using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;
public sealed partial class Run
{
    (Cast c, int until, double power)? bank;
    public float Width(Slot s) => (Stats.Area + (float)(Wider + s.Swell)) * .01f * (s.Has("widen") ? 1 + (float)s.Of("widen") / 100 : s.Has("focus") ? .65f : 1);
    public double Interval(Slot s) => (s.Interval * (Is("hunt", 0) && s.Id == "bow" ? 1.2 : 1) + (N("18") && Tag(s.Id, "melee") ? .35 : 0)) * 100 / Stats.Speed;
    // What a support does to the damage of its weapon, always.
    static double Weight(string id, int rank) => Links[id].Power * (Links[id].Climb is { Damage: true } ? 1 + Links[id].At(rank) / 100 : 1);
    public double Power(Slot s)
    {
        double mult = 1 + (T.WeaponUpgradePct * Room + BonusPower) / 100d;
        foreach (var k in s.Links) mult *= Weight(k, s.Rank(k));
        if (Is("keeper") && !Tag(s.Id, "minion") && !Born(s.Id, "swarm")) mult *= .85;
        if (Is("smith", 0) && Tag(s.Id, "melee")) mult *= .9;
        if (Choir && Tag(s.Id, "impact") && !Tag(s.Id, "wave")) mult *= .7;
        return mult;
    }
    float Range(Slot s)
    {
        bool wave = Tag(s.Id, "wave");
        // Ilgesys costs reach. Waves pay for it where they start, fires and jars with their radius.
        float cost = Tag(s.Id, "hex") && s.Has("slow") ? 2 : 0;
        float range = s.Skill.Reach + (s.Id == "fork" && Is("farmer", 0) ? 4 - Slots.Count : 0);
        return Far(s, wave || s.Id is "hammer" or "sweep" ? range * Width(s) : range - cost, wave);
    }
    // Only for the pictures: will this weapon strike within so many ticks if nothing changes? The hero then raises it in time.
    public bool Poised(Slot s, int ticks) => s.Due > Tick && s.Due - Tick <= ticks && !(Tag(s.Id, "minion") && Colony(s) >= BeeCap(s))
        && Closest(P, Range(s) + .3f, z => Terrain.Sight(P, z.P)) != null;
    // Where this weapon would strike now. The hero turns that way while raising it. Null when nobody is in reach.
    public Vector2? Aiming(Slot s) => Target(s) is { } to ? Toward(s, to) : null;
    Soldier? Target(Slot s)
    {
        string k = s.Id; float range = Range(s);
        var nearest = Closest(P, range + .3f, z => Terrain.Sight(P, z.P));
        if (nearest == null) return null;
        if (Fact(k, "seeks") || s.Has("homing")) nearest = Closest(P, range, z => z.Mark > Tick && Terrain.Sight(P, z.P)) ?? nearest;
        if (k is "eye" or "omen") nearest = Near(P, range + .3f).Where(z => Terrain.Sight(P, z.P)).MaxBy(z => z.Hp) ?? nearest;
        if (Fact(k, "strongest")) nearest = Near(P, range + .3f).Where(z => Terrain.Sight(P, z.P)).MaxBy(z => z.Hp) ?? nearest;
        if (k is "altar" or "jar" or "sweep" || Fact(k, "crowd")) nearest = Near(P, range + .3f).Where(z => Terrain.Sight(P, z.P)).MaxBy(z => Near(z.P, 2.7f).Count()) ?? nearest;
        return nearest;
    }
    Vector2 Toward(Slot s, Soldier target)
    {
        float range = Range(s);
        return s.Id == "spear" && Moving && Near(P, range).Any(z => Segment(z.P, P, P + Face * range) < .68f) ? Face : Unit(target.P - P);
    }
    void Use(Slot s)
    {
        if (s.Joined) { UseJoined(s); return; }
        string k = s.Id; float w = Width(s), range = Range(s);
        bool has(string link) => s.Has(link);
        bool melee = Tag(k, "melee"), impact = Tag(k, "impact"), wave = Tag(k, "wave"), minion = Tag(k, "minion");
        if (minion && Colony(s) >= BeeCap(s)) { s.Due = Tick + 10; return; }
        s.Swell = Starved(s);
        var nearest = Target(s);
        if (nearest == null) { s.Due = Tick + 4; if (s.Hungry == 0) s.Hungry = Tick; return; }
        // With more area it may just have found somebody, so the reach is measured again.
        s.Hungry = 0; w = Width(s); range = Range(s);
        var origin = P; var focus = nearest.P; var dir = Toward(s, nearest);
        if (Begin(s, focus, dir, w) is not { } c) return;
        if (melee)
        {
            Melee(c, origin, dir, range, 1, false);
            Repeat(c, at => Melee(c, at, dir, range, After(s), true));
            Cue(k);
        }
        if (wave || impact && Choir && s.Count % 2 == 0) Sing(c, range, w);
        if (Fact(k, "hearth"))
        {
            int cap = Is("priest", 0) || Is("priest", 2) ? 1 : s.Skill.Most;
            // The fires of a joined weapon have a limit of their own.
            if (Areas.Count(x => x.Kind == "altar" && !x.C!.Slot.Joined) >= cap) { var old = Areas.First(x => x.Kind == "altar" && !x.C!.Slot.Joined); Areas.Remove(old); Quench(old); }
            int life = Frames(s.Skill.Lasts) + (Is("priest", 0) ? 120 : 0) - (has("guest") ? Frames(T.Hearth.GuestCost) : 0);
            if (has("embers")) life = Round(life * T.Hearth.EmberLife);
            Areas.Add(new("altar", Is("priest", 2) ? P : focus, (Is("priest", 2) ? 2 : s.Skill.Radius) * w * (has("slow") ? .75f : 1), Tick, life, c));
            Cue("altar");
        }
        if (minion)
        {
            int extra = Is("keeper") ? (nearest.Poison.Count > 0 ? 1 : 0) + (nearest.Burn > Tick ? 1 : 0) + (nearest.Bleed > Tick ? 1 : 0) : 0;
            var fire = Areas.Where(z => z.Kind == "altar").MinBy(z => Dist(z.P, P));
            var pos = Is("keeper", 1) && fire != null ? fire.P : P;
            int life = Frames(s.Skill.Lasts) - (has("wax") ? 60 : 0) - (has("heir") ? 60 : 0) + (Is("keeper", 1) ? fire == null ? -60 : 120 : 0);
            Hatch(c, pos, s.Skill.Sends + extra + (has("hive") ? (int)s.Of("hive") : 0) - (N("44") ? 1 : 0), life); Cue("swarm");
        }
        if (k is "eye" or "omen")
        {
            int others = has("stare") ? 0 : s.Skill.Targets - 1 + (k == "omen" && Is("seer", 0) ? 2 : 0);
            var pack = new[] { nearest }.Concat(Near(focus, s.Skill.Radius * w).Where(z => z != nearest).OrderBy(z => Dist(focus, z.P)).Take(others)).ToArray();
            foreach (var z in pack) { Show(k, z.P, 48); Hit(z, c); }
            Cue(k);
        }
        if (k is "bow" or "jar")
        {
            int count = has("volley") ? 3 : 1;
            for (int j = 0; j < count; j++)
            {
                float angle = Angle(dir) + (j == 0 ? 0 : j == 1 ? .314f : -.314f);
                float speed = s.Skill.Flight / 60 * (1 + (float)Best("flight") / 100) * (has("homing") ? .8f : 1);
                Shots.Add(new(P, Dir(angle) * speed, has("orbit") ? Frames(s.Of("orbit")) : (int)MathF.Ceiling((k == "jar" ? Dist(P, focus) : range) / speed), c, null, (count == 3 ? (float)s.Of("volley") / 100 : 1) * (has("return") ? .85f : 1)));
            }
            Cue(k == "jar" ? "jar-throw" : k);
        }
    }
    // What every use brings along, whatever the weapon then does. Null when Tyla has banked this use. Quiet: the hero himself does not strike, so he neither turns nor swings.
    Cast? Begin(Slot s, Vector2 focus, Vector2 dir, float w, bool quiet = false)
    {
        string k = s.Id; bool has(string link) => s.Has(link);
        Primary++; s.Count++;
        s.Due = Tick + Frames(Interval(s));
        if (!quiet)
        {
            CastTick = Tick; Weapon = k; CastDir = s.Aim = dir; s.Cast = Tick;
            if (Math.Abs(dir.X) > .1) Left = dir.X < 0;
        }
        var c = new Cast(s, ++castId, P, Power(s)); Ready(c);
        if (Is("rider") && Born(k, "spear") && Momentum >= (Is("rider", 0) ? 4 : 6)) { c.Primed = true; Momentum = 0; }
        if (has("silence"))
        {
            if (s.Count % 3 == 0) { Show("store", P); return null; }
            if (s.Count > 1 && s.Count % 3 == 1) { c.Power *= 1 + s.Of("silence") / 100; Show("banked-hit", P); }
        }
        if (has("blood"))
        {
            int price = Round(MaxHp * T.Blood.Price / 100 * (N("58") ? 2 : 1));
            bool able = Hp >= MaxHp * T.Blood.Floor / 100; // Below a third neither health nor a bee buys anything (decision 93).
            if (able && N("58") && Bees.Count > 0) { LoseBee(Bees[0], true); c.Power *= 1 + s.Of("blood") / 100; }
            else if (Hp - price >= MaxHp * T.Blood.Floor / 100) { Hp -= price; c.Power *= 1 + s.Of("blood") / 100; Show("price", P); }
        }
        if (has("rain")) { Show("rain", focus, 42); foreach (var z in Near(focus, 2.75f * w)) Wet(z); }
        if (has("haste")) Show("speed", P, 16);
        return c;
    }
    // Call and answer. With Wrong Choir a heavy weapon sings too, at half strength.
    void Sing(Cast c, float range, float w)
    {
        var s = c.Slot; string k = s.Id; bool wave = Tag(k, "wave"); var origin = P; bool has(string link) => s.Has(link);
        float r = (wave ? range : Far(s, Arts["song"].Reach * w, true)) + (N("00") && firstWave++ == 0 ? 2 : 0) - (has("slow") ? 2 : 0);
        double mult = wave ? 1 : .5;
        var at = N("08") ? priorAnswer ?? origin : origin;
        var call = Front(c, at, 0, r, mult * (Is("singer", 0) && k == "song" ? 1.6 : 1));
        if (k == "drum" || Level >= 2 || !wave) Later(60, () =>
        {
            // A Choir of One: a call that has met a single man leaves the answer with him.
            var from = Known("lone") != null && call.Seen.Count == 1 ? call.Man!.P : P;
            priorAnswer = from; Front(c, from, 1, r, Is("singer", 0) && k == "song" ? 0 : mult);
        });
        if (has("aidas")) Later(Frames(r / (wave ? s.Skill.Flight : 4)), () => Front(c, at, -1, r, mult * .625 * s.Of("aidas") / 100));
        if (has("choir") && s.Previous is { } prior) { Front(c, prior, 2, r, mult * .45 * s.Of("choir") / 100); Show("shade", prior, 80); }
        if (k == "drum") Repeat(c, q => Front(c, q, 2, r, After(s)));
        s.Previous = at;
    }
    double After(Slot s) => (s.Has("after") ? s.Of("after") : 60) / 100 + (N("14") && s.Has("after") || Is("smith", 0) ? .2 : 0);
    void Repeat(Cast c, Action<Vector2> callback)
    {
        if (!c.Has("after") && !N("14")) return;
        if (c.Has("toll")) { bank = (c, Tick + 240, c.Slot.Skill.Raw * After(c.Slot) * c.Of("toll") / 100 * c.Power); Show("store", c.Origin); return; }
        Later(36, () => callback(c.Origin));
    }
    void Melee(Cast c, Vector2 at, Vector2 dir, float reach, double mult, bool after)
    {
        var k = c.Id; var edge = at + dir * reach; bool thrust = k is "spear" or "fork";
        Show(k + (after ? "-after" : ""), at, 32, Angle(dir), reach / Arts[k].Reach);
        if (N("14")) mult *= after ? 1 : .75;
        float width = Width(c.Slot) * (k == "fork" && Is("farmer", 1) ? .55f : c.Slot.Skill.Width / 2);
        int most = c.Slot.Skill.Targets;
        int n = k == "spear" ? most - (Is("rider", 0) ? 1 : 0) : k == "fork" ? (Is("farmer", 1) ? 1 : most + (Is("farmer") && Mastery == -1 ? 4 - Slots.Count : 0)) : 100;
        var picked = Near(at, reach + .38f).Where(e => (thrust ? Segment(e.P, at, edge) <= width : Vector2.Dot(Unit(e.P - at), dir) >= MathF.Cos(c.Slot.Skill.Arc / 2 * MathF.PI / 180)) && Terrain.Sight(at, e.P)).OrderBy(e => Dist(at, e.P)).Take(n).ToArray();
        foreach (var e in picked)
        {
            bool stopped = thrust && Guards(e, at);
            Hit(e, c, mult, !after, after); if (stopped) break;
        }
    }
    Wave Front(Cast c, Vector2 p, int voice, float size, double power)
    {
        power *= Audience(p, size);
        var front = new Wave(p, c, voice, size, (Tag(c.Id, "wave") ? c.Slot.Skill.Flight : 4) * (voice < 0 && N("05") ? 1.2f : 1), power); Waves.Add(front);
        if (c.Id == "drum") Cue("drum"); else Cue("v" + ((Primary + (voice == 1 ? 2 : 0)) % 6));
        Show(c.Id == "drum" ? "beat" : voice == 0 ? "call" : voice < 0 ? "return" : "answer", p, 56);
        return front;
    }
    // Darnumas: one full blow and what the two weaker ones lost.
    const double CrossBonus = 1.4;
    void CrossHit(Soldier e, Cast c, double share)
    {
        c.Crosses++; Chains++; Show(c.Has("darna") ? "darnumas" : "knot", e.P, 38); Cue("crossing");
        // Whoever was just stopped by a front takes the damage of a crossing, but it does not stop him again.
        bool free = e.Steady <= Tick;
        if (e.Boss) Force(e, 25);
        else if (free && c.Has("confuse")) { e.Confuse = Tick + 120; Show("discord", e.P); }
        else if (free) { e.Stunned = Math.Max(e.Stunned, Tick + (N("03") ? 42 : 30)); Dazed(e, c.Id); e.Wind = 0; }
        if (N("02") && c.Crosses == 1) Mark(e);
        if (Is("singer", 1) && Closest(e.P, 4, z => z != e) is { } n) Mark(n);
        if (N("07") && c.Crosses == 1 && free) Force(e, 50);
        if (N("09") && Closest(e.P, 5, z => z != e) is { } q) Force(q, 40, true);
        if (free && !e.Boss) e.Steady = Math.Max(e.Stunned, e.Confuse) + Frames(T.Waves.Steady);
        if (c.Has("darna") || N("08")) Damage(e, c.Slot.Skill.Raw * ((c.Has("darna") ? CrossBonus * c.Of("darna") / 100 : 0) + (N("08") ? 1 : 0)) * share, "spirit", c);
        if (God == "earth" && !OfferedBread && c.Crosses == 1 && bread++ < 3) foreach (var t in Near(e.P, 3)) Pin(t, 120);
        if (bank is { } v && v.until > Tick)
        {
            bank = null; Show("bell", e.P, 48); foreach (var t in Near(e.P, 3)) Damage(t, v.power, "physical", v.c);
        }
    }
    // What Vaidilutė's voice does to one soldier, at her present level. Leading: he is the first one her own call reaches.
    void Voice(Soldier e, Cast c, double share, bool leading)
    {
        if (Level >= 3) Mark(e);
        if (Level >= 4 && e.Wind > 0 && e.Steady <= Tick && leading) { e.Wind = 0; e.Steady = Tick + Frames(T.Waves.Steady); }
        if (Level < 5 || !(c.Cursed ??= []).Add(e.Id)) return;
        Curse(e);
        if (Level >= 7 && e.Stacks >= 3) { Damage(e, 50 * share, "spirit", c); e.Stacks = e.Curse = 0; Show("discord", e.P); }
    }
    void AdvanceWaves()
    {
        for (int i = Waves.Count - 1; i >= 0; i--)
        {
            var w = Waves[i]; var c = w.C;
            w.R += (w.Voice == -1 ? -1 : 1) * w.Speed / 60;
            foreach (var e in Near(w.P, w.R + .48f))
            {
                if (MathF.Abs(Dist(e.P, w.P) - w.R) > .47f || !w.Seen.Add(e.Id)) continue;
                w.Man ??= e;
                // Fronts lose energy through a crowd, and so do their bonuses. The stun of a crossing does not.
                double share = T.Waves.Share(w.Seen.Count);
                // The voices are the gift of Vaidilutė, not of the song. One use curses the same soldier once, however many fronts reach him (decision 120).
                if (c.Id == "song" && Is("singer")) Voice(e, c, share, w.Voice == 0 && w.Seen.Count == 1);
                double scale = w.Voice switch { 0 => 1, 1 => T.Waves.Answer, _ => T.Waves.Support };
                Hit(e, c, w.Power * scale * share, w.Voice is 0 or 1, force: share, ring: true);
                if (w.Voice is 0 or 1)
                {
                    if (c.Pairs.TryGetValue(e.Id, out var prior) && prior.voice != w.Voice && Tick - prior.tick <= (N("01") ? 21 : 18)) CrossHit(e, c, share);
                    else c.Pairs[e.Id] = (w.Voice, Tick);
                }
            }
            if (w.R >= w.Size && w.Voice != -1 || w.R <= 0) Waves.RemoveAt(i);
        }
    }
    void Pool(Vector2 point, float radius, int length) => Areas.Add(new("wet", point, radius, Tick, length + (N("21") ? 60 : 0)));
    void Zones()
    {
        for (int i = Areas.Count - 1; i >= 0; i--)
        {
            var a = Areas[i]; if (Tick >= a.Until) { Areas.RemoveAt(i); Quench(a); continue; }
            if (a.Kind == "altar" && a.C!.Has("guest") && !a.Welcomed) Welcome(a);
            if (Tick < a.Next) continue;
            switch (a.Kind)
            {
                case "wet": foreach (var e in Near(a.P, a.Radius)) Wet(e); a.Next = Tick + 3; break;
                case "sparks": Smother(a); break;
                case "altar":
                case "coals":
                    if (a.C is { Slot.Joined: true } made) { Smoulder(a, made); break; }
                    if (a.Kind == "altar" && Is("priest", 2)) { a.P = P; if (Tick % 60 == 0) Hp = Math.Max(1, Hp - 1); }
                    if (a.Kind == "altar" && a.Includes(P)) Sick = 0;
                    foreach (var z in Near(a.P, a.Radius))
                    {
                        if (a.Kind == "altar") Hit(z, a.C!); else { Damage(z, 25, "fire", a.C); Loosen(z); }
                    }
                    a.Next = Tick + 60; break;
                case "mead": foreach (var e in Near(a.P, a.Radius)) { Souse(e, a.C!); if (a.C!.Has("slow")) e.Slow = Tick + Frames(a.C.Of("slow")); } a.Next = Tick + 6; break;
                case "channel": foreach (var e in Mobs) if (e.Alive && a.Includes(e.P)) { Wet(e); e.Mired = Tick + 12; } a.Next = Tick + 6; break;
                case "cinders":
                    foreach (var e in Near(a.P, a.Radius).ToArray()) if (e.Singed <= Tick) { e.Singed = Tick + 60; Hit(e, a.C!, Share(a.C!.Slot, "track"), false, true); }
                    a.Next = Tick + 10; break;
                case "nightmare":
                    if (a.Includes(P)) Impact(a.Owner!, a.Owner!.D.Attack.EchoRaw, "spirit", false);
                    a.Next = a.Until; break;
                case "plague":
                    if (a.Includes(P)) Impact(a.Owner!, a.Owner!.D.Attack.Raw);
                    if (Tick % 60 == 0) foreach (var e in Mobs.Where(e => e.Alive && e.D.Faction != "plague" && a.Includes(e.P))) Damage(e, 9, "poison", null);
                    break;
            }
        }
    }
    // The standing fire of a joined weapon, and the coals its supports leave.
    void Smoulder(Area a, Cast c)
    {
        var s = c.Slot; a.Next = Tick + (s.Id == "more" ? Frames(s.Part("beat")) : 60); if (a.Kind == "altar" && a.Includes(P)) Sick = 0;
        foreach (var z in Near(a.P, a.Radius).ToArray())
        {
            if (a.Kind == "coals") { Damage(z, 25, "fire", c); Loosen(z); }
            // Every beat of Morė's fire is her blow. For the others the blow has been struck, and the fire is what stays.
            else if (s.Id == "more") Hit(z, c); else Hit(z, c, Share(s, "rest"), false, true);
        }
    }
    // Guest Right: the first ordinary soldier who steps into the fire from outside stops there. Whoever stood in it from the start fights on.
    void Welcome(Area a)
    {
        var inside = Near(a.P, a.Radius).ToArray();
        var guest = a.Inside == null ? null : inside.FirstOrDefault(e => !e.Elite && e.D.Faction != "night" && !a.Inside.Contains(e.Id));
        a.Inside = [.. inside.Select(e => e.Id)];
        if (guest == null) return;
        a.Welcomed = true; guest.Wind = 0; guest.Stunned = Math.Max(guest.Stunned, Tick + Frames(a.C!.Of("guest"))); Show("dust", guest.P, 30);
    }
    // Warm Hands: the hero stands in a fire that protects.
    public bool Warm => Shelter > 0;
    double Shelter => Areas.Where(a => a.Kind == "altar" && a.C!.Has("warm") && a.Includes(P)).Select(a => a.C!.Of("warm")).DefaultIfEmpty().Max();
    // What a death does for the fires. One who dies in a fed fire keeps it burning, one who carries embers out of it leaves a small fire where he falls.
    void Feed(Soldier e)
    {
        var h = T.Hearth; bool within = false;
        foreach (var a in Areas.Where(a => a.Kind == "altar" && a.Includes(e.P)))
        {
            within = true; if (!a.C!.Has("fed")) continue;
            int more = Math.Min(Frames(h.FedSeconds), Frames(a.C.Of("fed")) - a.Fed); a.Until += more; a.Fed += more;
        }
        if (within || e.Burn <= Tick || e.Wound is not { } w || !w.Has("embers") || w.Embers >= w.Of("embers")) return;
        w.Embers++; Areas.Add(new("coals", e.P, h.EmberRadius, Tick, Frames(h.EmberSeconds), w));
    }
    int BeeCap(Slot s) => Is("keeper", 0) ? 1 : N("38") ? 2 : s.Skill.Most + (N("42") ? 1 : 0) + (s.Has("hive") ? (int)s.Of("hive") : 0);
    int Colony(Slot s) => Bees.Count(b => b.C.Slot == s);
    void Hatch(Cast c, Vector2 p, int n, int life)
    {
        for (int i = 0; i < n && Colony(c.Slot) < BeeCap(c.Slot); i++) Bees.Add(new(p + Dir(i * 2.39f) * .65f, Tick + life, c) { Next = Tick + 5 + i * 4 });
    }
    void LoseBee(Insect b, bool sacrifice)
    {
        if (!Bees.Remove(b)) return;
        var c = b.C; var at = b.P;
        if (sacrifice)
        {
            sacrified();
            Show("tithe", at); foreach (var e in Near(at, 2.5f)) { Damage(e, c.Has("tithe") ? c.Of("tithe") : 80, "spirit", c); if (N("43")) Pin(e, 60); }
        }
        void sacrified()
        {
            if (N("49") && ++sacrificed % 2 == 0 && Closest(at, 6) is { } victim) Curse(victim);
            if (N("47") && Areas.Where(a => a.Kind == "altar" && a.Extra < 120).MinBy(a => Dist(at, a.P)) is { } fire) { fire.Until += 30; fire.Extra += 30; }
        }
        if (c.Has("wax")) { Show("wax", at); foreach (var e in Near(at, 2.2f)) Damage(e, c.Of("wax"), "fire", c); }
        if (N("48"))
        {
            void Slam(double ratio, bool repeat) { Show("lifting", at); foreach (var e in Near(at, 2)) Hit(e, c, ratio, false, repeat, true); }
            Slam(1, false); if (c.Has("after") || N("14")) Later(36, () => Slam(After(c.Slot), true));
        }
    }
    void Swarm()
    {
        if (Bees.Count == 0) return;
        if (Tick >= nextBee && Bees.Find(b => b.C.Has("tithe")) is { } offered) { nextBee = Tick + 120; LoseBee(offered, true); }
        for (int i = Bees.Count - 1; i >= 0; i--)
        {
            var b = Bees[i]; var c = b.C;
            if (b.End <= Tick) { LoseBee(b, false); continue; }
            var e = b.Target;
            if (e == null || !e.Alive || Dist(e.P, P) > 18) e = b.Target = Closest(b.P, 14, z => z.Mark > Tick) ?? Closest(b.P, 14);
            var anchor = e?.P ?? (N("46") ? Areas.FirstOrDefault(z => z.Kind == "altar" && Dist(z.P, b.P) <= 6)?.P : null) ?? P;
            b.Darting &= e != null;
            var dest = b.Darting ? anchor : anchor + Dir(i * 1.95f + Tick * .073f) * (e == null ? 1.55f : .58f);
            b.P += Unit(dest - b.P) * Math.Min((b.Darting ? .38f : .19f) * (N("40") ? 1.15f : 1) * (c.Has("homing") ? .8f : 1), Dist(dest, b.P));
            if (e == null || Dist(e.P, b.P) > 1 || Tick < b.Next) continue;
            b.Next = Tick + 60; b.Darting = false;
            if (N("38"))
            {
                // Wrong Rod gives each sting a flight. Its cast still owns the charge and fragment limits.
                var heading = Angle(e.P - b.P);
                for (int j = 0; j < (c.Has("volley") ? 3 : 1); j++)
                {
                    float angle = heading + (j == 0 ? 0 : j == 1 ? .314f : -.314f);
                    Shots.Add(new(b.P, Dir(angle) * .29f, c.Has("orbit") ? Frames(c.Of("orbit")) : 24, c, null,
                        (c.Has("volley") ? (float)c.Of("volley") / 100 : 1) * (c.Has("return") ? .85f : 1) * (b.Heir ? 1 + (float)c.Of("heir") / 100 : 1)) { Bee = b });
                }
            }
            else { Hit(e, c, b.Heir ? 1 + c.Of("heir") / 100 : 1); if (!e.Alive) Sweeten(b); }
        }
    }
    void Fork(Cast c, Soldier e)
    {
        if (c.Has("split") || c.Has("chain"))
        {
            bool chain = c.Has("chain"); var start = e; double mult = chain ? .7 : c.Of("split") / 100;
            for (int j = 0; j < (chain ? c.Of("chain") : 2); j++)
            {
                var n = Closest(start.P, 5, x => x != start && x != e && !c.Victims.Contains(x.Id)); if (n == null) break;
                c.Victims.Add(n.Id); Show("dart", start.P, 12, end: n.P); Hit(n, c, mult, false);
                if (chain) { start = n; mult *= .7; }
            }
        }
    }
    void Shatter(Shot q)
    {
        var c = q.C!; float radius = c.Slot.Skill.Radius * Width(c.Slot) * (c.Has("slow") ? .75f : 1);
        Pool(q.P, radius, Frames(c.Slot.Skill.Lasts)); Show("splash", q.P, 26); Cue("jar-break");
        var targets = Near(q.P, radius).OrderBy(e => Dist(q.P, e.P)).ToArray();
        foreach (var e in targets) if (q.Returning ? q.Seen.Add(e.Id) : c.Victims.Add(e.Id))
            {
                Hit(e, c, q.Power, !q.Returning); if (q.Returning) Pin(e, 60);
            }
        if (targets.Length > 0 && !q.Returning) { Fledge(q, targets[0]); Fork(c, targets[0]); }
    }
    void Projectiles()
    {
        for (int i = Shots.Count - 1; i >= 0; i--)
        {
            var q = Shots[i]; var c = q.C; var before = q.P;
            q.Age++; q.Life--;
            if (c != null && c.Has("homing") && !q.Returning && Closest(q.P, 9, e => e.Mark > Tick && !q.Seen.Contains(e.Id)) is { } marked)
                q.V = Unit(Vector2.Lerp(Unit(q.V), Unit(marked.P - q.P), .17f)) * q.V.Length();
            if (c != null && c.Has("orbit")) q.P = P + Dir(q.Age * .087f + Angle(q.V)) * 3; else q.P += q.V;
            if (!Terrain.Free(q.P, .05f) && !q.Lobbed) { q.P = before; q.Life = 0; }
            // The straw woman stops what is shot at her.
            if (c == null && Works.Any(x => x.Kind == "more" && x.Phase == 0 && Dist(x.P, q.P) < .5f)) q.Life = 0;
            if (c == null)
            {
                if (Segment(P, before, q.P) < .46f) { Impact(q.Owner!, q.Owner!.D.Attack.Raw); q.Life = 0; }
            }
            else if (!q.Lobbed)
            {
                var e = Closest(q.P, .64f, z => !q.Seen.Contains(z.Id));
                if (e != null)
                {
                    q.Seen.Add(e.Id);
                    if (c.Id == "jar")
                    {
                        if (q.Returning) q.Seen.Remove(e.Id);
                        if (c.Has("pierce") && ++q.Hits <= c.Of("pierce") || c.Has("orbit"))
                        {
                            Shatter(q); if (c.Has("pierce")) q.Power *= .85f;
                        }
                        else q.Life = 0;
                    }
                    else if (Is("hunt", 0) && !q.Skipped && e.Mark <= Tick) q.Skipped = true;
                    else if (q.Returning || Tag(c.Id, "minion") || c.Victims.Add(e.Id))
                    {
                        bool stopped = !Tag(c.Id, "minion") && !q.Returning && Guards(e, before);
                        Hit(e, c, q.Power, !q.Returning); Fledge(q, e); if (!e.Alive && q.Bee is { } bee) Sweeten(bee);
                        if (stopped) { q.Life = 0; }
                        else
                        {
                            if (q.Returning) Pin(e, 60); else Fork(c, e);
                            if (c.Has("pierce") && ++q.Hits <= c.Of("pierce")) q.Power *= .85f;
                            else if (!c.Has("orbit") && !c.Has("return")) q.Life = 0;
                        }
                    }
                }
            }
            if (q.Life > 0) continue;
            if (c != null && c.Has("return") && !q.Returning)
            {
                if (c.Id == "jar") Shatter(q);
                q.Returning = true; q.Seen.Clear(); q.Life = q.Age; q.V = (q.Start - q.P) / q.Age; q.Power = (float)c.Of("return") / 100; continue;
            }
            if (c?.Id == "jar") Shatter(q); else if (q.Lobbed) Spill(q);
            Shots.RemoveAt(i);
        }
    }
    void ActiveEffects() { Zones(); AdvanceWaves(); AdvanceWorks(); Swarm(); Projectiles(); }
}

