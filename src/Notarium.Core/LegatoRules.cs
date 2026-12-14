namespace Notarium.Core;
public static class LegatoRules {
 // Curvature is measured from the chord between the actual endpoints, not the note centers.
 public static double CurveRise(double span,bool tie)=>Math.Clamp(span*(tie?0.15:0.20),tie?6:9,tie?16:24);

 public static bool Contiguous(Score s,VoiceEvent a,VoiceEvent b)=>a.Staff==b.Staff&&a.Voice==b.Voice&&Math.Abs(VoiceTimeline.MeasureStart(s,a.Measure)+a.Start+a.Duration-VoiceTimeline.MeasureStart(s,b.Measure)-b.Start)<=MeasureLayout.Epsilon;
 public static bool CanTie(Score s,VoiceEvent a,VoiceEvent b,IReadOnlyList<int> first,IReadOnlyList<int> second)=>!s.Notes[a.Index].Rest&&!s.Notes[b.Index].Rest&&!s.Notes[a.Index].Grace&&!s.Notes[b.Index].Grace&&Contiguous(s,a,b)&&first.Count>0&&first.SequenceEqual(second);
 public static List<(decimal Time,int Index,bool On)> Schedule(Score s,IEnumerable<int> order,Func<int,int[]> pitches){
 var pitchCache=new Dictionary<int,int[]>();int[] Cached(int i){if(!pitchCache.TryGetValue(i,out var value))pitchCache[i]=value=pitches(i);return value;}
 var timeline=VoiceTimeline.Build(s);var byMeasure=timeline.ToLookup(e=>e.Measure);var expanded=new List<(VoiceEvent Event,decimal Start)>();decimal cursor=0;
 foreach(int m in order){foreach(var e in byMeasure[m])expanded.Add((e,cursor+e.Start));cursor+=s.CapacityAt(m);}
 var result=new List<(decimal Time,int Index,bool On)>();
 foreach(var lane in expanded.GroupBy(v=>(v.Event.Staff,v.Event.Voice))){var a=lane.ToArray();var ornamentDelay=new Dictionary<int,decimal>();
 for(int k=0;k<a.Length;k++){if(!s.Notes[a[k].Event.Index].Grace)continue;int begin=k;while(k+1<a.Length&&s.Notes[a[k+1].Event.Index].Grace&&a[k+1].Start==a[begin].Start)k++;int target=k+1;if(target>=a.Length||s.Notes[a[target].Event.Index].Rest||a[target].Start!=a[begin].Start||a[target].Event.Duration<=0)continue;decimal span=Math.Min(a[target].Event.Duration/4,8m*(k-begin+1));decimal unit=span/(k-begin+1);for(int g=begin;g<=k;g++){decimal at=a[target].Start+(g-begin)*unit;result.Add((at,a[g].Event.Index,true));result.Add((at+unit,a[g].Event.Index,false));}ornamentDelay[target]=span;}
 for(int j=0;j<a.Length;j++){var e=a[j];var n=s.Notes[e.Event.Index];if(n.Rest||n.Grace)continue;int last=j;while(last+1<a.Length&&s.Notes[a[last].Event.Index].Tie&&!s.Notes[a[last+1].Event.Index].Rest&&!s.Notes[a[last+1].Event.Index].Grace&&Math.Abs(a[last].Start+a[last].Event.Duration-a[last+1].Start)<=MeasureLayout.Epsilon&&Contiguous(s,a[last].Event,a[last+1].Event)&&Cached(a[last].Event.Index).SequenceEqual(Cached(a[last+1].Event.Index)))last++;
 var end=a[last];decimal gate=last!=j?end.Event.Duration:n.Articulation=="Staccato"?e.Event.Duration/2:n.Articulation=="Tenuto"||n.Slur?e.Event.Duration:e.Event.Duration*0.92m;
 decimal attack=e.Start+ornamentDelay.GetValueOrDefault(j);decimal release=end.Start+gate;if(release>attack){result.Add((attack,e.Event.Index,true));result.Add((release,e.Event.Index,false));}j=last;}}
 return result.OrderBy(v=>v.Time).ThenBy(v=>v.On).ToList();
 }
}
