using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

// Something that a joined weapon has sent out or set up. What the phases mean stands beside each weapon below. The pictures only read this.
public sealed class Work(string kind, Vector2 p, Vector2 dir, int start, int until, Cast? cast = null)
{
    public readonly string Kind = kind;
    // From: where it began. To: where it is going.
    public Vector2 P = p, From = p, To = p, Dir = dir;
    public int Start = start, Until = until, Phase, Since = start, Number;
    // How far it has come, in tiles. For the cuckoo the part of her loop, from 0 to 1.
    public float Way;
    public Cast? C = cast;
    // Again: the weaker second one of Aftershock.
    public bool Again, Done;
    public HashSet<int> Met = [];
    public List<Soldier> Held = [];
    public Soldier? Prey;
    public Area? Fire;
    public void Turn(int phase, int tick) { Phase = phase; Since = tick; }
}

// What the twelve joined weapons do. Their numbers stand in evolutions.json.
public sealed partial class Run
{
    public readonly List<Work> Works = [];
    // Where the last dash began. How far the hero has walked since the last root.
    Vector2? dashedFrom; float sown; int roots;

    // The heroes' gifts to heavy weapons count here as they do for a plain blow.
    double First(Cast c) => N("14") && Tag(c.Id, "impact") ? .75 : 1;
    static double Share(Slot s, string key) => s.Part(key) / s.Skill.Raw;
    IEnumerable<Work> Out(string kind) => Works.Where(w => w.Kind == kind);
    // How long a standing fire burns.
    int Burning(Cast c)
    {
        int life = Frames(c.Slot.Skill.Lasts) + (Is("priest", 0) ? 120 : 0) - (c.Has("guest") ? Frames(T.Hearth.GuestCost) : 0);
        return Math.Max(30, c.Has("embers") ? Round(life * T.Hearth.EmberLife) : life);
    }

    // How far a weapon has come towards its next use, from 0 to 1, for the bar under its icon. The Procession counts steps, the Cuckoo her loop.
    public float Ready(Slot s) => s.Id switch
    {
        "procession" => (float)((afoot - s.Paced) / (s.Part("stride") * Interval(s) / s.Skill.Period)),
        "cuckoo" => Out("cuckoo").FirstOrDefault()?.Way ?? 0,
        // The next wheel comes when this one has burned down.
        "wheel" when Rolling is { } w => w.Phase == 1 ? 1 - (w.Until - Tick) / (float)Math.Max(1, w.Until - w.Since) : 0,
        _ => 1 - (s.Due - Tick) / (float)(Beating ? rhythm : Frames(Interval(s)))
    };

