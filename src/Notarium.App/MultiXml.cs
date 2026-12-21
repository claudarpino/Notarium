using System.Xml.Linq;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 XElement StaffClef(int staff,bool numbered,string? local=null){string c=local??score.ClefAt(staff);var el=ClefRules.ToXml(c);if(numbered)el.SetAttributeValue("number",staff+1);return el;}
 static XElement XmlMeter(MeterChange meter){var el=new XElement("time",new XElement("beats",meter.Numerator),new XElement("beat-type",meter.Denominator));if(meter.Hidden)el.SetAttributeValue("print-object","no");return el;}
 void ExportMultiXml(string target){
 var root=new XElement("score-partwise",new XAttribute("version","4.0"),new XElement("work",new XElement("work-title",score.Title)),new XElement("movement-title",score.Subtitle),EditorialMetadata.Identification(score));
 var list=new XElement("part-list");root.Add(list);bool piano=score.GrandStaff&&score.StaffCount==2;int count=piano?1:score.StaffCount;var measures=Measures();var timeline=VoiceTimeline.Build(score).ToDictionary(e=>e.Index);
 for(int p=0;p<count;p++){int[] staves=piano?new[]{0,1}:new[]{p};string id="P"+(p+1),instrument=id+"I1",name=piano?"Piano":score.Staves.Count>p?score.Staves[p].Name:"Instrumento";int channel=p>=9?p+2:p+1;
 list.Add(new XElement("score-part",new XAttribute("id",id),new XElement("part-name",name),new XElement("score-instrument",new XAttribute("id",instrument),new XElement("instrument-name",name)),new XElement("midi-instrument",new XAttribute("id",instrument),new XElement("midi-channel",channel),new XElement("midi-program",(score.Staves.Count>p?score.Staves[p].Program:score.Instrument)+1))));
 var part=new XElement("part",new XAttribute("id",id));root.Add(part);var activeClefs=staves.ToDictionary(st=>st,st=>score.ClefAt(st));
 for(int m=0;m<measures.Count;m++){var measure=new XElement("measure",new XAttribute("number",m+(score.PickupTicks>0?0:1)));part.Add(measure);if(m==0){if(score.PickupTicks>0)measure.SetAttributeValue("implicit","yes");var attr=new XElement("attributes",new XElement("divisions",322560),new XElement("key",new XElement("fifths",score.KeyAt(0))),XmlMeter(score.MeterAt(0)));if(piano)attr.Add(new XElement("staves",2));foreach(int staff in staves)attr.Add(StaffClef(staff,piano));measure.Add(attr);measure.Add(new XElement("direction",new XElement("sound",new XAttribute("tempo",score.TempoAt(0)))));}
 if(m>0&&score.KeyChanges.ContainsKey(m))measure.Add(new XElement("attributes",new XElement("key",new XElement("fifths",score.KeyAt(m)))));
 if(m>0&&score.TempoChanges.ContainsKey(m))measure.Add(new XElement("direction",new XElement("sound",new XAttribute("tempo",score.TempoAt(m)))));
 if(m>0&&score.MeterChanges.TryGetValue(m,out var change))measure.Add(new XElement("attributes",XmlMeter(change)));
 foreach(var tempo in score.TemposInside(m))measure.Add(new XElement("direction",new XElement("offset",Math.Round(tempo.Key*5040)),new XElement("sound",new XAttribute("tempo",tempo.Value))));
 decimal previous=0;var lanes=measures[m].Where(i=>staves.Contains(score.Notes[i].StaffIndex)).GroupBy(i=>(score.Notes[i].StaffIndex,score.Notes[i].Voice)).OrderBy(g=>g.Key.StaffIndex).ThenBy(g=>g.Key.Voice);
 foreach(int staff in staves){string written=score.ClefAt(staff,m);if(score.ClefChanges.TryGetValue(staff,out var changes)&&changes.ContainsKey(m)&&activeClefs[staff]!=written){measure.Add(new XElement("attributes",StaffClef(staff,piano,written)));activeClefs[staff]=written;}}
 foreach(var lane in lanes){if(previous>0)measure.Add(new XElement("backup",new XElement("duration",(int)Math.Round(previous*5040))));previous=0;foreach(int i in lane.OrderBy(i=>timeline[i].Start).ThenBy(i=>i)){var n=score.Notes[i];decimal delta=timeline[i].Start-previous;if(delta!=0)measure.Add(new XElement(delta>0?"forward":"backup",new XElement("duration",(int)Math.Round(Math.Abs(delta)*5040))));previous=timeline[i].Start;string clef=score.ClefOf(n);if(activeClefs[n.StaffIndex]!=clef){measure.Add(new XElement("attributes",StaffClef(n.StaffIndex,piano,clef)));activeClefs[n.StaffIndex]=clef;}void Add(int step,bool chord){var el=XmlNote(n,step,chord);if(piano){el.Element("voice")!.Value=(n.Voice+n.StaffIndex*4).ToString();var before=el.Elements().FirstOrDefault(e=>e.Name.LocalName is "beam" or "notations" or "lyric");var st=new XElement("staff",n.StaffIndex+1);if(before!=null)before.AddBeforeSelf(st);else el.Add(st);}if(!chord)AddXmlBeams(el,i);measure.Add(el);}Add(n.Step,false);if(!n.Rest)foreach(int off in n.Chord??Array.Empty<int>())Add(n.Step+off,true);previous+=n.Ticks;}}
 int remaining=(int)Math.Round((score.CapacityAt(m)-previous)*5040);if(remaining>0)measure.Add(new XElement("forward",new XElement("duration",remaining)));
 AddXmlRepeats(measure,m);
 }}new XDocument(root).Save(target);
 }
}
