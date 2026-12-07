namespace Notarium.Core;
public readonly record struct VoiceEvent(int Index,int Measure,int Voice,decimal Start,decimal Duration);
public static class VoiceTimeline {
 public static List<VoiceEvent> Build(Score s){
 var result=new List<VoiceEvent>();var cursor=new Dictionary<int,(int Measure,decimal Used)>();var used=new Dictionary<(int,int),decimal>();
 for(int i=0;i<s.Notes.Count;i++){var n=s.Notes[i];int voice=Math.Clamp(n.Voice,1,4);var c=cursor.GetValueOrDefault(voice);
 int m=n.Measure??c.Measure;decimal start=n.Measure.HasValue?used.GetValueOrDefault((m,voice)):m==c.Measure?c.Used:0;
 if(n.Measure==null&&start>0&&start+n.Ticks>s.CapacityAt(m)+MeasureLayout.Epsilon){m++;start=0;}
 result.Add(new(i,m,voice,start,n.Ticks));decimal end=start+n.Ticks;used[(m,voice)]=end;
 cursor[voice]=n.Measure==null&&end>=s.CapacityAt(m)-MeasureLayout.Epsilon?(m+1,0):(m,end);
 }
 return result.OrderBy(e=>e.Measure).ThenBy(e=>e.Start).ThenBy(e=>e.Voice).ThenBy(e=>e.Index).ToList();}
 public static void Pin(Score s){foreach(var e in Build(s))s.Notes[e.Index]=s.Notes[e.Index] with{Measure=e.Measure};}
 public static bool Fits(Score s,int measure,int voice,decimal ticks)=>ticks>0&&Build(s).Where(e=>e.Measure==measure&&e.Voice==voice).Sum(e=>e.Duration)+ticks<=s.CapacityAt(measure)+MeasureLayout.Epsilon;
 public static int NextMeasure(Score s,int voice,decimal ticks){var a=Build(s).Where(e=>e.Voice==voice).ToArray();int m=a.Length==0?0:a.Max(e=>e.Measure);return Fits(s,m,voice,ticks)?m:m+1;}
 public static decimal MeasureStart(Score s,int m)=>m<=0?0:s.CapacityAt(0)+(m-1)*s.Capacity;
}
