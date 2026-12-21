namespace Notarium.Core;
public sealed record NoteHeadSpec(string Shape="normal",bool? Filled=null,string? Smufl=null,string? Text=null,bool Parenthesized=false);
public sealed record Note(int Step, int Duration=4, bool Rest=false, bool Dotted=false, int Accidental=0, int[]? Chord=null, string Dynamic="mf", string Articulation="", bool Tie=false, bool Slur=false, bool DoubleDotted=false, int StemDirection=0, double? Horizontal=null, int TupletActual=1, int TupletNormal=1, string? TupletGroup=null, int BeamMode=0, int Voice=1, int? Measure=null, string Lyric="", string Harmony="", string Ornament="", bool Fermata=false, int StaffIndex=0, int TabString=1, int Fret=0, int DrumPitch=38, string? LocalClef=null, decimal? ImportedTicks=null, decimal? ImportedStart=null, bool Grace=false, Dictionary<int,int>? ChordAccidentals=null,NoteHeadSpec? Head=null,Dictionary<int,NoteHeadSpec>? ChordHeads=null)
{
 public int BaseTicks => (256/Duration)*(DoubleDotted?7:Dotted?6:4)/4;
 public decimal Ticks => Grace?0:ImportedTicks??(decimal)BaseTicks*TupletNormal/Math.Max(1,TupletActual);
}
public sealed record StaffPart(string Name="Piano",string Clef="Sol",int Program=0,string Kind="Standard");
public sealed record MeterChange(int Numerator,int Denominator,bool Hidden=false);
public sealed class Score {
 public List<StaffPart> Staves {get;set;}=new();
 public bool GrandStaff {get;set;}
 public string ClefAt(int staff)=>staff>=0&&staff<Staves.Count?Staves[staff].Clef:Clef;
 public Dictionary<int,Dictionary<int,string>> ClefChanges {get;set;}=new();
 public string ClefAt(int staff,int measure)=>ClefChanges.TryGetValue(staff,out var changes)?changes.Where(v=>v.Key<=measure).OrderByDescending(v=>v.Key).Select(v=>v.Value).FirstOrDefault()??ClefAt(staff):ClefAt(staff);
 public string ClefOf(Note n)=>n.LocalClef??ClefAt(n.StaffIndex,n.Measure??0);
 public int StaffCount=>Math.Max(1,Staves.Count);
 public string Title {get;set;}="Nueva partitura";
 public int[] VoicePrograms {get;set;}=new[]{-1,-1,-1,-1};
 public int[] VoiceVolumes {get;set;}=new[]{100,100,100,100};
 public Dictionary<int,int> Endings {get;set;}=new();
 public Dictionary<int,int> RepeatCounts {get;set;}=new();
 public string Composer {get;set;}="";
 public string Lyricist {get;set;}="";
 public string Arranger {get;set;}="";
 public string Genre {get;set;}="";
 public string Source {get;set;}="";
 public string Subtitle {get;set;}="";
 public decimal PickupTicks {get;set;}
 public bool AutoBeam {get;set;}=true;
 public string BeatGrouping {get;set;}="";
 public int MinimumMeasures {get;set;}
 public HashSet<int> SystemBreaks {get;set;}=new();
 public HashSet<int> PageBreaks {get;set;}=new();
 public Dictionary<int,int> SystemMeasureCounts {get;set;}=new();
 public int MeasuresPerSystem {get;set;}=4;
 public int FixedMeasuresPerSystem=>MeasuresPerSystem==0?4:MeasuresPerSystem;
 public int ConfirmedSystems {get;set;}=1;
 public Dictionary<int,double> BarOffsets {get;set;}=new();
 public Dictionary<int,string> BarStyles {get;set;}=new();
 public int Instrument {get;set;}=0;
 public Dictionary<int,int> KeyChanges {get;set;}=new();
 public Dictionary<int,int> TempoChanges {get;set;}=new();
 public int KeyAt(int measure)=>KeyChanges.Where(v=>v.Key<=measure).OrderByDescending(v=>v.Key).Select(v=>(int?)v.Value).FirstOrDefault()??Key;
 public Dictionary<int,SortedDictionary<decimal,int>> InternalTempoChanges {get;set;}=new();
 public int TempoAt(int measure){int start=TempoChanges.Keys.Where(k=>k<=measure).DefaultIfEmpty(-1).Max();int internalMeasure=InternalTempoChanges.Where(v=>v.Key<measure&&v.Value.Count>0).Select(v=>v.Key).DefaultIfEmpty(-1).Max();return internalMeasure>=0&&internalMeasure>=start?InternalTempoChanges[internalMeasure].Last().Value:start>=0?TempoChanges[start]:Tempo;}
 public IEnumerable<KeyValuePair<decimal,int>> TemposInside(int measure)=>InternalTempoChanges.TryGetValue(measure,out var changes)?changes:Enumerable.Empty<KeyValuePair<decimal,int>>();
 public int Tempo {get;set;}=120;
 public string Clef {get;set;}="Sol";
 public int Numerator {get;set;}=4;
 public int Denominator {get;set;}=4;
 public int Key {get;set;}=0;
 public List<Note> Notes {get;set;}=new();
 public Dictionary<int,decimal> ImportedMeasureCapacities {get;set;}=new();
 public Dictionary<int,MeterChange> MeterChanges {get;set;}=new();
 public MeterChange MeterAt(int measure)=>MeterChanges.Where(v=>v.Key<=measure).OrderByDescending(v=>v.Key).Select(v=>v.Value).FirstOrDefault()??new(Numerator,Denominator);
 public decimal NominalCapacityAt(int measure){var meter=MeterAt(measure);return meter.Numerator*256m/meter.Denominator;}
 public decimal CapacityAt(int measure)=>ImportedMeasureCapacities.TryGetValue(measure,out decimal imported)?imported:measure==0&&PickupTicks>0&&PickupTicks<NominalCapacityAt(0)?PickupTicks:NominalCapacityAt(measure);
 public int Capacity => Numerator*256/Denominator;
}
