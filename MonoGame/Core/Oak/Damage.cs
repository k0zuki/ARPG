using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;
public sealed partial class Run
{
    Soldier? Closest(Vector2 p, float radius, Func<Soldier, bool>? filter = null)
    {
        Soldier? found = null; float best = radius * radius;
        foreach (var e in Mobs)
        {
            if (!e.Alive) continue;
            var d = Vector2.DistanceSquared(p, e.P);
            if (d <= best && (filter == null || filter(e))) { found = e; best = d; }
        }
        return found;
    }
    IEnumerable<Soldier> Near(Vector2 p, float r) => Mobs.Where(e => e.Alive && Vector2.DistanceSquared(e.P, p) <= r * r);
    void Status()
    {
        foreach (var e in Mobs)
        {
            if (!e.Alive) continue;
            if (Terrain.Water(e.P)) Wet(e);
            if (e.Stagger > 0 && Tick > e.LastForce + 60) e.Stagger--;
            if (e.Curse <= Tick) e.Stacks = e.Stare = 0;
            if (e.ChargeEnd <= Tick) e.Charges = 0;
            e.Poison.RemoveAll(x => x < Tick);
            Steam(e);
            if (Tick % 60 != 1) continue;
            if (e.Burn >= Tick) Damage(e, Lingers(e.Wound, "burn", 12), "fire", e.Wound);
            if (e.Bleed >= Tick) Damage(e, (10 + (Is("farmer", 2) ? 4 - Slots.Count : 0)) * (e.Moving ? 2 : 1), "physical", e.Wound);
            if (e.Poison.Count > 0) Damage(e, e.Poison.Count * Lingers(e.Wound, "venom", 4), "poison", e.Wound);
        }
    }
    // Fire and poison of a joined weapon hurt more, where its numbers say so.
    static double Lingers(Cast? c, string key, double plain) => c != null && Joins.TryGetValue(c.Id, out var e) ? e.Numbers.GetValueOrDefault(key, plain) : plain;
    void Mark(Soldier e) => e.Mark = Tick + (Is("singer", 1) || Is("hunt", 2) ? 120 : 240) + (N("06") ? 60 : 0);
    void Curse(Soldier e)
    {
        if (e.EverCursed && Known("look") is { } look && Again(look, e)) MarkFor(e, look.Amount);
        if (!e.EverCursed && (N("51") || Is("witch", 1))) Mark(e);
        e.EverCursed = true; e.Stacks = Math.Min(N("54") ? 2 : 3, (e.Curse > Tick ? e.Stacks : 0) + 1);
        e.Curse = Tick + (360 + (N("50") ? 60 : 0)) / (Is("witch", 1) ? 2 : 1) * (Lasting(e) ? (int)Best("grudge") : 1);
    }
    void Wet(Soldier e) { if (e.Wet <= Tick) e.Fresh = true; e.Wet = Tick + (N("25") ? 240 : 180); }
    void Steam(Soldier e)
    {
        if (e.Wet <= Tick || e.Burn <= Tick) return;
        e.Wet = e.Burn = 0; Show("steam", e.P); Cue("steam");
        if (Known("scald") is { } scald) Push(e, Unit(e.P - P), (float)scald.Amount, e.Wound);
    }
    void Burn(Soldier e, Cast c) { e.Burn = Tick + (N("45") ? 240 : 180); e.Wound = c; }
    void Poison(Soldier e, Cast c, int n = 1)
    {
        int life = (N("41") ? 300 : 240) * (Tag(c.Id, "minion") && Is("keeper", 2) ? 2 : 1);
        for (int j = 0; j < n; j++) { if (e.Poison.Count >= 5) e.Poison.RemoveAt(0); e.Poison.Add(Tick + life); }
        e.Wound = c;
    }
    // Ring: the stagger comes from a front of song or drum.
    void Force(Soldier e, int points, bool ring = false)
    {
        if (points == 0 || !e.Alive || e.Boss && e.Immune > Tick || ring && e.Steady > Tick) return;
        if (e.Standard > Tick) points = Round(points * Ways.BannerStagger);
        if (e.D.Faction == "night") points = Round(points * T.Night.Stagger);
        e.Stagger += points; e.LastForce = Tick;
        if (e.Stagger < 100) return;
        e.Stagger = 0; e.Wind = 0; e.Stunned = Tick + (e.Boss ? 120 : N("11") ? 84 : 72);
        Dazed(e, wielded.Tick == Tick ? wielded.Id : "");
        if (e.Boss) e.Immune = e.Stunned + 240;
        if (ring) e.Steady = e.Stunned + Frames(T.Waves.Steady);
        Show("shatter", e.P, 22);
    }
    void Pin(Soldier e, int length) { if (e.Boss) Force(e, 25); else e.Pin = Math.Max(e.Pin, Tick + length); }
    void Push(Soldier e, Vector2 dir, float tiles, Cast? c)
    {
        if (e.Boss) { Force(e, 25); return; }
        bool held = c != null && Known("landing") != null && Zoned(e.P);
        tiles = (tiles + Thrust - (Is("boatman", 0) ? 1 : 0)) * (N("24") ? .5f : 1);
        if (Is("boatman", 1)) Pool(e.P, 1.3f, 120);
        for (float t = 0; t < tiles; t += .2f)
        {
            var next = e.P + dir * .2f;
            var other = Closest(next, .78f, x => x != e);
            if (other != null || !Terrain.Free(next, .35f))
            {
                if (other != null && N("24"))
                {
                    var delta = dir * (tiles - t);
                    other.P = Terrain.Slide(other.P, delta, .35f); e.P = Terrain.Slide(e.P, delta, .35f);
                    Damage(other, 120, "physical", c); Force(other, 60);
                }
                int mass = N("24") ? 3 : e.D.Mass + (Is("boatman") && !Is("boatman", 1) ? 1 : 0);
                Damage(e, 40 * mass, "physical", c); Force(e, N("23") ? 85 : 60); Show("shatter", e.P);
                if (N("29") && e.Wet > Tick) e.Shock = Tick + 180;
                if (Is("boatman", 0) && Tick - lastHeal >= 60) { lastHeal = Tick; Heal(1); }
                Crush(e, c);
                break;
            }
            e.P = next;
        }
        if (held && e.Alive && !Zoned(e.P) && c!.Once("landing", e.Id)) { Damage(e, Known("landing")!.Amount, "physical", c); Show("shatter", e.P); }
    }
    public void Damage(Soldier e, double raw, string type, Cast? c, int guard = 0, bool pulse = false, bool direct = false, int seam = 0)
    {
        if (!e.Alive || raw <= 0) return;
        double power = (e.Spent > Tick ? 1 + Ways.SpentPct / 100d : 1) * (N("37") && type == "lightning" && e.Wet > Tick ? 1.1 : 1);
        int hit = Packet(raw, type, e.D, e.Armour - seam - (e.Bared > Tick ? (int)Best("beak") : 0), power, Sky(type), guard, e.Shock > Tick, e.Curse > Tick ? e.Stacks : 0);
        if (direct) Siphon(Math.Min(e.Hp, hit));
        e.Hp -= hit; e.Flash = Tick + 5;
        if (type == "lightning") e.Shock = Tick + 180 + (N("30") ? 60 : 0) - (c?.Has("charge") == true ? 60 : 0);
        if (type == "cold") e.Rime = Tick + 90;
        if (hit >= 20) Show("number", e.P, 28, text: hit.ToString());
        if (e.Alive) return;
        Kills++; LapKills++; var acorn = Spoils(e); if (c != null) Harvest(e, acorn);
        if (Grove.Locks.ContainsKey(e.D.Id)) Felled.Add(e.D.Id);
        if (e == Quarry) { Quarry = null; Rescue(); }
        Bury(e, type, c); if (Human(e)) Show("dust", e.P, 28); Cue("fall");
        deaths.Enqueue(() => { Reap(e, c, pulse, direct); OnDeath(e, c, pulse); });
    }
    void OnDeath(Soldier e, Cast? c, bool pulse)
    {
        if (c != null && N("56") && !c.Short && Dist(e.P, P) <= 2) { Dash -= 12; c.Short = true; }
        if (Is("priest") && Areas.Any(a => a.Kind == "altar" && Dist(e.P, a.P) < 4))
        {
            int award = Is("priest", 1) ? (e.Elite ? 2 : ++offerCount % 2 == 0 ? 1 : 0) : 1;
            for (int j = 0; j < award; j++)
            {
                if (People["priest"].Steps!.FirstOrDefault(x => x.At == Auka + 1) is { } answer) Notify($"Auka {answer.At}   /   {answer.Says}");
                switch (++Auka)
                {
                    case 10: Heal(10); break;
                    case 25: if (Closest(P, 25) is { } z) { Show("lightning", z.P); Cue("lightning-strike"); Damage(z, 200, "lightning", c); } break;
                    case 50: foreach (var w in Near(P, 18).Take(2)) { Show("shade", w.P); Damage(w, 120, "spirit", c); } break;
                    case 100: foreach (var fire in Areas.Where(a => a.Kind == "altar")) foreach (var w in Near(fire.P, fire.Radius)) Damage(w, 64, "fire", c); break;
                    case 200: Hp = Math.Max(1, Hp - Round(Hp * .2)); Show("wax", P, 45, size: 3); foreach (var w in Near(P, 9)) Damage(w, 500, "fire", c); break;
                }
            }
        }
        if (e.News == 1 && e.Doom > Tick && Closest(e.P, T.News.Reach, n => n.Doom <= Tick) is { } next)
        {
            next.Doom = Tick + 240; next.News = 2; Show("news", e.P, 32, end: next.P);
        }
        Feed(e);
        if (N("44") && e.Poison.Count > 0 && ++poisoned % 3 == 0 && Slots.Find(s => Tag(s.Id, "minion")) is { } hive) Hatch(new(hive, ++castId, e.P, 1), e.P, 2, 180);
        if (c != null && Is("hunt", 2) && e.Mark > Tick && !c.MarkSpread) { c.MarkSpread = true; foreach (var n in Near(e.P, 6).Take(2)) Mark(n); }
        if (e.Curse <= Tick) return;
        if (N("52") && firstCurse++ == 0) Heal(5);
        if (N("53")) Pool(e.P, 1.8f, 120);
        var dest = Near(e.P, 6).OrderBy(n => Dist(e.P, n.P)).Take(2).ToArray();
        if (e.Wound?.Id == "eye") foreach (var n in dest) Curse(n);
        if (Bees.Where(b => b.C.Has("heir") && !b.Heir).MinBy(b => Dist(b.P, e.P)) is { } bee)
        {
            bee.Heir = true; bee.End += 120; bee.Target = dest.FirstOrDefault();
        }
        if (c == null || pulse) return;
        if (Is("witch") && !c.DotTransfer)
        {
            c.DotTransfer = true;
            int last = Math.Max(e.Burn, Math.Max(e.Bleed, e.Poison.DefaultIfEmpty().Max()));
            if (last > Tick) foreach (var n in dest.Take(Is("witch", 0) ? 2 : 1))
                {
                    int until = Tick + (last - Tick) / (Is("witch", 0) ? 2 : 1); n.Wound = c;
                    if (last == e.Burn) n.Burn = until;
                    else if (last == e.Bleed) n.Bleed = until;
                    else if (n.Poison.Count < 5) n.Poison.Add(until);
                }
        }
        if (c.DeathPulse) return;
        c.DeathPulse = true;
        if (N("59") && dest.Length > 0) Mark(dest[0]);
        int raw = (c.Has("wake") ? (int)c.Of("wake") : 0) + (N("54") ? 50 : 0) + (Is("singer") && Level >= 6 ? Is("singer", 2) ? 90 : 45 : 0);
        if (raw > 0)
        {
            Show("last-word", e.P, 38);
            foreach (var n in Near(e.P, N("55") ? 4 : 3)) Damage(n, raw, "spirit", c, pulse: true);
        }
    }
    void Charge(Soldier e, Cast c)
    {
        if (e.LastCharge == c.Serial || !e.Alive) return;
        e.LastCharge = c.Serial; e.Charges = Math.Min(3, e.Charges + (N("32") && firstArc++ == 0 ? 2 : 1));
        e.ChargeEnd = Tick + (N("33") ? 600 : 480);
        Show("charge-" + e.Charges, e.P, 22);
        if (e.Charges < 3 || !c.Has("release")) return;
        e.Charges = 0; Show("discharge", e.P, 32); Cue("lightning");
        foreach (var t in Near(e.P, 3)) Damage(t, c.Of("release"), "lightning", c);
    }
    void Conduct(Soldier e, Cast c)
    {
        if (c.Has("charge")) Charge(e, c);
        if (!c.Has("conduct") || c.Arc || e.Wet <= Tick && !N("34")) return;
        c.Arc = true; var prev = e; HashSet<int> seen = [e.Id]; int count = 0;
        for (int i = 0; i < c.Of("conduct"); i++)
        {
            var n = Closest(prev.P, N("31") ? 7 : 5, t => !seen.Contains(t.Id) && (t.Wet > Tick || N("34")));
            if (n == null) break;
            seen.Add(n.Id); Show("arc", prev.P, 16, end: n.P); Damage(n, 45, "lightning", c);
            if (c.Has("charge")) Charge(n, c);
            if (N("34") && n.Wet <= Tick && !c.Stolen) { Hp = Math.Max(1, Hp - 2); c.Stolen = true; Show("arc", n.P, 12, end: P); }
            prev = n; count++;
        }
        Chains++; BestChain = Math.Max(BestChain, count + 1);
    }
    // A raised shield covers the front only. Stagger, ice and his own bash open it.
    public bool Guards(Soldier e, Vector2 from) => e.Role == "shield" && e.Stunned <= Tick && e.Ice <= Tick && Vector2.Dot(e.Face, Unit(from - e.P)) > .38f;
    // Way: only to those who stand on that side of him.
    void Fragments(Soldier e, Cast c, int count, int power, Vector2? way = null)
    {
        var at = e.P; float reach = (N("15") ? 9 : 7) * (Is("smith", 2) ? .5f : 1);
        var victims = Near(at, reach).Where(z => z != e && (way == null || Vector2.Dot(Unit(z.P - at), way.Value) > .5f)).OrderBy(z => Dist(z.P, at)).Take(count).ToArray();
        foreach (var n in victims)
        {
            Show("shard", at, 15, end: n.P); Damage(n, power * (c.Has("echo") ? .85 : 1), "physical", c);
            if (c.Has("echo")) Later(15, () => { Show("copy", at, 15, end: n.P); Damage(n, power * c.Of("echo") / 100, "physical", c); });
        }
    }
    void Hit(Soldier e, Cast c, double mult = 1, bool primary = true, bool repeat = false, bool slam = false, double force = 1, bool ring = false)
    {
        if (!e.Alive) return;
        string k = c.Id; var s = c.Slot.Skill; bool has(string id) => c.Has(id);
        bool melee = Tag(k, "melee"), impact = Tag(k, "impact") || slam, sting = Tag(k, "minion") && !slam;
        string type = slam ? "physical" : has("bolt") ? "lightning" : has("frost") ? "cold" : s.Type;
        bool first = c.First && primary;
        // What the tree adds is judged before the blow changes anything about him.
        var met = Meet(e, c, primary, first);
        double learned = 1 + (c.Boost + Against(e, c) + met.More) / 100; bool open = primary && melee && Guards(e, c.Origin);
        if (!repeat) Count(e, c);
        if (first)
        {
            c.First = false; c.Slot.Connected++; c.Crit = has("crit") && c.Slot.Connected % 4 == 0;
            if (c.Crit) Show("critical", e.P);
        }
        if (has("rain") || Fact(k, "wet") || N("28") && primary) Wet(e);
        bool marked = Born(k, "bow") && e.Mark > Tick;
        bool foretold = e.Doom > Tick && primary;
        // An omen that can move on is a third weaker.
        double told = foretold && e.News > 0 ? T.News.Share : 1;
        if (foretold) e.Doom = 0;
        if (marked) { e.Mark = 0; if (Is("hunt", 1)) Pin(e, 120); else if (!Is("singer", 2)) mult *= 1.5; }
        if (met.Dry) { mult *= 1 + Known("dry")!.Amount / 100; Show("critical", e.P); }
        if (primary && has("mark") && c.Marked++ < c.Of("mark")) Mark(e);
        if (k is "eye" or "omen")
        {
            if (k == "eye") Poison(e, c); else { Mark(e); e.Doom = Tick + 240; e.News = has("news") ? 1 : 0; }
            if (Is("witch", 2)) mult *= Closest(e.P, 3, z => z != e) == null ? 1.5 : .85;
        }
        if (Fact(k, "burn") || Tag(k, "minion") && has("wax")) Burn(e, c);
        if (sting && Fact(k, "poison")) Poison(e, c);
        if (has("plague")) Poison(e, c, (int)c.Of("plague"));
        if (primary && (has("bleed") || marked && Is("hunt"))) { e.Bleed = Tick + (has("bleed") ? Frames(c.Of("bleed")) : 180); e.Wound = c; }
        if (k == "fork" && first && e.Pin > Tick) mult *= Is("farmer", 1) ? 3 : 2;
        if (sting) mult *= (Is("keeper", 0) ? 6 : Is("keeper", 2) ? .5 : 1) * (N("48") ? .5 : 1);
        if (N("35") && impact && Tick < e.Ice) mult *= 1.15;
        if (has("crit")) mult *= c.Crit ? c.Of("crit") / 100 : .9;
        if (primary && Keen > 0 && luck.Next(100) < Keen) { mult *= 2; Show("critical", e.P); }
        if (k == "omen" && Is("seer", 0)) mult = 0;
        if (first && has("coals")) { Burn(e, c); Areas.Add(new("coals", e.P, 2, Tick, Frames(c.Of("coals")), c)); Show("coals", e.P, 120); }
        int guard = k is "spear" or "fork" or "hammer" or "sweep" or "bow" or "jar" && Guards(e, c.Origin) ? e.D.Attack.FrontReductionPct : 0;
        if (guard > 0) { Show("chip", e.P + e.Face * .5f, 18); Cue("iron-hit"); }
        var raw = (slam ? 60 : s.Raw) * c.Power * mult * learned;
        Damage(e, raw, type, c, guard, direct: primary && (!Fact(k, "hearth") || c.Victims.Add(e.Id)), seam: e.Stunned > Tick ? (int)Best("seam") : 0);
        Aftermath(e, c, raw, type, primary, first, repeat, met);
        if (Fact(k, "curse")) Curse(e);
        if (has("stare") && e.Stare == 0) e.Stare = 1;
        if (primary && e.Impale > 0 && e.Stored != c.Serial)
        {
            int stored = e.Impale; e.Impale = 0; Damage(e, stored * (N("12") ? 40 : 30) * (Is("rider", 2) ? .5 : 1), "physical", c);
        }
        // He died of the blow itself, so the omen never came true and may still move on.
        if (foretold && !e.Alive) e.Doom = Tick + 240;
        else if (foretold) { if (Is("seer", 1)) Later(120, () => Damage(e, 60 * told, "spirit", c)); else Damage(e, 30 * told, "spirit", c); }
        if (primary && (Fact(k, "impale") || has("skewer")))
        {
            e.Impale = Math.Min(3, e.Impale + (Fact(k, "impale") ? 1 : 0) + (has("skewer") ? 1 : 0)); e.Stored = c.Serial;
            if (Is("rider", 2)) Pin(e, 60);
            Show(e.Impale > 1 ? "extra-tines" : "impale", e.P, 24);
        }
        if (primary && God == "thunderer" && ++globalHits % 50 == 0) { Show("lightning", e.P); Cue("lightning-strike"); foreach (var z in Near(e.P, 2)) Damage(z, 200, "lightning", c); }
        if (primary && has("thunder") && c.Slot.Count % 3 == 0 && !c.Thunder) { c.Thunder = true; Damage(e, c.Of("thunder"), "lightning", c); Show("lightning", e.P); Cue("lightning-strike"); }
        if (first && Is("seer") && Primary % 5 == 0)
        {
            var next = Is("seer", 2) ? Near(P, 12).MaxBy(t => t.Hp) : Closest(e.P, 5, t => t != e);
            if (next != null) { if (Fact(k, "curse")) Curse(next); Mark(next); }
        }
        if (first && c.Crit) Fragments(e, c, 2, 30);
        if (first && N("18") && melee) Fragments(e, c, 2, 30);
        if (type == "lightning") Conduct(e, c);
        if (Tag(k, "minion") && N("39") && e.Shock > Tick && !c.Charge && Slots.Any(a => a.Has("charge"))) { Charge(e, c); c.Charge = true; }
        if (type == "cold" && e.Wet > Tick && e.CoolIce <= Tick) { e.Wet = 0; e.CoolIce = Tick + 180; if (e.Boss) Force(e, 25); else e.Ice = Tick + 60; Show("ice", e.P, 50); Cue("ice"); }
        if (has("slow")) e.Slow = Tick + Frames(c.Of("slow"));
        // He has paid with the water. A shot that wets him itself leaves him wet.
        if (met.Dry && !Fact(k, "wet")) e.Wet = 0;
        Steam(e);
        if (raw > 0) Show("hit-" + (type switch { "fire" => "fire", "lightning" => "bolt", "cold" => "frost", "poison" => "honey", "spirit" => k switch { "song" => "song", "drum" or "procession" => "drum", "omen" => "bone", _ => "eye" }, _ => k switch { "swarm" => "honey", "bow" => "bow", "jar" or "ferry" => "water", _ => "iron" } }), e.P, 18, size: c.Slot.Joined && type != "physical" ? 1.6f : 1);
        if (c.Slot.Joined && (type != "physical" || Fact(k, "wet"))) { e.Element = type == "physical" ? "wet" : type; e.Lit = Tick + 180; }
        if (!e.Alive) return;
        if (raw > 0) Disturb(e);
        int points = (slam ? 45 : s.Stagger) + (melee ? (Is("smith") ? 15 : 0) + (N("10") ? 10 : 0) : 0) + (has("heavy") && !repeat ? 60 : 0) + (impact && N("13") ? 30 : 0) + (N("19") && melee && e.Wet > Tick ? 50 : 0) + (open ? (int)Best("stagger", "shield") : 0) + (first && c.Rested ? (int)Best("stagger", "rested") : 0);
        if (primary && !Fact(k, "hearth") && (points >= Heavy || c.Crit || k == "bow" && raw >= e.Max * .3)) Reel(e, c, type == "physical");
        Force(e, Round(points * force * (repeat ? mult : 1) * (c.Primed && !Is("rider", 1) ? 2 : 1)), ring);
        // One tile more, or one tile at all, for the first armoured man of a heavy blow.
        float drive = met.Plated && Known("drive") is { } driving && c.Once("drive") ? (float)driving.Amount : 0;
        // Stakes, boat and net move whom they catch in their own way.
        if (primary && melee && !Fact(k, "carries"))
        {
            float shove = k != "fork" && s.Push > 0 || k == "fork" && !first ? s.Push : c.Primed && Is("rider", 1) ? 4 : 0;
            if (has("ram")) shove += (float)c.Of("ram");
            if (shove > 0) { shove += drive; drive = 0; }
            if (shove > 0) Push(e, Unit(e.P - c.Origin), shove, c);
            if (shove > 0) Reel(e, c, false);
        }
        if (drive > 0) Push(e, Unit(e.P - c.Origin), drive, c);
        if (has("fracture") && e.Armour > 0 && e.Stunned > Tick)
        {
            e.Armour = 0; ArmourBreaks++; Show("break", e.P); Cue("armour-break");
            if (Is("smith") && !c.Broken) { Shield = Is("smith", 1) ? 20 : 10; ShieldUntil = Tick + 120; }
            c.Broken = true;
            if (N("16")) { e.Bleed = Tick + 180; e.Wound = c; }
            if (has("shards")) Fragments(e, c, (int)c.Of("shards") + (Is("smith", 2) ? 1 : 0), 35);
        }
    }
}

