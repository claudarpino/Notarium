namespace Notarium.Core;
public static class EngravingLayout {
 // Width demand uses distinct rhythmic columns, accidentals, grace notes and clef changes.
 public static double MeasureDemand(Score s,IEnumerable<VoiceEvent> events){
 var a=events.ToArray();var columns=a.GroupBy(e=>e.Start).ToArray();
 return Math.Max(90,26+columns.Sum(g=>7.5+g.Max(e=>{var n=s.Notes[e.Index];return (n.Accidental!=0?2:0)+(n.ChordAccidentals?.Count>0?3:0)+(n.Grace?4:0); })));
 }
 // Conservative ink extents, in the same units as the 10-unit staff-line spacing.
 public static (int Above,int Below) StaffExtents(IEnumerable<Note> notes){
 int above=45,below=65;
 foreach(var n in notes){if(n.Rest)continue;
 var steps=new[]{n.Step}.Concat((n.Chord??Array.Empty<int>()).Select(o=>n.Step+o));
 int high=steps.Max(),low=steps.Min();
 above=Math.Max(above,high*5-40+(n.TupletActual>1?65:42));
 below=Math.Max(below,40-low*5+42);
 }
 return(above,below);
 }
 public static (int[] Offsets,int Top,int Height) SystemGeometry(Score score,IEnumerable<Note> notes){
 var groups=notes.ToLookup(n=>n.StaffIndex);
 var extents=Enumerable.Range(0,score.StaffCount).Select(i=>StaffExtents(groups[i])).ToArray();
 int[] offsets=new int[score.StaffCount];int top=Math.Max(45,extents[0].Above+5);
 for(int i=1;i<offsets.Length;i++)offsets[i]=offsets[i-1]+Math.Max(105,extents[i-1].Below+extents[i].Above+8);
 return(offsets,top,top+offsets[^1]+extents[^1].Below+10);
 }
 public static int StaffGap((int Above,int Below) upper,(int Above,int Below) lower)=>Math.Max(140,upper.Below+lower.Above+16);
 public static Dictionary<int,int> AccidentalColumns(IEnumerable<int> steps){
 var result=new Dictionary<int,int>();var last=new List<int>();
 foreach(int step in steps.Distinct().OrderByDescending(v=>v)){int c=0;while(c<last.Count&&last[c]-step<6)c++;if(c==last.Count)last.Add(step);else last[c]=step;result[step]=c;}
 return result;
 }
 public static List<int[]> FixedSystems(Score score,int measures){
 var result=new List<int[]>();int start=0;
 for(int row=0;row<score.ConfirmedSystems||start<measures;row++){
 int count=score.SystemMeasureCounts.GetValueOrDefault(row,score.FixedMeasuresPerSystem);
 count=Math.Clamp(count,1,8);result.Add(Enumerable.Range(start,count).ToArray());start+=count;
 }
 return result;
 }
 public static List<int[]> Systems(IReadOnlyList<double> demands,double width,ISet<int>? breaks=null){
 var result=new List<int[]>();var row=new List<int>();double used=0;
 for(int i=0;i<demands.Count;i++){double demand=Math.Min(width,Math.Max(90,demands[i]));if(row.Count>0&&(used+demand>width||row.Count==4||breaks?.Contains(i)==true)){result.Add(row.ToArray());row.Clear();used=0;}row.Add(i);used+=demand;}
 if(row.Count>0)result.Add(row.ToArray());return result;
 }
 public static double[] Boundaries(IReadOnlyList<double> demands,double left,double right){
 double total=demands.Sum(d=>Math.Max(90,d));var result=new double[demands.Count+1];result[0]=left;
 for(int i=0;i<demands.Count;i++)result[i+1]=result[i]+(right-left)*Math.Max(90,demands[i])/total;
 if(demands.Count>0)result[^1]=right;return result;
 }

 public static double[] OffsetBoundaries(double[] natural,int[] measures,IReadOnlyDictionary<int,double> offsets){
 var result=(double[])natural.Clone();
 for(int i=1;i<result.Length-1;i++){
 double gap=Math.Min(40,Math.Min(natural[i]-natural[i-1],natural[i+1]-natural[i])*.5);
 double lo=Math.Max(result[i-1]+gap,natural[i]-(natural[i]-natural[i-1])*.45);
 double hi=Math.Min(natural[i+1]-gap,natural[i]+(natural[i+1]-natural[i])*.45);
 result[i]=Math.Clamp(natural[i]+offsets.GetValueOrDefault(measures[i-1]),lo,Math.Max(lo,hi));
 }
 return result;
 }
 public static double[] ManualPositions(Score score,IReadOnlyList<int> ids,double[] automatic,double left,double right){
 var xs=(double[])automatic.Clone();double lo=left+16,hi=Math.Max(lo,right-16),span=hi-lo;
 foreach(var lane in Enumerable.Range(0,ids.Count).GroupBy(j=>(score.Notes[ids[j]].StaffIndex,score.Notes[ids[j]].Voice))){
 var positions=lane.ToArray();double gap=positions.Length>1?Math.Min(10,span/(positions.Length-1)):0;
 for(int k=0;k<positions.Length;k++){int j=positions[k];var n=score.Notes[ids[j]];double target=n.Horizontal is double h&&double.IsFinite(h)?lo+Math.Clamp(h,0,1)*span:automatic[j];double lower=k==0?lo:xs[positions[k-1]]+gap;double upper=Math.Max(lower,hi-(positions.Length-1-k)*gap);xs[j]=Math.Clamp(target,lower,upper);}
 }return xs;
 }

