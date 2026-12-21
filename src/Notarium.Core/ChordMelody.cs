namespace Notarium.Core;
public sealed record HarmonyChoice(int Index,int Measure,decimal Beat,string Symbol,int[] Offsets,int[] Midi);
public static class ChordMelody {
 static int Mod(int n,int d)=>(n%d+d)%d;
 static readonly string[] Names={"C","D","E","F","G","A","B"};
 public static IReadOnlyList<HarmonyChoice> Suggest(Score s,int staff,int voice,int tones,int perMeasure,bool minor,bool below,IEnumerable<int>? selection=null){
 if(tones is <2 or >3||perMeasure is <1 or >2)throw new ArgumentOutOfRangeException();
 if(staff<0||staff>=s.StaffCount||voice<1||voice>4)throw new ArgumentOutOfRangeException();
 if(s.Staves.Count>staff&&s.Staves[staff].Kind!="Standard")return Array.Empty<HarmonyChoice>();
 var chosen=selection?.ToHashSet();var timeline=VoiceTimeline.Build(s);
 var resolved=PitchRules.Resolve(s,MeasureLayout.Measures(s));
 // Resolve the accompaniment pitches using the existing notation model, not a separate audio-only chord.
 var result=new List<HarmonyChoice>();int tonic=Mod(s.Key*4+(minor?5:0),7);
 int[] roots={tonic,Mod(tonic+4,7),Mod(tonic+3,7),Mod(tonic+5,7),Mod(tonic+1,7),Mod(tonic+2,7),Mod(tonic+6,7)};
 var lane=timeline.Where(e=>e.Staff==staff&&e.Voice==voice).ToArray();
 var tied=new HashSet<int>();for(int i=0;i<lane.Length;i++)if(s.Notes[lane[i].Index].Tie){tied.Add(lane[i].Index);if(i+1<lane.Length)tied.Add(lane[i+1].Index);}
 foreach(var measure in lane.GroupBy(e=>e.Measure)){
 for(int slot=0;slot<perMeasure;slot++){
 decimal start=s.CapacityAt(measure.Key)*slot/perMeasure,end=s.CapacityAt(measure.Key)*(slot+1)/perMeasure;
 foreach(var e in measure.Where(e=>e.Start>=start&&e.Start<end&&!s.Notes[e.Index].Rest&&!tied.Contains(e.Index)&&(chosen==null||chosen.Contains(e.Index))&&(s.Notes[e.Index].Chord?.Length??0)==0)){
 var n=s.Notes[e.Index];string clef=s.ClefAt(staff);int degree=Mod(PitchRules.Baseline(clef)+n.Step,7);
 int melody=PitchRules.Midi(clef,n.Step,resolved[e.Index][n.Step]);
 if(resolved[e.Index][n.Step]!=PitchRules.KeyAlter(s.Key,degree))continue;
 HarmonyChoice? best=null;
 foreach(int root in roots){
 int[] degrees={root,Mod(root+2,7),Mod(root+4,7)};if(!degrees.Contains(degree))continue;
 var offsets=new List<int>();
 foreach(int target in degrees.Where(d=>d!=degree)){
 int off=below?-Mod(degree-target,7):Mod(target-degree,7);
 if(off!=0&&n.Step+off>=-8&&n.Step+off<=16)offsets.Add(off);
 }
 var arr=offsets.OrderBy(Math.Abs).Take(tones-1).ToArray();if(arr.Length!=tones-1)continue;
 // Run the normal pitch resolver on the proposed chord to catch contextual accidentals.
 var old=s.Notes[e.Index];Dictionary<int,int> pitches;
 try{s.Notes[e.Index]=old with{Chord=arr};pitches=PitchRules.Resolve(s,MeasureLayout.Measures(s))[e.Index];}
 finally{s.Notes[e.Index]=old;}
 if(arr.Any(o=>pitches[n.Step+o]!=PitchRules.KeyAlter(s.Key,Mod(degree+o,7))))continue;
 int rootStep=n.Step+Mod(root-degree,7);
 int rootMidi=PitchRules.Midi(clef,rootStep,PitchRules.KeyAlter(s.Key,root));
 int third=PitchRules.Midi(clef,rootStep+2,PitchRules.KeyAlter(s.Key,Mod(root+2,7)))-rootMidi;
 int fifth=PitchRules.Midi(clef,rootStep+4,PitchRules.KeyAlter(s.Key,Mod(root+4,7)))-rootMidi;
 int alt=PitchRules.KeyAlter(s.Key,root);
 string symbol=Names[root]+(alt==1?"#":alt==-1?"b":"")+(fifth==6?"dim":third==3?"m":"");
 best=new(e.Index,e.Measure,e.Start/64+1,symbol,arr,new[]{melody}.Concat(arr.Select(o=>PitchRules.Midi(clef,n.Step+o,pitches[n.Step+o]))).ToArray());break;
 }
 if(best!=null){result.Add(best);break;}
 }
 }}
 return result;
 }
 public static Note MelodyStem(Note n)=>n.StemDirection==0?n with{StemDirection=1}:n;
 public static bool TryPlanHarmony(Score s,int melodyIndex,Note figure,IEnumerable<int> steps,out Note? harmony,out int existingIndex){
 harmony=null;existingIndex=-1;if(melodyIndex<0||melodyIndex>=s.Notes.Count)return false;var melody=s.Notes[melodyIndex];if(melody.Rest||figure.Rest||figure.Ticks<=0)return false;
 var timeline=VoiceTimeline.Build(s);var at=timeline.First(e=>e.Index==melodyIndex);if(at.Start+figure.Ticks>s.CapacityAt(at.Measure)+MeasureLayout.Epsilon)return false;
 var pitches=steps.Distinct().ToArray();if(pitches.Length==0||pitches.Any(p=>p< -42||p>42))return false;
 foreach(int voice in Enumerable.Range(1,4).Where(v=>v!=melody.Voice).OrderBy(v=>v==2?0:1)){
 var overlap=timeline.Where(e=>e.Staff==at.Staff&&e.Measure==at.Measure&&e.Voice==voice&&e.Start<at.Start+figure.Ticks-MeasureLayout.Epsilon&&e.Start+e.Duration>at.Start+MeasureLayout.Epsilon).ToArray();
 if(overlap.Length==1&&overlap[0].Start==at.Start&&overlap[0].Duration==figure.Ticks){var existing=s.Notes[overlap[0].Index];if(existing.Rest||existing.StemDirection!=-1||existing.Duration!=figure.Duration||existing.Dotted!=figure.Dotted||existing.DoubleDotted!=figure.DoubleDotted)continue;var all=(existing.Chord??Array.Empty<int>()).Select(o=>existing.Step+o).Append(existing.Step).Concat(pitches).Distinct().ToArray();if(all.Length>9||all.Any(p=>Math.Abs(p-existing.Step)>42))continue;existingIndex=overlap[0].Index;harmony=existing with{Chord=all.Where(p=>p!=existing.Step).Select(p=>p-existing.Step).ToArray()};return true;}
 if(overlap.Length!=0)continue;int root=pitches[0];if(pitches.Length>9||pitches.Any(p=>Math.Abs(p-root)>42))return false;
 harmony=figure with{Step=root,Chord=pitches.Skip(1).Select(p=>p-root).ToArray(),Voice=voice,StaffIndex=at.Staff,Measure=at.Measure,ImportedStart=at.Start,Horizontal=melody.Horizontal,StemDirection=-1,Tie=false,Slur=false,LocalClef=melody.LocalClef};return true;
 }return false;
 }
 public static void Apply(Score s,IEnumerable<HarmonyChoice> choices,bool labels){foreach(var c in choices){var n=MelodyStem(s.Notes[c.Index]);s.Notes[c.Index]=n with{Chord=c.Offsets.ToArray(),Harmony=labels?c.Symbol:n.Harmony};}}
}
