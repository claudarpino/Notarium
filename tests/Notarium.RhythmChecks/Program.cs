using Notarium.Core;
void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("OK "+name);}
foreach(int d in new[]{8,16,32,64}){
 int count=d/4;var a=new Score{Notes=Enumerable.Range(0,count*4).Select(i=>new Note(i%8,d)).ToList()};
 var b=new Score{Notes=a.Notes.Select(n=>n with{Horizontal=.5}).ToList()};
 var ga=RhythmRules.BeamGroups(a,MeasureLayout.Measures(a));var gb=RhythmRules.BeamGroups(b,MeasureLayout.Measures(b));
 Check(ga.Count==4&&ga.All(g=>g.Length==count)&&ga.SelectMany(g=>g).SequenceEqual(gb.SelectMany(g=>g)), "mouse/piano beams "+d);
 var xs=MeasureLayout.Positions(b.Notes,100,330);Check(xs.Zip(xs.Skip(1)).All(p=>p.First<p.Second)&&xs[^1]<=314.000001,"ordered layout "+d);}
var six=new Score{Numerator=6,Denominator=8,Notes=Enumerable.Repeat(new Note(4,8),6).ToList()};Check(RhythmRules.BeamGroups(six,MeasureLayout.Measures(six)).Select(g=>g.Length).SequenceEqual(new[]{3,3}),"6/8");
var pickup=new Score{PickupTicks=64,Notes=Enumerable.Repeat(new Note(4,8),10).ToList()};var ms=MeasureLayout.Measures(pickup);Check(ms.Select(m=>m.Count).SequenceEqual(new[]{2,8}),"pickup measure");Check(RhythmRules.BeamGroups(pickup,ms).Count==5,"pickup beams");
var mixed=new Score{Notes=new(){new(4,8),new(5,16),new(6,16)}};Check(RhythmRules.BeamGroups(mixed,MeasureLayout.Measures(mixed)).Single().Length==3,"mixed durations");

var poly=new Score{Notes=new(){new(5,4,Voice:1,Measure:0),new(6,4,Voice:1,Measure:0),new(2,2,Voice:2,Measure:0),new(0,1,Voice:3,Measure:0)}};var events=VoiceTimeline.Build(poly);Check(events.Count==4&&events.Count(e=>e.Start==0)==3&&events.All(e=>e.Measure==0),"independent voices");Check(VoiceTimeline.Fits(poly,0,2,128)&&!VoiceTimeline.Fits(poly,0,3,64),"independent capacity");
var repeatScore=new Score();repeatScore.BarStyles[1]="Fin repetición";repeatScore.Endings[1]=1;repeatScore.Endings[2]=2;Check(RhythmRules.RepeatMeasures(repeatScore,3).SequenceEqual(new[]{0,1,0,2}),"first and second ending");
repeatScore.Endings.Clear();repeatScore.RepeatCounts[1]=3;Check(RhythmRules.RepeatMeasures(repeatScore,3).SequenceEqual(new[]{0,1,0,1,0,1,2}),"three passes");

var ensemble=new Score{Staves=new(){new("Piano MD","Sol",0),new("Piano MI","Fa",0)},Notes=new(){new(4,4,StaffIndex:0,Measure:0),new(4,2,StaffIndex:1,Measure:0),new(5,4,StaffIndex:0,Measure:0)}};var et=VoiceTimeline.Build(ensemble);Check(et.Count(e=>e.Start==0)==2&&et.Single(e=>e.Index==2).Start==64,"independent staves");Check(VoiceTimeline.Fits(ensemble,0,1,128,1)&&!VoiceTimeline.Fits(ensemble,0,1,192,1),"staff capacity");
Check(InstrumentRules.TabPitch("GuitarTab",1,0)==64&&InstrumentRules.TabPitch("GuitarTab",6,12)==52,"guitar tuning");Check(InstrumentRules.TabPitch("BassTab",4,0)==28,"bass tuning");Check(InstrumentRules.DrumStep(38)==4&&InstrumentRules.Cymbal(42),"drum mapping");
var cols=EngravingLayout.Columns(new decimal[]{0,4,8,64,128},256,0,200);Check(cols[4]-cols[0]>=17.99&&cols[128]<=184,"spacing rhythmic columns");var collisions=new Score{Notes=new(){new(4,4,Voice:1,Measure:0),new(5,4,Voice:2,Measure:0),new(9,4,Voice:3,Measure:0)}};var offsets=EngravingLayout.HeadOffsets(collisions,VoiceTimeline.Build(collisions));Check(offsets[0]==0&&offsets[1]>=12&&offsets[2]==0,"adjacent voice head separation");

var full=new Score{Notes=new(){new(4,4,Measure:0),new(5,4,Measure:0),new(6,4,Measure:0),new(7,4,Measure:0)}};ScoreValidation.Validate(full);Check(!ScoreValidation.CanReplace(full,0,full.Notes[0] with{Duration=2}),"reject duration overflow");Check(ScoreValidation.CanReplace(full,0,full.Notes[0] with{Duration=8}),"allow shorter duration");Check(!ScoreValidation.CanResizeGroup(full,new[]{0,1},2,3),"reject expanded tuplet");Check(ScoreValidation.CanResizeGroup(full,new[]{0,1,2},3,2),"allow triplet");var roundTrip=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(ensemble))!;ScoreValidation.Validate(roundTrip);Check(VoiceTimeline.Build(roundTrip).SequenceEqual(et),"JSON multi-staff round trip");bool rejected=false;try{ScoreValidation.Validate(new Score{Notes=new(){new(0,0)}});}catch(System.IO.InvalidDataException){rejected=true;}Check(rejected,"reject invalid duration before arithmetic");

var midiGate=new MidiGate();Check(midiGate.Start(0,60)&&!midiGate.Start(0,60)&&!midiGate.End(0,60)&&midiGate.End(0,60)&&!midiGate.End(0,60),"shared MIDI pitch reference count");Check(midiGate.Start(0,60)&&midiGate.Start(1,60)&&midiGate.End(0,60)&&midiGate.Active.Single()==(1,60),"independent MIDI channels");

var manual=new Score{Notes=new(){new(4,4,Voice:1,Horizontal:.25),new(5,4,Voice:1,Horizontal:.75),new(6,4,Voice:2)}};var manualXs=EngravingLayout.ManualPositions(manual,new[]{0,1,2},new double[]{16,48,16},0,200);Check(manualXs[0]==58&&manualXs[1]==142&&manualXs[2]==16,"manual horizontal positions in polyphony");Check(manual.Notes[0].Ticks==64,"manual spacing preserves duration");