    void UseJoined(Slot s)
    {
        s.Swell = Starved(s); float w = Width(s);
        switch (s.Id)
        {
            case "cuckoo" when Out("cuckoo").FirstOrDefault() is { Way: < 1 }: s.Due = Tick + 1; return;
            case "cuckoo": Close(s); return;
            case "wolf": Bite(s, w); return;
            case "procession": Drum(s, w); return;
            case "plough": Tug(s, w); return;
            case "wheel" when Rolling != null: s.Due = Tick + 1; return;
        }
        var prey = Target(s);
        if (prey == null) { s.Due = Tick + 4; if (s.Hungry == 0) s.Hungry = Tick; return; }
        s.Hungry = 0; w = Width(s);
        var dir = Unit(prey.P - P); var focus = prey.P; var art = s.Skill;
        if (Begin(s, focus, dir, w) is not { } c) return;
        if (Choir && Tag(s.Id, "impact") && s.Count % 2 == 0) Sing(c, 0, w);
        Work Send(string kind, Vector2 at, int life) { var work = new Work(kind, at, dir, Tick, Tick + life, c); Works.Add(work); return work; }
        switch (s.Id)
        {
            case "mead":
                float speed = art.Flight / 60 * (1 + (float)Best("flight") / 100); bool three = s.Has("volley");
                for (int j = 0; j < (three ? 3 : 1); j++)
                {
                    float angle = Angle(dir) + (j == 0 ? 0 : j == 1 ? .5f : -.5f);
                    Shots.Add(new(P, Dir(angle) * speed, Math.Max(12, (int)MathF.Ceiling(Dist(P, focus) / speed)), c, null, three ? (float)s.Of("volley") / 100 : 1) { Lobbed = true });
                }
                Cue("jar-throw"); break;
            case "more":
                Works.RemoveAll(x => x.Kind == "more" && x.Phase == 0); Areas.RemoveAll(a => a.C?.Id == "more" && a.Kind == "altar");
                var stand = P + dir * Math.Min((float)s.Part("far"), Dist(P, focus)); if (!Terrain.Free(stand, .6f)) stand = focus;
                int lure = Frames(s.Part("lure")), burn = Burning(c);
                var her = Send("more", stand, lure + burn);
                her.Fire = new("altar", stand, art.Radius * w * (s.Has("slow") ? .75f : 1), Tick + lure, burn, c); Areas.Add(her.Fire);
                Cue("swarm"); break;
            case "palisade":
                void Row(Vector2 at, bool again) { var row = Send("palisade", at + dir * 1.1f, 600); row.Again = again; }
                Row(P, false); Repeat(c, at => Row(at, true)); Cue("fork"); break;
            case "ferry":
                float half = (float)s.Part("run") / 2;
                void Launch(bool again)
                {
                    var boat = Send("ferry", focus - dir * half, 600); boat.To = focus + dir * half; boat.Again = again;
                    boat.Fire = new("channel", boat.P, art.Width / 2 * w, Tick, Frames(2 * half / art.Flight + art.Lasts), c); Areas.Add(boat.Fire);
                }
                Launch(false); Repeat(c, _ => { Launch(true); Cue("ferry-pass"); }); Cue("ferry-pass"); break;
            case "wheel":
                Send("wheel", P + dir * .8f, 3600); Cue("wheel-roll"); break;
            case "aitvaras":
                var from = dashedFrom is { } d && Dist(d, P) < s.Part("near") ? d : P;
                var serpent = Send("aitvaras", from, 900); serpent.Dir = Unit(focus - from); serpent.To = focus + serpent.Dir * (float)s.Part("past");
                Cue("altar"); break;
            case "sash": Send("sash", P, Frames(art.Lasts)).Prey = prey; Cue("eye"); break;
            case "net":
                Works.RemoveAll(x => x.Kind == "net" && x.Phase < 2);
                var net = Send("net", P, 3600); net.To = focus;
                Repeat(c, _ => { foreach (var e in net.Held.ToArray()) Hit(e, c, After(s), false, true); });
                Cue("sweep"); break;
        }
    }

    void AdvanceWorks()
    {
        // The two that are always there.
        foreach (var s in Slots) if (s.Id is "cuckoo" or "wolf" && !Out(s.Id).Any()) Works.Add(new(s.Id, P, Vector2.UnitX, Tick, int.MaxValue) { Number = s.Id == "wolf" ? Tick + Frames(s.Part("howl")) : 0 });
        for (int i = Works.Count - 1; i >= 0; i--)
        {
            var w = Works[i];
            switch (w.Kind)
            {
                case "cuckoo": Circle(w, Held("cuckoo")!); break;
                case "wolf": Hunt(w, Held("wolf")!); break;
                case "grey": Pass(w); break;
                case "more": Lure(w); break;
                case "palisade": Rush(w); break;
                case "ferry": Drive(w); break;
                case "wheel": Trundle(w); break;
                case "aitvaras": Fly(w); break;
                case "sash": Weave(w); break;
                case "net": Haul(w); break;
                case "drummer": if (Dist(w.P, P) > w.C!.Slot.Part("lost")) { w.Done = true; Depart(w); } break;
                case "root": Mire(w); break;
            }
            if (w.Done || Tick >= w.Until) Works.RemoveAt(i);
        }
    }

