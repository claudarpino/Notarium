using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
namespace Notarium.App;
internal sealed class MidiPlayer : IDisposable {
 IntPtr handle; LocalSynth? fallback;
 public string Backend=>fallback!=null?"Síntesis interna WASAPI":"MIDI Windows";
 [DllImport("winmm.dll")] static extern uint midiOutOpen(out IntPtr handle,uint device,IntPtr callback,IntPtr instance,uint flags);
 [DllImport("winmm.dll")] static extern uint midiOutShortMsg(IntPtr handle,uint message);
 [DllImport("winmm.dll")] static extern uint midiOutReset(IntPtr handle);
 [DllImport("winmm.dll")] static extern uint midiOutClose(IntPtr handle);
 [DllImport("winmm.dll")] static extern uint midiOutGetNumDevs();
 [DllImport("winmm.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] static extern uint midiOutGetErrorTextW(uint error,StringBuilder text,uint length);
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
 struct MidiOutCaps {public ushort Manufacturer,Product;public uint Version;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string Name;public ushort Technology,Voices,Notes,ChannelMask;public uint Support;}
 [DllImport("winmm.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] static extern uint midiOutGetDevCapsW(UIntPtr device,out MidiOutCaps caps,uint size);
 static string ErrorText(uint error){var text=new StringBuilder(256);return midiOutGetErrorTextW(error,text,256)==0?text.ToString():$"Código {error}";}
 public MidiPlayer(){
 uint count=midiOutGetNumDevs();var errors=new List<string>();
 // Prefer the Windows mapper, then local software synthesizers. Do not automatically send notes to external hardware.
 var candidates=new List<(uint Id,string Name)>{(uint.MaxValue,"Asignador MIDI de Windows")};
 for(uint id=0;id<count;id++){
 if(midiOutGetDevCapsW(new UIntPtr(id),out var caps,(uint)Marshal.SizeOf<MidiOutCaps>())!=0)continue;
 if(caps.Technology is 2 or 3 or 4 or 7)candidates.Add((id,caps.Name??$"Dispositivo {id}"));
 }
 foreach(var device in candidates){
 uint result=midiOutOpen(out var opened,device.Id,IntPtr.Zero,IntPtr.Zero,0);
 if(result==0&&opened!=IntPtr.Zero){handle=opened;return;}
 errors.Add($"{device.Name}: {ErrorText(result)} ({result})");
 }
 try{fallback=new LocalSynth();return;}catch(Exception ex){errors.Add("Síntesis interna WASAPI: "+ex.Message);}
 throw new InvalidOperationException("No se pudo abrir un sintetizador MIDI local.\nDispositivos MIDI detectados: "+count+"\n"+string.Join("\n",errors)+"\n\nComprobá que el servicio Audio de Windows esté activo y que ninguna otra aplicación esté utilizando el sintetizador.");
 }
 void Send(int status,int a,int b=0){if(fallback!=null){fallback.Send(status,a,b);return;}if(handle!=IntPtr.Zero){uint result=midiOutShortMsg(handle,(uint)(status|(a<<8)|(b<<16)));if(result!=0)throw new InvalidOperationException($"Error del sintetizador MIDI de Windows ({result}).");}}
 public void Program(int program,int channel=0)=>Send(0xc0|channel,Math.Clamp(program,0,127));
 public void On(int pitch,int velocity=85,int channel=0)=>Send(0x90|channel,Math.Clamp(pitch,0,127),Math.Clamp(velocity,0,127));
 public void Off(int pitch,int channel=0)=>Send(0x80|channel,Math.Clamp(pitch,0,127));
 public void Volume(int volume,int channel=0)=>Send(0xb0|channel,7,Math.Clamp(volume,0,127));
 public void Silence(){fallback?.Silence();if(handle!=IntPtr.Zero)midiOutReset(handle);}
 public void Dispose(){var local=fallback;fallback=null;local?.Dispose();var old=handle;if(old==IntPtr.Zero)return;handle=IntPtr.Zero;midiOutReset(old);midiOutClose(old);}
}