var recoveryDirectory = Path.Combine(Path.GetTempPath(), "notarium-recovery-test-" + Guid.NewGuid().ToString("N"));
using (var first = new RecoveryStore(recoveryDirectory))
using (var second = new RecoveryStore(recoveryDirectory))
{
    first.PrepareWrite();
    string firstJson=System.Text.Json.JsonSerializer.Serialize(new Score{Title="first"});
    File.WriteAllText(first.SnapshotPath, firstJson);
    second.Clear();
    Check(File.Exists(first.SnapshotPath) && second.ReadLatest() == null, "live session recovery isolated");
    second.PrepareWrite();
    File.WriteAllText(second.SnapshotPath, "second");
    second.Clear();
    first.Dispose(); // Simulate loss of the process lock after an unexpected exit.
    Check(second.ReadLatest() == firstJson, "abandoned recovery survives another session closing");
    File.Delete(first.SnapshotPath);
    string legacyPath = Path.Combine(recoveryDirectory, "recovery.notarium");
    string legacyJson=System.Text.Json.JsonSerializer.Serialize(new Score{Title="legacy"});
    File.WriteAllText(legacyPath, legacyJson);
    Check(second.ReadLatest() == legacyJson, "legacy recovery readable");
    string damaged=Path.Combine(recoveryDirectory,"recovery-"+Guid.NewGuid().ToString("N")+".notarium");
    File.WriteAllText(damaged,"{broken");File.SetLastWriteTimeUtc(damaged,DateTime.UtcNow.AddMinutes(1));
    Check(second.ReadLatest()==legacyJson,"corrupt latest recovery falls back to valid snapshot");
    File.WriteAllText(damaged,System.Text.Json.JsonSerializer.Serialize(new Score{Tempo=0}));File.SetLastWriteTimeUtc(damaged,DateTime.UtcNow.AddMinutes(1));
    Check(second.ReadLatest()==legacyJson,"invalid score recovery falls back");File.Delete(damaged);
    File.Delete(legacyPath);
}
Directory.Delete(recoveryDirectory);

var trebleVoices = MusicXmlVoiceMap.Build(new[]{"3","1"},1);
Check(trebleVoices["3"]==3 && trebleVoices["1"]==1,"sparse MusicXML voice identity");
var bassVoices = MusicXmlVoiceMap.Build(new[]{"8","5","7"},2);
Check(bassVoices["8"]==4 && bassVoices["5"]==1 && bassVoices["7"]==3,"piano lower staff voice identity");
var namedVoices = MusicXmlVoiceMap.Build(new[]{"upper","1","4"},1);
Check(namedVoices["upper"]==2 && namedVoices["1"]==1 && namedVoices["4"]==4,"external voice labels preserve numbered lanes");

Check(PitchRules.ImportedAccidental(0,0,false)==0 && PitchRules.ImportedAccidental(1,1,false)==0,"omit implied accidentals on import");
Check(PitchRules.ImportedAccidental(0,1,false)==2 && PitchRules.ImportedAccidental(0,0,true)==2,"retain cancellation and written natural");
Check(PitchRules.ImportedAccidental(2,0,false)==3 && PitchRules.ImportedAccidental(-2,0,false)==-2,"preserve double accidentals");

var melodyScore=new Score{Notes=new(){new(5,4,Measure:0),new(6,4,Measure:0),new(7,4,Measure:0),new(8,4,Measure:0),new(5,4,Measure:1),new(6,4,Rest:true,Measure:1)}};
var melodyBefore=VoiceTimeline.Build(melodyScore);var proposals=ChordMelody.Suggest(melodyScore,0,1,3,2,false,true);Check(proposals.Count==3&&proposals.All(c=>c.Offsets.Length==2&&c.Offsets.All(o=>o<0)&&c.Midi.Length==3),"chord melody two slots and lower triads");Check(melodyScore.Notes.All(n=>n.Chord==null),"harmony preview does not modify score");ChordMelody.Apply(melodyScore,proposals,true);Check(VoiceTimeline.Build(melodyScore).SequenceEqual(melodyBefore)&&melodyScore.Notes[0].Step==5&&melodyScore.Notes[5].Rest,"harmony preserves melody rhythm and rests");Check(ChordMelody.Suggest(melodyScore,0,1,2,1,false,true,new[]{0}).Count==0,"preserve existing chords");

var deletionScore=new Score{Notes=new(){new(4,4,Measure:0,Tie:true),new(4,4,Measure:0),new(6,4,Voice:2,Measure:0),new(7,4,Measure:1)}};
ScoreEdits.Delete(deletionScore,new[]{1,99});Check(deletionScore.Notes.Count==3&&!deletionScore.Notes[0].Tie&&deletionScore.Notes[2].Measure==1,"deletion preserves other lanes and clears orphan tie");
var deletionTuplets=new Score{Notes=new(){new(4,8,TupletActual:3,TupletNormal:2,TupletGroup:"g"),new(5,8,TupletActual:3,TupletNormal:2,TupletGroup:"g"),new(6,8,TupletActual:3,TupletNormal:2,TupletGroup:"g"),new(7,4)}};
Check(ScoreEdits.DeletionSet(deletionTuplets,new[]{1}).Length==3,"tuplet deletion expands group");
Check(ScoreEdits.BarOffset(0,350,100,700,100,500)==50,"manual bar offset");Check(ScoreEdits.BarOffset(2,500,100,700,500,700)==0,"system end remains fixed");

var insertedMeasureScore=new Score{Notes=new(){new(4,4,Measure:0),new(5,4,Measure:1)},BarStyles=new(){{1,"Final"}}};
ScoreEdits.InsertMeasure(insertedMeasureScore,1);Check(MeasureLayout.Measures(insertedMeasureScore).Count==3&&MeasureLayout.Measures(insertedMeasureScore)[1].Count==0&&insertedMeasureScore.Notes[1].Measure==2&&insertedMeasureScore.BarStyles[2]=="Final","insert empty measure shifts notes and styles");
ScoreEdits.InsertMeasure(insertedMeasureScore,3);Check(MeasureLayout.Measures(insertedMeasureScore).Count==4,"persist trailing empty measures");
var tiedScore=new Score{Notes=new(){new(4,1,Measure:0,Tie:true),new(4,4,Measure:1),new(5,4,Measure:1)}};
var tiedEvents=LegatoRules.Schedule(tiedScore,new[]{0,1},i=>new[]{60+tiedScore.Notes[i].Step});Check(tiedEvents.Count==4&&tiedEvents.Any(e=>!e.On&&e.Index==0&&e.Time==320),"tie sustains across bar without reattack");
tiedScore.Notes[1]=tiedScore.Notes[1] with{Step=6};Check(LegatoRules.Schedule(tiedScore,new[]{0,1},i=>new[]{60+tiedScore.Notes[i].Step}).Count==6,"different pitches do not tie");

