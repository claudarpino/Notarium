namespace Notarium.Core;
public readonly record struct VoiceEvent(int Index,int Measure,int Voice,decimal Start,decimal Duration,int Staff=0);
public static class VoiceTimeline {
 public static List<VoiceEvent> Build(Score s){
 var result=new List<VoiceEvent>();var cursor=new Dictionary<(int,int),(int Measure,decimal Used)>();var used=new Dictionary<(int,int,int),decimal>();
 for(int i=0;i<s.Notes.Count;i++){var n=s.Notes[i];int voice=Math.Clamp(n.Voice,1,4);int staff=n.StaffIndex;var lane=(staff,voice);var c=cursor.GetValueOrDefault(lane);
 int m=n.Measure??c.Measure;decimal start=n.ImportedStart??(n.Measure.HasValue?used.GetValueOrDefault((m,staff,voice)):m==c.Measure?c.Used:0);
 if(n.ImportedStart==null&&n.Measure==null&&start>0&&start+n.Ticks>s.CapacityAt(m)+MeasureLayout.Epsilon){m++;start=0;}
 result.Add(new(i,m,voice,start,n.Ticks,staff));decimal end=start+n.Ticks;used[(m,staff,voice)]=Math.Max(used.GetValueOrDefault((m,staff,voice)),end);
 cursor[lane]=n.Measure==null&&end>=s.CapacityAt(m)-MeasureLayout.Epsilon?(m+1,0):(m,end);
 }
 return result.OrderBy(e=>e.Measure).ThenBy(e=>e.Start).ThenBy(e=>e.Staff).ThenBy(e=>e.Voice).ThenBy(e=>e.Index).ToList();}
 public static void Pin(Score s){foreach(var e in Build(s))s.Notes[e.Index]=s.Notes[e.Index] with{Measure=e.Measure};}
 public static bool Fits(Score s,int measure,int voice,decimal ticks,int staff=0)=>ticks>0&&Build(s).Where(e=>e.Measure==measure&&e.Voice==voice&&e.Staff==staff).Select(e=>e.Start+e.Duration).DefaultIfEmpty(0).Max()+ticks<=s.CapacityAt(measure)+MeasureLayout.Epsilon;
 public static int NextMeasure(Score s,int voice,decimal ticks,int staff=0){var a=Build(s).Where(e=>e.Voice==voice&&e.Staff==staff).ToArray();int m=a.Length==0?0:a.Max(e=>e.Measure);return Fits(s,m,voice,ticks,staff)?m:m+1;}
 public static decimal MeasureStart(Score s,int m)=>m<=0?0:s.MeterChanges.Count==0?s.CapacityAt(0)+(decimal)(m-1)*s.Capacity+s.ImportedMeasureCapacities.Where(v=>v.Key>0&&v.Key<m).Sum(v=>v.Value-s.Capacity):Enumerable.Range(0,m).Sum(s.CapacityAt);
}
