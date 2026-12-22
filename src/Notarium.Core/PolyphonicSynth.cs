namespace Notarium.Core;
// Offline procedural fallback. No sample bank or MIDI device is required.
public sealed class PolyphonicSynth {
 public const int SampleRate=44100;
 readonly object sync=new();
 readonly int[] programs=new int[16];
 readonly int[] volumes=Enumerable.Repeat(100,16).ToArray();
 readonly List<Voice> voices=new();
 sealed class Voice {public int Channel,Pitch,Program;public double Phase,Increment,Gain,Age,Envelope;public bool Released;}
 public void Send(int status,int a,int b){int ch=status&15;a=Math.Clamp(a,0,127);b=Math.Clamp(b,0,127);lock(sync){switch(status&240){
 case 0xc0:programs[ch]=a;break;
 case 0xb0:if(a==7)volumes[ch]=b;else if(a is 120 or 123)voices.RemoveAll(v=>v.Channel==ch);break;
 case 0x90 when b>0:
 foreach(var v in voices.Where(v=>v.Channel==ch&&v.Pitch==a))v.Released=true;
 if(voices.Count>=96)voices.RemoveAt(0);
 voices.Add(new Voice{Channel=ch,Pitch=a,Program=programs[ch],Gain=b/127.0,Increment=2*Math.PI*440*Math.Pow(2,(a-69)/12.0)/SampleRate});break;
 case 0x80:case 0x90:foreach(var v in voices.Where(v=>v.Channel==ch&&v.Pitch==a))v.Released=true;break;
 }}}
 public void Clear(){lock(sync)voices.Clear();}
 public void Render(Span<float> output){lock(sync){output.Clear();for(int i=0;i+1<output.Length;i+=2){double sum=0;foreach(var v in voices){
 v.Age+=1.0/SampleRate;v.Envelope=v.Released?Math.Max(0,v.Envelope-1.0/(.025*SampleRate)):Math.Min(1,v.Envelope+1.0/(.008*SampleRate));
 double fundamental=Math.Sin(v.Phase),wave=fundamental;int family=v.Program/8;
 if(v.Channel==9){wave=Math.Sin(v.Phase*1.71)+.35*Math.Sin(v.Phase*3.13);wave*=Math.Exp(-v.Age*32);if(v.Age>.2)v.Released=true;}
 else if(family is 0 or 3){wave=(fundamental+.28*Math.Sin(v.Phase*2)+.12*Math.Sin(v.Phase*3))*Math.Exp(-v.Age*(family==0?1.4:2.8));}
 else if(family is 5 or 6 or 7)wave=fundamental+.22*Math.Sin(v.Phase*2)+.14*Math.Sin(v.Phase*3);
 else wave=fundamental+.15*Math.Sin(v.Phase*3);
 sum+=wave*v.Gain*v.Envelope*volumes[v.Channel]/127.0*.16;
 v.Phase+=v.Increment;if(v.Phase>=2*Math.PI)v.Phase-=2*Math.PI;
 }float sample=(float)Math.Tanh(sum);output[i]=sample;output[i+1]=sample;}voices.RemoveAll(v=>v.Released&&v.Envelope<=0);}}
}
