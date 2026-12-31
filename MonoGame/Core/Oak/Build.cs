using static Skuodas.Data;
namespace Skuodas;

public sealed class Slot(string id)
{
    // The numbers of the weapon at its present level. Levels last for the run (decision 88).
    public Art Skill { get; private set; } = Arts[id];
    // A joined weapon arrives complete.
    public int Level { get; private set; } = Joins.ContainsKey(id) ? B.Weapons.Top : 1;
    public bool Full => Level >= B.Weapons.Top;
    public void Rise() { Level++; Skill = B.Weapons.At(Arts[Id], Level); }
    public string Id => Skill.Id;
    public bool Joined => Joins.ContainsKey(Id);
    // A number that only this joined weapon has.
    public double Part(string key) => Joins[Id].Numbers[key];
    public List<string> Links = [];
    // Levels of the supports, for those above the first (decision 89).
    public readonly Dictionary<string, int> Raised = [];
    public int Rank(string id) => Raised.GetValueOrDefault(id, 1);
    public bool Grown(string id) => Rank(id) >= Data.Links[id].Top;
    // The number of a support at its present level.
    public double Of(string id) => Data.Links[id].At(Rank(id));
    public int Due, Count, Connected;
    // For the steps of the tree. Lead: the part of a tick gained by attack speed that comes and goes. Hungry: since when it finds nobody. Swell: more area for this attack, in percent.
    // Paced: how far the hero had walked when it last struck.
    public double Lead, Swell;
    public int Hungry;
    public float Paced;
    // Only for the pictures: when it was last used, and in which direction.
    public int Cast = -100;
    public System.Numerics.Vector2 Aim;
    public System.Numerics.Vector2? Previous;
    public bool Has(string id) => Links.Contains(id);
    public float Interval => (float)(Skill.Period * (Has("heavy") ? 1 + Of("heavy") / 100 : 1) * (Has("after") ? 1.1 : 1) * (Has("release") ? 1.1 : 1) * (Has("haste") ? 1 - Of("haste") / 100 : 1));
}
public record Option(string Kind, string Id, int Slot, string Name, string Detail, string Cost, string Excludes = "", string Old = "");

