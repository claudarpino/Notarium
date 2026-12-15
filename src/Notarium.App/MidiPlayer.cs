using System.Runtime.InteropServices;
namespace Notarium.App;
internal sealed class MidiPlayer : IDisposable {
 IntPtr handle;
 [DllImport("winmm.dll")] static extern uint midiOutOpen(out IntPtr handle,uint device,IntPtr callback,IntPtr instance,uint flags);
 [DllImport("winmm.dll")] static extern uint midiOutShortMsg(IntPtr handle,uint message);
 [DllImport("winmm.dll")] static extern uint midiOutReset(IntPtr handle);
 [DllImport("winmm.dll")] static extern uint midiOutClose(IntPtr handle);
 public MidiPlayer(){if(midiOutOpen(out handle,0xffffffff,IntPtr.Zero,IntPtr.Zero,0)!=0)throw new InvalidOperationException("No se pudo abrir el sintetizador MIDI de Windows.");}
 void Send(int status,int a,int b=0){if(handle!=IntPtr.Zero){uint result=midiOutShortMsg(handle,(uint)(status|(a<<8)|(b<<16)));if(result!=0)throw new InvalidOperationException($"Error del sintetizador MIDI de Windows ({result}).");}}
 public void Program(int program,int channel=0)=>Send(0xc0|channel,Math.Clamp(program,0,127));
 public void On(int pitch,int velocity=85,int channel=0)=>Send(0x90|channel,Math.Clamp(pitch,0,127),Math.Clamp(velocity,0,127));
 public void Off(int pitch,int channel=0)=>Send(0x80|channel,Math.Clamp(pitch,0,127));
 public void Volume(int volume,int channel=0)=>Send(0xb0|channel,7,Math.Clamp(volume,0,127));
 public void Silence(){if(handle!=IntPtr.Zero)midiOutReset(handle);}
 public void Dispose(){if(handle==IntPtr.Zero)return;Silence();midiOutClose(handle);handle=IntPtr.Zero;}
}