Check(Math.Abs(PageLayout.A4Width/96*25.4-210)<0.000001&&Math.Abs(PageLayout.A4Height/96*25.4-297)<0.000001,"A4 physical dimensions");
var pageSlices=PageLayout.Split(2870,280,70,1200);Check(pageSlices.Sum(v=>v.Height)==2870&&pageSlices.Zip(pageSlices.Skip(1),(a,b)=>a.Start+a.Height==b.Start).All(v=>v),"pagination covers complete score without gaps");
Check(pageSlices.Take(pageSlices.Count-1).All(v=>v.Height%280==0),"pagination breaks on system boundaries");
Check(PageLayout.Split(1190,280,70,1200).Count==1,"trailing space does not create blank page");

foreach(int sh in new[]{140,280,560,1120}){int pp=PageLayout.SystemsPerPage(sh);double sc=PageLayout.EditorScale(sh);Check(pp>=1&&sc>0,"editor page capacity");Check(Math.Abs((PageLayout.EditorSystemY(pp,sh)-PageLayout.EditorSystemY(0,sh))*sc-PageLayout.A4Height-PageLayout.EditorGap)<0.0001,"editor page gap and system origin");Check(Math.Abs(PageLayout.EditorPageHeight(sh)*sc-PageLayout.A4Height)<0.0001,"editor retains A4 height");}

foreach(int sh in new[]{140,280,420,560,1120}){int per=PageLayout.SystemsPerPage(sh);double scale=PageLayout.EditorScale(sh),pitch=(PageLayout.A4Height+PageLayout.EditorGap)/scale;
for(int row=0;row<per*3;row++){double local=PageLayout.EditorSystemY(row,sh)-(row/per)*pitch;Check(local>=PageLayout.Margin/scale&& (local+sh+35)*scale<=PageLayout.A4Height-PageLayout.Margin-PageLayout.Footer+0.001,"whole system fits inside A4 page");}}

var xmlLinkScore=new Score{Notes=new(){new(4,1,Measure:0,Tie:true,Slur:true),new(4,4,Measure:1,Slur:true),new(6,4,Measure:1),new(7,4,Measure:1,Voice:2)}};
var xmlLinkMarks=MusicXmlLinks.Build(xmlLinkScore,i=>new[]{60+xmlLinkScore.Notes[i].Step});
Check(xmlLinkMarks[0].TieStart&&xmlLinkMarks[1].TieStop&&xmlLinkMarks[0].SlurStart&&xmlLinkMarks[2].SlurStop&&!xmlLinkMarks[3].SlurStart,"MusicXML lane-aware link endpoints");
var xmlLinkReader=new MusicXmlLinks.Reader();
for(int i=0;i<xmlLinkScore.Notes.Count;i++){var element=new System.Xml.Linq.XElement("note",new System.Xml.Linq.XElement("duration",64),new System.Xml.Linq.XElement("voice",xmlLinkScore.Notes[i].Voice));MusicXmlLinks.Write(element,xmlLinkMarks[i],false);var parsed=xmlLinkReader.Read(xmlLinkScore.Notes[i] with{Tie=false,Slur=false},element);Check(parsed.Tie==xmlLinkScore.Notes[i].Tie&&parsed.Slur==xmlLinkScore.Notes[i].Slur,"MusicXML links round trip "+i);}

var midiAuditScore=new Score{Notes=new(){new(4,4,Measure:0,Articulation:"Staccato"),new(4,4,Rest:true,Measure:0),new(5,4,Measure:0,Articulation:"Tenuto"),new(6,4,Measure:2)}};
var midiAuditEvents=LegatoRules.Schedule(midiAuditScore,new[]{0,1,2},i=>new[]{60+midiAuditScore.Notes[i].Step});
Check(midiAuditEvents.Any(e=>e.Index==0&&!e.On&&e.Time==32),"staccato MIDI gate");
Check(midiAuditEvents.Any(e=>e.Index==2&&e.On&&e.Time==128)&&midiAuditEvents.Any(e=>e.Index==2&&!e.On&&e.Time==192),"rest and tenuto preserve timing");
Check(midiAuditEvents.Any(e=>e.Index==3&&e.On&&e.Time==512),"empty measure preserved in MIDI timeline");
var repeatTieAudit=new Score{Notes=new(){new(4,1,Measure:0),new(4,1,Measure:1,Tie:true)}};
Check(LegatoRules.Schedule(repeatTieAudit,new[]{0,1,0,1},i=>new[]{64}).Count==8,"tie never joins across backward repeat jump");

foreach(int count in new[]{100,500,1000,5000,10000}){
 var large=new Score{Title="Stress "+count};
 for(int i=0;i<count;i++)large.Notes.Add(new Note(2+i%9,8,Measure:i/8));
 var timer=System.Diagnostics.Stopwatch.StartNew();long initialMemory=GC.GetTotalAllocatedBytes(true);
 ScoreValidation.Validate(large);var timeline=VoiceTimeline.Build(large);var measures=MeasureLayout.Measures(large);var pitchMap=PitchRules.Resolve(large,measures);var stressOffsets=EngravingLayout.HeadOffsets(large,timeline);
 var stressEvents=LegatoRules.Schedule(large,Enumerable.Range(0,measures.Count),i=>new[]{60+large.Notes[i].Step});
 string json=System.Text.Json.JsonSerializer.Serialize(large);var restored=System.Text.Json.JsonSerializer.Deserialize<Score>(json)!;ScoreValidation.Validate(restored);
 Check(timeline.Count==count&&pitchMap.Count==count&&stressOffsets.Count==count&&stressEvents.Count==2*count&&restored.Notes.Count==count,"stress integrity "+count);
 Check(stressEvents.Zip(stressEvents.Skip(1),(a,b)=>a.Time<=b.Time).All(x=>x),"stress chronological MIDI "+count);
 Console.WriteLine($"STRESS notes={count} measures={measures.Count} elapsed_ms={timer.Elapsed.TotalMilliseconds:F1} allocated_bytes={GC.GetTotalAllocatedBytes(true)-initialMemory}");
}

