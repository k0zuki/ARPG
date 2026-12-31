using System.Globalization;
using Microsoft.Xna.Framework.Input;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// Lets someone play who cannot hold a key and watch at the same time, such as an AI (design/ideas/T-003).
// A text file holds the orders. The whole file is played again from the start every time, so a longer file continues the same run.
// The helper uses the same keys as a player. It walks as it was told, and knows only what is on the screen and on the forest map.
public sealed partial class CrossingGame
{
    const int Reaction = 15, Habit = 8; // A warning is noticed after a quarter of a second. From this level on a list of wishes may choose.
    static readonly Dictionary<string, Vec> Compass = new() { ["n"] = -Vec.UnitY, ["s"] = Vec.UnitY, ["e"] = Vec.UnitX, ["w"] = -Vec.UnitX, ["ne"] = Unit(new(1, -1)), ["nw"] = Unit(new(-1, -1)), ["se"] = Unit(new(1, 1)), ["sw"] = Unit(new(-1, 1)) };
    Queue<string>? orders;
    string[] wishes = [];
    readonly Dictionary<Soldier, int> noticed = [];
    Vec heading, post;
    bool dashed; int looks;
    // True when a picture is wanted.
    bool PlayStep()
    {
        if (renderCount < looks) return true; // The last picture is not drawn yet.
        orders ??= new(File.ReadAllLines(args[2]).Select(l => l.Split('#')[0].Trim()).Where(l => l != ""));
        while (orders.TryDequeue(out string? line))
        {
            var w = line.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine("> " + line);
            if (w[0] == "hero")
            {
                pick = int.Parse(w[1]) - 1; seed = int.Parse(w[3]); span = 0; examples = false; memory = new(); StartOak(true); heading = Vec.Zero; Report(); continue;
            }
            var s = oak ?? throw new InvalidOperationException("The first line must be: hero 1 seed 7001");
            if (w[0] == "look") { looks++; return true; }
            if (w[0] == "prefer") { wishes = line[6..].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries); continue; }
            if (s.Mode is State.Won or State.Lost) { Console.WriteLine("  The run is over."); continue; }
            if (w[0] == "go") Go(s, (int)(double.Parse(w[1], CultureInfo.InvariantCulture) * 60), w[2..]);
            else if (s.Mode != State.Draft) Console.WriteLine("  Nothing to choose now.");
            else if (w[0] == "redraw") { Hold(Keys.R); Hold(); }
            else if (w[0] == "take") Take(int.Parse(w[1]) - 1);
            else throw new InvalidOperationException("Unknown order: " + line);
            Report();
        }
        Console.WriteLine($"Looks used: {looks}"); Exit(); return false;
    }
    void Hold(params Keys[] keys) => OakInput(new KeyboardState(keys), default, default, true);
    void Take(int i) { Hold(); Hold(Keys.D1 + i); Hold(); }
    void Go(Run s, int ticks, string[] how)
    {
        string? bad = how.FirstOrDefault(h => !Compass.ContainsKey(h) && h is not ("near" or "mid" or "far" or "marshal" or "boxes" or "hold" or "ferry"));
        if (bad != null) throw new InvalidOperationException("Unknown word: " + bad);
        post = s.P; int end = s.Tick + ticks;
        while (s.Tick < end && s.Mode is State.Fight or State.Draft)
        {
            if (s.Mode == State.Draft)
            {
                if (s.Level < Habit || wishes.Length == 0 || s.Trading || s.Joining) return;
                int at = wishes.Select(x => s.Options.FindIndex(o => o.Name.Equals(x, StringComparison.OrdinalIgnoreCase))).FirstOrDefault(i => i >= 0, 0);
                Console.WriteLine($"  {Clock(s.Tick)} took {s.Options[at].Name}"); Take(at); continue;
            }
            foreach (var e in s.Mobs) if (e.Wind > s.Tick && s.InView(e.P)) noticed.TryAdd(e, s.Tick); else noticed.Remove(e);
            bool dash = false;
            if (s.Tick % 6 == 0) dash = Steer(s, how);
            int hp = s.Hp, hits = s.Hits; string note = s.Notice;
            List<Keys> keys = [];
            if (heading.X > .1f) keys.Add(Keys.D); if (heading.X < -.1f) keys.Add(Keys.A);
            if (heading.Y > .1f) keys.Add(Keys.S); if (heading.Y < -.1f) keys.Add(Keys.W);
            if (dash && !dashed) keys.Add(Keys.Space); dashed = dash;
            Hold([.. keys]);
            if (s.Hits > hits) Console.WriteLine($"  {Clock(s.Tick)} hit by {B.Enemies.First(d => d.Id == s.LastSource).Name}, {hp} to {s.Hp} HP");
            if (s.Notice != note && s.Notice != "") Console.WriteLine($"  {Clock(s.Tick)} {s.Notice}");
        }
    }
    // Would this enemy's blow land here? The marks on the ground show the same.
    static bool Lands(Soldier e, Vec q)
    {
        string k = e.Role; const float body = .35f;
        if (e.Charging) return Segment(q, e.P, e.Aim) < 1.15f + body;
        if (k == "sheet") { var side = Skuodas.Run.Cross(e.Face) * 3.2f; return Segment(q, e.Aim - side, e.Aim + side) < .85f + body; }
        if (k == "grain") return Enumerable.Range(0, 3).Any(i => Dist(q, Skuodas.Run.Patch(e, i)) < 1.1f + body);
        if (Skuodas.Run.LineAttack(k)) return Segment(q, e.P, e.Aim) < Skuodas.Run.Lane(k) + body;
        if (Skuodas.Run.SpotAttack(k)) return Dist(q, e.Aim) < 1.32f + body;
        return Dist(q, e.P) < Skuodas.Run.Reach(k) + body && Vec.Dot(Unit(q - e.P), e.Face) > MathF.Cos(Math.Min(MathF.PI, Skuodas.Run.Arc(k) + .2f));
    }
    // Chooses one of the eight directions, or to stand. Returns whether to dash.
    bool Steer(Run s, string[] how)
    {
        float keep = how.Contains("near") ? 1.9f : how.Contains("far") ? 5.5f : 3.4f, pace = s.Stats.Walk * .001f;
        var mobs = s.Mobs.Where(e => e.Alive && s.InView(e.P)).ToArray();
        var warned = mobs.Where(e => noticed.TryGetValue(e, out int since) && s.Tick - since >= Reaction).ToArray();
        var running = mobs.Where(e => e.Rush > s.Tick || e.Leap > s.Tick).ToArray();
        var nearest = mobs.MinBy(e => Dist(e.P, s.P));
        Vec? goal = how.Contains("ferry") && s.Calling ? Skuodas.Run.Landing : how.Contains("marshal") ? s.Mobs.FirstOrDefault(e => e.Bearer)?.P : null;
        var weapon = s.Drops.Where(d => d.Weapon).OrderBy(d => Dist(d.P, s.P)).FirstOrDefault(); if (weapon != null) goal = weapon.P;
        else if (how.Contains("boxes")) goal ??= s.Caches.Where(c => Dist(c.P, s.P) < 40).OrderBy(c => Dist(c.P, s.P)).FirstOrDefault()?.P;
        if (goal is { } far && !Terrain.Sight(s.P, far, .4f)) { s.Nav.Fill(far); goal = s.Nav.Towards(s.P, far); s.Nav.Fill(s.P); }
        // One thing on the ground at a time, or heaps on both sides would hold the hero in the middle. Those lying together count more.
        var lying = s.Drops.Where(d => !d.Weapon && !d.Flying && Dist(d.P, s.P) < 12 && (d.Kind != "bread" || s.Hp < s.MaxHp - 10)).ToArray();
        var find = lying.MaxBy(d => (d.Kind == "bread" ? 8 : lying.Count(o => Dist(o.P, d.P) < 2) + 1) / (Dist(d.P, s.P) + 2) - (mobs.Any(e => Dist(e.P, d.P) < 1.5f) ? 1 : 0));
        float Danger(Vec q)
        {
            float sum = 0;
            foreach (var e in warned) if (Lands(e, q)) sum += e.Wind - s.Tick < 40 ? 24 : 10;
            foreach (var e in running) if (Segment(q, e.P, e.P + e.Face * 6) < 1.4f) sum += 24;
            foreach (var shot in s.Shots) if (shot.Owner != null && s.InView(shot.P) && Segment(q, shot.P, shot.P + shot.V * 24) < .8f) sum += 20;
            foreach (var a in s.Areas) if (a.Kind is "plague" or "nightmare" && a.Includes(q)) sum += 18;
            return sum;
        }
        var best = Vec.Zero; float top = float.MinValue, risk = 0;
        foreach (var dir in Compass.Values.Prepend(Vec.Zero))
        {
            var q = Terrain.Slide(s.P, dir * pace * 15); q = Terrain.Slide(q, dir * pace * 15);
            float moved = Dist(s.P, q), danger = Math.Max(Danger(q), .6f * Danger((s.P + q) / 2)), score = -danger + .7f * Vec.Dot(dir, heading) + .5f * moved;
            foreach (var e in mobs) { float d = Dist(q, e.P); if (d < keep && e.Stunned < s.Tick) score -= (keep - d) * (keep - d) * .55f; }
            // Where there is still room a little further on.
            var on = Terrain.Slide(q, dir * 2.5f); score += .6f * Dist(q, on);
            foreach (var e in mobs) { float d = Dist(on, e.P); if (d < keep) score -= (keep - d) * .3f; }
            if (nearest != null && Dist(nearest.P, s.P) > keep + 1.5f) score += 1.2f * (Dist(nearest.P, s.P) - Dist(nearest.P, q));
            foreach (var h in how) if (Compass.TryGetValue(h, out var to)) score += 3 * Vec.Dot(dir, to);
            if (how.Contains("hold")) score -= 1.3f * Math.Max(0, Dist(q, post) - 1.5f);
            if (goal is { } g) score += 1.6f * (Dist(s.P, g) - Dist(q, g));
            if (find != null) score += (find.Kind == "bread" ? 1.6f : 1.1f) * (Dist(find.P, s.P) - Dist(find.P, q));
            if (score > top) { top = score; best = dir; risk = danger; }
        }
        heading = best;
        bool struck = warned.Any(e => e.Wind - s.Tick is > 0 and <= 14 && Lands(e, s.P)) && risk >= 20;
        return s.Tick >= s.Dash && best != Vec.Zero && (struck || mobs.Count(e => Dist(e.P, s.P) < 1.6f) >= 5);
    }
    void Report()
    {
        var s = oak!;
        Console.WriteLine($"  {Clock(s.Tick)}  {s.Hp}/{s.MaxHp} HP  level {s.Level}  {s.Amber} amber  {s.Kills} slain  {s.Hits} hits taken  {(s.Night ? "night" : "day")}  {s.Stage.Name}  wave {s.Wave}");
        Console.WriteLine("  " + string.Join("   ", s.Slots.Select(x => $"{x.Skill.Name} {x.Level} [{string.Join(", ", x.Links.Select(l => Links[l].Name + (x.Rank(l) > 1 ? " " + x.Rank(l) : "")))}]")));
        if (s.Mode is State.Won or State.Lost) { Console.WriteLine($"  {(s.Mode == State.Won ? "SURVIVED" : "DIED")}   {s.Result}   {s.Source}"); return; }
        Console.WriteLine("  On screen: " + string.Join(", ", s.Mobs.Where(e => s.InView(e.P)).GroupBy(e => e.Bearer ? "marshal with a weapon" : e.D.Name).Select(g => $"{g.Count()} {g.Key}")));
        if (s.Mode == State.Draft) for (int i = 0; i < s.Options.Count; i++)
            {
                var o = s.Options[i]; Console.WriteLine($"  {i + 1}. {(o.Kind is "link" or "rise" or "swap" or "level" ? $"{o.Name}, for {s.Slots[o.Slot].Skill.Name}{(o.Kind is "rise" or "level" ? ", next level" : "")}" : o.Name)}: {o.Detail} {o.Cost} {o.Excludes}");
            }
    }
}
