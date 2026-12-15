namespace Notarium.Core;
public static class ScoreEdits {
 public static void DeleteStaff(Score score,int staff){
 if(score.StaffCount<=1||staff<0||staff>=score.StaffCount)throw new ArgumentOutOfRangeException(nameof(staff));
 int measures=MeasureLayout.Measures(score).Count;
 VoiceTimeline.Pin(score);
 score.Notes=score.Notes.Where(n=>n.StaffIndex!=staff).Select(n=>n.StaffIndex>staff?n with{StaffIndex=n.StaffIndex-1}:n).ToList();
 score.Staves.RemoveAt(staff);
 score.ClefChanges=score.ClefChanges.Where(k=>k.Key!=staff).ToDictionary(k=>k.Key>staff?k.Key-1:k.Key,k=>k.Value);
 score.GrandStaff=false;
 score.Clef=score.Staves[0].Clef;score.Instrument=score.Staves[0].Program;
 score.MinimumMeasures=Math.Max(score.MinimumMeasures,measures);
 }

 public static int InstrumentAt(Score score,int staff)=>score.Staves.Count>0?score.Staves[staff].Program:score.Instrument;
 public static void SetInstrument(Score score,int staff,int program){
 if(staff<0||staff>=score.StaffCount||program<0||program>127)throw new ArgumentOutOfRangeException();
 if(score.Staves.Count>0)score.Staves[staff]=score.Staves[staff] with{Program=program};
 if(staff==0)score.Instrument=program;
 }

 public static bool CanChangeClef(Score score,int staff,int from,string clef,int until=10001){
 if(staff<0||staff>=score.StaffCount||from<0||until<=from||until>10001||!ClefRules.IsValid(clef))return false;
 return VoiceTimeline.Build(score).Where(e=>e.Staff==staff&&e.Measure>=from&&e.Measure<until).All(e=>{var n=score.Notes[e.Index];int step=n.Step+PitchRules.Baseline(score.ClefOf(n))-PitchRules.Baseline(clef);return n.Rest||step>=-42&&step<=42;});
 }
 public static void ChangeClef(Score score,int staff,int from,string clef,int until=10001){
 if(!CanChangeClef(score,staff,from,clef,until))throw new ArgumentException("Cambio de clave fuera de rango.");
 string restore=score.ClefAt(staff,until);
 VoiceTimeline.Pin(score);
 for(int i=0;i<score.Notes.Count;i++){
 var n=score.Notes[i];if(n.StaffIndex!=staff||n.Measure<from||n.Measure>=until)continue;
 score.Notes[i]=n with{Step=n.Rest?n.Step:n.Step+PitchRules.Baseline(score.ClefOf(n))-PitchRules.Baseline(clef),LocalClef=null};
 }
 if(!score.ClefChanges.TryGetValue(staff,out var changes))score.ClefChanges[staff]=changes=new();
 foreach(int key in changes.Keys.Where(k=>k>=from&&k<until).ToArray())changes.Remove(key);
 if(from==0){if(score.Staves.Count>0)score.Staves[staff]=score.Staves[staff] with{Clef=clef};if(staff==0)score.Clef=clef;}
 else changes[from]=clef;
 if(until<=10000)changes[until]=restore;
 }
 public static void InsertMeasure(Score score,int at){
 int count=MeasureLayout.Measures(score).Count;if(at<0||at>count||count>=10001||at==0&&score.PickupTicks>0)throw new ArgumentOutOfRangeException(nameof(at));
 VoiceTimeline.Pin(score);for(int i=0;i<score.Notes.Count;i++){var n=score.Notes[i];if(n.Measure>=at)score.Notes[i]=n with{Measure=n.Measure+1};}
 Dictionary<int,T> Shift<T>(Dictionary<int,T> d)=>d.ToDictionary(v=>v.Key>=at?v.Key+1:v.Key,v=>v.Value);
 score.SystemBreaks=score.SystemBreaks.Select(v=>v>=at?v+1:v).ToHashSet();score.PageBreaks=score.PageBreaks.Select(v=>v>=at?v+1:v).ToHashSet();
 foreach(int staff in score.ClefChanges.Keys.ToArray())score.ClefChanges[staff]=Shift(score.ClefChanges[staff]);
 score.KeyChanges=Shift(score.KeyChanges);score.TempoChanges=Shift(score.TempoChanges);score.InternalTempoChanges=Shift(score.InternalTempoChanges);
 score.MeterChanges=Shift(score.MeterChanges);score.ImportedMeasureCapacities=Shift(score.ImportedMeasureCapacities);score.BarStyles=Shift(score.BarStyles);score.Endings=Shift(score.Endings);score.RepeatCounts=Shift(score.RepeatCounts);
 // Offsets are system-relative; recalculate layout after measure insertion.
 score.BarOffsets.Clear();score.MinimumMeasures=count+1;
 score.ConfirmedSystems=Math.Max(score.ConfirmedSystems,(score.MinimumMeasures+score.FixedMeasuresPerSystem-1)/score.FixedMeasuresPerSystem);
 }