    // THE MEAD BARREL. It flies over everyone, bursts, and whoever stands in the mead forgets the hero.
    void Spill(Shot q)
    {
        var c = q.C!; var s = c.Slot; float radius = s.Skill.Radius * Width(s) * (c.Has("slow") ? .75f : 1);
        Areas.Add(new("mead", q.P, radius, Tick, Frames(s.Skill.Lasts), c)); Show("spill", q.P, 36, size: radius / 3); Cue("mead-burst");
        var struck = Near(q.P, radius).OrderBy(e => Dist(q.P, e.P)).ToArray();
        foreach (var e in struck) if (c.Victims.Add(e.Id)) Hit(e, c, q.Power);
        if (struck.Length > 0) { Fledge(q, struck[0]); Fork(c, struck[0]); }
    }
    void Souse(Soldier e, Cast c)
    {
        if (e.Elite) return;
        if (e.Drunk <= Tick) e.Swing = Tick + 15 + e.Id % 20;
        e.Drunk = Tick + Frames(c.Slot.Part("sober")); e.Barrel = c;
    }
    // A drunk man staggers to his neighbour and beats him. The blow counts for the barrel.
    void Brawl(Soldier e)
    {
        var s = e.Barrel!.Slot; e.Wind = e.Rush = e.Leap = 0; e.Charging = false; Disturb(e);
        var foe = Closest(e.P, (float)s.Part("seek"), z => z != e); var way = foe == null ? Dir(e.Id * 2.4f + Tick * .02f) : Unit(foe.P - e.P);
        bool near = foe != null && Dist(foe.P, e.P) < 1.3f; e.Moving = false;
        if (!near && e.Pin <= Tick) Shuffle(e, way + Cross(way) * (MathF.Sin((Tick + e.Id * 37) * .09f) * .7f), foe == null ? .35f : .7f);
        e.Face = way;
        if (!near || Tick < e.Swing) return;
        e.Swing = Tick + Frames(s.Part("every")); e.Released = Tick; Show("hit-iron", foe!.P, 18);
        Damage(foe, s.Part("blow") * e.Barrel.Power, "physical", e.Barrel);
    }
    // One tick on foot towards a place of his own, at a share of his pace.
    void Shuffle(Soldier e, Vector2 to, float share)
    {
        foreach (var z in Mobs)
        {
            var gap = e.P - z.P; float r = gap.LengthSquared();
            if (z != e && r is > .0001f and < .9f) to += Unit(gap) * (.95f - MathF.Sqrt(r)) * 1.8f;
        }
        var prior = e.P; float slow = (e.Slow > Tick ? .3f : 0) + (e.Mired > Tick ? .5f : 0);
        e.P = Terrain.Slide(e.P, to / Math.Max(1, to.Length()) * (Pace(e) * share * (1 - Math.Min(.6f, slow)) / 60), .35f);
        e.Walk += Dist(prior, e.P); e.Moving = Dist(prior, e.P) > .004f;
    }

    // MORĖ. 0 she stands, 1 she falls. Her fire is an ordinary standing fire that begins three seconds after her.
    void Lure(Work w)
    {
        var s = w.C!.Slot;
        if (w.Phase == 1) return;
        foreach (var e in Near(w.P, (float)s.Part("call"))) if (!e.Elite) { e.Baited = Tick + 10; e.Bait = w.P; }
        if (Tick == w.Fire!.Start) Cue("more-burn");
        // A fed fire keeps her standing.
        w.Until = Math.Max(w.Until, w.Fire!.Until + 1);
        if (Tick < w.Fire.Until) return;
        w.Turn(1, Tick); w.Until = Tick + 130; Cue("wall-crash"); // Her ashes stay for a moment. They do nothing.
        foreach (var e in Near(w.P, w.Fire.Radius).ToArray()) Hit(e, w.C, Share(s, "fall"), false, true);
    }
    // An ordinary soldier goes for the straw woman as he would for the hero. His blow is aimed at her, but it hits the hero if he stands in it.
    void Worry(Soldier e)
    {
        var at = e.Bait; float d = Dist(e.P, at), range = Reach(e.Role); var a = e.D.Attack;
        if (Tick >= e.Ready && d <= range - .1f && Terrain.Sight(e.P, at))
        {
            e.Charging = e.Second = e.Moving = false; e.Fixed = true; e.Face = Unit(at - e.P);
            e.Aim = SpotAttack(e.Role) ? at : e.P + e.Face * (e.Role == "bow" ? 15 : range);
            e.Wind = Tick + Frames(a.Tell); e.Ready = Tick + Frames(a.Period); return;
        }
        if (e.Pin <= Tick) Shuffle(e, d < 1.3f ? Vector2.Zero : Unit(at - e.P), 1);
        e.Face = Unit(at - e.P);
    }

    // THE CUCKOO. Every call one hears cuts notches, and with the last call of a loop everyone who has some is struck (146).
    // A bird does not call faster than so many seconds after her last call ("least"). Whatever attack speed is left over then makes the blow harder.
    float Loop(Slot s) => (float)Math.Max(Interval(s), s.Part("calls") * s.Part("least"));
    void Circle(Work w, Slot s)
    {
        int calls = (int)s.Part("calls"); w.Way += (float)Math.Min((1 - w.Way) / Math.Max(1, s.Due - Tick), 1 / (60 * calls * s.Part("least")));
        var was = w.P; w.P = P + Dir(w.Way * MathF.Tau) * s.Skill.Reach; w.Dir = w.P - was;
        if (w.Number >= calls || w.Way * calls < w.Number + 1) return;
        w.Number++; w.Since = Tick; Show("cuckoo-call", w.P, 28); Cue("cuckoo-call");
        foreach (var e in Near(w.P, s.Skill.Radius * Width(s))) { e.Notches = Math.Min(calls, e.Notches + 1); Show("notch", e.P, 20); }
        // Her call has two beats, and the ring on the ground shows both.
        var at = w.P; Later(24, () => Show("cuckoo-call", at, 28));
    }
    void Close(Slot s)
    {
        if (Out("cuckoo").FirstOrDefault() is { } bird) { bird.Way = 0; bird.Number = 0; }
        s.Due = Tick + Frames(Interval(s)); double spare = Loop(s) / Interval(s);
        var cut = Mobs.Where(e => e.Alive && e.Notches > 0).ToArray(); if (cut.Length == 0) return;
        if (Begin(s, P, Face, Width(s), true) is not { } c) return; // Banked: the notches stay for the next loop.
        Cue("spirit-strike");
        foreach (var e in cut) { int n = e.Notches; e.Notches = 0; Show("eye", e.P, 48); Hit(e, c, n * (1 + (n - 1) * s.Part("more") / 100) * spare); }
    }

