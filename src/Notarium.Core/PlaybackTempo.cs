namespace Notarium.Core;
public sealed class PlaybackTempo {
 public sealed record Segment(decimal Tick,double Milliseconds,int Bpm);
 public IReadOnlyList<Segment> Segments {get;}
 public decimal TotalTicks {get;}
 public PlaybackTempo(Score score,IEnumerable<int> order){
 var segments=new List<Segment>();decimal tick=0;double ms=0;
 foreach(int m in order){int bpm=score.TempoAt(m);if(segments.Count==0||segments[^1].Bpm!=bpm)segments.Add(new(tick,ms,bpm));decimal length=score.CapacityAt(m),local=0;foreach(var change in score.TemposInside(m)){if(change.Key<=0||change.Key>=length)continue;ms+=(double)(change.Key-local)*60000/(bpm*64);local=change.Key;bpm=change.Value;if(segments[^1].Bpm!=bpm)segments.Add(new(tick+local,ms,bpm));}ms+=(double)(length-local)*60000/(bpm*64);tick+=length;}
 if(segments.Count==0)segments.Add(new(0,0,score.Tempo));
 Segments=segments;TotalTicks=tick;
 }
 public double MillisecondsAt(decimal tick){var s=Segments.LastOrDefault(v=>v.Tick<=tick)??Segments[0];return s.Milliseconds+(double)(tick-s.Tick)*60000/(s.Bpm*64);}
 public decimal TickAt(double ms){var s=Segments.LastOrDefault(v=>v.Milliseconds<=ms)??Segments[0];return Math.Clamp(s.Tick+(decimal)((ms-s.Milliseconds)*s.Bpm*64/60000),0,TotalTicks);}
 public static IEnumerable<(decimal Tick,bool Accent)> Clicks(Score score,IEnumerable<int> order){decimal start=0;foreach(int m in order){var meter=score.MeterAt(m);decimal beat=256m/meter.Denominator;if(meter.Denominator==8&&meter.Numerator>=6&&meter.Numerator%3==0)beat*=3;decimal length=score.CapacityAt(m);for(decimal t=0;t<length;t+=beat)yield return(start+t,t==0);start+=length;}}
}
