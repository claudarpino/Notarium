namespace Notarium.Core;
public static class RhythmRules {
 public static int[] BeatGroups(Score s){
 var parts=(s.BeatGrouping??"").Split('+',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries);
 if(parts.Length>0&&parts.All(p=>int.TryParse(p,out int v)&&v>0&&v<=32)){var a=parts.Select(int.Parse).ToArray();if(a.Sum()==s.Numerator)return a;}
 if(s.Numerator>=6&&s.Numerator%3==0)return Enumerable.Repeat(3,s.Numerator/3).ToArray();
 if(s.Denominator>=8&&s.Numerator>=5&&s.Numerator%2==1)return Enumerable.Repeat(2,(s.Numerator-3)/2).Append(3).ToArray();
 return Enumerable.Repeat(1,s.Numerator).ToArray();
 }
 public static int Levels(Note n)=>n.Rest?0:n.Duration switch{8=>1,16=>2,32=>3,64=>4,_=>0};
 public static List<int[]> BeamGroups(Score s,List<List<int>> measures){
 var result=new List<int[]>();
 var boundaries=new List<decimal>{0};foreach(int b in BeatGroups(s))boundaries.Add(boundaries[^1]+b*256m/s.Denominator);
 for(int mi=0;mi<measures.Count;mi++){foreach(var m in measures[mi].GroupBy(i=>(s.Notes[i].StaffIndex,s.Notes[i].Voice)).Select(g=>g.ToArray())){decimal pos=s.Capacity-s.CapacityAt(mi);int prev=-1;string? group=null;var run=new List<int>();
 void Flush(){if(run.Count>1)result.Add(run.ToArray());run.Clear();}
 foreach(int i in m){var n=s.Notes[i];int beat=boundaries.FindLastIndex(v=>v<=pos+0.00000001m);bool fits=beat>=0&&beat+1<boundaries.Count&&pos+n.Ticks<=boundaries[beat+1]+0.00000001m;
 if(Levels(n)==0||n.BeamMode==2){Flush();prev=-1;}else{bool force=n.BeamMode==1&&run.Count>0;if(n.BeamMode==3||!force&&(!s.AutoBeam||!fits||beat!=prev||group!=n.TupletGroup))Flush();run.Add(i);prev=beat;group=n.TupletGroup;}pos+=n.Ticks;}Flush();}
 }return result;
 }
 public static List<int> RepeatMeasures(Score s,int count){
 var order=new List<int>();int start=0;
 for(int m=0;m<count;m++){s.BarStyles.TryGetValue(m,out var style);bool end=style=="Fin repetición"||style=="Ambas repeticiones";
 if(s.Endings.GetValueOrDefault(m)!=2)order.Add(m);
 if(end){int passes=Math.Clamp(s.RepeatCounts.GetValueOrDefault(m,2),2,8);
 for(int pass=2;pass<=passes;pass++){for(int j=start;j<=m;j++){int ending=s.Endings.GetValueOrDefault(j);if(ending==0||ending==1&&pass<passes||ending==2&&pass==passes)order.Add(j);}}
 start=m+1;}
 if(s.Endings.GetValueOrDefault(m)==2&&!end)order.Add(m);
 if(style=="Inicio repetición"||style=="Ambas repeticiones")start=m+1;
 }return order;}
 public static List<int> RepeatOrder(Score s,List<List<int>> measures)=>RepeatMeasures(s,measures.Count).SelectMany(m=>measures[m]).ToList();
}