    // THE IRON WOLF. 0 he runs, 1 he bites, 2 he howls. Number: when he howls next.
    // He and his pack go round trees, huts and deep water like everyone else, and never leave the forest (151). Nav always leads to the hero, so they have two fields of their own.
    const float Paws = .35f;
    readonly Terrain hunt = new(), trail = new();
    static void Lope(Work w, Vector2 to, float step)
    {
        var prior = w.P; w.P = Terrain.Slide(w.P, Unit(to - w.P) * Math.Min(step, Dist(to, w.P)), Paws);
        float gone = Dist(prior, w.P); w.Way += gone; if (gone > .001f) w.Dir = Unit(w.P - prior);
    }
    void Hunt(Work w, Slot s)
    {
        if (!Terrain.Free(w.P, .3f) || Dist(w.P, P) > 40) w.P = P;
        if (w.Phase == 2)
        {
            if (Tick - w.Since == 20) Pack(w, s);
            if (Tick - w.Since >= 50) w.Turn(0, Tick);
            return;
        }
        if (w.Phase == 1 && Tick - w.Since >= 12) w.Turn(0, Tick);
        if (Tick >= w.Number && Near(P, 11).Take((int)s.Part("least")).Count() == (int)s.Part("least"))
        {
            // He looks the way the hero last walked, and the pack will run that way.
            w.Dir = Face; w.Turn(2, Tick); w.Number = Tick + Frames(s.Part("howl") * Interval(s) / s.Skill.Period); Cue("wolf-howl"); return;
        }
        float range = s.Skill.Reach;
        if (w.Prey is not { Alive: true } || Dist(w.Prey.P, P) > range + 3)
        {
            w.Prey = null; var near = Near(P, range).ToArray();
            if (near.Length > 0)
            {
                // Whoever stands behind a long way round comes last, marksmen too.
                hunt.Fill(w.P);
                w.Prey = near.Where(e => hunt.Steps(e.P) < int.MaxValue).OrderBy(e => hunt.Steps(e.P) > s.Part("detour") ? 1 : 0).ThenBy(e => e.Role is "bow" or "priest" ? 0 : 1).ThenBy(e => hunt.Steps(e.P)).FirstOrDefault();
            }
        }
        var goal = P; float stop = 1.2f;
        if (w.Prey != null) { goal = w.Prey.P; stop = .9f; }
        else foreach (var heel in new[] { P + Cross(Face) * 1.7f, P - Cross(Face) * 1.7f }) if (Terrain.Sight(P, heel, Paws) && Terrain.Free(heel, Paws)) { goal = heel; stop = .3f; break; }
        float gap = Dist(goal, w.P), step = (float)s.Part("pace") / 60 * (w.Prey == null && gap < 4 ? .6f : 1);
        if (Terrain.Sight(w.P, goal, .1f)) step = Math.Min(step, gap - stop);
        if (step < .01f) { w.To = w.P; if (w.Prey != null) w.Dir = Unit(goal - w.P); return; }
        w.To = goal; hunt.Fill(goal); Lope(w, hunt.Towards(w.P, goal), step);
    }
    void Bite(Slot s, float wide)
    {
        if (Out("wolf").FirstOrDefault() is not { Phase: < 2 } w || w.Prey is not { Alive: true } prey || Dist(prey.P, w.P) > 1.3f || !Terrain.Sight(w.P, prey.P, .1f)) { s.Due = Tick + 2; return; }
        if (Begin(s, prey.P, w.Dir, wide, true) is not { } c) return;
        c.Origin = w.P; w.Turn(1, Tick); Cue("spear");
        var struck = Near(prey.P, s.Skill.Radius * wide).Where(e => e != prey).OrderBy(e => Dist(e.P, prey.P)).Take(s.Skill.Targets - 1).Prepend(prey).ToArray();
        foreach (var e in struck) Hit(e, c, First(c));
        Repeat(c, _ => { foreach (var e in struck) Hit(e, c, After(s), false, true); });
        if (Choir && s.Count % 4 == 0) Sing(c, 0, wide);
    }
    void Pack(Work wolf, Slot s)
    {
        var c = new Cast(s, ++castId, P, Power(s)); int n = (int)s.Part("pack"); var dir = wolf.Dir; var side = Cross(dir); HashSet<int> met = [];
        const float behind = 8; float run = (float)s.Part("packRun"); double detour = s.Part("detour");
        // Way round something solid takes longer. Whoever arrives fades out by himself.
        int life = Frames(1.4 * run / s.Part("packPace"));
        bool Open(Vector2 at) => Terrain.Free(at, Paws) && Nav.Steps(at) <= detour;
        // From behind the hero to a place ahead of him, as far as the forest allows.
        Nav.Fill(P); var goal = Terrain.Slide(P, dir * (run - behind), Paws);
        for (float far = run - behind; far > 4; far--) if (Open(P + dir * far)) { goal = P + dir * far; break; }
        for (int i = 0; i < n; i++)
        {
            var lane = side * ((i - (n - 1) / 2f) * 1.7f); var start = Terrain.Slide(P, lane, Paws);
            for (float back = behind + i % 2 * 1.3f; back > 0; back--) if (Open(P - dir * back + lane)) { start = P - dir * back + lane; break; }
            Works.Add(new("grey", start, dir, Tick, Tick + life, c) { Met = met, Number = i, From = goal, To = Open(goal + lane) ? goal + lane : goal });
        }
    }
    // Every enemy is struck once by the whole pack. To: where his own lane ends. From: where the whole pack is going. Since: when something solid last stood before him.
    void Pass(Work w)
    {
        var s = w.C!.Slot; float step = (float)s.Part("packPace") / 60; var to = w.To;
        if (!Terrain.Sight(w.P, to, Paws))
        {
            if (!Terrain.Sight(w.P, w.P + Unit(to - w.P) * 2.5f, Paws)) w.Since = Tick;
            if (w.Since > w.Start && Tick - w.Since < 12) { trail.Fill(w.From); to = trail.Towards(w.P, w.From); }
        }
        Lope(w, to, step); w.C.Origin = w.P; if (Dist(w.P, w.To) < step * 14) w.Until = Math.Min(w.Until, Tick + 14);
        foreach (var e in Near(w.P, (float)s.Part("lane") * Width(s)).ToArray()) if (w.Met.Add(e.Id)) Hit(e, w.C, Share(s, "packRaw"), false);
    }

