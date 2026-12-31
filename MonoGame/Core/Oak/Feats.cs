using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

// The steps of the lasting tree that do something of their own in a fight (decision 160). Their numbers stand in tree.json as boons, written by Tools/tree.py. Here Gives names the step.
// An extra hit that a step brings never brings another one by the same step. The calls and One for Each are in Marshals.cs.
public sealed partial class Run
{
    // What a blow meets, judged before it changes anything about the man. More: percent of damage beside the other numbers of the tree.
    // Dry: he is wet and pays for a shot like a mark. Soaked: he has just become wet. Loosed: a wave uses up a layer of his curse. Bare and Plated: without armour and with it, for a heavy blow. Open: a shield that does not cover this side.
    readonly record struct Meeting(double More, bool Dry, bool Soaked, bool Loosed, bool Bare, bool Plated, bool Open);
    // Neighbours stand a little apart, so "within one tile" is measured to the edge of a body.
    const float Body = .4f;
    // When a step works again, for the whole fight (0) or for one enemy.
    readonly Dictionary<(string Step, int Enemy), int> resting = [];
    // Who has been warning the ground under the hero's feet, for Tailwind. Whether he stood in water a tick ago. An acorn waits for its fire. The last acorn of one he slew.
    readonly List<Soldier> shadowed = [];
    bool bathed, belly; Drop? shed;
    // How far he had walked at the last Static, and since when the next hit is not softened yet.
    float charged; int braced;
    // Which weapon struck last, so that a stun knows who brought it.
    (string Id, int Tick) wielded = ("", -1);

    void Unwind()
    {
        resting.Clear(); shadowed.Clear(); bathed = belly = false; shed = null; charged = afoot; braced = 0; wielded = ("", -1); beat = 20; early = 0;
    }
    // Whether a step may work now. If so its rest begins. Without a rest it works once for each enemy.
    bool Again(Boon b, Soldier? e = null)
    {
        var key = (b.Gives, e?.Id ?? 0);
        if (Tick < resting.GetValueOrDefault(key)) return false;
        resting[key] = b.Every > 0 ? Tick + Frames(b.Every) : int.MaxValue; return true;
    }
    bool Bathing => Terrain.Water(P) || Areas.Any(a => a.Kind == "wet" && a.Includes(P));
    // The ground that a weapon of the hero holds.
    bool Zoned(Vector2 p) => Areas.Any(a => a.Kind is "altar" or "coals" or "wet" or "mead" or "channel" or "cinders" && a.Start <= Tick && a.Includes(p))
        || Held("plough") is { } s && Works.Any(w => w.Kind == "root" && Dist(w.P, p) <= s.Skill.Radius);
    // The Wrong Rod turns stings into shots.
    bool Shoots(string weapon) => Tag(weapon, "projectile") || N("38") && Tag(weapon, "minion");
    void MarkFor(Soldier e, double seconds) => e.Mark = Math.Max(e.Mark, Tick + Frames(seconds) + (N("06") ? 60 : 0));
    // A short fire. Without a weapon behind it, nobody is credited with it unless he is wounded already.
    void Singe(Soldier e, Cast? c, double seconds)
    {
        if (c != null || e.Burn <= Tick && e.Bleed <= Tick && e.Poison.Count == 0) e.Wound = c;
        e.Burn = Math.Max(e.Burn, Tick + Frames(seconds));
    }
    void Jolt(Soldier e, double seconds) { e.Shock = Math.Max(e.Shock, Tick + Frames(seconds)); Show("hit-bolt", e.P, 18); }
    void Dazed(Soldier e, string by) { e.Dazer = by; e.Dazed = e.Stunned; }

