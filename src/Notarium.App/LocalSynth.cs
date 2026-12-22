using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;
using Notarium.Core;
namespace Notarium.App;
internal sealed class LocalSynth : IDisposable {
 readonly PolyphonicSynth synth=new();
 readonly WasapiOut output;
 Exception? fault;
 bool disposed;
 sealed class Source(PolyphonicSynth synth):ISampleProvider {
 public WaveFormat WaveFormat {get;}=WaveFormat.CreateIeeeFloatWaveFormat(PolyphonicSynth.SampleRate,2);
 public int Read(float[] buffer,int offset,int count){synth.Render(buffer.AsSpan(offset,count));return count;}
 }
 public LocalSynth(){
 output=new WasapiOut(AudioClientShareMode.Shared,true,50);
 try{output.PlaybackStopped+=(_,e)=>{if(e.Exception!=null)System.Threading.Volatile.Write(ref fault,e.Exception);};output.Init(new SampleToWaveProvider(new Source(synth)));output.Play();}
 catch{output.Dispose();throw;}
 }
 public void Send(int status,int a,int b){if(disposed)throw new ObjectDisposedException(nameof(LocalSynth));if(System.Threading.Volatile.Read(ref fault) is Exception ex)throw new InvalidOperationException("Error de salida WASAPI.",ex);synth.Send(status,a,b);}
 public void Silence()=>synth.Clear();
 public void Dispose(){if(disposed)return;disposed=true;synth.Clear();try{output.Stop();}finally{output.Dispose();}}
}