    // THE PALISADE. 0 the stakes rise, 1 they rush, 2 they fall apart.
    void Rush(Work w)
    {
        var c = w.C!; var s = c.Slot;
        if (w.Phase == 0) { if (Tick - w.Since >= 8) w.Turn(1, Tick); return; }
        if (w.Phase == 2) return;
        float step = s.Skill.Flight / 60, half = s.Skill.Width / 2 * Width(s); var side = Cross(w.Dir); w.Way += step; w.P += w.Dir * step;
        foreach (var e in Near(w.P, half + 1.2f).ToArray())
        {
            var v = e.P - w.P; float along = Vector2.Dot(v, w.Dir), across = Vector2.Dot(v, side);
            if (Math.Abs(across) > half + .3f || along is < -.7f or > .9f || !w.Met.Add(e.Id)) continue;
            Hit(e, c, w.Again ? After(s) : First(c), !w.Again, w.Again);
            if (e.Alive && !e.Elite) w.Held.Add(e);
        }
        foreach (var e in w.Held.ToArray())
        {
            if (!e.Alive) { w.Held.Remove(e); continue; }
            e.Caught = Tick + 2; var next = e.P + w.Dir * step;
            if (Terrain.Free(next, .35f)) { e.P = next; continue; }
            // Something solid stands behind him.
            w.Held.Remove(e); int hold = Frames(s.Part("hold"));
            Works.Add(new("stake", e.P, w.Dir, Tick, Tick + hold, c) { Prey = e }); Show("shatter", e.P); Cue("wall-crash");
            Damage(e, s.Part("pin") * c.Power, c.Has("bolt") ? "lightning" : c.Has("frost") ? "cold" : "physical", c); if (e.Alive) Pin(e, hold); Crush(e, c);
        }
        if (w.Way < s.Skill.Reach + (c.Has("ram") ? (float)c.Of("ram") : 0) + Thrust && Terrain.Free(w.P + w.Dir * .5f, .2f)) return;
        foreach (var e in w.Held) Force(e, (int)s.Part("spill"));
        w.Turn(2, Tick); w.Until = Tick + 24;
    }

