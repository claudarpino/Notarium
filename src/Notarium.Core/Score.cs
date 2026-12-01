namespace Notarium.Core;
public sealed record Note(int Step, int Duration=4, bool Rest=false, bool Dotted=false, int Accidental=0)
{
 public int Ticks => (128/Duration)*(Dotted?3:2)/2;
}
public sealed class Score {
 public string Title {get;set;}="Nueva partitura";
 public int Tempo {get;set;}=120;
 public string Clef {get;set;}="Sol";
 public int Numerator {get;set;}=4;
 public int Denominator {get;set;}=4;
 public int Key {get;set;}=0;
 public List<Note> Notes {get;set;}=new();
 public int Capacity => Numerator*128/Denominator;
}
