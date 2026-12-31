using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

// Two weapons at their last level become a new one, and both are gone (decisions 103 and 130). From: the two. Does: what the player does with it.
// Art holds the numbers that every weapon has, Numbers those that only this one needs. All of them stand in evolutions.json.
// Tags say which supports suit it. Facts for the code: crowd aims at the thickest crowd, strongest at the most health, hearth leaves a standing fire, carries moves enemies itself.
public record Evolution(string[] From, string Does, string[] Tags, string[] Facts, Art Art, Dictionary<string, double> Numbers)
{
    public string Id => Art.Id;
    public string Partner(string weapon) => From[0] == weapon ? From[1] : From[0];
}

// The joining itself: the card, what happens to the supports, and the one trade of the fourth weapon. What the new weapons do is in Works.cs.
public sealed partial class Run
{
    // The weapon joined in this run. A run makes one.
    public string Made { get; private set; } = "";
    // Whether the fourth weapon has been given away for a missing partner.
    public bool Traded { get; private set; }
    // A try-out: two weapons are at their last level from the beginning, and nothing comes home.
    public readonly bool Practice;
    // Supports for which there is no place now. They wait for the next weapon.
    public readonly List<(string Id, int Level)> Waiting = [];
    readonly Queue<(string Id, int Level)> homeless = new();
    readonly HashSet<string> asked = [];
    bool ripened;
    Random mender = null!;

    public bool Joining => Mode == State.Draft && Options.Count > 0 && Options[0].Kind is "join" or "exchange";
    // Whether this weapon is the other one, or was made from it. What a hero can do with his own weapon stays with him.
    static bool Born(string weapon, string from) => weapon == from || Joins.TryGetValue(weapon, out var e) && e.From.Contains(from);
    public static IEnumerable<Evolution> Futures(string weapon) => Evolutions.Where(e => e.From.Contains(weapon));
    Slot? Held(string weapon) => Slots.Find(s => s.Id == weapon);
    // What can be joined now.
    public Evolution[] Ripe => Made != "" ? [] : [.. Evolutions.Where(e => e.From.All(id => Held(id) is { Full: true }))];
    // What a new weapon could become together with one the hero carries.
    public IEnumerable<Evolution> Matches(string weapon) => Made != "" ? [] : Futures(weapon).Where(e => Held(e.Partner(weapon)) != null);