    // THE BLACK FERRY. One pass along the line it was given. The dark water stays behind it.
    void Drive(Work w)
    {
        var c = w.C!; var s = c.Slot; float step = s.Skill.Flight / 60, half = s.Skill.Width / 2 * Width(s); var side = Cross(w.Dir);
        w.P += w.Dir * step; w.Way += step; w.Fire!.End = w.P;
        foreach (var e in Near(w.P, half + 1.6f).ToArray())
        {
            var v = e.P - w.P; float across = Vector2.Dot(v, side);
            if (Math.Abs(across) > half || Math.Abs(Vector2.Dot(v, w.Dir)) > 1.7f || !w.Met.Add(e.Id)) continue;
            if (w.Number == 0 || Tick - w.Since >= 9) { w.Number = 1; w.Since = Tick; Show("boat-impact", w.P + w.Dir * 1.6f, 30, Angle(w.Dir)); }
            Hit(e, c, w.Again ? After(s) : First(c), !w.Again, w.Again);
            if (e.Alive) Push(e, side * (across == 0 ? e.Id % 2 * 2 - 1 : Math.Sign(across)), s.Skill.Push + (c.Has("ram") ? (float)c.Of("ram") : 0), c);
        }
        if (w.Way >= Dist(w.From, w.To)) w.Done = true;
    }

    // THE MIDSUMMER WHEEL. One at a time: it rolls its way, falls and burns down, and only then the next one comes. A dash into it sets it going again at once.
    // Aftershock sends no second wheel (139). It strikes once more around the place where this one falls. 0 it rolls, 1 it lies and burns, 2 it is getting up after a dash.
    Work? Rolling => Out("wheel").FirstOrDefault();
    void Trundle(Work w)
    {
        var c = w.C!; var s = c.Slot; float wide = Width(s);
        if (w.Phase == 1)
        {
            // Number: which of the twelve steps of its burning it has reached. From "whole" on it breaks apart, and a dash can no longer set it going.
            w.Until = w.Fire!.Until; int since = w.Since + 18; w.Number = Math.Clamp((Tick - since) * 12 / Math.Max(1, w.Until - since), w.Number, 11);
            if (Tick >= w.Until) { Show("ash", w.P, 40); return; }
            if (w.Number >= s.Part("whole") || Tick >= DashEnd || Tick - w.Since < 20 || Dist(P, w.P) > s.Part("kick")) return;
            Areas.Remove(w.Fire); w.Fire = null; w.Dir = DashDir; w.Met.Clear(); w.Way = 0; w.Turn(2, Tick); w.Until = Tick + 3600; Cue("dash"); return;
        }
        if (w.Phase == 2) { if (Tick - w.Since >= 24) { w.Turn(0, Tick); Cue("wheel-roll"); } return; }
        float step = s.Skill.Flight / 60; var next = w.P + w.Dir * step; bool open = Terrain.Free(next, .4f);
        // It rolls round a tree instead of falling at its foot.
        for (int i = 0; i < 8 && !open; i++)
        {
            var bent = Dir(Angle(w.Dir) + (i / 2 + 1) * .35f * (i % 2 == 0 ? 1 : -1));
            if (Terrain.Free(w.P + bent * step, .4f)) { w.Dir = bent; next = w.P + bent * step; open = true; }
        }
        if (open)
        {
            int marks = (int)(w.Way / .9f); w.P = next; w.Way += step;
            if ((int)(w.Way / .9f) > marks) Areas.Add(new("cinders", w.P, .8f * wide, Tick, Frames(s.Part("trackLasts")), c));
            foreach (var e in Near(w.P, (float)s.Part("wide") * wide).ToArray()) if (w.Met.Add(e.Id)) Hit(e, c, First(c));
        }
        if (open && w.Way < s.Part("run")) return;
        w.Fire = new("altar", w.P, s.Skill.Radius * wide * (c.Has("slow") ? .75f : 1), Tick + 18, Round(Burning(c) * Interval(s) / s.Skill.Period), c); Areas.Add(w.Fire); // A faster weapon burns down sooner.
        w.Turn(1, Tick); w.Number = 0; w.Until = w.Fire.Until; Cue("wheel-fall");
        c.Origin = w.P; Repeat(c, at => { Show("dust", at); Cue("wall-crash"); foreach (var e in Near(at, s.Skill.Radius * wide).ToArray()) Hit(e, c, After(s), false, true); });
    }

