using System.Xml.Linq;
namespace Notarium.Core;
public static class ClefRules {
 public sealed record Definition(string Id,string Name,string Sign,int Line,int Octave){
 public int Baseline=>(Sign=="G"?32:Sign=="F"?24:28)-2*(Line-1)+7*Octave;
 public string Glyph=>Sign=="F"?"𝄢":Sign=="C"?"𝄡":"𝄞";
 }
 public static readonly Definition[] All=Build();
 static Definition[] Build(){
 var standard=new Definition[]{new("Sol","Sol · 2.ª línea","G",2,0),new("Fa","Fa · 4.ª línea","F",4,0),new("Do","Do · 3.ª línea (contralto)","C",3,0),new("Sol1","Sol · 1.ª línea (francesa)","G",1,0),new("Fa3","Fa · 3.ª línea (barítono)","F",3,0),new("Fa5","Fa · 5.ª línea (subbajo)","F",5,0),new("Do1","Do · 1.ª línea (soprano)","C",1,0),new("Do2","Do · 2.ª línea (mezzosoprano)","C",2,0),new("Do4","Do · 4.ª línea (tenor)","C",4,0),new("Do5","Do · 5.ª línea (barítono)","C",5,0)};
 return standard.Concat(standard.Take(2).SelectMany(d=>new[]{-2,-1,1,2}.Select(o=>new Definition(d.Id+(o>0?"+":"")+o,d.Name+" · "+(Math.Abs(o)==1?"8":"15")+(o>0?" arriba":" abajo"),d.Sign,d.Line,o)))).ToArray();
 }
 public static bool IsValid(string? id)=>All.Any(d=>d.Id==id);
 public static Definition Get(string id)=>All.FirstOrDefault(d=>d.Id==id)??throw new InvalidDataException("Clave no compatible: "+id);
 public static string FromXml(XElement? el)=>el==null?"Sol":FromXml((string?)el.Element("sign")??"G",(int?)el.Element("line")??2,(int?)el.Element("clef-octave-change")??0);
 public static string FromXml(string sign,int line,int octave)=>All.FirstOrDefault(d=>d.Sign==sign&&d.Line==line&&d.Octave==octave)?.Id??throw new InvalidDataException($"Clave no compatible: {sign}{line}, octava {octave}.");
 public static XElement ToXml(string id){var d=Get(id);var el=new XElement("clef",new XElement("sign",d.Sign),new XElement("line",d.Line));if(d.Octave!=0)el.Add(new XElement("clef-octave-change",d.Octave));return el;}
}