var mxlAuditPath=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".mxl");
try{
 using(var archive=System.IO.Compression.ZipFile.Open(mxlAuditPath,System.IO.Compression.ZipArchiveMode.Create)){
  using(var writer=new StreamWriter(archive.CreateEntry("META-INF/container.xml").Open()))writer.Write("<container><rootfiles><rootfile full-path=\"scores/test.musicxml\" media-type=\"application/vnd.recordare.musicxml+xml\"/></rootfiles></container>");
  using(var writer=new StreamWriter(archive.CreateEntry("scores/test.musicxml").Open()))writer.Write("<score-partwise version=\"4.0\"><part id=\"P1\"/></score-partwise>");
 }
 Check(MusicXmlPackage.Load(mxlAuditPath).Root?.Name.LocalName=="score-partwise","compressed MusicXML manifest and nested score");
 File.Delete(mxlAuditPath);
 using(var archive=System.IO.Compression.ZipFile.Open(mxlAuditPath,System.IO.Compression.ZipArchiveMode.Create)){archive.CreateEntry("unrelated.txt");}
 bool rejectedMxl=false;try{MusicXmlPackage.Load(mxlAuditPath);}catch(InvalidDataException){rejectedMxl=true;}
 Check(rejectedMxl,"reject invalid MXL container");
}finally{File.Delete(mxlAuditPath);}

var repeatedXmlAttributes=System.Xml.Linq.XElement.Parse("<part><measure number='1'><attributes><divisions>4</divisions><key><fifths>0</fifths></key><clef><sign>G</sign><line>2</line></clef></attributes><note><duration>4</duration></note></measure><measure number='2'><attributes><divisions>8</divisions><key><fifths>0</fifths></key><clef><sign>G</sign><line>2</line></clef></attributes><note><duration>8</duration></note></measure></part>");
MusicXmlAttributes.Normalize(repeatedXmlAttributes);
Check(repeatedXmlAttributes.Descendants("attributes").Count()==1&&repeatedXmlAttributes.Descendants("duration").All(e=>(int)e==322560),"redundant attributes and duration units normalized");
var changingMeterXml=System.Xml.Linq.XElement.Parse("<part><measure number='1'><attributes><time><beats>4</beats><beat-type>4</beat-type></time></attributes></measure><measure number='2'><attributes><time><beats>3</beats><beat-type>4</beat-type></time></attributes></measure></part>");
MusicXmlAttributes.Normalize(changingMeterXml);
Check(changingMeterXml.Descendants("time").Count()==2&&(int?)changingMeterXml.Descendants("time").Last().Element("beats")==3,"actual meter changes preserved");
var dynamicMeterAudit=new Score{Numerator=12,Denominator=8,MeterChanges=new(){{2,new(6,4,true)},{4,new(2,4)},{5,new(12,8)}},Notes=new(){new(4,4,Measure:4,ImportedStart:64,ImportedTicks:64)}};
ScoreValidation.Validate(dynamicMeterAudit);
Check(dynamicMeterAudit.CapacityAt(0)==384&&dynamicMeterAudit.CapacityAt(3)==384&&dynamicMeterAudit.CapacityAt(4)==128&&dynamicMeterAudit.CapacityAt(5)==384,"dynamic meter capacity");
Check(VoiceTimeline.MeasureStart(dynamicMeterAudit,5)==1664,"dynamic meter absolute timing");
Check(RhythmRules.BeatGroups(dynamicMeterAudit,4).SequenceEqual(new[]{1,1}),"beat grouping follows active meter");
var dynamicMeterRoundtrip=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(dynamicMeterAudit))!;
Check(dynamicMeterRoundtrip.MeterAt(3).Hidden&&dynamicMeterRoundtrip.MeterAt(5).Denominator==8,"meter changes survive native save");


var advancedChordAudit=new Score{Notes=new(){new(4,4,Chord:new[]{2,4},Measure:0,ChordAccidentals:new(){{2,-1},{4,1}},ImportedStart:32,ImportedTicks:48)}};
var advancedChordPitches=PitchRules.Resolve(advancedChordAudit,MeasureLayout.Measures(advancedChordAudit));
Check(advancedChordPitches[0][6]==-1&&advancedChordPitches[0][8]==1,"independent chord accidentals");
var advancedChordEvent=VoiceTimeline.Build(advancedChordAudit).Single();
Check(advancedChordEvent.Start==32&&advancedChordEvent.Duration==48,"exact imported timing");
ScoreValidation.Validate(advancedChordAudit);

var graceAuditScore=new Score{Notes=new(){new(3,8,Measure:0,ImportedStart:0,Grace:true),new(4,8,Measure:0,ImportedStart:0,Grace:true),new(5,4,Measure:0,ImportedStart:0),new(6,4,Measure:0,ImportedStart:64)}};
var graceAuditEvents=LegatoRules.Schedule(graceAuditScore,new[]{0},i=>new[]{60+graceAuditScore.Notes[i].Step});
Check(graceAuditEvents.Count==8&&graceAuditEvents.Any(e=>e.Index==2&&e.On&&e.Time==16)&&graceAuditEvents.Any(e=>e.Index==3&&e.On&&e.Time==64),"grace playback preserves following note timing");
Check(VoiceTimeline.Build(graceAuditScore).Where(e=>graceAuditScore.Notes[e.Index].Grace).All(e=>e.Duration==0),"grace notes consume no written duration");

var voiceReuseAuditGroups=new[]{new[]{"5","6","7","9"},new[]{"5","6","10","9"},new[]{"5","6","11"}};
var voiceReuseAuditMap=MusicXmlVoiceMap.BuildByMeasure(voiceReuseAuditGroups,2);
Check(voiceReuseAuditMap.Count==6&&voiceReuseAuditGroups.All(g=>g.Select(n=>voiceReuseAuditMap[n]).Distinct().Count()==g.Length),"six source labels map to four nonconflicting lanes");
bool voiceReuseAuditRejected=false;try{MusicXmlVoiceMap.BuildByMeasure(new[]{new[]{"1","2","3","4","5"}},1);}catch(InvalidDataException){voiceReuseAuditRejected=true;}
Check(voiceReuseAuditRejected,"reject five conflicting voices");

