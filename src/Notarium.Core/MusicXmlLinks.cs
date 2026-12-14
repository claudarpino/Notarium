using System.Xml.Linq;
namespace Notarium.Core;
public static class MusicXmlLinks {
 public readonly record struct Markers(bool TieStart,bool TieStop,bool SlurStart,bool SlurStop);
 public static bool HasTie(XElement note,string type)=>note.Elements("tie").Concat(note.Elements("notations").Elements("tied")).Any(e=>(string?)e.Attribute("type")==type);
 public static Dictionary<int,Markers> Build(Score score,Func<int,int[]> pitches){
 var result=new Dictionary<int,Markers>();
 foreach(var group in VoiceTimeline.Build(score).GroupBy(e=>(e.Staff,e.Voice))){
 var lane=group.ToArray();for(int j=0;j<lane.Length;j++){
 var e=lane[j];var n=score.Notes[e.Index];bool next=j+1<lane.Length&&!score.Notes[lane[j+1].Index].Rest,prev=j>0&&!score.Notes[lane[j-1].Index].Rest;
 bool start=next&&n.Tie&&LegatoRules.CanTie(score,e,lane[j+1],pitches(e.Index),pitches(lane[j+1].Index));
 bool stop=prev&&score.Notes[lane[j-1].Index].Tie&&LegatoRules.CanTie(score,lane[j-1],e,pitches(lane[j-1].Index),pitches(e.Index));
 bool forward=!n.Rest&&next&&n.Slur,back=!n.Rest&&prev&&score.Notes[lane[j-1].Index].Slur;
 result[e.Index]=new(start,stop,forward&&!back,back&&!forward);
 }}return result;
 }
 public static void Write(XElement note,Markers marks,bool chord){
 void Add(string name,string type)=>note.Add(new XElement(name,new XAttribute("type",type)));
 var duration=note.Element("duration");
 if(marks.TieStop&&duration!=null)duration.AddAfterSelf(new XElement("tie",new XAttribute("type","stop")));
 if(marks.TieStart&&duration!=null){var after=note.Elements("tie").LastOrDefault()??duration;after.AddAfterSelf(new XElement("tie",new XAttribute("type","start")));}
 var notation=note.Element("notations");
 if(marks.TieStart||marks.TieStop||!chord&&(marks.SlurStart||marks.SlurStop)){
 if(notation==null){notation=new XElement("notations");var lyric=note.Element("lyric");if(lyric!=null)lyric.AddBeforeSelf(notation);else note.Add(notation);}
 if(marks.TieStop)notation.Add(new XElement("tied",new XAttribute("type","stop")));
 if(marks.TieStart)notation.Add(new XElement("tied",new XAttribute("type","start")));
 if(!chord){if(marks.SlurStop)notation.Add(new XElement("slur",new XAttribute("type","stop"),new XAttribute("number",1)));if(marks.SlurStart)notation.Add(new XElement("slur",new XAttribute("type","start"),new XAttribute("number",1)));}
 }}
 public sealed class Reader {
 readonly Dictionary<(int Staff,int Voice),HashSet<string>> active=new();
 public Note Read(Note n,XElement element){
 if(n.Rest){active.Remove((n.StaffIndex,n.Voice));return n with{Tie=false,Slur=false};}
 var lane=(n.StaffIndex,n.Voice);if(!active.TryGetValue(lane,out var set))active[lane]=set=new();
 foreach(var slur in element.Elements("notations").Elements("slur").Where(x=>(string?)x.Attribute("type")=="stop"))set.Remove((string?)slur.Attribute("number")??"1");
 foreach(var slur in element.Elements("notations").Elements("slur").Where(x=>(string?)x.Attribute("type")=="start"))set.Add((string?)slur.Attribute("number")??"1");
 return n with{Tie=HasTie(element,"start"),Slur=set.Count>0};
 }
 }
}