 public static Dictionary<decimal,double> AdaptiveColumns(Score score,IEnumerable<VoiceEvent> events,double left,double right){
 var groups=events.GroupBy(e=>e.Start).OrderBy(g=>g.Key).ToArray();
 var result=new Dictionary<decimal,double>();if(groups.Length==0)return result;
 var before=groups.Select(g=>g.Max(e=>{
 var n=score.Notes[e.Index];
 var steps=(n.ChordAccidentals?.Keys??Enumerable.Empty<int>()).Select(o=>n.Step+o).Concat(n.Accidental!=0?new[]{n.Step}:Array.Empty<int>());
 var columns=AccidentalColumns(steps);
 return Math.Max(8,columns.Count==0?8:23+11*columns.Values.Max())+(n.Grace?8:0);
 })).ToArray();
 double available=Math.Max(1,right-left-12);
 double required=before.Sum()+groups.Length*10;
 double scale=Math.Min(1,available/Math.Max(1,required));
 double extra=Math.Max(0,available-required)/(groups.Length+1);
 double x=left+6+extra;
 for(int i=0;i<groups.Length;i++){x+=before[i]*scale;result[groups[i].Key]=x;x+=10*scale+extra;}
 return result;
 }
 public static Dictionary<decimal,double> Columns(IEnumerable<decimal> starts,decimal capacity,double left,double right){
 var times=starts.Distinct().OrderBy(t=>t).ToArray();var result=new Dictionary<decimal,double>();if(times.Length==0)return result;
 double lo=left+16,hi=Math.Max(lo,right-16),span=hi-lo;
 double gap=times.Length>1?Math.Min(18,span/(times.Length-1)):0;
 for(int i=0;i<times.Length;i++){double desired=lo+(double)Math.Clamp(times[i]/Math.Max(1,capacity),0,1)*span;double lower=i==0?lo:result[times[i-1]]+gap;double upper=Math.Max(lower,hi-(times.Length-1-i)*gap);result[times[i]]=Math.Clamp(desired,lower,upper);}
 return result;
 }
 // Resolve simultaneous voice collisions after manual positioning, without modifying saved coordinates.
 public static double[] SeparateVoicePositions(Score score,IReadOnlyList<int> ids,double[] positions,IReadOnlyDictionary<int,VoiceEvent> events,double left,double right){
 var xs=(double[])positions.Clone();double lo=left+7,hi=Math.Max(lo,right-7);
 foreach(var cluster in Enumerable.Range(0,ids.Count).Where(j=>events.ContainsKey(ids[j])).GroupBy(j=>{var e=events[ids[j]];return(e.Measure,e.Staff,e.Start);})){
 var occupied=new List<(double X,int Low,int High,int Voice)>();
 foreach(int j in cluster.OrderBy(j=>events[ids[j]].Voice)){
 var n=score.Notes[ids[j]];if(n.Rest)continue;
 var steps=(n.Chord??Array.Empty<int>()).Select(v=>n.Step+v).Append(n.Step).ToArray();
 if(score.Staves.Count>n.StaffIndex&&InstrumentRules.IsTab(score.Staves[n.StaffIndex].Kind))steps=new[]{n.TabString*2};
 else if(score.Staves.Count>n.StaffIndex&&score.Staves[n.StaffIndex].Kind=="Drums")steps=new[]{InstrumentRules.DrumStep(n.DrumPitch)};
 int low=steps.Min(),high=steps.Max();if(n.Duration!=1){if(n.StemDirection==1||n.StemDirection==0&&n.Voice==1)high+=7;else low-=7;}
 bool Free(double x)=>occupied.All(o=>o.Voice==n.Voice||Math.Abs(o.X-x)>=14||low>o.High+1||high<o.Low-1);
 double original=xs[j];if(!Free(original)){for(int k=1;k<=8;k++){double a=original+k*14,b=original-k*14;if(a<=hi&&Free(a)){xs[j]=a;break;}if(b>=lo&&Free(b)){xs[j]=b;break;}}}
 occupied.Add((xs[j],low,high,n.Voice));
 }}return xs;
 }
 public static Dictionary<int,double> HeadOffsets(Score score,IEnumerable<VoiceEvent> events){
 var result=new Dictionary<int,double>();
 foreach(var cluster in events.GroupBy(e=>(e.Measure,e.Staff,e.Start))){
 var occupied=new List<(int Step,double Offset)>();
 foreach(var e in cluster.OrderBy(e=>e.Voice)){var n=score.Notes[e.Index];if(n.Rest)continue;
 var steps=new[]{n.Step}.Concat((n.Chord??Array.Empty<int>()).Select(v=>n.Step+v)).ToArray();
 if(score.Staves.Count>e.Staff&&InstrumentRules.IsTab(score.Staves[e.Staff].Kind))steps=new[]{n.TabString*2};
 else if(score.Staves.Count>e.Staff&&score.Staves[e.Staff].Kind=="Drums")steps=new[]{InstrumentRules.DrumStep(n.DrumPitch)};
 double offset=0;while(occupied.Any(o=>Math.Abs(o.Offset-offset)<11&&steps.Any(s=>Math.Abs(s-o.Step)<=1)))offset+=12;
 result[e.Index]=offset;foreach(int step in steps)occupied.Add((step,offset));
 }}
 return result;
 }
}