foreach(int units in new[]{1917,1916,1908,1918})Check(MusicXmlCursor.Move(units*64m/480,256,true,256,"audit")==0,"rounded full-measure rewind "+units);
Check(MusicXmlCursor.Move(64,32,true,256,"audit")==32,"ordinary backup unchanged");
bool cursorAuditRejected=false;try{MusicXmlCursor.Move(10,32,true,256,"audit");}catch(InvalidDataException){cursorAuditRejected=true;}
Check(cursorAuditRejected,"reject genuine negative cursor");

Check(MusicXmlCursor.Move(191.6m,192m,true,256m,"31")==0,"partial rewind rounding at measure 31");
Check(MusicXmlCursor.Move(191.6m,190m,true,256m,"31")==1.6m,"positive partial rewind unchanged");
bool partialRewindRejected=false;try{MusicXmlCursor.Move(180m,192m,true,256m,"31");}catch(InvalidDataException){partialRewindRejected=true;}
Check(partialRewindRejected,"reject substantial partial rewind underflow");

Check(MusicXmlCursor.AlignLane(1664m/  7.5m,222m,50,3,"11")==222m,"source measure 50 one tick overlap");
Check(MusicXmlCursor.AlignLane(230m,222m,50,3,"11")==230m,"positive gap preserved");
bool overlapAuditRejected=false;try{MusicXmlCursor.AlignLane(220m,222m,50,3,"11");}catch(InvalidDataException){overlapAuditRejected=true;}
Check(overlapAuditRejected,"substantial overlap rejected");

var exceptionalMeasureAudit=new Score{ImportedMeasureCapacities=new(){{0,264m},{28,256.4m},{47,256.26666666666666666666666667m},{51,256.8m},{54,256.13333333333333333333333333m}},Notes=new(){new(4,1,Measure:0,ImportedStart:0,ImportedTicks:256),new(5,32,Measure:0,ImportedStart:256,ImportedTicks:8),new(6,4,Measure:1,ImportedStart:0)}};
ScoreValidation.Validate(exceptionalMeasureAudit);
Check(VoiceTimeline.MeasureStart(exceptionalMeasureAudit,1)==264m&&VoiceTimeline.MeasureStart(exceptionalMeasureAudit,29)==7432.4m,"exceptional measure durations included in absolute timing");
var exceptionalMeasureRoundtrip=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(exceptionalMeasureAudit))!;
ScoreValidation.Validate(exceptionalMeasureRoundtrip);
Check(exceptionalMeasureRoundtrip.CapacityAt(0)==264m&&exceptionalMeasureRoundtrip.CapacityAt(28)==256.4m,"exceptional measure capacities survive native save");

var spacingPlain=EngravingLayout.StaffExtents(new[]{new Note(4)});
var spacingTall=EngravingLayout.StaffExtents(new[]{new Note(20,16,TupletActual:6,TupletNormal:4)});
var spacingLow=EngravingLayout.StaffExtents(new[]{new Note(-12,4,Chord:new[]{-4,2})});
Check(EngravingLayout.StaffGap(spacingPlain,spacingPlain)==140,"minimum staff separation preserved");
Check(EngravingLayout.StaffGap(spacingLow,spacingTall)>140,"expanded vertical clearance for extreme chords and tuplets");
var adaptiveAuditRows=EngravingLayout.Systems(new[]{100d,200d,500d,100d},600);
Check(adaptiveAuditRows.SelectMany(a=>a).SequenceEqual(Enumerable.Range(0,4)),"adaptive systems preserve measure sequence");
var adaptiveAuditBounds=EngravingLayout.Boundaries(new[]{100d,300d},100,700);
Check(adaptiveAuditBounds.SequenceEqual(new[]{100d,250d,700d}),"weighted measure widths");

var independentSystemsAudit=new Score{ConfirmedSystems=2,MinimumMeasures=8};
Check(EngravingLayout.FixedSystems(independentSystemsAudit,8).Select(a=>a.Length).SequenceEqual(new[]{4,4}),"default four measures per system");
ScoreEdits.InsertMeasure(independentSystemsAudit,4);independentSystemsAudit.SystemMeasureCounts[0]=5;independentSystemsAudit.ConfirmedSystems=2;
Check(EngravingLayout.FixedSystems(independentSystemsAudit,9).Select(a=>a.Length).SequenceEqual(new[]{5,4}),"one system expands independently");
var independentSystemsSaved=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(independentSystemsAudit))!;
Check(EngravingLayout.FixedSystems(independentSystemsSaved,9).Select(a=>a.Length).SequenceEqual(new[]{5,4}),"individual system widths persist");

var deleteMeasureAudit=new Score{MinimumMeasures=9,ConfirmedSystems=2,SystemMeasureCounts=new(){{0,5}},Notes=new(){new Note(4,Measure:0),new Note(5,Measure:4),new Note(6,Measure:5)},MeterChanges=new(){{4,new(3,4)}}};
ScoreEdits.DeleteMeasure(deleteMeasureAudit,4);deleteMeasureAudit.SystemMeasureCounts[0]=4;
Check(deleteMeasureAudit.Notes.Count==2&&deleteMeasureAudit.Notes[1].Measure==4&&deleteMeasureAudit.MeterAt(4).Numerator==3,"delete measure preserves following notes and meter");
Check(EngravingLayout.FixedSystems(deleteMeasureAudit,8).Select(a=>a.Length).SequenceEqual(new[]{4,4}),"delete measure preserves other system counts");

var manualBreakAudit=new Score{MinimumMeasures=8,SystemBreaks=new(){2},PageBreaks=new(){5}};
var breakRows=EngravingLayout.Systems(Enumerable.Repeat(90d,8).ToArray(),700,manualBreakAudit.SystemBreaks.Concat(manualBreakAudit.PageBreaks).ToHashSet());
Check(breakRows.Select(a=>a.Length).SequenceEqual(new[]{2,3,3}),"manual breaks split adaptive systems");
ScoreEdits.InsertMeasure(manualBreakAudit,1);
Check(manualBreakAudit.SystemBreaks.Contains(3)&&manualBreakAudit.PageBreaks.Contains(6),"break markers follow inserted measures");
ScoreEdits.DeleteMeasure(manualBreakAudit,1);
Check(manualBreakAudit.SystemBreaks.Contains(2)&&manualBreakAudit.PageBreaks.Contains(5),"break markers follow deleted measures");
var savedBreakAudit=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(manualBreakAudit))!;
Check(savedBreakAudit.SystemBreaks.SetEquals(new[]{2})&&savedBreakAudit.PageBreaks.SetEquals(new[]{5}),"manual breaks persist");

