using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

public sealed partial class Run
{
    static readonly int[][][] Armies = [
        [[0,0,1,2,3],[0,1,1,2,4],[0,0,2,5,6]],
        [[3,3,1,1,2],[3,4,1,2,5],[3,3,1,2,6]]];
    // The first two waves of the long fight have no knights and no priests.
    static readonly int[][] Recruits = [[0, 0, 0, 1, 2], [0, 0, 1, 0, 1], [0, 0, 1, 2, 3]];
    Random deck = null!; bool visit;
    // The wave that pours in: footmen and trained squads still to come, footmen in one second, the squads that came, the next one, and its side.
    int coming, trained, squad, squads, nextSquad;
    float front, drip;
    int nextPush, nextBearer, dark;
    // How many spirits have come in this fight, and the order of the three lighter kinds.
    int ghosts; readonly int[] kinds = [19, 20, 21];
    // A spirit that comes close takes the sound of the acorns with it, until it has struck once.
    Soldier? hush; bool hushed; int hushFrom;
    public bool Hushed => hush is { Alive: true } && hush.Released < hushFrom && Tick < hushFrom + Frames(T.Night.HushSeconds);
    // Minutes since the road began. The crowd keeps growing from one fight to the next.
    public int Minute => Room * T.Duration / 60 + Tick / 3600;
    int CrowdLimit => T.Crowd.Limit + T.Crowd.LimitPerMinute * Minute;
    void Pressure()
    {
        bool pouring = coming + trained > 0 && Tick >= nextSquad;
        if (Tick < nextPush && Tick < nextBearer && !pouring) return;
        Nav.Fill(P);
        if (Tick >= nextBearer)
        {
            // While he still walks the forest, nobody else comes in his place.
            if (Mobs.Any(e => e.Bearer && e.Alive)) nextBearer = Tick + 600;
            else
            {
                var at = Nav.Spawn(P, deck.NextSingle() * MathF.Tau, 20);
                Spawn(Ranks[deck.NextDouble() < Stage.Teutonic ? "teutonic.marshal" : "livonian.marshal"], at, true);
            }
        }
        if (pouring) Squad();
        if (Tick < nextPush) return;
        int pause = deck.Next(T.Crowd.PauseMin, T.Crowd.PauseMax + 1); nextPush = Tick + pause;
        int count = T.Crowd.Group + T.Crowd.GroupPerMinute * Minute - (Tick < 1200 ? 1 : 0);
        if (Long)
        {
            // Between the waves the road is never quite empty.
            var w = T.Long.Surge; drip += (float)(w.Size(Tick / 3600d) * w.Between * pause / (60 * w.Every)); count = (int)drip; drip -= count;
        }
        float angle = deck.NextSingle() * MathF.Tau;
        for (int i = 0; i < count && Mobs.Count < CrowdLimit; i++)
        {
            var at = Nav.Spawn(P, angle + i * 2.4f, 20 + deck.NextSingle() * 2);
            Spawn(B.Enemies[Footman(i)], at);
        }
    }
    // Mostly footmen, with a spear or a shield among them.
    int Footman(int i)
    {
        int rank = deck.NextDouble() < Stage.Teutonic ? 9 : 0;
        if (i % 4 == 2 && deck.Next(2) == 0) rank += 1;
        if (i % 4 == 3 && deck.Next(3) == 0) rank += 3;
        return rank;
    }
    // A wave of the long fight. Whoever is left of the wave before stays away.
    void Muster(int sec)
    {
        var w = T.Long.Surge; bool opens = sec > 0 && Stage.From == sec;
        trained = Stage.Trained; squads = 0; nextSquad = Tick; front = deck.NextSingle() * MathF.Tau;
        coming = Math.Max(0, Round(w.Size(sec / 60d) * (opens ? w.Opening : 1) * (1 - w.Between)) - 5 * trained);
        squad = (coming + w.Pour - 1) / w.Pour;
        if (opens) Cue("orders");
    }
    // One second of a wave. Footmen wait while the crowd is at its limit, trained soldiers do not.
    void Squad()
    {
        nextSquad = Tick + 60; List<int> units = [];
        if (trained > 0 && squads % 2 == 0)
        {
            trained--; int army = deck.NextDouble() < Stage.Teutonic ? 1 : 0;
            units.AddRange(Tick < 2700 ? Recruits[deck.Next(3)] : Armies[army][deck.Next(3)].Select(i => army * 9 + i));
        }
        int more = Math.Clamp(CrowdLimit - Mobs.Count - units.Count, 0, Math.Min(squad, coming)); coming -= more;
        for (int i = 0; i < more; i++) units.Add(Footman(i));
        for (int i = 0; i < units.Count; i++)
        {
            float angle = front + (squads + i) % Stage.Sides * MathF.Tau / Stage.Sides + (deck.NextSingle() - .5f) * T.Long.Surge.Spread;
            Spawn(B.Enemies[units[i]], Nav.Spawn(P, angle, 20 + deck.NextSingle() * 3));
        }
        squads++;
    }
    public Soldier Spawn(Fighter d, Vector2 p, bool bearer = false)
    {
        var m = T.Marshal; double minutes = Room * T.Duration / 60d + Tick / 3600d;
        Soldier e = new(d, ++Spawned, p, Round(d.Hp * Stage.Hp * (bearer ? m.Hp * Math.Pow(m.HpGrowth, Bearers) : d.Faction == "night" ? T.Night.Hp + T.Night.HpPerMinute * minutes : 1) * (1 + T.Harder.Hp * Harder / 100d)), Tick) { Bearer = bearer };
        if (d.Faction == "night") e.Might = T.Night.Hit + T.Night.HitPerMinute * minutes;
        if (bearer)
        {
            e.Might = m.Hit * Math.Pow(m.HitGrowth, Bearers); nextBearer = Tick + m.Every * 60; Cue("marshal");
            Notify(++Bearers == 1 ? "The marshal   /   He carries a choice of weapons" : "The marshal returns   /   Stronger than before");
        }
        e.Seek = P; Mobs.Add(e); Show("dust", p, 28);
        if (d.Faction == "night") Spirits++;
        if (d.Faction == "plague") Visitors++;
        return e;
    }
    // Spirits steam away at dawn, so none come in the last hour of the night.
    bool Haunted => Night && (Hour >= T.Encounters.NightStart || Hour < T.Encounters.NightEnd - 1);
    // One spirit at a time, a small boss of the night. All kinds have their turn, and the wraith closes the second night.
    void Haunt()
    {
        hushed = false; nextPush = Math.Max(nextPush, Tick + Frames(T.Night.QuietSeconds));
        int turn = ghosts++ % 5;
        var e = Spawn(B.Enemies[turn == 4 ? 18 : kinds[turn % 3]], Nav.Spawn(P, deck.NextSingle() * MathF.Tau, 20));
        Notify(e.D.Name + "   /   A spirit walks tonight"); Cue("spirits-near");
    }
    void Patrol(int sec)
    {
        if (!Night) dark = 0;
        var command = Long ? T.Long.Commands.FirstOrDefault(c => c.Second == sec) : null;
        if (Long)
        {
            if (T.Long.Wall.Second == sec) { Wallup(T.Long.Wall); return; }
            if (sec % T.Long.Surge.Every == 0) Muster(sec);
            if (Haunted && T.Long.Spirits.Contains(sec)) Haunt();
            if (command == null) return;
        }
        bool commanded = Mobs.Any(e => e.Role is "master" or "marshal" && !e.Bearer), plague = Mobs.Any(e => e.D.Faction == "plague");
        int army = deck.NextDouble() < Stage.Teutonic ? 1 : 0;
        List<int> units = [];
        if (command != null)
        {
            int lead = Array.FindIndex(B.Enemies, e => e.Id == command.Enemy), side = B.Enemies[lead].Faction == "teutonic" ? 9 : 0;
            units = B.Enemies[lead].Faction == "plague" ? [lead] : [lead, side + 3, side + 1, side];
            Notify(B.Enemies[lead].Name + "   /   Approaching");
        }
        else if (sec == 200) units = [Room switch { 0 => 14, 1 => 16, 2 => 8, _ => 17 }, army * 9 + 3, army * 9 + 1, army * 9];
        else if (Room == 0 && sec < 45) units = sec switch { 0 => [0, 0, 0, 1, 2], 17 => [0, 0, 1, 0, 1], _ => [0, 0, 1, 2, 3] };
        else if (visit && !commanded && !plague && sec >= T.Encounters.PlagueEarliestSeconds)
        {
            units = [22 + deck.Next(2)]; visit = false;
        }
        else if (Haunted && !commanded && !plague && dark++ % T.Night.Every == 0)
        {
            Haunt(); return;
        }
        else
        {
            units = Armies[army][deck.Next(3)].Select(i => army * 9 + i).ToList();
            int extra = Math.Min(T.Crowd.PatrolPerMinute * Minute, CrowdLimit - Mobs.Count - units.Count);
            for (int j = 0; j < extra; j++) units.Add(9 * army + (j % 3 == 2 ? 1 : 0));
        }
        float baseAngle = deck.NextSingle() * MathF.Tau;
        for (int i = 0; i < units.Count; i++)
        {
            // In the long fight a commander comes on the side of his wave.
            float a = Long ? front + (i - 1.5f) * .2f : baseAngle + i * (units.Count > 6 ? 2.395f : 1.256f) + deck.NextSingle() * .3f;
            float radius = 20 + deck.NextSingle() * 2.9f;
            Vector2 v = Nav.Spawn(P, a, radius);
            for (int j = 0; j < 4 && Mobs.Any(e => Dist(e.P, v) < .9f); j++) v = Nav.Spawn(P, a + j * .4f, radius + j);
            // A marshal who leads a patrol is the one with the weapon, unless that one is here already.
            Spawn(B.Enemies[units[i]], v, B.Enemies[units[i]].Role == "marshal" && !Showcase && !Mobs.Any(e => e.Bearer && e.Alive));
        }
    }
    // A row of shields comes from where the hero is heading, with a crossbowman behind it. Running on in the same circle leads into it.
    void Wallup(ShieldWall w)
    {
        var centre = Nav.Spawn(P, Angle(Face), 20); var away = Unit(centre - P);
        void Place(string id, float side, float depth)
        {
            var at = Nav.Reachable(centre + Cross(away) * side + away * depth);
            Spawn(Ranks[id], InView(at) ? centre : at).Face = -away;
        }
        for (int i = 0; i < w.Front.Length; i++) Place(w.Front[i], (i - (w.Front.Length - 1) / 2f) * w.Gap, 0);
        for (int i = 0; i < w.Behind.Length; i++) Place(w.Behind[i], (i - (w.Behind.Length - 1) / 2f) * w.Gap, w.Depth);
        Notify("A wall of shields   /   Across your path"); Cue("orders");
    }
    public static float Reach(string role) => role switch
    {
        "bow" => 13,
        "priest" => 9,
        "wraith" => 8,
        "sheet" or "grain" => 10,
        "spear" => 4.2f,
        "master" => 4,
        "marshal" => 5.5f,
        "knight" => 4,
        "banner" => 2.5f,
        "kaukas" or "zaltys" => 5,
        "vele" => 3.1f,
        _ => 2.25f
    };
    public static float Lane(string role) => role switch { "spear" => .68f, "marshal" or "zaltys" => .75f, "bow" => .32f, "sheet" => .95f, _ => .7f };
    public static float Arc(string role) => role switch { "master" => 1.52f, "knight" => 1.1f, "vele" => 2.35f, _ => .95f };
    public static bool LineAttack(string role) => role is "spear" or "zaltys" or "marshal" or "bow";
    public static bool SpotAttack(string role) => role is "wraith" or "priest" or "kaukas" or "grain";
    public static Vector2 Cross(Vector2 v) => new(-v.Y, v.X);
    public static Vector2 Patch(Soldier e, int i) => e.Aim + Cross(e.Face) * (2.7f * (i - 1));
    float Pace(Soldier e) => e.Role switch
    {
        _ when e.Bearer => T.Marshal.Pace,
        "levy" => e.D.Faction == "livonian" ? 4.18f : 4.05f,
        "shield" => 3.12f,
        "spear" => 3.85f,
        "knight" => 4.5f,
        "banner" => 3.4f,
        "kaukas" => 4.95f,
        "zaltys" => 5.2f,
        "vele" => 4.1f,
        "wraith" => 3.3f,
        "sheet" or "grain" => 2.9f,
        _ => 3.7f
    };
    void Orders()
    {
        if (Mobs.Count == 0) return;
        if (Tick % 21 == 0) Nav.Fill(P);
        for (int i = 0; i < Mobs.Count && Mode == State.Fight; i++)
        {
            var e = Mobs[i]; if (!e.Alive) continue;
            bool spirit = e.D.Faction == "night";
            if (spirit && !hushed && Dist(e.P, P) < T.Night.HushWithin) { hushed = true; hush = e; hushFrom = Tick; }
            if (spirit && !Night) { e.Hp = 0; Show("steam", e.P); Cue("steam"); continue; }
            if (e.Stunned > Tick || e.Ice > Tick) { e.Wind = e.Rush = e.Leap = 0; Disturb(e); continue; }
            // Stakes or a net hold him. Whoever is drunk has forgotten the hero.
            if (e.Caught > Tick) { e.Wind = e.Rush = e.Leap = 0; e.Moving = e.Charging = false; Disturb(e); continue; }
            if (e.Drunk > Tick) { Brawl(e); continue; }
            if (e.Rush > Tick) { Rush(e); continue; }
            if (e.Leap > Tick) { Lunge(e); continue; }
            if (e.Spent > Tick) { e.Moving = false; continue; }
            if (e.Role == "banner" && Tick % 15 == e.Id % 15)
                foreach (var ally in Near(e.P, Ways.BannerRadius)) if (ally != e && ally.D.Faction == e.D.Faction) ally.Standard = Tick + 30;
            if (e.Role == "priest") { Tend(e); if (e.Pray > 0) continue; }
            if (e.Wind > 0)
            {
                // Aim follows during the wind-up. The final bright warning is fixed in world space.
                int left = e.Wind - Tick;
                if (left > Lock(e) && Moving && !e.Charging && Follows(e.Role))
                {
                    float travel = e.Role == "bow" ? Dist(e.P, P) / 18 : 0;
                    var target = Terrain.Slide(P, Face * ((e.Role == "levy" ? 2.45f : 5.2f) * (left / 60f + travel)), .08f);
                    e.Face = Unit(target - e.P);
                    e.Aim = e.Role == "priest" ? target : e.P + e.Face * (e.Role == "bow" ? 15 : Reach(e.Role));
                }
                // A kaukas is in the air while his mark is still on the ground, and strikes as he lands.
                if (e.Role == "kaukas" && left > 0 && left <= Frames(Ways.BoundSeconds)) e.P = Terrain.Slide(e.P, (e.Aim - e.P) / left, .35f);
                if (Tick >= e.Wind) { e.Wind = 0; Release(e); }
                continue;
            }
            if (e.Baited > Tick) { Worry(e); continue; }
            float range = Reach(e.Role), d = Dist(e.P, P);
            if (d > 32 && Tick % 60 == e.Id % 60 && e.Role is not ("zaltys" or "kaukas"))
            {
                e.P = Nav.Spawn(P, e.Id * 2.39f, 20); e.Ready = Tick + 60; e.Seek = P; continue;
            }
            if (!e.Settled && d < 11) { e.Settled = true; e.Home = e.P; }
            bool home = e.Settled && e.Role is "zaltys" or "kaukas" && Dist(e.Home, P) > 15;
            var a = e.D.Attack;
            // Keep a readable number of simultaneous close-range warnings in dense packs.
            if (e.Role == "levy" && d < range && e.Ready <= Tick && Mobs.Count(z => z.Wind > Tick && z.Role == "levy") >= Ways.Strikers + Minute / Ways.MinutesPerStriker) e.Ready = Tick + 22;
            if (e.Role == "knight" && Tick >= e.Ready && d >= Ways.ChargeFrom && d <= Ways.ChargeTo && Terrain.Sight(e.P, P, .3f))
            {
                e.Charging = true; e.Struck = e.Second = e.Moving = e.Fixed = false;
                e.Face = Unit(P - e.P); e.Aim = e.P + e.Face * Ways.ChargeTo;
                e.Wind = Tick + Frames(Ways.ChargeTell); e.Ready = Tick + Frames(a.Period + Ways.ChargeTell); Cue("charge");
                continue;
            }
            // A shield strikes only where it faces. Everyone else turns with the blow.
            if (!home && !Looking(e) && Tick >= e.Ready && d <= range - .1f && Terrain.Sight(e.P, P) && (e.Role != "bow" || Aimed(e)) && (e.Role != "shield" || Vector2.Dot(e.Face, Unit(P - e.P)) > .6f))
            {
                e.Charging = false;
                // Ranged ranks lead a running hero, then commit. A change of direction beats the shot.
                Vector2 lead = P;
                if (Moving && e.Role is "bow" or "priest" or "grain" or "sheet" or "kaukas")
                {
                    float delay = (float)a.Tell + (e.Role == "bow" ? d / 13.5f : 0);
                    lead = Terrain.Slide(P, Face * (delay * 5.4f), .1f);
                    if (!Terrain.Sight(e.P, lead)) lead = P;
                }
                if (e.Role != "shield") e.Face = Unit(lead - e.P);
                e.Aim = SpotAttack(e.Role) || e.Role == "sheet" ? lead : e.P + e.Face * range;
                if (e.Role == "bow") e.Aim = e.P + e.Face * 15;
                e.Moving = false; e.Wind = Tick + Frames(a.Tell); e.Ready = Tick + Frames(a.Period); e.Second = false;
                // Staring Match: the first such attack during a curse stops following the hero at once.
                e.Fixed = e.Stare == 1 && e.Curse > Tick && Follows(e.Role);
                if (e.Fixed) { e.Stare = 2; Show("stare", e.P, 40); }
                if (e.Role is "bow" or "master" or "marshal") Cue("bolt");
                continue;
            }
            if (e.Pin > Tick || Tick % 2 != 0) continue;
            if (d < 1.12f) { e.Moving = false; if (Looking(e)) e.Face = Past(e); continue; }
            if ((Tick / 2 + e.Id) % 7 == 0 || Dist(e.P, e.Seek) < .22f)
            {
                var ahead = P + Face * Math.Min(4, d * .6f);
                e.Seek = !home && Moving && e.Id % 3 != 0 && Terrain.Free(ahead) && Terrain.Sight(e.P, ahead, .36f) ? ahead : Nav.Towards(e.P, home ? e.Home : P);
            }
            Vector2 to = Unit(e.Seek - e.P);
            if (home) to = Dist(e.P, e.Home) < 1 ? Vector2.Zero : Unit(e.Home - e.P);
            else if (e.Lured > Tick && Terrain.Sight(e.P, e.Lure, .37f)) to = Dist(e.P, e.Lure) < .5f ? Vector2.Zero : Unit(e.Lure - e.P);
            else if (e.Order > Tick && Dist(e.P, e.OrderPoint) > 1 && Terrain.Sight(e.P, e.OrderPoint, .37f)) to = Unit(e.OrderPoint - e.P);
            else if (e.Role == "spear" && d < range && Terrain.Sight(e.P, P)) to = d < 3 ? Unit(e.P - P) * .7f : d < 3.9f ? Vector2.Zero : to;
            else if (e.Role == "banner" && d < 7 && Terrain.Sight(e.P, P) && Mobs.Any(z => z.Standard > Tick && z.D.Faction == e.D.Faction && Dist(z.P, e.P) < Ways.BannerRadius)) to = d < 5.5f ? Unit(e.P - P) : Vector2.Zero;
            else if (e.Role == "bow" && d < range + 3 && Stand(e) is { } post) to = Dist(e.P, post) < .4f ? Vector2.Zero : Unit(post - e.P);
            else if (d < range && range >= 7 && Terrain.Sight(e.P, P)) to = d < 5 ? Unit(e.P - P) : Cross(Unit(P - e.P)) * (i % 2 == 0 ? .58f : -.58f);
            else if (e.Role == "shield" && d < 7 && Tick % 10 == 0)
            {
                var archer = Closest(e.P, 4, x => x.Role == "bow" && x.D.Faction == e.D.Faction);
                if (archer != null) to = Unit(archer.P + Unit(P - archer.P) * 1.5f - e.P);
            }
            else if (e.Role == "levy" && d > 2.6f && d < 9)
            {
                // Each footman heads for his own side of the hero. Together they close the circle.
                var place = P + Dir(e.Id * 2.39996f) * 2;
                if (Terrain.Free(place) && Terrain.Sight(e.P, place, .36f)) to = Unit(place - e.P);
            }
            Vector2 repel = Vector2.Zero;
            for (int j = 0; j < Mobs.Count; j++)
            {
                if (i == j) continue; var delta = e.P - Mobs[j].P; float r = delta.LengthSquared();
                if (r < 1.1f) repel += r < .0001f ? Dir(i * 2.39f) : Unit(delta) * (1.05f - MathF.Sqrt(r)) * 2.35f;
            }
            float slow = e.Slow > Tick ? .30f : 0;
            if (e.Mired > Tick) slow += .5f;
            if (e.Poison.Count >= 5) slow += .4f;
            if (N("26") && e.Wet > Tick) slow += .15f;
            if (N("36") && e.Shock > Tick) slow += .1f;
            if (e.Hobbled > Tick) slow += (float)Best("hobble") / 100;
            float speed = Pace(e) * (d > 13 ? 1.12f : 1) * (e.Role == "spear" && d is > 4 and < 7 ? 1.24f : 1) * (1 - Math.Min(.6f, slow)) * (e.Order > Tick ? 1.32f : 1) * (e.Standard > Tick ? Ways.BannerPace : 1) * (Looking(e) ? T.Fear.Pace : 1);
            var prior = e.P; var motion = to + repel;
            e.P = Terrain.Slide(e.P, motion / Math.Max(1, motion.Length()) * speed / 30, .35f);
            e.Walk += Dist(prior, e.P); e.Moving = Dist(prior, e.P) > .01f;
            e.Face = e.Role == "shield" ? Turn(e.Face, Unit(P - e.P), (float)Ways.ShieldTurn * MathF.PI / 5400) : Looking(e) ? Past(e) : Unit(P - e.P);
        }
    }
    // He shoots from his place. Kept from it for too long, he shoots from where he is, but never into a tree.
    bool Aimed(Soldier e) => Terrain.Sight(e.P, P, .3f) && (e.Post is not { } post || Dist(e.P, post) < 1 || Tick >= e.Ready + Frames(Ways.BowPatience));
    // A crossbowman looks for open ground: a clear line to the hero, room around him, other soldiers in between and no second bow beside him.
    Vector2? Stand(Soldier e)
    {
        if (Tick < e.Scout) return e.Post;
        e.Scout = Tick + Frames(Ways.BowScout); e.Post = null;
        float best = float.MinValue, side = Angle(e.P - P), now = Dist(e.P, P);
        void Weigh(Vector2 v)
        {
            if (!Terrain.Free(v, .6f) || !Terrain.Sight(v, P, .3f) || !Terrain.Sight(e.P, v, .37f)) return;
            float score = -.35f * Dist(e.P, v), far = Dist(v, P); int cover = 0;
            for (int i = 0; i < 8; i++) if (Terrain.Free(v + Dir(i * MathF.PI / 4) * 1.5f, .3f)) score += .25f;
            foreach (var z in Mobs)
            {
                if (z == e || !z.Alive) continue;
                if (z.Role == "bow") { if (Dist(z.P, v) < 2) score -= 1; }
                else if (cover < 3 && Dist(z.P, P) < far - 1 && Segment(z.P, v, P) < 1.6f) { cover++; score += 1.5f; }
            }
            if (score > best) { best = score; e.Post = v; }
        }
        if (now >= Ways.BowNear && now < Reach("bow") - 1) Weigh(e.P);
        for (int i = -3; i <= 3; i++)
        {
            Weigh(P + Dir(side + i * .42f) * Ways.BowStand); Weigh(P + Dir(side + i * .42f) * (Ways.BowStand - 2));
        }
        return e.Post;
    }
    static Vector2 Turn(Vector2 from, Vector2 to, float most)
    {
        float gap = MathF.IEEERemainder(Angle(to) - Angle(from), MathF.Tau);
        return Dir(Angle(from) + Math.Clamp(gap, -most, most));
    }
    // The knight cannot steer. He runs until his time is up, his man is struck and passed, or something solid stops him.
    void Rush(Soldier e)
    {
        var prior = e.P; float step = Ways.ChargePace / 60;
        e.P = Terrain.Slide(e.P, e.Face * step, .35f); e.Walk += step; e.Moving = true;
        if (Tick % 3 == 0) Show("dust", prior, 27);
        if (!e.Struck && Dist(e.P, P) < 1.15f) { e.Struck = true; Attacks++; Impact(e, e.D.Attack.Raw); }
        if (Vector2.Dot(e.P - prior, e.Face) < step * .4f)
        {
            e.Rush = 0; e.Stunned = Math.Max(e.Stunned, Tick + Frames(Ways.WallStun)); Show("shatter", e.P); Cue("wall-crash");
        }
        else if (e.Rush <= Tick + 1) e.Spent = Tick + Frames(Ways.SpentSeconds);
    }
    // How far ahead of himself a marshal or a snake strikes while he runs down his lane.
    const float Ahead = 1.3f;
    static bool Runs(string role) => role is "marshal" or "zaltys";
    void Throw(Soldier e, Vector2 dir, float tiles) { e.Thrown = dir; e.Leap = Tick + 1 + Round(tiles / Ways.LungePace * 60); }
    // Every step of the way is seen. A marshal and a snake strike whom they meet, so one can still step out of the lane. A knight has struck already.
    void Lunge(Soldier e)
    {
        var prior = e.P; float step = Ways.LungePace / 60;
        if (Runs(e.Role) && !e.Struck && Segment(P, e.P, e.P + e.Thrown * Ahead) <= Lane(e.Role) && Terrain.Sight(e.P, P))
        {
            e.Struck = true; bool open = Tick >= Safe; Impact(e, e.D.Attack.Raw);
            if (open) { e.Leap = 0; return; }
        }
        e.P = Terrain.Slide(e.P, e.Thrown * step, .35f); e.Walk += Dist(prior, e.P); e.Moving = true;
        if (Tick % 4 == 0) Show("dust", prior, 27);
    }
    // A priest kneels and prays while wounded men of his Order stand in his circle. Twice a second it gives all of them a share of their full health, in percent.
    // Circles do not add up. A weapon that hits him, a stagger or ice breaks the prayer.
    void Tend(Soldier e)
    {
        if (e.Broken > Tick || e.Wind > 0 || Tick % 30 != e.Id % 30) return;
        var a = e.D.Attack;
        var wounded = Near(e.P, a.HealRadius).Where(z => z != e && z.Hp < z.Max && z.D.Faction == e.D.Faction).ToArray();
        if (wounded.Length == 0) { e.Pray = 0; return; }
        if (e.Pray == 0) { e.Pray = Tick; e.Moving = false; }
        if (Tick - e.Pray < Frames(Ways.PrayerStart)) return;
        foreach (var z in wounded) if (z.Blessed <= Tick) { z.Hp = Math.Min(z.Max, z.Hp + Math.Max(1, Round(z.Max * a.Heal / 100d * (z.Role is "marshal" or "master" ? Ways.PrayerLeader : 1)))); z.Blessed = Tick + 29; }
    }
    void Disturb(Soldier e)
    {
        if (e.Pray == 0) return;
        e.Pray = 0; e.Broken = Tick + Frames(Ways.PrayerBroken); Show("shatter", e.P); Cue("crack");
    }
    // Whether his blow, aimed as it is now, reaches this place.
    static bool Covers(Soldier e, Vector2 p) => LineAttack(e.Role) ? Segment(p, e.P, e.Aim) <= Lane(e.Role) : SpotAttack(e.Role) ? Dist(p, e.Aim) <= 1.32f :
        Dist(p, e.P) <= Reach(e.Role) && Vector2.Dot(Unit(p - e.P), e.Face) >= MathF.Cos(Arc(e.Role)) && (e.Role != "vele" || Dist(p, e.P) > .75f);
    void Release(Soldier e)
    {
        if (e.Charging) { e.Charging = false; e.Began = Tick; e.Rush = Tick + Round(Ways.ChargeTo / Ways.ChargePace * 60); return; }
        e.Released = Tick;
        var a = e.D.Attack; string k = e.Role;
        if (e.Confuse > Tick)
        {
            if (Closest(e.P, 4, t => t != e) is { } ally) Damage(ally, a.Raw, a.Type, null);
            e.Confuse = 0; return;
        }
        if (k is "banner" or "marshal" or "master")
        {
            foreach (var z in Mobs.Where(z => z != e && z.D.Faction == e.D.Faction && Dist(z.P, e.P) < 10))
            {
                z.Order = Tick + 135; z.OrderPoint = k == "banner" ? e.P : e.Aim + Cross(e.Face) * (z.Id % 2 == 0 ? 1.7f : -1.7f);
            }
            Show("bell", e.P, 40); Cue("orders");
        }
        Attacks++;
        if (k == "bow")
        {
            if (e.D.Faction == "livonian") foreach (float offset in new[] { -.095f, .095f }) Shots.Add(new(e.P, Dir(Angle(e.Face) + offset) * .30f, 50, null, e, 1));
            else Shots.Add(new(e.P, e.Face * .36f, 42, null, e, 1));
            Cue("crossbow"); return;
        }
        if (k == "grain" || k == "sheet")
        {
            for (int i = 0; i < a.Patches; i++)
            {
                var spot = k == "sheet" ? e.Aim : Patch(e, i); var edge = k == "sheet" ? Cross(e.Face) * 3.2f : Vector2.Zero;
                Areas.Add(new("plague", spot - edge, k == "sheet" ? .85f : 1.1f, Tick + i * 15, a.Life * 60, owner: e) { End = spot + edge });
            }
            return;
        }
        if (Runs(k))
        {
            e.Struck = false; Throw(e, Unit(e.Aim - e.P), Reach(k) - Ahead);
            if (k == "zaltys") { Show("spirit-zaltys", e.P, 27, Angle(e.Face), end: e.Aim); Cue("spirit-strike"); }
            return;
        }
        if (Covers(e, P) && Terrain.Sight(e.P, P))
        {
            bool open = Tick >= Safe;
            Impact(e, e.Second ? a.SecondRaw : a.Raw);
            if (open && k == "shield") P = Terrain.Slide(P, e.Face * (e.D.Faction == "teutonic" ? 2.3f : 1.55f));
        }
        if (k == "knight" && Dist(P, e.P) > 1) Throw(e, e.Face, Math.Min(Dist(P, e.P) - 1, 1.9f));
        // A spirit's blow fills the ground it strikes, so that one sees what hit, or what one got away from.
        if (e.D.Faction == "night")
        {
            Show("spirit-" + k, SpotAttack(k) ? e.Aim : e.P, k == "kaukas" ? 30 : 36, Angle(e.Face)); Cue("spirit-strike");
        }
        else Show(k == "priest" ? "hit-eye" : "dust", SpotAttack(k) ? e.Aim : e.P + e.Face * 1.1f, k == "priest" ? 16 : 27);
        if (a.SecondRaw > 0 && !e.Second) { e.Second = true; e.Fixed = false; e.Face = Unit(P - e.P); e.Aim = e.P + e.Face * Reach(k); e.Wind = Tick + Frames(a.Delay); }
    }
    // Whose aim follows a running hero during the wind-up.
    static bool Follows(string role) => role is not ("shield" or "wraith" or "vele" or "kaukas" or "zaltys" or "grain" or "sheet");
    // For how many ticks before the blow the aim stands still. A stare fixes it from the beginning.
    public static int Lock(Soldier e) => e.Fixed ? int.MaxValue : e.Role switch { "bow" or "priest" => 23, "levy" or "shield" => 24, "spear" or "knight" => 23, _ => 27 };
}

