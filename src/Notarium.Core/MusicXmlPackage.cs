using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;
namespace Notarium.Core;
public static class MusicXmlPackage {
 const long MaxBytes=64L*1024*1024;
 static XDocument Read(Stream stream){
 using var reader=XmlReader.Create(stream,new XmlReaderSettings{DtdProcessing=DtdProcessing.Ignore,XmlResolver=null,MaxCharactersInDocument=MaxBytes});
 return XDocument.Load(reader);
 }
 public static XDocument Load(string path){
 if(!string.Equals(Path.GetExtension(path),".mxl",StringComparison.OrdinalIgnoreCase)){
 using var stream=File.OpenRead(path);return Read(stream);}
 using var zip=ZipFile.OpenRead(path);
 var manifest=zip.GetEntry("META-INF/container.xml")??throw new InvalidDataException("El archivo MXL no contiene META-INF/container.xml.");
 if(manifest.Length>1024*1024)throw new InvalidDataException("Contenedor MXL demasiado grande.");
 XDocument container;using(var stream=manifest.Open())container=Read(stream);
 var rootfiles=container.Descendants().Where(e=>e.Name.LocalName=="rootfile").ToArray();
 var root=rootfiles.FirstOrDefault(e=>(string?)e.Attribute("media-type")=="application/vnd.recordare.musicxml+xml")??rootfiles.FirstOrDefault();
 string? name=(string?)root?.Attribute("full-path");
 if(string.IsNullOrWhiteSpace(name))throw new InvalidDataException("El contenedor MXL no identifica una partitura.");
 var entry=zip.GetEntry(name)??throw new InvalidDataException("No se encuentra la partitura dentro del MXL.");
 if(entry.Length>MaxBytes)throw new InvalidDataException("Partitura MXL demasiado grande.");
 using var data=entry.Open();return Read(data);
 }
}