var clefCatalogAudit=ClefRules.All;
Check(clefCatalogAudit.Length==18&&clefCatalogAudit.Select(d=>d.Id).Distinct().Count()==18,"expanded clef catalog unique identifiers");
foreach(var d in clefCatalogAudit){
 int referenceMidi=(d.Sign=="G"?67:d.Sign=="F"?53:60)+12*d.Octave;
 Check(PitchRules.Midi(d.Id,2*(d.Line-1),0)==referenceMidi,"correct reference pitch "+d.Id);
 Check(ClefRules.FromXml(ClefRules.ToXml(d.Id))==d.Id,"MusicXML clef roundtrip "+d.Id);
 var clefScore=new Score{Clef=d.Id,Notes=new(){new Note(4)}};
 ScoreValidation.Validate(clefScore);
 var restoredClef=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(clefScore))!;
 Check(restoredClef.Clef==d.Id,"native clef persistence "+d.Id);
 foreach(var other in clefCatalogAudit){
 int step=32-PitchRules.Baseline(d.Id);
 int moved=step+PitchRules.Baseline(d.Id)-PitchRules.Baseline(other.Id);
 Check(PitchRules.Midi(d.Id,step,0)==PitchRules.Midi(other.Id,moved,0),"clef change preserves sounding pitch "+d.Id+" to "+other.Id);
 }
}

var lineClefAudit=new Score{MinimumMeasures=12,Notes=new(){new Note(4,Measure:0),new Note(4,Measure:4),new Note(4,Measure:8)}};
var beforeLineClef=lineClefAudit.Notes.Select(n=>PitchRules.Midi(lineClefAudit.ClefOf(n),n.Step,0)).ToArray();
ScoreEdits.ChangeClef(lineClefAudit,0,4,"Fa",8);
Check(lineClefAudit.ClefAt(0,0)=="Sol"&&lineClefAudit.ClefAt(0,4)=="Fa"&&lineClefAudit.ClefAt(0,8)=="Sol","only selected system changes clef");
Check(lineClefAudit.Notes.Select(n=>PitchRules.Midi(lineClefAudit.ClefOf(n),n.Step,0)).SequenceEqual(beforeLineClef),"bounded clef change preserves sounding pitch");
ScoreEdits.ChangeClef(lineClefAudit,0,0,"Do",4);
Check(lineClefAudit.ClefAt(0,0)=="Do"&&lineClefAudit.ClefAt(0,4)=="Fa"&&lineClefAudit.ClefAt(0,8)=="Sol","first system clef change preserves later systems");

var dynamicAudit=new Score{MinimumMeasures=3,KeyChanges=new(){{1,1},{2,-1}},TempoChanges=new(){{1,60},{2,180}},Notes=new(){new Note(1,Measure:0),new Note(1,Measure:1),new Note(1,Measure:2)}};
ScoreValidation.Validate(dynamicAudit);
var dynamicResolved=PitchRules.Resolve(dynamicAudit,MeasureLayout.Measures(dynamicAudit));
Check(dynamicResolved[0][1]==0&&dynamicResolved[1][1]==1&&dynamicResolved[2][1]==0,"dynamic key alters pitch only in relevant measures");
var tempoAudit=new PlaybackTempo(dynamicAudit,new[]{0,1,2,0});
Check(Math.Abs(tempoAudit.MillisecondsAt(256)-2000)<0.001&&Math.Abs(tempoAudit.MillisecondsAt(512)-6000)<0.001,"dynamic tempo elapsed time");
Check(Math.Abs(tempoAudit.TickAt(4000)-384)<0.001m,"pause resume inverse timing");
Check(tempoAudit.Segments.Select(s=>s.Bpm).SequenceEqual(new[]{120,60,180,120}),"tempo changes follow playback repeats");
Check(PlaybackTempo.Clicks(dynamicAudit,new[]{0,1}).Count()==8,"metronome four quarter beats per measure");
var compoundClickAudit=new Score{Numerator=6,Denominator=8};
Check(PlaybackTempo.Clicks(compoundClickAudit,new[]{0}).Select(v=>v.Tick).SequenceEqual(new[]{0m,96m}),"compound meter dotted quarter metronome");
var savedDynamic=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(dynamicAudit))!;
Check(savedDynamic.KeyAt(1)==1&&savedDynamic.TempoAt(2)==180,"dynamic attributes persist");
ScoreEdits.InsertMeasure(dynamicAudit,1);
Check(dynamicAudit.KeyAt(2)==1&&dynamicAudit.TempoAt(2)==60,"dynamic maps shift on insertion");
ScoreEdits.DeleteMeasure(dynamicAudit,1);
Check(dynamicAudit.KeyAt(1)==1&&dynamicAudit.TempoAt(1)==60,"dynamic maps shift on deletion");
var dynamicKeyXml=System.Xml.Linq.XElement.Parse("<part><measure><attributes><divisions>4</divisions><key><fifths>0</fifths></key></attributes></measure><measure><attributes><key><fifths>2</fifths></key></attributes></measure></part>");
MusicXmlAttributes.Normalize(dynamicKeyXml);
Check(dynamicKeyXml.Descendants("fifths").Select(v=>(int)v).SequenceEqual(new[]{0,2}),"MusicXML normalization retains key changes");

var manualBarAudit=EngravingLayout.OffsetBoundaries(new[]{100d,250d,500d,778d},new[]{0,1,2},new Dictionary<int,double>{{0,35},{1,-20},{2,99}});
Check(manualBarAudit.SequenceEqual(new[]{100d,285d,480d,778d}),"manual bar offsets preserve adaptive widths and final boundary");
var emptySystemsAudit=new Score{MinimumMeasures=8,ConfirmedSystems=2};
Check(MeasureLayout.Measures(emptySystemsAudit).Count==8&&EngravingLayout.FixedSystems(emptySystemsAudit,8).Count==2,"empty added systems retain all measure slots");