public sealed partial class Run
{
    public readonly Fighter Hero;
    public readonly List<Slot> Slots = [];
    // Nodes are the learned steps of the tree, Rules what they switch on in the code.
    public readonly HashSet<string> Nodes, Rules;
    // What each learned road step gives, one of Grove.Choices. Body: numbers for the hero from outside the tree.
    readonly IReadOnlyDictionary<string, string> roads;
    readonly IReadOnlyDictionary<string, double> body;
    public readonly string God;
    public readonly int Mastery, Seed;
    // The step of the harder nights, 0 for an ordinary run.
    public readonly int Harder;
    public readonly bool Route, Showcase, Long;
    public bool N(string key) => Rules.Contains(key);
    // The tree and the supports ask for a kind of weapon, never for one weapon, so a weapon added later fits in (decision 46).
    // Tags and facts of each weapon are in rules.json. wave sings or drums, minion sends out a swarm, hearth leaves a standing fire.
    static bool Tag(string weapon, string tag) => Forms[weapon].Tags.Contains(tag);
    static bool Fact(string weapon, string fact) => Forms[weapon].Facts.Contains(fact);
    // Wrong Choir sleeps until a weapon with a voice is carried.
    bool Choir => N("04") && Slots.Any(s => Tag(s.Id, "wave"));
    public bool Is(string id, int spec = -1) => Hero.Id == id && (spec < 0 || Mastery == spec);
    public List<Option> Options = [];
    public bool Shuffled, Dressing;
    public bool OfferedBread, RescueUsed;
    public int MaxHp, BonusPower;
    public string Result = "";
    public string Source = "";
    public List<string> History = [];
    readonly Random draft;
    public Run(int hero, int seed = 1259, bool route = false, IEnumerable<string>? nodes = null, int mastery = -1, string god = "none", Example? example = null, bool longFight = false,
        IReadOnlyDictionary<string, string>? roads = null, IReadOnlyDictionary<string, double>? body = null, string order = "", string[]? given = null, int harder = 0)
    {
        Harder = Math.Clamp(harder, 0, T.Harder.Steps); Seed = seed; Route = route; Long = longFight; Showcase = example != null; Practice = given is { Length: > 0 };
        Hero = example == null ? B.Heroes[hero] : B.Heroes.Single(h => h.Id == example.Hero);
        Mastery = example?.Choice ?? mastery; God = example?.God ?? god;
        // A prepared build brings its own rules and takes nothing from the tree.
        Nodes = new(nodes ?? []); if (example != null) Nodes.Clear();
        boons = Nodes.Where(Grove.Steps.ContainsKey).SelectMany(k => Grove.Steps[k].Boons ?? []).ToLookup(b => b.Gives);
        Rules = new((example?.Rules ?? Nodes.AsEnumerable()).Select(k => Grove.Rule(k)));
        this.roads = roads ?? new Dictionary<string, string>(); this.body = example?.Stats ?? body ?? new Dictionary<string, double>();
        Recalculate(); MaxHp = Hp = Frail(Hero.Hp + Round(Learned("health"))); BonusPower = Round(Learned("power"));
        if (example == null) Slots.Add(new(Hero.Starter)); else foreach (var s in example.Slots) Slots.Add(new(s.Skill) { Links = [.. s.Links] });
        mender = new(seed ^ 77213);
        if (Practice) { Slots.Clear(); foreach (string id in given!) Slots.Add(new(id)); Made = given[0]; }
        if (!Legal()) throw new InvalidOperationException("Incompatible loadout");
        ordered = order; Pack();
        draft = new(seed ^ 12921); StartRoom();
    }
    // Compute a least fixed point after conversion. Never offer an upgrade which disables an existing link.
    // With room, a weapon may hold more supports than it has places. Only Excludes asks that way.
    public bool Legal(bool room = false)
    {
        HashSet<string> global = [], used = [];
        if (N("27") || N("28") || Is("boatman", 1)) global.Add("wet");
        if (Is("singer") && Level >= 5 && Slots.Any(s => Born(s.Id, "song"))) global.Add("curse");
        // One conversion of damage at a time in the whole build (decision 42). The ferryman may trade it away or for another (decision 96).
        if (Slots.Sum(s => s.Links.Count(k => Links[k].Group == "element")) > 1) return false;
        if (Slots.Any(s => s.Has("homing") && s.Has("orbit") || s.Has("hive") && (Is("keeper", 0) || N("38")))) return false;
        if (Is("rider", 1)) global.Add("stun");
        var local = new List<(Slot slot, HashSet<string> facts, HashSet<string> tags)>();
        foreach (var s in Slots)
        {
            if (s.Links.Count > 5 && !room) return false;
            var form = Forms[s.Id];
            HashSet<string> f = [.. form.Facts], tags = [.. form.Tags], groups = [];
            foreach (string k in s.Links) if (!used.Add(k) || Links[k].Group is { Length: > 0 } g && !groups.Add(g)) return false;
            if (Choir && tags.Contains("impact")) { tags.Add("wave"); f.Add("crossing"); }
            if (N("38") && tags.Contains("minion")) tags.Add("projectile");
            if (N("48") && tags.Contains("minion")) tags.Add("impact");
            if (N("14") && tags.Contains("impact")) f.Add("aftershock");
            if (N("18") && tags.Contains("melee") || boons.Contains("fan") && tags.Contains("impact")) f.Add("fragment");
            if (f.Contains("physical") && (s.Has("bolt") || s.Has("frost")))
            {
                f.Remove("physical"); f.Add(s.Has("bolt") ? "lightning" : "cold");
            }
            global.UnionWith(f); local.Add((s, f, tags));
        }
        HashSet<string> active = []; bool more;
        do
        {
            more = false;
            foreach (var (s, f, tags) in local) foreach (string k in s.Links)
                {
                    var l = Links[k]; if (active.Contains(k) || !l.Suits(tags)) continue;
                    if (l.Needs.Any(q => q[0] == '+' ? !global.Contains(q[1..]) && !(k == "conduct" && N("34")) :
                        l.Group == "element" ? !Forms[s.Id].Facts.Contains(q) : !f.Contains(q))) continue;
                    active.Add(k); global.UnionWith(l.Gives); f.UnionWith(l.Gives); more = true;
                }
            if (N("53") && global.Contains("curse")) more |= global.Add("wet");
            if (N("49") && global.Contains("sacrifice")) more |= global.Add("curse");
            if (N("58") && active.Contains("blood") && Slots.Any(s => Tag(s.Id, "minion"))) more |= global.Add("sacrifice");
        } while (more);
        // Water puts out fire. One weapon never brings both.
        return active.Count == used.Count && !local.Any(x => x.facts.Contains("wet") && x.facts.Contains("burn"));
    }
    public bool Fits(int at, string id, bool room = false)
    {
        var s = Slots[at]; s.Links.Add(id); bool ok = Legal(room); s.Links.RemoveAt(s.Links.Count - 1); return ok;
    }
    // What can no longer be chosen once this support is taken. A conversion counts for the whole run, everything else for its weapon.
    public string Excludes(int at, string id)
    {
        bool element = Links[id].Group == "element"; var s = Slots[at];
        var open = B.Supports.Where(l => l.Id != id && !(element && l.Group == "element") && Fits(at, l.Id, true)).ToArray();
        s.Links.Add(id);
        string here = string.Join(", ", open.Where(l => !Fits(at, l.Id, true)).Select(l => l.Name));
        s.Links.RemoveAt(s.Links.Count - 1);
        string run = element ? string.Join(", ", B.Supports.Where(l => l.Id != id && l.Group == "element").Select(l => l.Name)) : "";
        return (run == "" ? "" : "Rules out for this run: " + run + ". ") + (here == "" ? "" : (run == "" ? "Rules out on this weapon: " : "On this weapon: ") + here + ".");
    }
    // The effect in the numbers of this weapon, for supports whose words alone are hard to follow. Empty for all others.
    public string InNumbers(Option o)
    {
        if (o.Kind is not ("link" or "rise" or "swap") || o.Id is not ("darna" or "silence")) return "";
        var s = Slots[o.Slot]; int now = s.Rank(o.Id), next = o.Kind == "rise" ? now + 1 : o.Kind == "swap" ? s.Rank(o.Old) : 1;
        // The blow without this support, and without the one it replaces.
        double bare = s.Skill.Raw * Power(s);
        if (s.Has(o.Id)) bare /= Weight(o.Id, now);
        if (o.Kind == "swap") bare /= Weight(o.Old, next);
        double held = bare * Weight(o.Id, next); var link = Links[o.Id];
        if (o.Id == "silence")
        {
            if (s.Id == "omen" && Is("seer", 0)) return "Your omens strike for 0 themselves, so on them this only skips every third use.";
            double Bank(int rank) => Round(held * (1 + link.At(rank) / 100));
            return o.Kind == "rise" ? $"Example: the use after the silent one hits for {Bank(next)} instead of {Bank(now)}."
                : $"Example: three uses hit for {Round(held)}, 0 and {Bank(next)} instead of {Round(bare)} each.";
        }
        // With Wrong Choir a heavy weapon calls too, at half strength and only on every second use.
        bool wave = Tag(s.Id, "wave"), wrong = !wave && Choir && Tag(s.Id, "impact");
        if (!wave && !wrong) return "";
        double both = Is("singer", 0) && s.Id == "song" ? 1.6 : (1 + T.Waves.Answer) * (wrong ? .5 : 1); string when = wrong ? "on every second use, " : "";
        double Cross(int rank) => Round(held * both + s.Skill.Raw * CrossBonus * link.At(rank) / 100);
        return o.Kind == "rise" ? $"Example: {when}where call and answer cross, {Cross(next)} damage instead of {Cross(now)}."
            : $"Example: {when}call and answer hit for {Round(bare * both)}. With it {Round(held * both)}, but {Cross(next)} where they cross.";
    }
    public bool MoveLink(int from, int index, int to, bool commit)
    {
        if (from == to || to < 0 || to >= Slots.Count) return false;
        var a = Slots[from]; var b = Slots[to]; var k = a.Links[index];
        bool debt = God == "devil" && from == 0 && index is 1 or 2;
        if (debt && MaxHp < 30) return false;
        a.Links.RemoveAt(index); b.Links.Add(k);
        bool valid = Legal();
        if (!valid || !commit) { b.Links.RemoveAt(b.Links.Count - 1); a.Links.Insert(index, k); }
        else
        {
            if (a.Raised.Remove(k, out int level)) b.Raised[k] = level;
            if (debt) { MaxHp -= 5; Hp = Math.Min(MaxHp, Hp); }
        }
        return valid;
    }
    public int Need => Round(R.FirstCost * Math.Pow(R.CostGrowth, Level - 1));
    public bool Arming => Mode == State.Draft && Options.Count > 0 && Options[0].Kind is "weapon" or "level" or "part" or "join";
    // The first redraw of a fight is free. After that each one within the same choice costs twice as much as the last.
    int redraws;
    public int RollCost => Shuffled && Redraws == 0 ? T.RedrawPrice << redraws : 0;
    public void Reroll()
    {
        if (Mode != State.Draft || Arming || Trading || Joining || Hailing || Amber < RollCost) return;
        Amber -= RollCost;
        if (Shuffled && Redraws > 0) Redraws--; else if (Shuffled) redraws++;
        Shuffled = true; Deal(true);
    }
    void Deal(bool shuffle = false)
    {
        if (!shuffle) redraws = 0;
        if (opening) { Present(); return; }
        Mode = State.Draft; Options.Clear();
        var path = Hero.Path;
        var best = new List<(int order, Option card)>();
        for (int i = 0; i < Slots.Count; i++)
        {
            var s = Slots[i]; var target = path.FirstOrDefault(x => x.Skill == s.Id);
            foreach (var l in B.Supports)
            {
                if (!Fits(i, l.Id) || burned.Contains("link:" + l.Id)) continue;
                int weight = draft.Next(100);
                if (!shuffle)
                {
                    if (l.Id == target?.Link && Level == target.LinkLevel || target?.More.GetValueOrDefault(Level) == l.Id) weight = -500;
                    else if (s.Links.Count == 0) weight -= 100;
                    if (Level == 2 && Is("singer") && l.Id is "darna" or "slow") weight = -200;
                    if (l.Needs.Length > 0) weight -= 15;
                }
                best.Add((weight, new("link", l.Id, i, l.Name, l.Effect, l.Cost)));
            }
        }
        if ((Room > 0 || Long && Minute >= 4) && !Dressing && R.RemedyLevels.Contains(Level) && Hp <= MaxHp * R.RemedyAtPct / 100 && !path.Any(x => x.More.ContainsKey(Level)))
            Options.Add(new("heal", "", 0, "Linen dressing", "Restore 15 health. Sickness reduces the heal.", "Once per fight. Uses this choice."));
        int room = 2 - Options.Count;
        var fresh = best.OrderBy(p => p.order).DistinctBy(p => p.card.Id).Take(room).ToList();
        // A support the hero carries may come again, one level higher. The first card stays a new one as long as one fits.
        var growing = Slots.SelectMany((s, i) => s.Links.Where(k => !s.Grown(k) && !burned.Contains("rise:" + k)).Select(k => (slot: i, id: k, order: draft.Next(100) - (s.Rank(k) > 1 ? B.SupportLevels.Favour : 0)))).OrderBy(g => g.order).ToArray();
        if (growing.Length > 0 && fresh.Count == 2 && fresh[1].order > -200 && draft.Next(100) < B.SupportLevels.Chance) fresh.RemoveAt(1);
        foreach (var q in fresh) Options.Add(q.card with { Excludes = Excludes(q.card.Slot, q.card.Id) });
        foreach (var (slot, id, _) in growing.Take(room - fresh.Count))
            Options.Add(Growth(slot, id));
        foreach (var t in T.Training.Where(t => (t.Most == 0 || Stock(t.Id) < t.Most) && !burned.Contains("trait:" + t.Id))
            .OrderBy(t => draft.Next()).Take(3 - Options.Count)) Options.Add(t.Card);
        if (Options.Count < 3) Options.Add(new("heal", "", 0, "Linen dressing", "Restore 15 health.", "Recovery"));
        Bring(shuffle);
    }
    Option Growth(int slot, string id)
    {
        var l = Links[id]; int now = Slots[slot].Rank(id);
        return new("rise", id, slot, l.Name, l.Grows(now, now + 1), "Its price does not grow." + (now + 1 == l.Top ? " Its highest level." : ""));
    }
    // How many more finds are of use: a free place for a weapon, a level that a weapon still lacks, or two weapons that can become one.
    public int Wanting => Math.Max(0, 4 - Slots.Count) + Slots.Sum(s => B.Weapons.Top - s.Level) + (CanPart || Ripe.Length > 0 ? 1 : 0);
    // What a marshal leaves is chosen when it is picked up: a weapon the hero does not hold, or a level for one that he does.
    // Seen: the cards of a choice that is drawn again.
    // Call: the call that he answers.
    void Arm(HashSet<string>? seen = null, Step? call = null)
    {
        Mode = State.Draft; Options.Clear(); if (seen == null) calling = call;
        var pool = B.Skills.Where(a => Slots.All(s => s.Id != a.Id)).ToArray();
        loot.Shuffle(pool);
        var lower = Enumerable.Range(0, Slots.Count).Where(i => !Slots[i].Full).ToArray();
        loot.Shuffle(lower);
        if (seen != null) { pool = [.. pool.OrderBy(a => seen.Contains("weapon:" + a.Id))]; lower = [.. lower.OrderBy(i => seen.Contains("level:" + Slots[i].Id))]; }
        else pool = [.. pool.OrderBy(a => !Promised(a.Id))];
        pool = Answered(pool);
        // Two weapons at their last level that belong together: what they become takes the place of an ordinary card. Whoever leaves it sees it again at the next find.
        foreach (var e in Ripe.Take(2)) Options.Add(new("join", e.Id, 0, e.Art.Name, e.Art.Effect, e.Does, Moves(e)));
        int room = T.WeaponChoices - Options.Count, levels = Math.Min(lower.Length, Slots.Count >= 4 ? room : Slots.Count >= B.Weapons.MixFrom ? 1 : 0);
        foreach (var a in pool.Take(Slots.Count >= 4 ? 0 : room - levels))
            Options.Add(new("weapon", a.Id, Slots.Count, a.Name, a.Effect, FormattableString.Invariant($"{a.Raw} {a.Type} damage every {a.Period} s")));
        var part = Part();
        foreach (int i in lower.Take(part != null ? Math.Min(levels, T.WeaponChoices - 1) : levels)) Options.Add(Higher(i));
        if (part != null) Options.Add(part);
        if (Options.All(o => o.Kind is "join" or "part")) Options.Add(new("later", "", 0, "Not now", "All weapons stay as they are.", ""));
        Answer();
    }
    Option Higher(int i)
    {
        var s = Slots[i]; var now = s.Skill; var next = B.Weapons.At(Arts[s.Id], s.Level + 1); var rung = B.Weapons.Rungs[s.Level - 1];
        string gain = rung.Peak && now.Peak != null ? now.Peak.Text : rung.Speed > 0 ? $"{rung.Speed}% faster." : $"{rung.Power}% more damage.";
        string numbers = next.Raw != now.Raw ? $"{now.Raw} damage becomes {next.Raw}."
            : next.Period != now.Period ? FormattableString.Invariant($"Every {now.Period:0.##} s becomes every {next.Period:0.##} s.") : "";
        var twin = Twin(s);
        return new("level", s.Id, i, now.Name, gain + (twin == null ? "" : $" One for Each: {twin.Skill.Name} gains a level too."), (numbers + (s.Level + 1 == B.Weapons.Top ? " Its highest level." : "")).Trim(), Old: twin?.Id ?? "");
    }
    public void Choose(int i)
    {
        if (Mode != State.Draft || i < 0 || i >= Options.Count) return;
        var b = Options[i]; opening = false;
        if (Aside == b) { Aside = null; Keeps++; }
        Saved = null;
        if (Decide(b)) return;
        if (b.Kind == "weapon")
        {
            Slots.Add(new(b.Id) { Due = Tick + 4 }); Rehome(Slots.Count - 1);
            History.Add("Found  " + b.Name); Notify("Recovered   /   " + b.Name);
            Options.Clear(); Mode = State.Fight; return;
        }
        if (b.Kind == "level")
        {
            var s = Slots[b.Slot]; s.Rise();
            History.Add($"{b.Name}  level {s.Level}"); Notify($"{b.Name}   /   Level {s.Level}"); Double(b);
            Options.Clear(); Mode = State.Fight; return;
        }
        if (Trading) { Trade(b); return; }
        if (b.Kind == "trait") Train(b.Id);
        if (b.Kind == "link") Slots[b.Slot].Links.Add(b.Id);
        if (b.Kind == "rise") Slots[b.Slot].Raised[b.Id] = Slots[b.Slot].Rank(b.Id) + 1;
        if (b.Kind == "heal") { Heal(R.RemedyHP); Dressing = true; }

        History.Add($"L{Level}  {b.Name}" + (b.Kind == "rise" ? $"  level {Slots[b.Slot].Rank(b.Id)}" : "")); Options.Clear(); Mode = State.Fight;
    }
    void LevelUp()
    {
        if (Mode != State.Fight || Xp < Need) return;
        Xp -= Need; Level++; Rivet(); Heal(R.LevelHeal); if (Level == 2) FirstChoice = Tick;
        Cue("level-up"); Deal();
    }
}

