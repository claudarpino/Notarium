namespace Notarium.Core;
public static class ScoreEdits {
 // Move an existing boundary without changing rhythm or the measure count.
 public static double BarOffset(int measure,double x,double start,double end,double left,double right){
 if(measure<0||measure%3==2||!double.IsFinite(x)||end<=start||right-left<80)return 0;
 double w=(end-start)/3,standard=start+(measure%3+1)*w;
 return Math.Clamp(Math.Clamp(x,left+40,right-40)-standard,-w*.25,w*.25);
 }
 public static int[] DeletionSet(Score score,IEnumerable<int> selection){
 var ids=selection.Where(i=>i>=0&&i<score.Notes.Count).ToHashSet();
 var groups=ids.Select(i=>score.Notes[i].TupletGroup).OfType<string>().ToHashSet();
 foreach(int i in Enumerable.Range(0,score.Notes.Count))if(score.Notes[i].TupletGroup is string g&&groups.Contains(g))ids.Add(i);
 return ids.OrderBy(i=>i).ToArray();
 }
 public static void Delete(Score score,IEnumerable<int> selection){
 var ids=DeletionSet(score,selection).ToHashSet();if(ids.Count==0)return;
 var timeline=VoiceTimeline.Build(score);VoiceTimeline.Pin(score);
 // Remove ties/slurs whose next note is removed, never connect to an unrelated note.
 foreach(var lane in timeline.GroupBy(e=>(e.Staff,e.Voice))){var a=lane.ToArray();for(int j=0;j+1<a.Length;j++)if(!ids.Contains(a[j].Index)&&ids.Contains(a[j+1].Index)){int i=a[j].Index;score.Notes[i]=score.Notes[i] with{Tie=false,Slur=false};}}
 foreach(int i in ids.OrderByDescending(i=>i))score.Notes.RemoveAt(i);
 }
}