var editorialAudit=new Score{Title="Obra",Subtitle="Versión coral",Lyricist="Poeta",Composer="Compositor",Arranger="Arreglador",Genre="Milonga",Source="Archivo"};
Check(EditorialMetadata.Credits(editorialAudit).SequenceEqual(new[]{"Letra: Poeta","Música: Compositor","Arr.: Arreglador"}),"editorial credit order");
Check(EditorialMetadata.Credits(new Score{Composer="Autor"}).SequenceEqual(new[]{"Música: Autor"}),"omit empty credits");
var editorialSaved=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(editorialAudit))!;
Check(editorialSaved.Lyricist=="Poeta"&&editorialSaved.Arranger=="Arreglador"&&editorialSaved.Genre=="Milonga"&&editorialSaved.Source=="Archivo","editorial native persistence");
var editorialLegacy=System.Text.Json.JsonSerializer.Deserialize<Score>("{\"Title\":\"Anterior\",\"Composer\":\"Autor\"}")!;
Check(EditorialMetadata.Credits(editorialLegacy).SequenceEqual(new[]{"Música: Autor"}),"legacy composer retained");
var editorialXml=new System.Xml.Linq.XElement("score-partwise",new System.Xml.Linq.XElement("work",new System.Xml.Linq.XElement("work-title",editorialAudit.Title)),new System.Xml.Linq.XElement("movement-title",editorialAudit.Subtitle),EditorialMetadata.Identification(editorialAudit));
var editorialImported=new Score();EditorialMetadata.Read(editorialImported,editorialXml);
Check(editorialImported.Title==editorialAudit.Title&&editorialImported.Subtitle==editorialAudit.Subtitle&&EditorialMetadata.Credits(editorialImported).SequenceEqual(EditorialMetadata.Credits(editorialAudit))&&editorialImported.Genre==editorialAudit.Genre&&editorialImported.Source==editorialAudit.Source,"editorial MusicXML roundtrip");

Check(LegatoRules.CurveRise(5,true)>=6&&LegatoRules.CurveRise(20,true)>=6,"short ties retain visible arc");
Check(LegatoRules.CurveRise(5,false)>=9&&LegatoRules.CurveRise(20,false)>=9,"short slurs retain visible arc");
Check(LegatoRules.CurveRise(100,true)>LegatoRules.CurveRise(5,true)&&LegatoRules.CurveRise(1000,true)<=16,"tie curvature scales within bounds");
Check(LegatoRules.CurveRise(100,false)>LegatoRules.CurveRise(5,false)&&LegatoRules.CurveRise(1000,false)<=24,"slur curvature scales within bounds");

var staffRemovalScore=new Score{Staves=new(){new("Piano 1","Fa",1),new("Piano 2","Sol",2),new("Piano 3","Fa",3)},GrandStaff=false,MinimumMeasures=8,Notes=new(){new Note(2,StaffIndex:0,Measure:0),new Note(3,StaffIndex:1,Measure:3),new Note(4,StaffIndex:2,Measure:7)},ClefChanges=new(){[1]=new(){[2]="Fa"},[2]=new(){[3]="Sol"}}};
ScoreEdits.DeleteStaff(staffRemovalScore,1);
Check(staffRemovalScore.StaffCount==2&&staffRemovalScore.Notes.Count==2&&staffRemovalScore.Staves[1].Name=="Piano 3","remove only selected staff");
Check(staffRemovalScore.Notes[1].StaffIndex==1&&staffRemovalScore.Notes[1].Measure==7&&staffRemovalScore.Notes[1].Step==4,"preserve surviving staff notes and positions");
Check(staffRemovalScore.ClefChanges.Count==1&&staffRemovalScore.ClefChanges[1][3]=="Sol"&&staffRemovalScore.MinimumMeasures>=8,"remap clefs and preserve measures");
ScoreEdits.DeleteStaff(staffRemovalScore,0);
Check(staffRemovalScore.StaffCount==1&&staffRemovalScore.Clef=="Fa"&&staffRemovalScore.Instrument==3&&staffRemovalScore.Notes[0].StaffIndex==0,"preserve remaining staff identity");
bool lastStaffProtected=false;try{ScoreEdits.DeleteStaff(staffRemovalScore,0);}catch(ArgumentOutOfRangeException){lastStaffProtected=true;}
Check(lastStaffProtected&&staffRemovalScore.Notes.Count==1,"protect last staff");

// Regression: all supported direct-entry ratios occupy exactly the normal duration.
foreach(var ratio in new[]{(2,3),(3,2),(4,3),(5,4),(6,4),(7,4),(8,6),(9,8)}){
 var irregularAudit=new Score{Notes=Enumerable.Range(0,ratio.Item1).Select(i=>new Note(i,16,TupletActual:ratio.Item1,TupletNormal:ratio.Item2,TupletGroup:"audit",Measure:0)).ToList()};
 ScoreValidation.Validate(irregularAudit);
 var timelineAudit=VoiceTimeline.Build(irregularAudit);
 Check(Math.Abs(timelineAudit.Sum(e=>e.Duration)-16m*ratio.Item2)<MeasureLayout.Epsilon,$"tuplet {ratio.Item1}:{ratio.Item2} duration");
 Check(Math.Abs(timelineAudit.Last().Start+timelineAudit.Last().Duration-16m*ratio.Item2)<MeasureLayout.Epsilon,$"tuplet {ratio.Item1}:{ratio.Item2} endpoint");
 var restoredIrregular=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(irregularAudit))!;
 Check(restoredIrregular.Notes.All(n=>n.TupletActual==ratio.Item1&&n.TupletNormal==ratio.Item2),$"tuplet {ratio.Item1}:{ratio.Item2} persistence");
}
var scopedTupletAudit=new Score{Notes=new(){new Note(0,8,TupletActual:3,TupletNormal:2,TupletGroup:"same",Measure:0),new Note(1,8,TupletActual:3,TupletNormal:2,TupletGroup:"same",Measure:0),new Note(2,8,TupletActual:3,TupletNormal:2,TupletGroup:"same",Measure:0),new Note(0,8,TupletActual:3,TupletNormal:2,TupletGroup:"same",Measure:1)}};
Check(ScoreEdits.DeletionSet(scopedTupletAudit,new[]{0}).SequenceEqual(new[]{0,1,2}),"tuplet deletion stays within measure");
foreach(int voiceAudit in Enumerable.Range(1,4)){
 var chordAudit=new Score{Notes=new(){new Note(0,4,Chord:new[]{2,4,6},Voice:voiceAudit,Measure:0)}};
 ScoreValidation.Validate(chordAudit);
 Check(VoiceTimeline.Build(chordAudit).Single().Duration==64m,$"chord voice {voiceAudit} consumes one duration");
 Check(PitchRules.Resolve(chordAudit,MeasureLayout.Measures(chordAudit))[0].Count==4,$"chord voice {voiceAudit} resolves all pitches");
}

