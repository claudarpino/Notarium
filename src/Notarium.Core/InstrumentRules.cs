namespace Notarium.Core;
public static class InstrumentRules {
 public static int[] GuitarTuning=>new[]{64,59,55,50,45,40};
 public static int[] BassTuning=>new[]{43,38,33,28};
 public static int[] Tuning(string kind)=>kind=="BassTab"?BassTuning:GuitarTuning;
 public static bool IsTab(string kind)=>kind is "GuitarTab" or "BassTab";
 public static int TabPitch(string kind,int str,int fret){var t=Tuning(kind);if(str<1||str>t.Length||fret<0||fret>24)throw new ArgumentOutOfRangeException();return t[str-1]+fret;}
 public static int[] DrumPitches=>new[]{49,51,46,42,50,47,38,45,41,36,44};
 public static int DrumStep(int pitch)=>Array.IndexOf(DrumPitches,pitch) switch{0=>10,1=>9,2=>8,3=>8,4=>7,5=>6,6=>4,7=>3,8=>1,9=>0,10=>-2,_=>4};
 public static bool Cymbal(int pitch)=>pitch is 42 or 44 or 46 or 49 or 51;
}