 public static void DeleteSystem(Score score,int[] row,int[] counts,int rowIndex){
 if(row.Length==0||counts.Length<=1||rowIndex<0||rowIndex>=counts.Length||counts[rowIndex]!=row.Length||row[0]<0||row[0]==0&&score.PickupTicks>0||row.Where((m,i)=>m!=row[0]+i).Any())throw new ArgumentException("Sistema no eliminable.");
 int total=counts.Sum();
 if(row[^1]>=total||total<=row.Length)throw new ArgumentException("Sistema no eliminable.");
 // Freeze the displayed measure count before deleting, then remove the original interval backwards.
 score.MinimumMeasures=Math.Max(score.MinimumMeasures,total);
 for(int i=row.Length-1;i>=0;i--){
 // Fixed layout reserves measures through ConfirmedSystems; reduce this reservation during deletion.
 if(score.MeasuresPerSystem!=0){score.ConfirmedSystems=1;score.SystemMeasureCounts.Clear();score.SystemMeasureCounts[0]=1;}
 DeleteMeasure(score,row[i]);
 }
 score.MinimumMeasures=total-row.Length;
 if(score.MeasuresPerSystem!=0){
 var remaining=counts.Where((_,i)=>i!=rowIndex).ToArray();
 score.SystemMeasureCounts=remaining.Select((n,i)=>(n,i)).ToDictionary(v=>v.i,v=>v.n);
 score.ConfirmedSystems=remaining.Length;
 }
 }
 public static void DeleteMeasure(Score score,int at){
 int count=MeasureLayout.Measures(score).Count;
 if(count<=1||at<0||at>=count||at==0&&score.PickupTicks>0)throw new ArgumentOutOfRangeException(nameof(at));
 VoiceTimeline.Pin(score);
 var ids=score.Notes.Select((n,i)=>(n,i)).Where(v=>v.n.Measure==at).Select(v=>v.i).ToHashSet();
 foreach(var lane in VoiceTimeline.Build(score).GroupBy(e=>(e.Staff,e.Voice))){var a=lane.ToArray();for(int j=0;j+1<a.Length;j++)if(!ids.Contains(a[j].Index)&&ids.Contains(a[j+1].Index)){int i=a[j].Index;score.Notes[i]=score.Notes[i] with{Tie=false,Slur=false};}}
 foreach(int i in ids.OrderByDescending(i=>i))score.Notes.RemoveAt(i);
 for(int i=0;i<score.Notes.Count;i++){var n=score.Notes[i];if(n.Measure>at)score.Notes[i]=n with{Measure=n.Measure-1};}
 Dictionary<int,T> Shift<T>(Dictionary<int,T> d)=>d.Where(v=>v.Key!=at).ToDictionary(v=>v.Key>at?v.Key-1:v.Key,v=>v.Value);
 foreach(int staff in score.ClefChanges.Keys.ToArray()){string followingClef=score.ClefAt(staff,at+1);score.ClefChanges[staff]=Shift(score.ClefChanges[staff]);if(at<count-1&&score.ClefAt(staff,at)!=followingClef)score.ClefChanges[staff][at]=followingClef;}
 int followingKey=score.KeyAt(at+1),followingTempo=score.TempoAt(at+1);
 score.KeyChanges=Shift(score.KeyChanges);score.TempoChanges=Shift(score.TempoChanges);score.InternalTempoChanges=Shift(score.InternalTempoChanges);
 if(at<count-1){if(score.KeyAt(at)!=followingKey)score.KeyChanges[at]=followingKey;if(score.TempoAt(at)!=followingTempo)score.TempoChanges[at]=followingTempo;}
 var following=score.MeterAt(at+1);
 score.MeterChanges=Shift(score.MeterChanges);
 if(at<count-1&&score.MeterAt(at)!=following)score.MeterChanges[at]=following;
 score.SystemBreaks=score.SystemBreaks.Select(v=>v>at?v-1:v).Where(v=>v>0&&v<count-1).ToHashSet();score.PageBreaks=score.PageBreaks.Select(v=>v>at?v-1:v).Where(v=>v>0&&v<count-1).ToHashSet();
 score.ImportedMeasureCapacities=Shift(score.ImportedMeasureCapacities);score.BarStyles=Shift(score.BarStyles);score.Endings=Shift(score.Endings);score.RepeatCounts=Shift(score.RepeatCounts);
 score.BarOffsets.Clear();score.MinimumMeasures=count-1;
 }
 // Move an existing boundary without changing rhythm or the measure count.
 public static double BarOffset(int measure,double x,double start,double end,double left,double right,int perSystem=3){
 if(measure<0||measure%perSystem==perSystem-1||!double.IsFinite(x)||end<=start||right-left<80)return 0;
 double w=(end-start)/perSystem,standard=start+(measure%perSystem+1)*w;
 return Math.Clamp(Math.Clamp(x,left+40,right-40)-standard,-w*.25,w*.25);
 }
 public static int[] DeletionSet(Score score,IEnumerable<int> selection){
 var ids=selection.Where(i=>i>=0&&i<score.Notes.Count).ToHashSet();
 var timeline=VoiceTimeline.Build(score);
 var groups=timeline.Where(e=>ids.Contains(e.Index)&&score.Notes[e.Index].TupletGroup!=null).Select(e=>(e.Staff,e.Voice,e.Measure,score.Notes[e.Index].TupletGroup)).ToHashSet();
 foreach(var e in timeline)if(groups.Contains((e.Staff,e.Voice,e.Measure,score.Notes[e.Index].TupletGroup)))ids.Add(e.Index);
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
