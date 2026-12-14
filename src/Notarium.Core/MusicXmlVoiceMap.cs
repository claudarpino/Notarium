namespace Notarium.Core;

public static class MusicXmlVoiceMap
{
    // Distinct labels may reuse a lane only if they never occur in the same measure.
    public static Dictionary<string,int> BuildByMeasure(IEnumerable<IEnumerable<string>> measures,int staffNumber)
    {
        var groups=measures.Select(g=>g.Distinct().ToArray()).ToArray();
        var names=groups.SelectMany(g=>g).Distinct().ToArray();
        if(names.Length<=4)return Build(names,staffNumber);
        if(groups.Any(g=>g.Length>4)||names.Length>64)throw new InvalidDataException("Más de cuatro voces por compás o demasiados identificadores.");
        var edges=names.ToDictionary(n=>n,n=>new HashSet<string>());
        foreach(var group in groups)foreach(var a in group)foreach(var other in group)if(a!=other)edges[a].Add(other);
        var result=new Dictionary<string,int>();int attempts=0;
        bool Color(){
            if(result.Count==names.Length)return true;
            if(++attempts>100000)return false;
            var label=names.Where(n=>!result.ContainsKey(n))
                .OrderByDescending(n=>edges[n].Where(result.ContainsKey).Select(v=>result[v]).Distinct().Count())
                .ThenByDescending(n=>edges[n].Count).ThenBy(n=>n,StringComparer.Ordinal).First();
            var forbidden=edges[label].Where(result.ContainsKey).Select(n=>result[n]).ToHashSet();
            int preferred=int.TryParse(label,out int raw)?raw is >=1 and <=4?raw:raw-4*(staffNumber-1):0;
            foreach(int voice in Enumerable.Range(1,4).OrderBy(v=>v==preferred?0:1)){
                if(forbidden.Contains(voice))continue;
                result[label]=voice;if(Color())return true;result.Remove(label);
            }
            return false;
        }
        if(!Color())throw new InvalidDataException("No se pueden asignar cuatro voces independientes sin conflictos.");
        return result;
    }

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