    // THE PROCESSION. A beat every five steps. The drummers strike in turn, odd and even. Since: when one last struck.
    void Drum(Slot s, float wide)
    {
        if (afoot - s.Paced < s.Part("stride") * Interval(s) / s.Skill.Period) { s.Due = Tick + 1; return; }
        if (Begin(s, P, Face, wide, true) is not { } c) return;
        float radius = s.Skill.Radius * wide * (s.Has("slow") ? .75f : 1); var before = s.Previous; s.Previous = P;
        void Beat(Vector2 at, double share, bool own)
        {
            Show("echo", at, 28, size: radius / 2.4f);
            foreach (var e in Near(at, radius).ToArray())
            {
                if (Is("singer")) Voice(e, c, 1, own);
                Hit(e, c, share, own);
            }
        }
        var struck = Out("drummer").Where(d => d.Number % 2 == s.Count % 2 && Tick - d.Start >= Frames(s.Part("rise"))).ToArray();
        void All(double share) { foreach (var d in struck) { d.Since = Tick; Beat(d.P, share, false); } }
        var here = P; Beat(here, 1, true); All(1); Cue("drum");
        if (s.Has("aidas")) Later(24, () => { double again = .625 * s.Of("aidas") / 100; Beat(here, again, false); All(again); });
        if (s.Has("choir") && before is { } prior) { Beat(prior, .45 * s.Of("choir") / 100, false); Show("shade", prior, 80); }
        // The ninth takes the place of the oldest and his turn.
        int number = Out("drummer").Count();
        if (number >= s.Skill.Most) { var oldest = Out("drummer").MinBy(d => d.Start)!; number = oldest.Number; Works.Remove(oldest); Depart(oldest); }
        else number = Enumerable.Range(0, s.Skill.Most).First(n => Out("drummer").All(d => d.Number != n));
        Works.Add(new("drummer", P, Left ? -Vector2.UnitX : Vector2.UnitX, Tick, int.MaxValue, c) { Number = number, Since = Tick - 100 });
    }

    // Only a picture: the drummer sinks back into the ground.
    void Depart(Work w) => Show("depart", w.P, 30, w.Dir.X < 0 ? MathF.PI : 0, w.Number % 3);

    // AITVARAS. Nothing burns on the ground: whoever he passes is struck and carries the fire himself. 0 he coils where the last dash began, 1 he shoots out, 2 he turns, 3 he comes back to the hero with what he stole.
    void Fly(Work w)
    {
        var c = w.C!; var s = c.Slot; int age = Tick - w.Since; float step = s.Skill.Flight / 60;
        if (w.Phase is 0 or 2)
        {
            if (age < (w.Phase == 0 ? 14 : 16)) return;
            if (w.Phase == 2) { w.Dir = Unit(P - w.P); w.Met.Clear(); }
            w.Turn(w.Phase + 1, Tick); return;
        }
        if (w.Phase == 3) w.Dir = Unit(P - w.P);
        w.P += w.Dir * step; w.Way += step;
        foreach (var e in Near(w.P, s.Skill.Width / 2 * Width(s) * (c.Has("slow") ? .75f : 1)).ToArray()) if (w.Met.Add(e.Id)) Hit(e, c, w.Phase == 1 ? 1 : s.Part("back"), w.Phase == 1);
        if (w.Phase == 1) { if (Dist(w.P, w.To) <= step || w.Way > 40) w.Turn(2, Tick); return; }
        foreach (var d in Drops) if (d.Kind is "acorn" or "amber" && Dist(d.P, w.P) < s.Part("gather")) d.Flying = true;
        if (Dist(w.P, P) < 1 || age > 240) w.Done = true;
    }

    // LAUMĖ'S SASH. 0 it hangs between the hero and the strongest, 1 it has snapped. Held: whom it has brushed.
    void Weave(Work w)
    {
        if (w.Phase == 1) return;
        var c = w.C!; var s = c.Slot; float reach = Range(s);
        if (w.Prey is not { Alive: true }) w.Prey = Near(P, reach + 2).Where(e => Terrain.Sight(P, e.P)).MaxBy(e => e.Hp);
        if (w.Prey is not { } prey) { w.Done = true; return; }
        w.P = prey.P; w.Dir = Unit(prey.P - P);
        foreach (var e in Near(P, Dist(P, prey.P) + 1).ToArray())
        {
            if (w.Held.Count >= s.Skill.Targets) break;
            if (e == prey || Segment(e.P, P, prey.P) > s.Skill.Width / 2 * Width(s) || !w.Met.Add(e.Id)) continue;
            w.Held.Add(e); if (Is("singer")) Voice(e, c, 1, false);
            Hit(e, c, Share(s, "brush"), false);
        }
        if (Tick < w.Until - 1 && Dist(P, prey.P) <= reach + s.Part("slack")) return;
        w.Turn(1, Tick); w.Until = Tick + 28; Cue("spirit-strike");
        Hit(prey, c, 1 + w.Held.Count * s.Part("more") / 100);
        foreach (var e in w.Held.Where(e => e.Alive)) { Damage(e, s.Part("snap") * c.Power, "spirit", c); Force(e, s.Skill.Stagger); }
    }

