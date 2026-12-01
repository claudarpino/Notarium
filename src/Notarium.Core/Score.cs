namespace Notarium.Core;
public sealed record Note(int Step, int Duration = 4);
public sealed class Score {
 public string Title {get;set;} = "Nueva partitura";
 public int Tempo {get;set;} = 120;
 public List<Note> Notes {get;set;} = new();
}
