using Skuodas;
using System.Numerics;
using static Skuodas.Data;

// The joining of two weapons, and the twelve weapons that come of it (decisions 103 and 130).
static class EvolutionChecks
{
    static void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
    const int Whole = 1_000_000;
    static Slot Full(string id) { var s = new Slot(id); while (!s.Full) s.Rise(); return s; }
    // A fight against soldiers who cannot die, so that every blow counts in full. Returns the damage of a second.
    static double Strength(int hero, string[] weapons, int crowd, int seconds = 40, Action<Run>? look = null, string[]? links = null, int seed = 5001)
    {
        var r = new Run(hero, seed) { WaveIndex = 99 }; r.Slots.Clear(); foreach (string id in weapons) r.Slots.Add(Joins.ContainsKey(id) ? new(id) : Full(id));
        if (links != null) r.Slots[0].Links.AddRange(links);
        string[] kinds = crowd == 1 ? ["teutonic.master"] : ["teutonic.levy", "livonian.levy", "teutonic.spear", "livonian.shield", "teutonic.bow", "livonian.levy"];
        for (int i = 0; i < crowd; i++) { var e = r.Spawn(Ranks[kinds[i % kinds.Length]], r.Nav.Reachable(r.P + Dir(i * 2.4f) * (4 + i % 5))); e.Hp = 50_000_000; }
        var start = r.P; long all = r.Mobs.Sum(e => (long)e.Hp);
        while (r.Tick < seconds * 60)
        {
            if (r.Mode == State.Draft) { r.Choose(0); continue; }
            r.Safe = r.Tick + 99; r.Hp = r.MaxHp; r.Xp = 0;
            var to = start + new Vector2(6 * MathF.Cos(r.Tick * .0105f), 4 * MathF.Sin(r.Tick * .0105f));
            r.Advance(Unit(to - r.P), r.Tick % 240 == 0); r.Mobs.RemoveAll(e => e.Hp < 500_000); look?.Invoke(r); // Strangers who arrive on their own.
            Check(Terrain.Free(r.P) && r.Mobs.All(e => float.IsFinite(e.P.X)), "somebody left the ground");
        }
        return (all - r.Mobs.Sum(e => (long)e.Hp)) / (double)seconds;
    }
    public static void Verify()
    {
        Check(Evolutions.Length == 12 && B.Skills.All(s => Evolutions.Any(e => e.From.Contains(s.Id))), "every weapon has a future");
        Check(Evolutions.All(e => e.From.Length == 2 && !B.Skills.Any(s => s.Id == e.Id)), "the new weapons are new");
        Joining(); Behaviour();
        Console.WriteLine("Damage a second, all without supports. Crowd: 30 ordinary soldiers. One: a single master.");
        Console.WriteLine($"  {"",-22}{"crowd",9}{"two old",9}{"times",7}{"one",9}{"two old",9}{"times",7}");
        var weak = new List<string>();
        foreach (var row in Evolutions.AsParallel().AsOrdered().Select(e => (e, a: Strength(1, [e.Id], 30), b: Strength(1, e.From, 30), c: Strength(1, [e.Id], 1), d: Strength(1, e.From, 1))))
        {
            Console.WriteLine($"  {row.e.Art.Name,-22}{row.a,9:0}{row.b,9:0}{row.a / row.b,7:0.00}{row.c,9:0}{row.d,9:0}{row.c / Math.Max(1, row.d),7:0.00}");
            if (row.a < row.b * 1.3) weak.Add(row.e.Art.Name);
        }
        Check(weak.Count == 0, "not clearly stronger than the two old ones: " + string.Join(", ", weak));
        Console.WriteLine("PASS  each new weapon strikes a crowd at least a third harder than its two old ones together");
        // Every hero with every new weapon, and the same seed twice.
        Parallel.ForEach(Evolutions, e =>
        {
            for (int h = 0; h < B.Heroes.Length; h++) Check(Strength(h, [e.Id], 12, 14) > 0, $"{e.Id} does nothing for {B.Heroes[h].Id}");
            Check(Strength(2, [e.Id], 20, 14, seed: 9) == Strength(2, [e.Id], 20, 14, seed: 9), e.Id + " is not the same twice");
            // Every support that fits is tried on it once.
            var probe = new Run(0) { Level = 9 }; probe.Slots.Clear(); probe.Slots.Add(new(e.Id));
            foreach (var l in B.Supports) if (probe.Fits(0, l.Id)) Check(Strength(0, [e.Id], 12, 14, links: [l.Id]) > 0, $"{e.Id} with {l.Id}");
        });
        Console.WriteLine("PASS  ten heroes with each new weapon, every support that fits, and the same seed gives the same fight");
    }
    static void Joining()
    {
        void Lie(Run r) { r.Drops.Add(new("weapon", r.P, 1, r.Tick)); for (int i = 0; i < 60 && r.Mode == State.Fight; i++) { r.Safe = 9999; r.Xp = 0; r.Advance(default); } Check(r.Arming, "a choice of weapons"); }
        foreach (var e in Evolutions)
        {
            var r = new Run(1, 5001, longFight: true) { WaveIndex = 99 }; r.Slots.Clear(); r.Slots.Add(Full(e.From[0])); r.Slots.Add(new(e.From[1])); while (r.Slots[1].Level < B.Weapons.Top - 1) r.Slots[1].Rise();
            Lie(r); Check(!r.Offering, e.Id + " is offered too early"); int up = r.Options.FindIndex(o => o.Kind == "level"); Check(up >= 0 && r.Options[up].Id == e.From[1], "the last level is on offer"); r.Choose(up);
            for (int i = 0; i < 60; i++) { r.Safe = 9999; r.Xp = 0; r.Advance(default); } Check(r.Mode == State.Fight && r.Ripe.Length == 1, "nothing opens before the next find");
            Lie(r); Check(r.Offering && r.Options[0].Id == e.Id && r.Options.Count == T.WeaponChoices && r.Options.Skip(1).All(o => o.Kind == "weapon"), e.Id + " lies among the cards of the next find");
            r.Choose(1); Check(r.Mode == State.Fight && r.Slots.Count == 3 && r.Made == "", "another card leaves both"); Lie(r); Check(r.Offering, "the find after it offers it again");
            r.Choose(0); Check(r.Made == e.Id && r.Slots.Count == 2 && r.Slots[0].Id == e.Id && r.Ripe.Length == 0 && r.Legal(), "two became one");
            Lie(r); Check(!r.Offering, "one in a run");
        }
        // Supports: what suits it stays, the rest moves or is exchanged at the same level, and nobody is lost.
        int stayed = 0, moved = 0, traded = 0, waited = 0;
        foreach (var e in Evolutions)
        {
            var r = new Run(1, 7001, longFight: true) { WaveIndex = 99 }; r.Slots.Clear(); r.Slots.Add(Full(e.From[0])); r.Slots.Add(Full(e.From[1])); r.Slots.Add(new(B.Skills.First(s => !e.From.Contains(s.Id)).Id));
            foreach (int slot in new[] { 0, 1 }) foreach (var l in B.Supports) if (r.Slots[slot].Links.Count < 3 && r.Fits(slot, l.Id)) { r.Slots[slot].Links.Add(l.Id); if (l.Top > 1) r.Slots[slot].Raised[l.Id] = 2; }
            Check(r.Legal(), "a full hand"); var had = r.Slots.SelectMany(s => s.Links.Select(k => (k, Level: s.Rank(k)))).ToArray();
            Lie(r); Check(r.Offering && r.Options[0].Excludes != "", "the card tells where the supports go"); r.Choose(0);
            for (int i = 0; i < 40 && r.Mode != State.Lost; i++) { r.Safe = 9999; if (r.Mode == State.Draft) { Check(r.Options[0].Kind == "exchange", "an exchange"); traded++; r.Choose(0); } else r.Advance(default); Check(r.Legal(), e.Id + ": the supports fit"); }
            Check(r.Slots.Sum(s => s.Links.Count) + r.Waiting.Count == had.Length, $"{e.Id}: {had.Length} supports became {r.Slots.Sum(s => s.Links.Count)} and {r.Waiting.Count} wait");
            stayed += r.Slots.First(s => s.Id == e.Id).Links.Count(k => had.Any(h => h.k == k)); moved += r.Slots.Where(s => s.Id != e.Id).Sum(s => s.Links.Count); waited += r.Waiting.Count;
        }
        // The fourth weapon can be given for a missing partner, once.
        var full = new Run(0, 5001, longFight: true) { WaveIndex = 99 }; full.Slots.Clear(); foreach (string id in new[] { "hammer", "song", "swarm", "bow" }) full.Slots.Add(new(id));
        bool lacks = Evolutions.All(e => !e.From.All(id => full.Slots.Any(s => s.Id == id))); Check(lacks, "these four have no pair");
        full.Drops.Add(new("weapon", full.P, 1, 0)); for (int i = 0; i < 60 && full.Mode != State.Draft; i++) { full.Safe = 9999; full.Advance(default); }
        int card = full.Options.FindIndex(o => o.Kind == "part"); Check(card >= 0, "a partner is offered for the fourth weapon"); string partner = full.Options[card].Id; full.Choose(card);
        Check(full.Traded && full.Slots.Count == 4 && full.Slots.All(s => s.Id != "bow") && full.Slots.Any(s => s.Id == partner), "the fourth weapon is traded");
        Console.WriteLine($"PASS  12 joinings, {stayed} supports stayed, {moved} on other weapons, {traded} exchanged, {waited} waiting, and the trade of a fourth weapon");
    }
    static void Behaviour()
    {
        Run Stage(string id, params (string Rank, float X, float Y)[] foes)
        {
            var r = new Run(1, 5001) { WaveIndex = 99 }; r.Slots.Clear(); r.Slots.Add(new(id));
            foreach (var (rank, x, y) in foes) { var e = r.Spawn(Ranks[rank], r.Nav.Reachable(r.P + new Vector2(x, y))); e.Hp = Whole; }
            return r;
        }
        void Go(Run r, int ticks, Vector2 way = default, Action? each = null) { for (int i = 0; i < ticks; i++) { r.Safe = r.Tick + 99; r.Xp = 0; if (r.Mode == State.Draft) r.Choose(0); else r.Advance(way); r.Mobs.RemoveAll(e => e.Hp < 500_000); each?.Invoke(); } }
        var levies = Enumerable.Range(0, 6).Select(i => ("teutonic.levy", 5 + i % 3 * .8f, i / 3 * .9f)).ToArray();
        // Mead: ordinary soldiers fight each other, the commander stays sober.
        var mead = Stage("mead", [.. levies, ("teutonic.master", 5, 1)]); bool drunk = false, sober = true, brawl = false;
        Go(mead, 240, default, () => { drunk |= mead.Mobs.Any(e => e.Drunk > mead.Tick); sober &= mead.Mobs.All(e => !e.Elite || e.Drunk <= mead.Tick); brawl |= mead.Mobs.Any(e => e.Drunk > mead.Tick && e.Released == mead.Tick); });
        Check(drunk && sober && brawl, $"mead: drunk {drunk}, commander sober {sober}, brawl {brawl}");
        // Morė: lured for three seconds, burning for three, and again after ten.
        var more = Stage("more", levies); int lured = 0, stands = 0, burns = -1; Go(more, 200, default, () => { if (more.Mobs.Any(e => e.Baited > more.Tick)) lured++; if (more.Works.Any(w => w.Kind == "more")) { if (stands == 0) stands = more.Tick; } if (burns < 0 && more.Mobs.FirstOrDefault(e => e.Hp < Whole) is { } hurt) { burns = more.Tick; } });
        Check(lured > 100, "nobody is lured"); Check(burns - stands is > 170 and < 200, $"she burns after {burns - stands} ticks"); Check(more.Mobs.Any(e => e.Burn > more.Tick && e.Element == "fire" && e.Lit > more.Tick), "nobody burns visibly");
        int cast = more.Slots[0].Cast; Go(more, 620); Check(more.Slots[0].Cast - cast is > 540 and < 640, $"the next one after {more.Slots[0].Cast - cast} ticks");
        // The cuckoo: notches, then one blow for all. She never calls faster than a real one, also with every bonus to attack speed.
        var bird = Stage("cuckoo", [.. levies.Select(l => (l.Item1, 2 - l.Item2, l.Item3))]); int notches = 0; Go(bird, 460, default, () => notches = Math.Max(notches, bird.Mobs.Max(e => e.Notches)));
        var quick = Stage("cuckoo", levies); int heard = 0, last = -999, least = 999; Go(quick, 900, default, () => { quick.Slots[0].Due -= 3; foreach (var w in quick.Works.Where(w => w.Kind == "cuckoo" && w.Since == quick.Tick && w.Number > 0)) { heard++; least = Math.Min(least, w.Since - last); last = w.Since; } }); Check(heard > 5 && least >= 88, $"{heard} calls, {least} ticks apart"); Check(notches >= 2 && bird.Mobs.Any(e => e.Hp < Whole && e.Curse > bird.Tick), $"cuckoo {notches} notches");
        // The wolf: bites on his own and calls the pack.
        var wolf = Stage("wolf", levies); bool pack = false; Go(wolf, 700, default, () => pack |= wolf.Works.Any(w => w.Kind == "grey")); Check(pack && wolf.Mobs.Any(e => e.Hp < Whole), "wolf");
        // Neither he nor the pack is ever inside something solid, and he still bites there.
        int bites = 0; for (int s = 0; s < 12; s++)
        {
            var wood = Stage("wolf", levies); wood.P = wood.Nav.Reachable(Pos(s % 7) + Dir(s) * 5); foreach (var e in wood.Mobs) e.P = wood.Nav.Reachable(wood.P + Dir(s * 1.3f + e.Id) * 5);
            Go(wood, 640, default, () => { foreach (var w in wood.Works.Where(w => w.Kind is "wolf" or "grey")) Check(Terrain.Free(w.P, .3f), $"{w.Kind} inside something solid at {w.P}"); }); if (wood.Slots[0].Count > 0) bites++;
        }
        Check(bites == 12, $"the wolf bites at {bites} of 12 places");
        // The palisade: moves whom it catches, and stakes stay at trees.
        var row = Stage("palisade", levies); float far = 0; Go(row, 200, default, () => far = Math.Max(far, row.Mobs.Max(e => Dist(e.P, row.P)))); Check(far > 8, $"pushed to {far:0.0}");
        bool impaled = false; for (int s = 0; s < 12 && !impaled; s++) { var wall = Stage("palisade", levies); wall.P = wall.Nav.Reachable(Pos(s % 7) + Dir(s) * 5); foreach (var e in wall.Mobs) e.P = wall.Nav.Reachable(wall.P + Dir(s * 1.3f) * 3); Go(wall, 420, default, () => impaled |= wall.Works.Any(w => w.Kind == "stake")); } Check(impaled, "nobody was impaled");
        // The boat leaves dark water that slows.
        var boat = Stage("ferry", levies); bool mired = false; Go(boat, 220, default, () => mired |= boat.Mobs.Any(e => e.Mired > boat.Tick && e.Wet > boat.Tick)); Check(mired && boat.Mobs.Any(e => e.Element == "wet"), "dark water");
        // The wheel lies down, burns, and gets up again after a dash.
        var wheel = Stage("wheel", levies); float rolled = 0; int wheels = 0; Go(wheel, 150, default, () => { rolled = Math.Max(rolled, wheel.Works.Where(w => w.Kind == "wheel").Select(w => w.Way).DefaultIfEmpty().Max()); wheels = Math.Max(wheels, wheel.Works.Count(w => w.Kind == "wheel")); }); Check(rolled > 10 && wheels == 1, $"the wheel rolled {rolled:0.0} tiles, {wheels} at once");
        var wait = Stage("wheel", levies); int second = 0; Go(wait, 600, default, () => { if (second == 0 && wait.Slots[0].Count == 2) second = wait.Tick; wheels = Math.Max(wheels, wait.Works.Count(w => w.Kind == "wheel")); }); Check(wheels == 1 && second is > 220 and < 360, $"the next wheel after {second} ticks, {wheels} at once");
        // Neither Aftershock nor the step of the tree sends a second wheel.
        var after = Stage("wheel", levies); after.Slots[0].Links.Add("after"); int pairs = 0; Go(after, 600, default, () => pairs = Math.Max(pairs, after.Works.Count(w => w.Kind == "wheel"))); Check(pairs == 1, $"{pairs} wheels at once with Aftershock");
        var lying = wheel.Works.FirstOrDefault(w => w.Kind == "wheel" && w.Phase == 1); Check(lying != null, "the wheel lies down");
        Go(wheel, 25); wheel.P = lying!.P + new Vector2(-1.2f, 0); wheel.Dash = 0; wheel.Advance(Vector2.UnitX, true); Go(wheel, 6, Vector2.UnitX); Check(lying.Phase == 2, "a dash sets it going again"); Go(wheel, 40); Check(lying.Phase is 0 or 1 && lying.Fire == null == (lying.Phase == 0), "it rolls on");
        // The procession grows with the steps, up to eight.
        var walk = Stage("procession", levies); int most = 0; var home = walk.P; for (int i = 0; i < 40; i++) { Go(walk, 60, Unit(home + Dir(i * .7f) * 5 - walk.P)); most = Math.Max(most, walk.Works.Count(w => w.Kind == "drummer")); } Check(most is > 5 and <= 8, $"{most} drummers");
        // Aitvaras brings things home. The sash and the net let go. Roots grow only behind a walking hero.
        var fly = Stage("aitvaras", levies); fly.Drops.Add(new("acorn", fly.P + new Vector2(6, 0), 1, 0)); bool ground = false; Go(fly, 200, default, () => ground |= fly.Areas.Any(a => a.C?.Id == "aitvaras")); Check(!ground, "aitvaras sets nobody's ground on fire"); Check(fly.Drops.All(d => d.Kind != "acorn" || d.Flying || Dist(d.P, fly.P) < 4) && fly.Mobs.Any(e => e.Burn > fly.Tick), "aitvaras");
        var sash = Stage("sash", [.. levies, ("teutonic.master", 7, 0)]); bool snapped = false; Go(sash, 260, default, () => snapped |= sash.Works.Any(w => w.Kind == "sash" && w.Phase == 1)); Check(snapped && sash.Mobs.Count(e => e.Hp < Whole) >= 2, "the sash");
        var net = Stage("net", levies); float dragged = 0; bool torn = false; Go(net, 330, -Vector2.UnitX, () => { foreach (var w in net.Works.Where(w => w.Kind == "net")) { dragged = Math.Max(dragged, w.Way); torn |= w.Phase == 2; } }); Check(dragged > 2 && torn, $"the net dragged {dragged:0.0} tiles, torn {torn}"); Go(net, 200); 
        var plough = Stage("plough", levies); Go(plough, 60); Check(plough.Works.All(w => w.Kind != "root"), "no roots while he stands"); for (int i = 0; i < 12; i++) Go(plough, 40, Dir(i * .6f)); Check(plough.Works.Count(w => w.Kind == "root") > 3 && plough.Mobs.Any(e => e.Poison.Count > 0 && e.Mired > 0), "roots");
        Console.WriteLine("PASS  drink, straw woman, notches, pack, stakes, dark water, wheel, drummers, serpent, sash, net and roots do what they should");
    }
}