    Meeting Meet(Soldier e, Cast c, bool primary, bool first)
    {
        if (boons.Count == 0) return default;
        string k = c.Id; wielded = (k, Tick); double more = 0; bool loosed = false, heavy = primary && Tag(k, "impact");
        if (first && Known("firm") is { } firm) more -= firm.Amount;
        // Each stun is known by its end. The weapon that brought it does not count, and does not use it up.
        if (e.Stunned > Tick && e.Cracked != e.Stunned && !(e.Dazed == e.Stunned && e.Dazer == k) && Known("crack") is { } crack) { e.Cracked = e.Stunned; more += crack.Amount; Show("critical", e.P); }
        if (e.Curse > Tick && e.Stacks > 0 && Tag(k, "wave") && Known("loose") is { } loose && c.Once("loose", e.Id)) { more += loose.Amount; loosed = true; }
        bool dry = e.Wet > Tick && e.Mark <= Tick && Shoots(k) && Known("dry") is { } shot && Again(shot, e);
        return new(more, dry, e.Fresh && e.Wet > Tick, loosed, heavy && e.Armour <= 0, heavy && e.Armour > 0, e.Role == "shield" && !Guards(e, c.Origin));
    }
    // Right after the damage of a blow. The first steps ask who stands around him, so they also work when the blow has killed him.
    void Aftermath(Soldier e, Cast c, double raw, string type, bool primary, bool first, bool repeat, Meeting met)
    {
        if (boons.Count == 0) return;
        string k = c.Id; var way = Unit(e.P - c.Origin);
        if (first && Known("row") is { } row && Closest(e.P, row.Range + Body, z => z != e && Vector2.Dot(Unit(z.P - e.P), way) > .5f) is { } second) { Force(second, (int)row.Amount); Show("hit-iron", second.P, 18); }
        if (met.Bare && Known("fan") is { } fan) Fragments(e, c, fan.Count, (int)fan.Amount, way);
        if (first && Known("footing") is { } footing && still >= Frames(footing.Limit) && Closest(e.P, footing.Range, z => z != e) is { } next)
        {
            Show("dart", e.P, 12, end: next.P); Damage(next, raw * footing.Amount / 100, type, c);
        }
        // Stings and fires on the ground rattle his plates. A wheel that rolls over him is a blow.
        if (Tag(k, "minion") || Fact(k, "hearth") && !(primary && Tag(k, "impact"))) Loosen(e);
        if (!e.Alive) return;
        if (met.Loosed && --e.Stacks <= 0) e.Stacks = e.Curse = 0;
        if (met.Soaked) { e.Fresh = false; if (Known("weight") is { } weight) { Force(e, (int)weight.Amount); Show("splash", e.P, 26, size: .5f); } }
        if (Known("twice") is { } twice)
        {
            if (e.Last?.Met is { Count: 1 } && e.LastAt < Tick && Tick - e.LastAt <= Frames(twice.Limit) && Again(twice, e)) { Force(e, (int)twice.Amount); Show("hit-iron", e.P, 18); }
            if (!repeat) { e.Last = c; e.LastAt = Tick; }
        }
        if (e.Rush > Tick && Known("undertow") is { } undertow) e.Rush = Math.Min(e.Rush, Math.Max(Tick + 1, e.Began + Round(Ways.ChargeTo / Ways.ChargePace * 60 * undertow.Amount / 100)));
        if (belly && Hp >= MaxHp && Known("belly") is { } full && Again(full)) { belly = false; Singe(e, c, full.Amount); }
        if (Night && Known("pale") is { } pale && Closest(e.P, pale.Range, z => z != e) == null && Again(pale, e)) MarkFor(e, pale.Amount);
        if ((e.Bearer || e.Boss || e.Role == "marshal") && Known("name") is { } name && Again(name, e)) { Curse(e); e.Curse = Math.Max(e.Curse, Tick + Frames(name.Amount)); }
        if (met.Open && Known("beak") is { } beak) { if (e.Bared <= Tick && e.Armour > 0) Show("break", e.P); e.Bared = Tick + Frames(beak.Limit); }
        if (primary && Known("static") is { } spark && afoot - charged >= spark.Limit) { charged = afoot; Jolt(e, spark.Amount); }
        if (primary && Known("light") is { } light && Dist(e.P, P) <= light.Range && Again(light)) Push(e, Unit(e.P - P), (float)light.Amount, c);
    }
    // Three hits by helpers or by fire on the ground, both counted together.
    void Loosen(Soldier e)
    {
        if (!e.Alive || e.Armour <= 0 || Known("plates") is not { } b || ++e.Rattled != b.Count) return;
        e.Armour = Math.Max(0, e.Armour - (int)b.Amount); Show("break", e.P);
    }
    // Somebody was shoved against something solid or against another man.
    void Crush(Soldier e, Cast? c)
    {
        if (e.Alive && Known("pressed") is { } b) MarkFor(e, b.Amount);
        if (e.Wet <= Tick || Known("splash") is not { } splash) return;
        Show("splash", e.P, 26);
        foreach (var z in Near(e.P, splash.Range).ToArray()) { Wet(z); Damage(z, splash.Amount, "physical", c); }
    }
    // What a death by the hero's hand brings. Direct: the blow of a weapon itself.
    void Reap(Soldier e, Cast? c, bool pulse, bool direct)
    {
        if (boons.Count == 0) return;
        bool burning = e.Burn > Tick; float far = Dist(e.P, P);
        if (burning && Known("leave") is { } leave) Areas.Add(new("sparks", e.P, leave.Range, Tick, Frames(leave.Amount), e.Wound ?? c));
        if (c == null) return;
        if (burning && !pulse && e.Curse <= Tick && Known("coal") is { } coal && c.Once("coal"))
        {
            Show("wax", e.P); foreach (var n in Near(e.P, coal.Range + (N("55") ? 1 : 0)).ToArray()) Damage(n, coal.Amount, "fire", c, pulse: true);
        }
        if (Rain && Known("sky") is { } sky && c.Once("sky") && Closest(e.P, sky.Range) is { } near) Jolt(near, sky.Amount);
        if (Known("elbow") is { } elbow && far <= elbow.Range && Near(P, 3).Take(elbow.Count).Count() == elbow.Count && Closest(P, 3, z => !z.Boss) is { } back && Again(elbow))
        {
            back.P = Terrain.Slide(back.P, Unit(back.P - P) * (float)elbow.Amount, .35f); Show("dust", back.P, 27);
        }
        if (Known("hobble") is { } hobble && Hp * 100 < MaxHp * hobble.Limit && far <= hobble.Range && Closest(P, 16, z => !z.Elite) is { } man) man.Hobbled = Tick + 60 * hobble.Count;
        if (direct && Known("straw") is { } straw && !Bathing && Closest(e.P, straw.Range + Body, z => z.Wet <= Tick) is { } dry && Again(straw)) Singe(dry, c, straw.Amount);
    }
    // The acorn of one the hero slew.
    void Harvest(Soldier e, Drop acorn)
    {
        if (Known("shadow") is { } shadow && Dist(e.P, P) >= shadow.Range)
            for (float t = (float)shadow.Amount / 100; t > .05f && acorn.Goal == null; t -= .1f) if (Vector2.Lerp(e.P, P, t) is var at && Terrain.Free(at, .12f)) acorn.Goal = at;
        if (Known("hum") is not { } hum) return;
        if (shed is { } prior && Tick - prior.Born <= Frames(hum.Limit) && Drops.Contains(prior) && Again(hum)) { prior.Farther = acorn.Farther = (float)hum.Amount; shed = null; }
        else shed = acorn;
    }
    void Nibble(Drop acorn)
    {
        belly = boons.Contains("belly");
        if (Known("hands") is { } hands && Tick - acorn.Born <= Frames(hands.Limit) && Upcoming() is { } s && Again(hands)) Prompt(s);
    }
    // The hero on foot: out of the water, and out of a warning whose aim is already fixed.
    void Roam()
    {
        if (Known("shake") is { } shake)
        {
            bool now = Bathing;
            if (bathed && !now && (Moving || Tick < DashEnd) && Near(P, shake.Range).Any() && Again(shake)) { Show("splash", P, 26); foreach (var e in Near(P, shake.Range)) Wet(e); }
            bathed = now;
        }
        if (Known("tailwind") is not { } wind) return;
        if (Moving && Tick >= DashEnd && shadowed.Any(e => e.Alive && e.Wind > Tick && !Threatens(e, P)) && Upcoming() is { } s && Again(wind)) Prompt(s);
        shadowed.Clear(); foreach (var e in Mobs) if ((e.Charging || !Follows(e.Role) || e.Wind - Tick <= Lock(e)) && Threatens(e, P)) shadowed.Add(e);
    }
    // A hit on the hero after he has stood still. It is softened once, then he has to stand still anew.
    int Soften(int hit)
    {
        if (Known("brace") is not { } b || Math.Min(still, Tick - braced) < Frames(b.Limit)) return hit;
        braced = Tick; return Math.Max(1, hit - (int)b.Amount);
    }
    // A fire on the ground has gone out.
    void Quench(Area a)
    {
        if (a.Kind is not ("altar" or "coals") || a.C is not { } c || Known("banked") is not { } b) return;
        double share = b.Amount / 100 * (c.Id == "wheel" ? Share(c.Slot, "rest") : 1);
        foreach (var e in Near(a.P, a.Radius).ToArray()) if (a.Kind == "coals") Damage(e, 25 * b.Amount / 100, "fire", c); else Hit(e, c, share, false, true);
    }
    // What a burning man left. Whoever stood there when he fell does not count, only one who steps on it.
    void Smother(Area a)
    {
        var there = Near(a.P, a.Radius).ToArray(); var one = a.Inside == null ? null : there.FirstOrDefault(e => !a.Inside.Contains(e.Id));
        a.Inside = [.. there.Select(e => e.Id)]; a.Next = Tick + 3;
        if (one == null) return;
        Singe(one, a.C, Known("leave")!.Limit); a.Until = Tick;
    }
    // A helper has killed. Once in its life it flies straight to the next man and stings him at once.
    void Sweeten(Insect b)
    {
        if (b.Sweet || Known("jelly") is not { } jelly || Closest(b.P, jelly.Range) is not { } e) return;
        b.Sweet = b.Darting = true; b.Target = e; b.Next = Tick; b.End = Math.Max(b.End, Tick + 40);
    }

