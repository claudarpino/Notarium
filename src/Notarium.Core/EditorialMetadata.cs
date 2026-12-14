using System.Xml.Linq;
namespace Notarium.Core;
public static class EditorialMetadata {
 public static string[] Credits(Score s)=>new[]{Credit("Letra",s.Lyricist),Credit("Música",s.Composer),Credit("Arr.",s.Arranger)}.Where(v=>v.Length>0).ToArray();
 static string Credit(string role,string? value)=>string.IsNullOrWhiteSpace(value)?"":role+": "+value.Trim();
 public static XElement Identification(Score s){
 var el=new XElement("identification");
 foreach(var (role,value) in new[]{("lyricist",s.Lyricist),("composer",s.Composer),("arranger",s.Arranger)})if(!string.IsNullOrWhiteSpace(value))el.Add(new XElement("creator",new XAttribute("type",role),value));
 if(!string.IsNullOrWhiteSpace(s.Source))el.Add(new XElement("source",s.Source));
 if(!string.IsNullOrWhiteSpace(s.Genre))el.Add(new XElement("miscellaneous",new XElement("miscellaneous-field",new XAttribute("name","genre"),s.Genre)));
 return el;
 }
 public static void Read(Score s,XElement root){
 var id=root.Element("identification");
 string Creator(params string[] roles)=>string.Join("; ",(id?.Elements("creator")??Enumerable.Empty<XElement>()).Where(e=>roles.Contains(((string?)e.Attribute("type")??"").ToLowerInvariant())).Select(e=>e.Value.Trim()).Where(v=>v.Length>0));
 s.Title=(string?)root.Element("work")?.Element("work-title")??(string?)root.Element("movement-title")??"Partitura importada";
 s.Subtitle=(string?)root.Element("movement-title")??"";
 if(s.Subtitle==s.Title)s.Subtitle="";
 s.Composer=Creator("composer");s.Lyricist=Creator("lyricist","poet","librettist");s.Arranger=Creator("arranger");
 s.Source=(string?)id?.Element("source")??"";
 s.Genre=(string?)id?.Element("miscellaneous")?.Elements("miscellaneous-field").FirstOrDefault(e=>(string?)e.Attribute("name")=="genre")??"";
 }
}
