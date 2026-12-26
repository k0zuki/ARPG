namespace Skuodas;

// One step of the web. Links name its neighbours, each road is written once.
// Needs says what it takes to do anything. Every group must be met, by any one of its entries: a kind of weapon by tag (#melee),
// a fact that weapons and supports bring (curse), one support (=aidas) or another step (@18).
public record Step(string Id, string Name, string Effect, string Kind, string Branch, string[] Links, int X, int Y,
    string[][]? Needs = null, Dictionary<string, double>? Stats = null);
public record Place(string Name, int X, int Y);
// Points is the largest number of steps. They are paid for with amber: quick at first, a long-term goal at the end.
public record Web(int Points, int Keystones, int Price, double PriceGrowth, double PricePower, Place[] Regions, Dictionary<string, string> Kinds, Step[] Nodes);

// The lasting tree, shared by all heroes and independent of them (decision 45). A new hero changes nothing here.
// The player begins at one of the gates on the rim, and learned steps must form one piece with it.
public static class Grove
{
    public static readonly Web Web = Data.Read<Web>("tree");
    public static readonly Dictionary<string, Step> Steps = Web.Nodes.ToDictionary(n => n.Id);
    // Neighbours in both directions. Steps that always help come first, so equal roads prefer them.
    public static readonly Dictionary<string, string[]> Next = Web.Nodes.ToDictionary(n => n.Id,
        n => n.Links.Concat(Web.Nodes.Where(o => o.Links.Contains(n.Id)).Select(o => o.Id)).Distinct().OrderBy(k => Steps[k].Needs != null).ToArray());
    public static readonly string[] Gates = [.. Web.Nodes.Where(n => n.Kind == "Start").Select(n => n.Id)];

    // The shortest road from the learned steps to a goal, in order. Empty when it is learned already or is a start.
    public static List<string> Road(string gate, HashSet<string> learned, string goal)
    {
        List<string> road = [];
        if (learned.Contains(goal) || Steps[goal].Kind == "Start") return road;
        Dictionary<string, string> from = [];
        HashSet<string> seen = [gate, .. learned];
        Queue<string> line = new(seen);
        while (!from.ContainsKey(goal) && line.TryDequeue(out var a))
            foreach (string b in Next[a]) if (Steps[b].Kind != "Start" && seen.Add(b)) { from[b] = a; line.Enqueue(b); }
        for (string at = goal; from.TryGetValue(at, out var prior); at = prior) road.Add(at);
        road.Reverse();
        return road;
    }
    public static bool Connected(string gate, HashSet<string> learned)
    {
        HashSet<string> seen = [gate];
        Queue<string> line = new(seen);
        while (line.TryDequeue(out var a)) foreach (string b in Next[a]) if (learned.Contains(b) && seen.Add(b)) line.Enqueue(b);
        return seen.Count == learned.Count + 1;
    }
    // Everything that meets one entry today, weapons first. A new weapon or support joins by its tags and facts.
    public static IEnumerable<string> Sources(string entry) => entry[0] switch
    {
        '#' => Data.B.Skills.Where(a => Data.Forms[a.Id].Tags.Contains(entry[1..])).Select(a => a.Name),
        '=' => [Data.Links[entry[1..]].Name],
        '@' => [Steps[entry[1..]].Name],
        _ => Data.B.Skills.Where(a => Data.Forms[a.Id].Facts.Contains(entry)).Select(a => a.Name)
            .Concat(Data.B.Supports.Where(l => l.Gives.Contains(entry)).Select(l => l.Name))
    };
    // The needs of a step in words, with a few examples from the weapon data.
    public static string Wants(Step n)
    {
        int most = n.Needs!.Length > 1 ? 2 : 4;
        var parts = n.Needs.Select(need =>
        {
            string[] names = [.. need.SelectMany(e => Sources(e)).Distinct()];
            string some = names.Length == 1 ? names[0] : string.Join(", ", names[..Math.Min(most, names.Length)][..^1]) + " or " + names[Math.Min(most, names.Length) - 1];
            return Web.Kinds.TryGetValue(need[0], out var kind) ? kind + ", such as " + some : some;
        });
        return string.Join(", and ", parts);
    }
    // The price of one more step when so many are paid for, in tens.
    public static int Price(int paid) => Data.Round((Web.Price + Web.PriceGrowth * Math.Pow(paid, Web.PricePower)) / 10) * 10;
    // The amber for having so many steps when some are paid for already. A step given back stays paid for.
    public static int Cost(int paid, int wanted) => Enumerable.Range(paid, Math.Max(0, wanted - paid)).Sum(k => Price(k));
    public static int Keystones(IEnumerable<string> learned) => learned.Count(k => Steps[k].Kind == "Keystone");
    public static bool Valid(string gate, HashSet<string> learned, int points) => learned.Count <= points &&
        learned.All(k => Steps.TryGetValue(k, out var n) && n.Kind != "Start") && Keystones(learned) <= Web.Keystones && Connected(gate, learned);
}