    // ON ONE BEAT. All weapons strike together, and their beat is as long as they wait on average. Whatever brings one weapon closer brings the beat closer by its share.
    bool Beating => boons.Contains("beat");
    int beat = 20, rhythm = 60; double early;
    void OnBeat()
    {
        if (Tick >= beat - early)
        {
            int before = Primary; early = 0;
            foreach (var s in Slots) { s.Due = Tick; Use(s); }
            // Nobody in reach of any weapon: it goes on listening. Whoever alone finds nobody waits for the next beat.
            beat = Tick + (Primary > before ? rhythm = Frames(Slots.Average(s => Interval(s))) : 4);
        }
        int due = Math.Max(Tick + 1, (int)Math.Ceiling(beat - early)); foreach (var s in Slots) s.Due = due;
    }
    // This weapon strikes so many ticks sooner.
    void Hurry(Slot s, int ticks) { if (Beating) early += ticks / (double)Slots.Count; else if (s.Due > Tick) s.Due -= ticks; }
    // The next weapon to strike. Those that walk, fly or roll to a time of their own cannot be called, and neither can one that only waits for an enemy.
    Slot? Upcoming() => Slots.Where(s => s.Due > Tick + 6 && s.Hungry == 0 && s.Id is not ("procession" or "cuckoo" or "wheel")).MinBy(s => s.Due);
    void Prompt(Slot s) { if (Beating) early = beat - Tick; else s.Due = Tick; Show("speed", P, 16); }
}