    // THE FISHER'S NET. 0 it flies, 1 it holds them, 2 it is torn. Prey: a heavy one who holds it fast. Way: how far it was dragged.
    void Haul(Work w)
    {
        var c = w.C!; var s = c.Slot; int age = Tick - w.Since;
        if (w.Phase == 2) return;
        if (w.Phase == 0)
        {
            int flight = Frames(s.Part("throw")); w.P = Vector2.Lerp(w.From, w.To, Math.Min(1, age / (float)flight)); if (age < flight) return;
            w.P = w.To; w.Turn(1, Tick); w.Until = Tick + Frames(s.Skill.Lasts) + 1;
            foreach (var e in Near(w.P, s.Skill.Radius * Width(s)).OrderBy(e => Dist(e.P, w.P)).ToArray())
            {
                Hit(e, c, First(c)); if (!e.Alive) continue;
                if (e.Elite) w.Prey ??= e;
                w.Held.Add(e);
            }
            if (w.Held.Count == 0) { w.Turn(2, Tick); w.Until = Tick + 30; }
            return;
        }
        w.Held.RemoveAll(e => !e.Alive); if (w.Prey is { Alive: false }) w.Prey = null;
        float gap = Dist(P, w.P), rope = (float)s.Part("rope");
        if (w.Prey != null) w.P = w.Prey.P;
        else if (gap > rope)
        {
            var pull = Unit(P - w.P) * Math.Min((float)s.Part("pull"), gap - rope); w.P += pull; w.Way += pull.Length();
            foreach (var e in w.Held) if (!e.Elite) e.P = Terrain.Slide(e.P, pull, .35f);
        }
        foreach (var e in w.Held) { if (e.Elite) e.Mired = Tick + 3; else e.Caught = Tick + 3; }
        if (age % 30 == 29) foreach (var e in w.Held.ToArray()) Hit(e, c, Share(s, "drag") / 2, false, true);
        if (w.Held.Count > 0 && Tick < w.Until - 1 && w.Way < s.Part("haul") && gap < rope + s.Part("slack")) return;
        foreach (var e in w.Held.ToArray())
        {
            if (!e.Alive) continue;
            Hit(e, c, Share(s, "tear"), false, true); Force(e, 60);
            if (e.Alive && c.Has("ram")) Push(e, Unit(e.P - P), (float)c.Of("ram"), c);
        }
        w.Turn(2, Tick); w.Until = Tick + 30; Cue("net-tear");
    }

    // ŽEMYNA'S PLOUGH. A root every step and a half, and every fourth is missing. Dashes leave none.
    void Sow(float way)
    {
        if (Held("plough") is not { } s || (sown += way) < s.Part("step")) return;
        sown = 0; if (++roots % (int)s.Part("gap") == 0) return;
        Works.Add(new("root", P, Face, Tick, Tick + Frames(s.Skill.Lasts)) { Number = roots });
    }
    bool Rooted(Soldier e, Slot s, float wide) => Works.Any(w => w.Kind == "root" && Tick - w.Start >= Frames(s.Part("grow")) && Dist(w.P, e.P) <= s.Skill.Radius * wide);
    void Mire(Work w)
    {
        if (Tick % 6 != w.Number % 6 || Held("plough") is not { } s || Tick - w.Start < Frames(s.Part("grow"))) return;
        foreach (var e in Near(w.P, s.Skill.Radius * Width(s))) e.Mired = Tick + 12;
    }
    void Tug(Slot s, float wide)
    {
        var caught = Mobs.Where(e => e.Alive && Rooted(e, s, wide)).ToArray(); if (caught.Length == 0) { s.Due = Tick + 6; return; }
        if (Begin(s, caught[0].P, Face, wide, true) is not { } c) return;
        foreach (var e in caught) { Hit(e, c); if (e.Alive) Poison(e, c); }
    }
}
