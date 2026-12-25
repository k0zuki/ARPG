using static Skuodas.Data;
namespace Skuodas;

public sealed class Slot(string id)
{
    public readonly Art Skill = Arts[id];
    public string Id => Skill.Id;
    public List<string> Links = [];
    public int Due, Count, Connected;
    public System.Numerics.Vector2? Previous;
    public bool Has(string id) => Links.Contains(id);
    public float Interval => (float)(Skill.Period * (Has("heavy") ? 1.25 : 1) * (Has("after") ? 1.1 : 1) * (Has("release") ? 1.1 : 1) * (Has("haste") ? .7 : 1));
}
public record Option(string Kind, string Id, int Slot, string Name, string Detail, string Cost);

public sealed partial class Run
{
    public readonly Fighter Hero;
    public readonly List<Slot> Slots = [];
    public readonly HashSet<string> Nodes;
    public readonly string God;
    public readonly int Mastery, Seed;
    public readonly bool Route, Showcase;
    public bool N(string key) => Nodes.Contains(key);
    public bool Is(string id, int spec = -1) => Hero.Id == id && (spec < 0 || Mastery == spec);
    public List<Option> Options = [];
    public bool Shuffled, Dressing;
    public bool OfferedBread, RescueUsed;
    public int MaxHp, BonusPower;
    public string Result = "";
    public string Source = "";
    public List<string> History = [];
    readonly Random draft;
    public Run(int hero, int seed = 1259, bool route = false, IEnumerable<string>? nodes = null, int mastery = -1, string god = "none", Example? example = null)
    {
        Seed = seed; Route = route; Showcase = example != null;
        Hero = example == null ? B.Heroes[hero] : B.Heroes.Single(h => h.Id == example.Hero);
        Mastery = example?.Choice ?? mastery; God = example?.God ?? god;
        Nodes = new(example?.Nodes ?? nodes ?? []);
        MaxHp = Hp = Hero.Hp;
        if (example == null) Slots.Add(new(Hero.Starter)); else foreach (var s in example.Slots) Slots.Add(new(s.Skill) { Links = [.. s.Links] });
        if (!Legal()) throw new InvalidOperationException("Incompatible loadout");
        draft = new(seed ^ 12921); StartRoom();
    }
    // Compute a least fixed point after conversion. Never offer an upgrade which disables an existing link.
    public bool Legal()
    {
        HashSet<string> global = [], used = [];
        if (N("27") || N("28") || Is("boatman", 1)) global.Add("wet");
        if (Is("singer") && Slots.Any(s => s.Id == "song")) global.Add("curse");
        if (Is("rider", 1)) global.Add("stun");
        var local = new List<(Slot slot, HashSet<string> facts, HashSet<string> tags)>();
        foreach (var s in Slots)
        {
            if (s.Links.Count > 5) return false;
            var form = Forms[s.Id];
            HashSet<string> f = [.. form.Facts], tags = [.. form.Tags], groups = [];
            foreach (string k in s.Links) if (!used.Add(k) || Links[k].Group is { Length: > 0 } g && !groups.Add(g)) return false;
            if (N("04") && tags.Contains("impact")) { tags.Add("wave"); f.Add("crossing"); }
            if (N("38") && tags.Contains("minion")) tags.Add("projectile");
            if (N("48") && tags.Contains("minion")) tags.Add("impact");
            if (N("14") && tags.Contains("impact")) f.Add("aftershock");
            if (N("18") && tags.Contains("melee")) f.Add("fragment");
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
                    var l = Links[k]; if (active.Contains(k) || !l.Fit.Any(t => t == "*" || tags.Contains(t))) continue;
                    if (l.Needs.Any(q => q[0] == '+' ? !global.Contains(q[1..]) && !(k == "conduct" && N("34")) :
                        l.Group == "element" ? !Forms[s.Id].Facts.Contains(q) : !f.Contains(q))) continue;
                    active.Add(k); global.UnionWith(l.Gives); f.UnionWith(l.Gives); more = true;
                }
            if (N("53") && global.Contains("curse")) more |= global.Add("wet");
            if (N("49") && global.Contains("sacrifice")) more |= global.Add("curse");
            if (N("58") && active.Contains("blood") && Slots.Any(s => s.Id == "swarm")) more |= global.Add("sacrifice");
        } while (more);
        return active.Count == used.Count;
    }
    public bool Fits(int at, string id)
    {
        var s = Slots[at]; s.Links.Add(id); bool ok = Legal(); s.Links.RemoveAt(s.Links.Count - 1); return ok;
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
        else if (debt) { MaxHp -= 5; Hp = Math.Min(MaxHp, Hp); }
        return valid;
    }
    public int Need => R.FirstCost + (Level - 1) * R.CostStep;
    public void Reroll()
    {
        if (Shuffled || Mode != State.Draft || Options.Any(o => o.Kind == "skill") && Level <= 3) return;
        Shuffled = true; Deal(true);
    }
    void Deal(bool shuffle = false)
    {
        Mode = State.Draft; Options.Clear();
        var path = Hero.Path;
        if (!Showcase && Level is 3 or 5 or 7 && Slots.Count < 4)
        {
            string first = path[Level / 2].Skill;
            var choices = B.Skills.Where(s => !Slots.Any(a => a.Id == s.Id)).OrderBy(s => !shuffle && s.Id == first ? -1 : draft.Next());
            foreach (var s in choices.Take(2)) Options.Add(new("skill", s.Id, -1, s.Name, s.Effect, $"{s.Raw} {s.Type}    /    {s.Period:0.##} s"));
            // A narrow build can keep empty slots by taking a working support instead.
            foreach (var a in Slots)
            {
                var match = B.Supports.Where(l => Fits(Slots.IndexOf(a), l.Id)).ToArray();
                if (match.Length == 0) continue;
                var link = match[(int)((uint)(Seed + Level + (shuffle ? 1 : 0)) % match.Length)];
                Options.Add(new("link", link.Id, Slots.IndexOf(a), link.Name, link.Effect, link.Cost)); break;
            }
            if (Options.Count < 3) Options.Add(new("power", "", 0, "Hone the edge", "Gain 5% of base weapon power for the rest of the run.", "All direct strikes."));
            return;
        }
        var best = new List<(int order, Option card)>();
        for (int i = 0; i < Slots.Count; i++)
        {
            var s = Slots[i]; var target = path.FirstOrDefault(x => x.Skill == s.Id);
            foreach (var l in B.Supports)
            {
                if (!Fits(i, l.Id)) continue;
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
        if (Room > 0 && !Dressing && R.RemedyLevels.Contains(Level) && Hp <= MaxHp * R.RemedyAtPct / 100 && !path.Any(x => x.More.ContainsKey(Level)))
            Options.Add(new("heal", "", 0, "Linen dressing", "Restore 15 health. Sickness reduces the heal.", "Once per fight. Uses this choice."));
        foreach (var q in best.OrderBy(p => p.order).DistinctBy(p => p.card.Id).Take(3 - Options.Count)) Options.Add(q.card);
        if (Options.Count < 3) Options.Add(new("power", "", 0, "Hone the edge", "Gain 5% of base weapon power for the rest of the run.", "All direct strikes."));
    }
    public void Choose(int i)
    {
        if (Mode != State.Draft || i < 0 || i >= Options.Count) return;
        var b = Options[i];
        if (b.Kind == "skill") Slots.Add(new(b.Id) { Due = Tick + 8 });
        if (b.Kind == "link") Slots[b.Slot].Links.Add(b.Id);
        if (b.Kind == "heal") { Heal(R.RemedyHP); Dressing = true; }
        if (b.Kind == "power") BonusPower += 5;
        History.Add($"L{Level}  {b.Name}"); Options.Clear(); Mode = State.Fight;
    }
    void LevelUp()
    {
        if (Mode != State.Fight || Amber < Need) return;
        Amber -= Need; Level++; Heal(R.LevelHeal); if (Level == 2) FirstChoice = Tick;
        Deal();
    }
}
