namespace Notarium.Core;
public static class ScoreValidation {
 static readonly int[] Durations={1,2,4,8,16,32,64};
 public static void Validate(Score s){
 if(s.Staves==null||s.Staves.Count>15||s.Staves.Any(p=>p==null||p.Kind is not ("Standard" or "GuitarTab" or "BassTab" or "Drums")||!ClefRules.IsValid(p.Clef)||p.Program<0||p.Program>127))throw new InvalidDataException("Pentagramas inválidos.");
 if(s.Numerator<1||s.Numerator>32||!Durations.Contains(s.Denominator)||s.PickupTicks<0||s.PickupTicks>=s.Capacity||Math.Abs((long)s.Key)>7||s.Tempo<20||s.Tempo>400||s.Instrument<0||s.Instrument>127||!ClefRules.IsValid(s.Clef)||s.MinimumMeasures<0||s.MinimumMeasures>10001||s.ConfirmedSystems<1||s.ConfirmedSystems>10001||s.MeasuresPerSystem<0||s.MeasuresPerSystem>8)throw new InvalidDataException("Configuración inválida.");
 if(s.ClefChanges==null||s.ClefChanges.Any(v=>v.Key<0||v.Key>=s.StaffCount||v.Value==null||v.Value.Any(c=>c.Key<0||c.Key>10000||!ClefRules.IsValid(c.Value))))throw new InvalidDataException("Cambios de clave inválidos.");
 if(s.SystemBreaks==null||s.PageBreaks==null||s.SystemBreaks.Concat(s.PageBreaks).Any(v=>v<1||v>10000))throw new InvalidDataException("Saltos de maquetación inválidos.");
 if(s.SystemMeasureCounts==null||s.SystemMeasureCounts.Any(v=>v.Key<0||v.Key>10000||v.Value<1||v.Value>8))throw new InvalidDataException("Distribución por sistema inválida.");
 if(s.MeterChanges==null||s.MeterChanges.Any(v=>v.Key<0||v.Key>10000||v.Value==null||v.Value.Numerator<1||v.Value.Numerator>32||!Durations.Contains(v.Value.Denominator)))throw new InvalidDataException("Cambios de compás inválidos.");
 if(s.ImportedMeasureCapacities==null||s.ImportedMeasureCapacities.Any(v=>v.Key<0||v.Key>10000||v.Value<=0||v.Value>8192))throw new InvalidDataException("Duraciones de compás importadas inválidas.");
 if(s.Notes==null||s.Notes.Count>200000)throw new InvalidDataException("Cantidad de notas inválida.");
 foreach(var n in s.Notes){if(n==null||n.LocalClef!=null&&!ClefRules.IsValid(n.LocalClef)||n.StaffIndex<0||n.StaffIndex>=s.StaffCount||n.Voice<1||n.Voice>4||n.Measure is <0 or >10000||!Durations.Contains(n.Duration)||n.Step< -42||n.Step>42||n.Accidental is < -2 or >3||n.TupletActual<1||n.TupletActual>128||n.TupletNormal<1||n.TupletNormal>128||n.ImportedTicks is decimal ticks&&(ticks<=0||ticks>8192)||n.ImportedStart is decimal start&&(start<0||start>8192)||n.StemDirection is < -1 or >1||n.BeamMode is <0 or >3||n.Horizontal is double h&&(!double.IsFinite(h)||h<0||h>1)||n.Fret<0||n.Fret>24||n.TabString<1||n.TabString>(s.Staves.Count>n.StaffIndex&&s.Staves[n.StaffIndex].Kind=="BassTab"?4:6)||!InstrumentRules.DrumPitches.Contains(n.DrumPitch)||n.ChordAccidentals!=null&&n.ChordAccidentals.Any(v=>v.Value< -2||v.Value>2||v.Key==0||Math.Abs((long)v.Key)>42)||n.Chord!=null&&(n.Chord.Length>8||n.Chord.Any(v=>v==0||v< -42||v>42)))throw new InvalidDataException("Elemento musical inválido.");}
 if(s.GrandStaff&&s.StaffCount!=2)throw new InvalidDataException("Piano de doble pentagrama inválido.");
 if(s.BarOffsets==null||s.BarStyles==null||s.Endings==null||s.RepeatCounts==null)throw new InvalidDataException("Datos de compás ausentes.");
 if(s.BarOffsets.Any(v=>v.Key<0||v.Key>10000||!double.IsFinite(v.Value))||s.BarStyles.Keys.Concat(s.Endings.Keys).Concat(s.RepeatCounts.Keys).Any(v=>v<0||v>10000))throw new InvalidDataException("Índice de compás inválido.");
 if(VoiceTimeline.Build(s).Any(e=>e.Measure>10000||e.Start<0||e.Start+e.Duration>s.CapacityAt(e.Measure)+MeasureLayout.Epsilon))throw new InvalidDataException("Partitura demasiado extensa.");
 }
 public static bool CanReplace(Score s,int index,Note replacement){var e=VoiceTimeline.Build(s).First(v=>v.Index==index);return replacement.Ticks<=s.Notes[index].Ticks||VoiceTimeline.Fits(s,e.Measure,e.Voice,replacement.Ticks-s.Notes[index].Ticks,e.Staff);}
 public static bool CanResizeGroup(Score s,IEnumerable<int> indices,int actual,int normal){var ids=indices.ToHashSet();return VoiceTimeline.Build(s).GroupBy(e=>(e.Measure,e.Staff,e.Voice)).All(g=>g.Sum(e=>ids.Contains(e.Index)?(decimal)s.Notes[e.Index].BaseTicks*normal/actual:e.Duration)<=s.CapacityAt(g.Key.Measure)+MeasureLayout.Epsilon);}
}