var voiceCollisionAudit=new Score{Notes=Enumerable.Range(1,4).Select(v=>new Note(4,4,Chord:new[]{2,4},Voice:v,Measure:0,Horizontal:.25)).ToList()};
var voiceCollisionEvents=VoiceTimeline.Build(voiceCollisionAudit).ToDictionary(e=>e.Index);
var voiceCollisionIds=new[]{0,1,2,3};
var voiceCollisionManual=EngravingLayout.ManualPositions(voiceCollisionAudit,voiceCollisionIds,new[]{50d,50d,50d,50d},0,200);
var voiceCollisionXs=EngravingLayout.SeparateVoicePositions(voiceCollisionAudit,voiceCollisionIds,voiceCollisionManual,voiceCollisionEvents,0,200);
Check(voiceCollisionXs.OrderBy(x=>x).Zip(voiceCollisionXs.OrderBy(x=>x).Skip(1),(a,b)=>b-a).All(d=>d>=14),"four simultaneous manual chords separate");
Check(voiceCollisionAudit.Notes.All(n=>n.Horizontal==.25&&n.Ticks==64),"collision correction preserves saved placement and rhythm");

var internalTempoAudit=new Score{Numerator=3,Denominator=8,Tempo=72,InternalTempoChanges=new(){[104]=new(){[48m]=66,[64m]=60,[80m]=48}}};
ScoreValidation.Validate(internalTempoAudit);
var internalClock=new PlaybackTempo(internalTempoAudit,new[]{104,105});
Check(internalClock.Segments.Select(s=>s.Bpm).SequenceEqual(new[]{72,66,60,48}),"intra-measure tempo progression");
Check(internalClock.Segments.Select(s=>s.Tick).SequenceEqual(new[]{0m,48m,64m,80m}),"intra-measure tempo offsets");
Check(internalTempoAudit.TempoAt(105)==48,"intra-measure final tempo carries forward");
Check(Math.Abs(internalClock.TickAt(internalClock.MillisecondsAt(73m))-73m)<0.001m,"intra-measure pause resume timing");
var internalSaved=System.Text.Json.JsonSerializer.Deserialize<Score>(System.Text.Json.JsonSerializer.Serialize(internalTempoAudit))!;
Check(internalSaved.InternalTempoChanges[104][64m]==60,"intra-measure tempo persistence");

var independentHarmonyAudit=new Score{Notes=new(){new Note(8,8,Measure:0),new Note(9,8,Measure:0)}};
Check(ChordMelody.TryPlanHarmony(independentHarmonyAudit,0,new Note(4,4),new[]{4,2},out var harmonyAudit,out int harmonyExisting)&&harmonyAudit!=null&&harmonyExisting==-1,"independent harmony planned");
independentHarmonyAudit.Notes[0]=ChordMelody.MelodyStem(independentHarmonyAudit.Notes[0]);independentHarmonyAudit.Notes.Add(harmonyAudit!);
var independentEvents=VoiceTimeline.Build(independentHarmonyAudit);Check(independentEvents.First(e=>e.Index==0).Start==independentEvents.First(e=>e.Index==2).Start&&independentEvents.First(e=>e.Index==2).Duration==64&&independentEvents.First(e=>e.Index==1).Start==32,"independent harmony starts with melody and sustains");
Check(independentHarmonyAudit.Notes[0].StemDirection==1&&independentHarmonyAudit.Notes[2].StemDirection==-1&&independentHarmonyAudit.Notes[2].Voice!=independentHarmonyAudit.Notes[0].Voice,"opposite stems and independent voices");
ScoreValidation.Validate(independentHarmonyAudit);
Check(ChordMelody.MelodyStem(new Note(1,StemDirection:-1)).StemDirection==-1,"explicit stem override preserved");

Check(PitchRules.ImportedAccidental(0,0,false)==0,"implicit natural does not require accidental");
Check(PitchRules.ImportedAccidental(0,0,true)==2,"explicit courtesy natural preserved");
Check(PitchRules.ImportedAccidental(0,1,false)==2,"natural cancels prior sharp");
Check(PitchRules.ImportedAccidental(1,1,false)==0,"key signature sharp remains implicit");

Check(PitchRules.ImportedTiedAccidental(1,0,false,1)==0,"tied sharp carries without written accidental");
Check(PitchRules.ImportedTiedAccidental(1,0,true,1)==1,"explicit tied sharp preserved");
Check(PitchRules.ImportedTiedAccidental(1,0,false,null)==1,"unmatched tie does not hide accidental");
Check(PitchRules.ImportedTiedAccidental(0,0,false,null)==0,"following natural has no accidental");
var tieAcrossAudit=new Score{Notes=new(){new Note(4,4,Accidental:1,Tie:true,Measure:0),new Note(4,4,Measure:1),new Note(4,4,Measure:1)}};
var tieAcrossPitches=PitchRules.Resolve(tieAcrossAudit,MeasureLayout.Measures(tieAcrossAudit));Check(tieAcrossPitches[0][4]==1&&tieAcrossPitches[1][4]==1&&tieAcrossPitches[2][4]==0,"tied pitch does not alter next measure state");

var synthAudit=new PolyphonicSynth();var synthBuffer=new float[4096];synthAudit.Render(synthBuffer);Check(synthBuffer.All(x=>x==0),"local synth silent initially");synthAudit.Send(0x90,60,100);synthAudit.Send(0x91,67,90);synthAudit.Render(synthBuffer);Check(synthBuffer.Any(x=>Math.Abs(x)>.001)&&synthBuffer.All(float.IsFinite),"local synth polyphonic finite samples");synthAudit.Send(0x80,60,0);synthAudit.Render(synthBuffer);Check(synthBuffer.Any(x=>Math.Abs(x)>.001),"local synth other voice sustains");synthAudit.Clear();synthAudit.Render(synthBuffer);Check(synthBuffer.All(x=>x==0),"local synth clear silences");
