namespace Notarium.Core;

public static class MusicXmlVoiceMap
{
    public static Dictionary<string, int> Build(IEnumerable<string> labels, int staffNumber)
    {
        var names = labels.Distinct().ToArray();
        if (names.Length > 4) throw new InvalidDataException("Máximo cuatro voces por pentagrama.");
        var result = new Dictionary<string, int>();
        var free = new SortedSet<int>(Enumerable.Range(1, 4));
        foreach (string label in names)
        {
            if (!int.TryParse(label, out int number)) continue;
            int local = number is >= 1 and <= 4 ? number : number - 4 * (staffNumber - 1);
            if (free.Remove(local)) result.Add(label, local);
        }
        foreach (string label in names.Where(label => !result.ContainsKey(label)))
        {
            int voice = free.Min;
            result.Add(label, voice);
            free.Remove(voice);
        }
        return result;
    }
}
