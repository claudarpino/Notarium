using System.Xml.Linq;
namespace Notarium.Core;
public static class MusicXmlAttributes {
 public static void Normalize(XElement part){
 const int target=322560;
 int divisions=1,beats=4,beatType=4,key=0,staves=1;
 var clefs=new Dictionary<int,(string Sign,int Line,int Octave)>();
 bool first=true;
 foreach(var measure in part.Elements("measure")){
 string number=(string?)measure.Attribute("number")??"?";
 foreach(var item in measure.Elements().ToArray()){
 if(item.Name=="attributes"){
 int incoming=(int?)item.Element("divisions")??divisions;
 if(incoming<=0)throw new InvalidDataException($"Divisiones inválidas en compás {number}.");
 divisions=incoming;
 if(item.Element("divisions") is XElement d)d.Value=target.ToString();
 else if(first)item.AddFirst(new XElement("divisions",target));
 void Constant(XElement? e,bool same,string label){
 if(e==null)return;
 if(!first&&!same)throw new InvalidDataException($"Cambio de {label} en compás {number}: todavía no compatible.");
 if(!first)e.Remove();
 }
 var time=item.Element("time");int b=(int?)time?.Element("beats")??beats,bt=(int?)time?.Element("beat-type")??beatType;
 if(time!=null){if(time.Elements("beats").Count()!=1||time.Elements("beat-type").Count()!=1||b<1||b>32||bt is not (1 or 2 or 4 or 8 or 16 or 32 or 64))throw new InvalidDataException($"Compás no compatible en {number}.");if(!first&&b==beats&&bt==beatType&&time.Attribute("print-object")==null)time.Remove();}beats=b;beatType=bt;
 var k=item.Element("key");int f=(int?)k?.Element("fifths")??key;Constant(k,f==key,"armadura");key=f;
 var st=item.Element("staves");int n=(int?)st??staves;Constant(st,n==staves,"cantidad de pentagramas");staves=n;
 foreach(var c in item.Elements("clef").ToArray()){
 int staff=(int?)c.Attribute("number")??1;var value=((string?)c.Element("sign")??"G",(int?)c.Element("line")??2,(int?)c.Element("clef-octave-change")??0);
 var prior=clefs.GetValueOrDefault(staff,("G",2,0));if(value.Item3!=0||value.Item1=="G"&&value.Item2!=2||value.Item1=="F"&&value.Item2!=4||value.Item1=="C"&&value.Item2!=3||value.Item1 is not ("G" or "F" or "C"))throw new InvalidDataException($"Clave no compatible en compás {number}.");
 if(!first&&value==prior)c.Remove();clefs[staff]=value;
 }
 if(!first){item.Element("divisions")?.Remove();if(!item.HasElements)item.Remove();}
 first=false;
 }else if(item.Name.LocalName is "note" or "backup" or "forward"){
 if(item.Element("duration") is XElement length){decimal v=(decimal)length*target/divisions;if(v!=decimal.Truncate(v))throw new InvalidDataException($"Duración no representable en compás {number}.");length.Value=v.ToString("0",System.Globalization.CultureInfo.InvariantCulture);}
 }
 }
 }
 }
}
