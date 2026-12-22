namespace Notarium.Core;
public static class PitchRules {
 public static int Baseline(string clef)=>ClefRules.Get(clef).Baseline;
 public static int KeyAlter(int key,int degree){int[] sharp={3,0,4,1,5,2,6},flat={6,2,5,1,4,0,3};return key>0&&sharp.Take(key).Contains(degree)?1:key<0&&flat.Take(-key).Contains(degree)?-1:0;}
 public static int ImportedAccidental(int alteration, int expected, bool written) {
     if (!written && alteration == expected) return 0;
     return alteration switch { 0 => 2, 2 => 3, _ => alteration };
 }
 public static int ImportedTiedAccidental(int alteration,int expected,bool written,int? tiedAlteration)=>!written&&tiedAlteration==alteration?0:ImportedAccidental(alteration,expected,written);
 public static int Explicit(int code)=>code switch{2=>0,3=>2,-2=>-2,_=>code};
 public static string Symbol(int code)=>code switch{1=>"♯",-1=>"♭",2=>"♮",3=>"𝄪",-2=>"𝄫",_=>""};
 public static string XmlAccidental(int code)=>code switch{1=>"sharp",-1=>"flat",2=>"natural",3=>"double-sharp",-2=>"flat-flat",_=>""};
 public static int[] SignaturePositions(string clef,bool sharp)=> SignaturePositionsCore(clef,sharp);
 static int[] SignaturePositionsCore(string clef,bool sharp){var d=ClefRules.Get(clef);string standard=d.Sign=="F"?"Fa":d.Sign=="C"?"Do":"Sol";int delta=2*(d.Line-ClefRules.Get(standard).Line);return StandardSignature(standard,sharp).Select(v=>v+delta).ToArray();}
 static int[] StandardSignature(string clef,bool sharp)=> (clef,sharp) switch {
 ("Fa",true)=>new[]{6,3,7,4,1,5,2},("Fa",false)=>new[]{2,5,1,4,0,3,-1},
 ("Do",true)=>new[]{7,4,8,5,2,6,3},("Do",false)=>new[]{3,6,2,5,1,4,0},
 (_,true)=>new[]{8,5,9,6,3,7,4},_=>new[]{4,7,3,6,2,5,1}};
 public static Dictionary<int,Dictionary<int,int>> Resolve(Score s,List<List<int>> measures){
 var result=new Dictionary<int,Dictionary<int,int>>();var prior=new Dictionary<(int,int),int>();
 int measureIndex=-1;foreach(var measure in measures){measureIndex++;int key=s.KeyAt(measureIndex);var state=new Dictionary<(int,int),int>();foreach(int i in measure){var n=s.Notes[i];var pitches=new Dictionary<int,int>();if(!n.Rest){foreach(int step in new[]{n.Step}.Concat((n.Chord??Array.Empty<int>()).Select(v=>n.Step+v)).Distinct()){int degree=((Baseline(s.ClefOf(n))+step)%7+7)%7;int alt=state.TryGetValue((n.StaffIndex,Baseline(s.ClefOf(n))+step),out int saved)?saved:KeyAlter(key,degree);
 if(step!=n.Step&&n.ChordAccidentals!=null&&n.ChordAccidentals.TryGetValue(step-n.Step,out int chordAcc)){alt=chordAcc;state[(n.StaffIndex,Baseline(s.ClefOf(n))+step)]=alt;}
 else if(step==n.Step&&n.Accidental!=0){alt=Explicit(n.Accidental);state[(n.StaffIndex,Baseline(s.ClefOf(n))+step)]=alt;}
 else if(prior.TryGetValue((n.StaffIndex,n.Voice),out int p)&&s.Notes[p].Tie&&result[p].TryGetValue(step+Baseline(s.ClefOf(n))-Baseline(s.ClefOf(s.Notes[p])),out int tied))alt=tied;
 pitches[step]=alt;}}result[i]=pitches;prior[(n.StaffIndex,n.Voice)]=i;}}
 return result;}
 public static int Midi(string clef,int step,int alteration){int d=Baseline(clef)+step,degree=((d%7)+7)%7,octave=(int)Math.Floor(d/7.0);int[] semis={0,2,4,5,7,9,11};return Math.Clamp(12+octave*12+semis[degree]+alteration,0,127);}
}
