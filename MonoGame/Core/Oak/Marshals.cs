using static Skuodas.Data;
namespace Skuodas;

// Two steps of the tree that meet the marshal (decision 160). A call asks for a kind of weapon before the hero looks at what he left. One for Each lets one weapon level count for two.
public sealed partial class Run
{
    // Used up for this run.
    public bool Called { get; private set; }
    public bool Doubled { get; private set; }
    // The call that the present choice answers.
    Step? calling;
    // How many levels the hero has gained while he carried such a pair, by step.
    readonly Dictionary<string, int> rivets = [];

    // The page before the cards: which call, if any.
    public bool Hailing => Mode == State.Draft && Options.Count > 0 && Options[^1].Kind == "silent";
    // Only the weapon itself counts, not its supports.
    static bool Answers(string weapon, string[] kinds) => kinds.Any(k => k[0] == '#' ? Tag(weapon, k[1..]) : Fact(weapon, k));
    // The calls that could bring a weapon now. With two joinings among the cards there is no room for one.
    Step[] Calls() => Called || Slots.Count >= 4 || Ripe.Length > 1 ? [] :
        [.. Grove.Web.Nodes.Where(n => n.Call != null && Nodes.Contains(n.Id) && B.Skills.Any(a => Held(a.Id) == null && Answers(a.Id, n.Call)))];
    // True when he may call first.
    bool Hail()
    {
        var calls = Calls(); if (calls.Length == 0) return false;
        Mode = State.Draft; Options.Clear();
        foreach (var n in calls) Options.Add(new("call", n.Id, 0, n.Name, $"Call for {n.Asks}.", ""));
        Options.Add(new("silent", "", 0, "Look without calling", "Keep the call for a later marshal.", ""));
        return true;
    }
    // The first weapon of the shuffled pool that answers comes to the front.
    Art[] Answered(Art[] pool) => calling is { } n && pool.FirstOrDefault(a => Answers(a.Id, n.Call!)) is { } one ? [one, .. pool.Where(a => a != one)] : pool;
    void Answer()
    {
        if (calling is { } n && Options.Any(o => o.Kind == "weapon" && Answers(o.Id, n.Call!))) Called = true;
    }

    static bool Paired(Step n, Slot a, Slot b) => a != b && (Answers(a.Id, n.Pair![0]) && Answers(b.Id, n.Pair[1]) || Answers(a.Id, n.Pair[1]) && Answers(b.Id, n.Pair[0]));
    IEnumerable<Step> Pairs => Nodes.Where(Grove.Steps.ContainsKey).Select(k => Grove.Steps[k]).Where(n => n.Pair != null);
    static int Rivets(Step n) => (int)n.Boons![0].Amount;
    // The hero has gained a level.
    void Rivet()
    {
        if (Doubled) return;
        bool ready = false;
        foreach (var n in Pairs) if (rivets.GetValueOrDefault(n.Id) < Rivets(n) && Slots.Any(a => Slots.Any(b => Paired(n, a, b)))) { rivets[n.Id] = rivets.GetValueOrDefault(n.Id) + 1; ready |= rivets[n.Id] == Rivets(n); }
        if (ready) Notify("One for Each   /   The next level for one of the two weapons counts for both", 240);
    }
    // The weapon that gains a level together with this one: of those that fit, the one closest to its last level. Null if there is none.
    Slot? Twin(Slot s) => Doubled ? null : Slots.Where(t => !t.Full && Pairs.Any(n => rivets.GetValueOrDefault(n.Id) >= Rivets(n) && Paired(n, s, t))).MaxBy(t => t.Level);
    void Double(Option b)
    {
        if (b.Old == "" || Held(b.Old) is not { Full: false } twin) return;
        twin.Rise(); Doubled = true; History.Add($"{twin.Skill.Name}  level {twin.Level}"); Notify($"One for Each   /   {b.Name} and {twin.Skill.Name}", 180);
    }
}
