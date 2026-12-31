using System.Globalization;
namespace Skuodas;

// The large enemy whose fall opens a keystone for good.
public record Deed(string Enemy, string Text);
// One step of the web. Links name its neighbours, each road is written once. Cost is the price of a keystone, in words.
// Needs says what it takes to do anything. Every group must be met, by any one of its entries: a kind of weapon by tag (#melee),
// a fact that weapons and supports bring (curse), one support (=aidas), another step (@river.dash) or a slow or fast weapon by its seconds (>2.5, <1.5).
// Stats are numbers for the hero. Boons are numbers that count under a condition, see Steps.cs. Rule names the part of the code that does the rest. Soon: approved, but it does nothing yet.
// Call: the kinds of weapon it can call for, and Asks the same in words. Pair: the two kinds of One for Each. Both are in Marshals.cs.
// Of two rivals only one can be learned.
public record Step(string Id, string Name, string Effect, string Kind, string Branch, string[] Links, int X, int Y, string Wheel = "", string Cost = "",
    string[][]? Needs = null, Dictionary<string, double>? Stats = null, Boon[]? Boons = null, string? Rule = null, string? Rival = null, Deed? Deed = null, bool Soon = false,
    string[]? Call = null, string? Asks = null, string[][]? Pair = null);
// A region: where its name stands on the map, by its middle (0), left (-1) or right end (1), its short description in lines, and its colour.
public record Place(string Name, int X, int Y, int Side, string[] About, int[] Tint);
// What a step of the older tree cost in amber. Only for giving it back.
public record Prior(int Price, double Growth, double Power);
// Points is the most that can be learned. A keystone more than Keystones needs ThirdFrom earned points and a survived run. Road is what one road step gives, in percent.
public record Web(int Points, int Keystones, int ThirdFrom, int Price, double PricePower, int PriceStep, int Road, Prior Old, Place[] Regions, Dictionary<string, string> Kinds, Step[] Nodes);
// What the player has achieved in all runs together.
public record Merits(int Points, IReadOnlySet<string> Deeds, bool Survived);

// The lasting tree, shared by all heroes and independent of them (decision 45). A new hero changes nothing here.
// Every acorn of every run counts towards its points (decision 105). tree.json is written by Tools/tree.py from the approved list.
// The player begins at one of the gates on the rim, and learned steps must form one piece with it.
public static class Grove
{
    public static readonly Web Web = Data.Read<Web>("tree");
    public static readonly Dictionary<string, Step> Steps = Web.Nodes.ToDictionary(n => n.Id);
    // Neighbours in both directions. Steps that always help come first, so equal roads prefer them.
    public static readonly Dictionary<string, string[]> Next = Web.Nodes.ToDictionary(n => n.Id,
        n => n.Links.Concat(Web.Nodes.Where(o => o.Links.Contains(n.Id)).Select(o => o.Id)).Distinct().OrderBy(k => Steps[k].Needs != null).ToArray());
    public static readonly string[] Gates = [.. Web.Nodes.Where(n => n.Kind == "Gate").Select(n => n.Id)];
    // The keystone that each large enemy keeps locked.
    public static readonly Dictionary<string, Step> Locks = Web.Nodes.Where(n => n.Deed != null).ToDictionary(n => n.Deed!.Enemy);
    // What a road step can give. The first is the choice of a new player.
    public static readonly string[] Choices = ["power", "speed", "area"];

    // The shortest road from the learned steps to a goal, in order. Empty when it is learned already or is a gate.
    public static List<string> Road(string gate, HashSet<string> learned, string goal)
    {
        List<string> road = [];
        if (learned.Contains(goal) || Steps[goal].Kind == "Gate") return road;
        Dictionary<string, string> from = [];
        HashSet<string> seen = [gate, .. learned];
        Queue<string> line = new(seen);
        while (!from.ContainsKey(goal) && line.TryDequeue(out var a))
            foreach (string b in Next[a]) if (Steps[b].Kind != "Gate" && seen.Add(b)) { from[b] = a; line.Enqueue(b); }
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
        '>' => Data.B.Skills.Where(a => a.Period >= Seconds(entry)).Select(a => a.Name),
        '<' => Data.B.Skills.Where(a => a.Period <= Seconds(entry)).Select(a => a.Name),
        _ => Data.B.Skills.Where(a => Data.Forms[a.Id].Facts.Contains(entry)).Select(a => a.Name)
            .Concat(Data.B.Supports.Where(l => l.Gives.Contains(entry)).Select(l => l.Name))
    };
    static double Seconds(string entry) => double.Parse(entry[1..], CultureInfo.InvariantCulture);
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
    // The rule behind a learned step. The prepared builds and the checks name rules directly.
    public static string Rule(string id) => Steps.TryGetValue(id, out var n) ? n.Rule ?? id : id;

    // The lasting experience for one more point, the first is number 1.
    public static int Price(int number) => Data.Round(Web.Price * Math.Pow(number, Web.PricePower) / Web.PriceStep) * Web.PriceStep;
    // The lasting experience for so many points together.
    public static int Total(int points) => Enumerable.Range(1, Math.Max(0, points)).Sum(k => Price(k));
    // How many points this much lasting experience has brought.
    public static int Earned(int xp)
    {
        int points = 0;
        while (points < Web.Points && xp >= Price(points + 1)) xp -= Price(++points);
        return points;
    }
    // The amber that so many steps of the older tree have cost.
    public static int Refund(int paid) => Enumerable.Range(0, Math.Max(0, paid)).Sum(k => Data.Round((Web.Old.Price + Web.Old.Growth * Math.Pow(k, Web.Old.Power)) / 10) * 10);

    public static int Keystones(IEnumerable<string> learned) => learned.Count(k => Steps[k].Kind == "Keystone");
    public static int Limit(Merits m) => Web.Keystones + (m.Points >= Web.ThirdFrom && m.Survived ? 1 : 0);
    public static bool Open(Step n, Merits m) => n.Deed == null || m.Deeds.Contains(n.Deed.Enemy);
    // Why a step cannot be learned now, in words for the player. Empty when it can.
    public static string Against(string gate, HashSet<string> learned, string goal, Merits m)
    {
        var n = Steps[goal]; int road = Road(gate, learned, goal).Count, all = learned.Count + road;
        if (!Open(n, m)) return "Still locked";
        if (n.Rival != null && learned.Contains(n.Rival)) return "Closed by " + Steps[n.Rival].Name;
        if (n.Kind == "Keystone" && Keystones(learned) >= Limit(m))
            return Limit(m) > Web.Keystones ? $"{Limit(m)} keystones are the limit" : $"A third needs {Web.ThirdFrom} points and a survived run";
        if (all > Web.Points) return $"{road} steps away. {Web.Points} are the limit";
        if (all > m.Points) return road == 1 ? "No free point" : $"{road} steps away. {all - m.Points} more points needed";
        return "";
    }
    public static bool Valid(string gate, HashSet<string> learned, Merits m) => learned.Count <= m.Points &&
        learned.All(k => Steps.TryGetValue(k, out var n) && n.Kind != "Gate" && Open(n, m) && !(n.Rival != null && learned.Contains(n.Rival))) &&
        Keystones(learned) <= Limit(m) && Connected(gate, learned);
}
