namespace Notarium.Core;
public static class MeasureLayout {
 public const decimal Epsilon=0.00000001m;
 public static List<List<int>> Measures(Score score){
 var result=new List<List<int>>{new()};if(score.Notes.Any(n=>n.Measure.HasValue||n.Voice!=1||n.StaffIndex!=0)){foreach(var e in VoiceTimeline.Build(score)){while(result.Count<=e.Measure)result.Add(new());result[e.Measure].Add(e.Index);}while(result.Count<score.MinimumMeasures)result.Add(new());return result;}decimal used=0;
 for(int i=0;i<score.Notes.Count;i++){decimal t=score.Notes[i].Ticks;
 if(used>0&&used+t>score.CapacityAt(result.Count-1)+Epsilon){result.Add(new());used=0;}
 result[^1].Add(i);used+=t;
 if(used>=score.CapacityAt(result.Count-1)-Epsilon&&i+1<score.Notes.Count){result.Add(new());used=0;}}
 while(result.Count<score.MinimumMeasures)result.Add(new());return result;}
 // Preserve requested positions where possible, but guarantee score order and distinct note heads.
 public static double[] Positions(IReadOnlyList<Note> notes,double left,double right){
 int n=notes.Count;var xs=new double[n];if(n==0)return xs;
 double lo=left+16,hi=Math.Max(lo,right-16),span=hi-lo,gap=n>1?Math.Min(18,span/(n-1)):0;
 for(int j=0;j<n;j++){double requested=notes[j].Horizontal is double h&&double.IsFinite(h)?Math.Clamp(h,0,1):j/(double)n;xs[j]=Math.Clamp(lo+requested*span,lo+j*gap,Math.Max(lo+j*gap,hi-(n-1-j)*gap));if(j>0)xs[j]=Math.Max(xs[j],xs[j-1]+gap);}
 return xs;}
}