    void Rehearse(string join)
    {
        mender = new Random(Seed ^ 77213);
        if (join == "") return;
        Slots.Clear();
        foreach (string id in Joins[join].From) { var s = new Slot(id); while (!s.Full) s.Rise(); Slots.Add(s); }
        ripened = true;
    }
    // Where every support goes when some weapons leave and a new one comes. First everyone on the weapon that carries him, and those of the old weapons on the new one.
    // Who does not suit it moves to another weapon. Slot is -1 when there is no place for him.
    (List<Slot> Hand, List<(string Id, int Level, int Slot)> Places) Reckon(string[] gone, string born)
    {
        var before = Slots.ToArray(); int at = Array.FindIndex(before, s => gone.Contains(s.Id));
        var hand = before.Where(s => !gone.Contains(s.Id)).ToList(); hand.Insert(at, new Slot(born));
        var all = hand.SelectMany((s, i) => s.Links.Select(k => (Id: k, Level: s.Rank(k), Home: i)))
            .Concat(before.Where(s => gone.Contains(s.Id)).SelectMany(s => s.Links.Select(k => (Id: k, Level: s.Rank(k), Home: at)))).ToArray();
        var to = Enumerable.Repeat(-1, all.Length).ToArray();
        // Tried out with bare copies, so that nothing changes yet.
        Slots.Clear(); Slots.AddRange(hand.Select(s => new Slot(s.Id)));
        bool Put(int i, int slot)
        {
            if (to[i] >= 0 || !Fits(slot, all[i].Id)) return false;
            Slots[slot].Links.Add(all[i].Id); to[i] = slot; return true;
        }
        for (bool more = true; more;)
        {
            more = false;
            for (int i = 0; i < all.Length; i++) more |= Put(i, all[i].Home);
            for (int i = 0; i < all.Length && !more; i++) for (int j = 0; j < Slots.Count && !more; j++) more = Put(i, j);
        }
        Slots.Clear(); Slots.AddRange(before);
        return (hand, [.. all.Select((x, i) => (x.Id, x.Level, to[i]))]);
    }
    void Settle(string[] gone, string born)
    {
        var (hand, places) = Reckon(gone, born);
        Slots.Clear(); Slots.AddRange(hand);
        foreach (var s in hand) { s.Links.Clear(); s.Raised.Clear(); }
        foreach (var p in places) if (p.Slot < 0) homeless.Enqueue((p.Id, p.Level)); else Fasten(p.Slot, p.Id, p.Level);
        var own = Held(born)!; own.Due = Tick + 20; own.Paced = afoot;
        // What the old weapons had sent out goes with them.
        bool Old(Cast? c) => c != null && gone.Contains(c.Id);
        Bees.RemoveAll(b => Old(b.C)); Areas.RemoveAll(a => Old(a.C)); Shots.RemoveAll(q => Old(q.C)); Waves.RemoveAll(w => Old(w.C));
    }
    void Fasten(int slot, string id, int level)
    {
        var s = Slots[slot]; s.Links.Add(id); level = Math.Min(level, Links[id].Top);
        if (level > 1) s.Raised[id] = level;
    }
    // The card of each possible joining, and the way to leave it for later.
    void Propose()
    {
        Mode = State.Draft; Options.Clear();
        foreach (var e in Ripe.Take(2)) { asked.Add(e.Id); Options.Add(new("join", e.Id, 0, e.Art.Name, e.Art.Effect, e.Does, Moves(e))); }
        Options.Add(new("later", "", 0, "Not now", "Both weapons stay as they are. You find this again in the pause.", "One such joining in a run."));
    }
    // What happens to the supports, in words.
    public string Moves(Evolution e)
    {
        var (hand, places) = Reckon(e.From, e.Id); int own = hand.FindIndex(s => s.Id == e.Id);
        var mine = e.From.SelectMany(id => Held(id)!.Links).ToHashSet();
        string Names(IEnumerable<(string Id, int Level, int Slot)> some) => string.Join(", ", some.Select(p => Links[p.Id].Name));
        List<string> says = [];
        var stay = places.Where(p => p.Slot == own).ToArray(); if (stay.Length > 0) says.Add("Stay: " + Names(stay) + ".");
        foreach (var group in places.Where(p => p.Slot >= 0 && p.Slot != own && mine.Contains(p.Id)).GroupBy(p => p.Slot)) says.Add($"To {hand[group.Key].Skill.Name}: {Names(group)}.");
        var none = places.Where(p => p.Slot < 0).ToArray(); if (none.Length > 0) says.Add("You exchange: " + Names(none) + ".");
        return string.Join(" ", says);
    }
    // From the pause.
    public void Join() { if (Mode == State.Fight && Ripe.Length > 0) Propose(); }
    void Join(Evolution e)
    {
        Settle(e.From, e.Id); Made = e.Id;
        History.Add($"{Arts[e.From[0]].Name} and {Arts[e.From[1]].Name} became {e.Art.Name}"); Notify($"{e.Art.Name}   /   A place for a new weapon is free");
        Show("lightning", P); Cue("level-up");
    }
    // A support without a place: three others at the same level to choose from. If none fits anywhere, he waits for the next weapon. True when a choice has opened.
    bool Exchange()
    {
        while (homeless.TryDequeue(out var lost))
        {
            var open = B.Supports.Where(l => l.Id != lost.Id && !burned.Contains("link:" + l.Id)).SelectMany(l => Enumerable.Range(0, Slots.Count).Where(i => Fits(i, l.Id)).Select(i => (Link: l, Slot: i))).ToArray();
            if (open.Length == 0) { Waiting.Add(lost); continue; }
            mender.Shuffle(open); Mode = State.Draft; Options.Clear();
            foreach (var (l, slot) in open.DistinctBy(o => o.Link).Take(3))
                Options.Add(new("exchange", l.Id, slot, l.Name, l.Effect + (Math.Min(lost.Level, l.Top) > 1 ? $" It takes over level {Math.Min(lost.Level, l.Top)}." : ""), l.Cost, Excludes(slot, l.Id), lost.Id));
            mending = lost.Level; return true;
        }
        return false;
    }
    int mending;
    // The fourth weapon for a partner that is missing: once in a run, and only while no two weapons belong together.
    bool CanPart => Slots.Count >= 4 && Made == "" && !Traded && !Showcase && Evolutions.All(e => e.From.Any(id => Held(id) == null));
    Option? Part()
    {
        if (!CanPart) return null;
        var last = Slots[^1];
        // For the weapon with the most levels, so that as little as possible is still missing.
        var (own, e) = Slots.SkipLast(1).SelectMany(s => Futures(s.Id).Select(e => (Own: s, e))).OrderByDescending(x => x.Own.Level).ThenBy(_ => mender.Next()).First();
        string partner = e.Partner(own.Id);
        return new("part", partner, Slots.Count - 1, Arts[partner].Name, $"It takes the place of {last.Skill.Name} and begins at level 1. With {own.Skill.Name} it can become {e.Art.Name}.", $"All levels of {last.Skill.Name} are lost. Once in a run.", Old: last.Id);
    }
    // True when the card was one of these.
    bool Decide(Option b)
    {
        switch (b.Kind)
        {
            case "join": Join(Joins[b.Id]); break;
            case "exchange": Fasten(b.Slot, b.Id, mending); History.Add($"{Links[b.Old].Name} for {b.Name}"); break;
            case "part":
                Traded = true; Settle([b.Old], b.Id); History.Add($"{Arts[b.Old].Name} for {b.Name}"); Notify($"{Arts[b.Old].Name} for {b.Name}"); break;
            case "later": break;
            default: return false;
        }
        Options.Clear(); Mode = State.Fight; return true;
    }
    // Whoever waits is tried on the new weapon.
    void Rehome(int slot)
    {
        foreach (var w in Waiting.ToArray()) if (Fits(slot, w.Id)) { Fasten(slot, w.Id, w.Level); Waiting.Remove(w); }
    }
}
