using Skuodas;
using System.Numerics;
using static Skuodas.Data;

// A repeatable mobile player. It reads visible warnings, seeks drops and avoids groups.
// No immunity, stat boosts, starting perks or knowledge of future spawns.
static class Traveller
{
    static Vector2 Steer(Run run)
    {
        var p = run.P;
        var goals = run.Drops.Where(x => run.InView(x.P)).ToArray();
        var mobs = run.Mobs.Where(x => Dist(p, x.P) < 9).ToArray();
        Vector2 best = run.Face; float top = float.MinValue;
        for (int i = 0; i < 20; i++)
        {
            var dir = Dir(i * MathF.PI / 10);
            var q = Terrain.Slide(p, dir * 2.7f);
            float score = Dist(p, q) * 4 + Vector2.Dot(run.Face, dir) * 2.7f;
            foreach (var e in mobs)
            {
                float d = Dist(q, e.P);
                if (e.Wind > run.Tick && e.Wind - run.Tick < 30 && e.Stunned < run.Tick)
                {
                    var aim = e.P + e.Face * Run.Reach(e.Role);
                    if (Segment(q, e.P, aim) < 1.45f || Dist(e.Aim, q) < 1.3f) score -= 16;
                }
                if (e.Stunned < run.Tick && d < 4.2f) score -= (4.2f - d) * (e.Ready <= run.Tick + 25 ? 2.45f : .55f);
                if (e.Bearer && d < 7) score += (7 - d) * 1.3f;
            }
            foreach (var x in goals)
            {
                var value = x.Weapon ? 7 : x.Kind == "bread" && run.Hp < run.MaxHp - 12 ? 6 : x.Kind == "acorn" ? .34f : .05f;
                score += value * (Dist(p, x.P) - Dist(q, x.P));
            }
            foreach (var c in run.Caches) if (Dist(c.P, p) < 12) score += 1.75f * (Dist(c.P, p) - Dist(c.P, q));
            if (score > top) { top = score; best = dir; }
        }
        return best;
    }
    public static void Trials(int seed, bool longFight = false)
    {
        for (int i = 0; i < 10; i++)
        {
            Run r = new(i, seed, longFight: longFight);
            Vector2 dir = Vector2.UnitX;
            while (r.Mode is State.Fight or State.Draft)
            {
                if (r.Mode == State.Draft)
                {
                    int best = r.Options.FindIndex(o => o.Id is "life" or "pierce" or "after" or "volley" or "shards" or "health");
                    r.Choose(Math.Max(0, best)); continue;
                }
                if (r.Tick % 10 == 0) dir = Steer(r);
                var danger = r.Mobs.Any(e => e.Wind > r.Tick && e.Wind - r.Tick <= 10 && (Dist(e.P, r.P) < 2.5f || Dist(e.Aim, r.P) < 1.6f));
                r.Advance(dir, danger);
            }
            Console.WriteLine($"{r.Hero.Id}  t={r.Tick / 60}  HP {r.Hp}  L{r.Level}  first {r.FirstChoice / 60f:F1}  {r.Kills}/{r.Spawned}  hit {r.Hits}/{r.Attacks}  peak {r.Peak}  loot {r.Broken} amber {r.Amber} steal {r.Leached}  {string.Join("/", r.Slots.Select(s => s.Id))}");
        }
    }
}
