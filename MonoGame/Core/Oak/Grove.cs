namespace Skuodas;

// One step of the web. Links name its neighbours, each road is written once. With names what it needs to do anything.
public record Step(string Id, string Name, string Effect, string Kind, string Branch, string[] Links, int X, int Y,
    string? With = null, Dictionary<string, double>? Stats = null);
public record Place(string Name, int X, int Y);
public record Web(int Points, int Keystones, int LevelsPerPoint, Place[] Regions, Step[] Nodes);

// The lasting tree. Every hero has a start on the rim, and learned steps must form one piece with it.
public static class Grove
{
    public static readonly Web Web = Data.Read<Web>("tree");
    public static readonly Dictionary<string, Step> Steps = Web.Nodes.ToDictionary(n => n.Id);
    // Neighbours in both directions. Steps that always help come first, so equal roads prefer them.
    public static readonly Dictionary<string, string[]> Next = Web.Nodes.ToDictionary(n => n.Id,
        n => n.Links.Concat(Web.Nodes.Where(o => o.Links.Contains(n.Id)).Select(o => o.Id)).Distinct().OrderBy(k => Steps[k].With != null).ToArray());

    // The shortest road from the learned steps to a goal, in order. Empty when it is learned already or is a start.
    public static List<string> Road(string hero, HashSet<string> learned, string goal)
    {
        List<string> road = [];
        if (learned.Contains(goal) || Steps[goal].Kind == "Start") return road;
        Dictionary<string, string> from = [];
        HashSet<string> seen = [hero, .. learned];
        Queue<string> line = new(seen);
        while (!from.ContainsKey(goal) && line.TryDequeue(out var a))
            foreach (string b in Next[a]) if (Steps[b].Kind != "Start" && seen.Add(b)) { from[b] = a; line.Enqueue(b); }
        for (string at = goal; from.TryGetValue(at, out var prior); at = prior) road.Add(at);
        road.Reverse();
        return road;
    }
    public static bool Connected(string hero, HashSet<string> learned)
    {
        HashSet<string> seen = [hero];
        Queue<string> line = new(seen);
        while (line.TryDequeue(out var a)) foreach (string b in Next[a]) if (learned.Contains(b) && seen.Add(b)) line.Enqueue(b);
        return seen.Count == learned.Count + 1;
    }
    public static int Keystones(IEnumerable<string> learned) => learned.Count(k => Steps[k].Kind == "Keystone");
    public static bool Valid(string hero, HashSet<string> learned, int points) => learned.Count <= points &&
        learned.All(k => Steps.TryGetValue(k, out var n) && n.Kind != "Start") && Keystones(learned) <= Web.Keystones && Connected(hero, learned);
}
