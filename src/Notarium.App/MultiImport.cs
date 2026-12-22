using System.IO;
using System.Xml.Linq;
using System.Windows;
using Notarium.Core;
namespace Notarium.App;
public partial class MainWindow {
 void ImportMultiDocument(XElement root){
 var next=new Score{MeasuresPerSystem=0,Title=(string?)root.Element("work")?.Element("work-title")??"Partitura importada",Subtitle=(string?)root.Element("movement-title")??"",Composer=(string?)root.Descendants("creator").FirstOrDefault()??""};
 EditorialMetadata.Read(next,root);
 void measureTempoAtNext(int m,int bpm){if(next.TempoChanges.TryGetValue(m,out int existing)&&existing!=bpm)throw new InvalidDataException("Tempos diferentes entre partes.");next.TempoChanges[m]=bpm;}
 var parts=root.Elements("part").ToArray();if(parts.Length==0)throw new InvalidDataException("No hay partes.");
 bool configured=false;decimal pickup=0;var metersByMeasure=new Dictionary<int,MeterChange>();var linkReader=new MusicXmlLinks.Reader();
 foreach(var part in parts){bool firstPart=!configured;next.MinimumMeasures=Math.Max(next.MinimumMeasures,part.Elements("measure").Count());
 var attrs=part.Descendants("attributes").ToArray();var first=attrs.FirstOrDefault()??throw new InvalidDataException("Atributos ausentes.");
 int div=(int?)first.Element("divisions")??1, num=(int?)first.Element("time")?.Element("beats")??4,den=(int?)first.Element("time")?.Element("beat-type")??4,key=(int?)first.Element("key")?.Element("fifths")??0;
 if(div<=0||num<1||num>32||!Durations.Contains(den)||Math.Abs(key)>7)throw new InvalidDataException("Configuración musical no compatible.");
 if(!configured){next.Numerator=num;next.Denominator=den;next.Key=key;next.Tempo=120;configured=true;}else if(num!=next.Numerator||den!=next.Denominator||key!=next.Key)throw new InvalidDataException("Las partes deben compartir compás y armadura.");
 if(attrs.Skip(1).Any(v=>v.Elements().Any(e=>e.Name.LocalName is "divisions" or "staves")))throw new InvalidDataException("Cambios internos no compatibles.");
 int count=(int?)first.Element("staves")??1,offset=next.Staves.Count;if(count<1||offset+count>15)throw new InvalidDataException("Máximo 15 pentagramas.");
 var meta=root.Element("part-list")?.Elements("score-part").FirstOrDefault(e=>(string?)e.Attribute("id")== (string?)part.Attribute("id"));string name=(string?)meta?.Element("part-name")??"Instrumento";int program=((int?)meta?.Descendants("midi-program").FirstOrDefault()??1)-1;if(program<0||program>127)throw new InvalidDataException("Programa MIDI inválido.");
 for(int k=0;k<count;k++){var clef=first.Elements("clef").FirstOrDefault(e=>((int?)e.Attribute("number")??1)==k+1);string c=ClefRules.FromXml(clef);next.Staves.Add(new(count==1?name:name+" "+(k+1),c,program));}
 var voicesByStaff = part.Elements("measure").Elements("note")
     .GroupBy(note => (int?)note.Element("staff") ?? 1)
     .ToDictionary(group => group.Key, group => MusicXmlVoiceMap.BuildByMeasure(
         group.GroupBy(note=>note.Parent).Select(measure=>measure.Select(note => (string?)note.Element("voice") ?? "1")), group.Key));
 var localClefs=Enumerable.Range(offset,count).ToDictionary(i=>i,i=>next.ClefAt(i));
 var pendingTies=new Dictionary<(int Staff,int Voice,int Pitch),int>();
 int measure=-1;var currentMeter=new MeterChange(num,den);
 foreach(var m in part.Elements("measure")){measure++;decimal cursor=0,lastStart=0;var used=new Dictionary<(int,int),decimal>();var accidentals = new Dictionary<(int Staff, int Step), int>();var previous=new Dictionary<(int,int),int>();foreach(var el in m.Elements()){
 if(el.Name=="direction"||el.Name=="sound"){var sound=el.Name=="sound"?el:el.Element("sound");if(sound?.Attribute("tempo") is XAttribute speed){decimal position=cursor+((decimal?)el.Element("offset")??0)*64/div;int bpm=(int)Math.Round((double)speed);if(bpm<20||bpm>400||position<0||position>next.NominalCapacityAt(measure))throw new InvalidDataException("Tempo o posición fuera de rango.");if(position==next.NominalCapacityAt(measure)){measureTempoAtNext(measure+1,bpm);}else if(position==0){measureTempoAtNext(measure,bpm);}else{if(!next.InternalTempoChanges.TryGetValue(measure,out var changes))next.InternalTempoChanges[measure]=changes=new();if(changes.TryGetValue(position,out int existing)&&existing!=bpm)throw new InvalidDataException("Tempos diferentes entre partes.");changes[position]=bpm;}}continue;}
 if(el.Name=="attributes"){if(el.Element("key") is XElement signature){if(cursor!=0)throw new InvalidDataException($"Cambio de armadura dentro del compás {measure+1} no compatible.");int fifths=(int?)signature.Element("fifths")??0;if(firstPart)next.KeyChanges[measure]=fifths;else if(next.KeyAt(measure)!=fifths)throw new InvalidDataException("Armaduras diferentes entre partes.");}if(el.Element("time") is XElement time){if(cursor!=0)throw new InvalidDataException($"Cambio de compás dentro del compás {measure+1} no compatible.");currentMeter=new MeterChange((int?)time.Element("beats")??num,(int?)time.Element("beat-type")??den,(string?)time.Attribute("print-object")=="no");if(firstPart)next.MeterChanges[measure]=currentMeter;else if(next.MeterAt(measure)!=currentMeter)throw new InvalidDataException($"Compases diferentes entre partes en {measure+1}.");}foreach(var c in el.Elements("clef")){int cs=offset+((int?)c.Attribute("number")??1)-1;if(!localClefs.ContainsKey(cs))throw new InvalidDataException("Clave en pentagrama inválido.");localClefs[cs]=ClefRules.FromXml(c);if(cursor==0){if(!next.ClefChanges.TryGetValue(cs,out var changes))next.ClefChanges[cs]=changes=new();changes[measure]=localClefs[cs];}}continue;}
 if(el.Name=="backup"||el.Name=="forward"){decimal delta=((decimal?)el.Element("duration")??0)*64/div;cursor=MusicXmlCursor.Move(cursor,delta,el.Name=="backup",next.NominalCapacityAt(measure),(string?)m.Attribute("number")??(measure+1).ToString());continue;}if(el.Name!="note")continue;
 int staff=((int?)el.Element("staff")??1)-1+offset;if(staff<offset||staff>=offset+count)throw new InvalidDataException("Pentagrama inválido.");string raw=(string?)el.Element("voice")??"1";int voice=voicesByStaff[staff-offset+1][raw];var lane=(staff,voice);bool chord=el.Element("chord")!=null,rest=el.Element("rest")!=null;decimal length=((decimal?)el.Element("duration")??0)*64/div;
 bool grace=el.Element("grace")!=null;if(length<=0&&!grace)throw new InvalidDataException("Duración inválida.");
 int type=Array.IndexOf(XmlTypes,(string?)el.Element("type"));if(type<0&&rest)type=0;if(type<0&&grace)type=3;if(type<0)throw new InvalidDataException("Figura no compatible.");
 int dots=el.Elements("dot").Count(),actual=(int?)el.Element("time-modification")?.Element("actual-notes")??1,normal=(int?)el.Element("time-modification")?.Element("normal-notes")??1;
 int step=4,acc=0;if(!rest){var pitch=el.Element("pitch")??throw new InvalidDataException("Altura ausente.");int degree=Array.IndexOf(XmlSteps,(string?)pitch.Element("step")),alt=(int?)pitch.Element("alter")??0;if(degree<0||alt< -2||alt>2)throw new InvalidDataException("Altura inválida.");step=7*((int?)pitch.Element("octave")??4)+degree-PitchRules.Baseline(localClefs[staff]);int expected = accidentals.GetValueOrDefault((staff,step+PitchRules.Baseline(localClefs[staff])), PitchRules.KeyAlter(next.KeyAt(measure),degree));
 
 bool explicitSign = el.Element("accidental") != null;
 bool endsTie = el.Elements("tie").Any(t => (string?)t.Attribute("type") == "stop");
 var tieKey=(staff,voice,step+PitchRules.Baseline(localClefs[staff]));
 int? tiedAlteration=endsTie&&pendingTies.TryGetValue(tieKey,out int carried)?carried:null;
 acc=PitchRules.ImportedTiedAccidental(alt,expected,explicitSign,tiedAlteration);
 if(endsTie)pendingTies.Remove(tieKey);
 if(el.Elements("tie").Any(t=>(string?)t.Attribute("type")=="start"))pendingTies[tieKey]=alt;
 if (acc != 0) accidentals[(staff,step+PitchRules.Baseline(localClefs[staff]))] = alt;}
 if(dots>2||actual<1||actual>128||normal<1||normal>128||step< -42||step>42)throw new InvalidDataException("Figura fuera del rango.");
 var n=new Note(step,Durations[type],rest,dots>0,acc,Tie:el.Elements("tie").Any(e=>(string?)e.Attribute("type")=="start"),DoubleDotted:dots==2,TupletActual:actual,TupletNormal:normal,Voice:voice,Measure:measure,StaffIndex:staff,Lyric:(string?)el.Element("lyric")?.Element("text")??"",Fermata:el.Descendants("fermata").Any(),LocalClef:localClefs[staff]==next.ClefAt(staff,measure)?null:localClefs[staff],ImportedTicks:grace?null:length,ImportedStart:chord?lastStart:cursor,Grace:grace,StemDirection:(string?)el.Element("stem")=="up"?1:(string?)el.Element("stem")=="down"?-1:0,Head:ReadNotehead(el));
 if(Math.Abs(n.Ticks-length)>0.0001m)throw new InvalidDataException("Duración no representable.");
 if(chord){if(!previous.TryGetValue(lane,out int i)||rest)throw new InvalidDataException("Acorde inválido.");var prior=next.Notes[i];int interval=step-prior.Step;if(interval==0||Math.Abs(interval)>42||prior.Ticks!=n.Ticks)throw new InvalidDataException("Acorde con alteración individual no compatible.");var alterations=new Dictionary<int,int>(prior.ChordAccidentals??new());if(n.Accidental!=0)alterations[interval]=PitchRules.Explicit(n.Accidental);var heads=new Dictionary<int,NoteHeadSpec>(prior.ChordHeads??new());heads[interval]=n.Head??new();next.Notes[i]=prior with{Chord=(prior.Chord??Array.Empty<int>()).Append(interval).ToArray(),ChordAccidentals=alterations,ChordHeads=heads};continue;}
 decimal occupied=used.GetValueOrDefault(lane);cursor=MusicXmlCursor.AlignLane(cursor,occupied,measure+1,staff+1,raw);lastStart=cursor;cursor+=length;used[lane]=cursor;previous[lane]=next.Notes.Count;next.Notes.Add(linkReader.Read(n with{ImportedStart=lastStart},el));
 }if(firstPart)metersByMeasure[measure]=currentMeter;else if(metersByMeasure.TryGetValue(measure,out var expectedMeter)&&(expectedMeter.Numerator!=currentMeter.Numerator||expectedMeter.Denominator!=currentMeter.Denominator))throw new InvalidDataException($"Compases diferentes entre partes en {measure+1}.");if(measure==0&&(string?)m.Attribute("implicit")=="yes")pickup=Math.Max(pickup,used.Values.DefaultIfEmpty(0).Max());}
 }
 next.Tempo=next.TempoAt(0);next.Key=next.KeyAt(0);if(next.Tempo<20||next.Tempo>400)throw new InvalidDataException("Tempo fuera de rango.");next.GrandStaff=parts.Length==1&&next.Staves.Count==2;next.Clef=next.Staves[0].Clef;next.Instrument=next.Staves[0].Program;if(pickup>0&&pickup<next.Capacity)next.PickupTicks=pickup;
 foreach(var group in VoiceTimeline.Build(next).GroupBy(v=>v.Measure)){
 decimal actualEnd=group.Max(v=>v.Start+v.Duration),nominal=next.CapacityAt(group.Key);
 if(actualEnd<=nominal+MeasureLayout.Epsilon)continue;
 decimal tolerance=group.Key==0?Math.Max(8m,nominal*0.01m):nominal*0.01m;
 if(actualEnd>nominal+tolerance+MeasureLayout.Epsilon)throw new InvalidDataException($"Exceso rítmico en compás {group.Key+1}: {actualEnd:F4} de {nominal:F4} unidades.");
 next.ImportedMeasureCapacities[group.Key]=actualEnd;
 }
 ScoreValidation.Validate(next);
 AssignImportedTuplets(next);Reset(next,null);dirty=true;RefreshEditorStatus();MessageBox.Show("Importación multipentagrama realizada. Revisá las alteraciones y expresiones."+(next.ImportedMeasureCapacities.Count>0?$" Se conservaron {next.ImportedMeasureCapacities.Count} compases con duración excepcional.":""));
 }
}
