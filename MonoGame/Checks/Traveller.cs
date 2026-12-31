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
    // One long fight played twice by the same player, without the tree and with one build from design/ideas/T-006/steps.json. Whenever less than half his health is left he is healed in full, so both fights last 15 minutes.
    // What counts is how much health the enemies take from him and how many of them stand around. He chooses the first card, plays plainly and never goes back for anything.
    public static void Measure(string file, string build, int hero, int seed)
    {
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(file));
        string[] path = [.. doc.RootElement.GetProperty("builds").EnumerateArray().Single(b => b.GetProperty("name").GetString() == build).GetProperty("path").EnumerateArray().Select(k => k.GetString()!).Where(k => Grove.Steps[k].Kind != "Gate")];
        foreach (string[] steps in new[] { [], path })
        {
            Run r = new(hero, seed, nodes: steps, longFight: true); var dir = Vector2.UnitX;
            Console.WriteLine($"{r.Hero.Name}, {steps.Length} steps, {r.MaxHp} health");
            int kills = 0, hits = 0, lost = 0, healed = 0, night = 0, dark = 0, day = 0, ticks = 0; long alive = 0;
            while (r.Mode is State.Fight or State.Draft)
            {
                if (r.Mode == State.Draft) { r.Choose(Math.Max(0, r.Options.FindIndex(o => o.Id is "life" or "pierce" or "after" or "volley" or "shards" or "health"))); continue; }
                if (r.Tick % 10 == 0) dir = Steer(r);
                var danger = r.Mobs.Any(e => e.Wind > r.Tick && e.Wind - r.Tick <= 10 && (Dist(e.P, r.P) < 2.5f || Dist(e.Aim, r.P) < 1.6f));
                int had = r.Hp, mended = r.HealTotal; r.Advance(dir, danger);
                int wound = Math.Max(0, had + r.HealTotal - mended - r.Hp); lost += wound; ticks++; alive += r.Mobs.Count;
                if (r.Night) { night += wound; dark++; } else day += wound;
                if (r.Mode != State.Lost && r.Hp * 2 < r.MaxHp) { r.Hp = r.MaxHp; healed++; }
                if (r.Tick % 10800 == 0 || r.Mode is State.Lost or State.Won)
                {
                    Console.WriteLine($"  to {r.Tick / 3600f,4:F1} min  L{r.Level,-2} kills {r.Kills - kills,4}  hits {r.Hits - hits,3}  health lost {lost,4}  healed in full {healed}  enemies around {alive / Math.Max(1, ticks),3}");
                    kills = r.Kills; hits = r.Hits; lost = healed = ticks = 0; alive = 0;
                }
            }
            Console.WriteLine($"  {r.Mode}, {r.Kills} slain, health lost a minute by night {night * 3600f / Math.Max(1, dark):F0}, by day {day * 3600f / Math.Max(1, r.Tick - dark):F0}; {string.Join(", ", r.Slots.Select(x => $"{x.Skill.Name} {x.Level} [{string.Join(" ", x.Links)}]"))}; called {r.Called}, doubled {r.Doubled}");
        }
    }
    // A tree of 40 points for these weapons: always the road that brings most for each point. Steps that would sleep count for nothing. Firm Footing is left out, because this player never stands still.
    static HashSet<string> Fitting(string[] weapons)
    {
        bool Meets(string need, HashSet<string> learned) => need[0] switch
        {
            '=' => false,
            '@' => learned.Contains(need[1..]),
            '#' => weapons.Any(w => Forms[w].Tags.Contains(need[1..])),
            '>' => weapons.Any(w => Arts[w].Period >= double.Parse(need[1..], System.Globalization.CultureInfo.InvariantCulture)),
            '<' => weapons.Any(w => Arts[w].Period <= double.Parse(need[1..], System.Globalization.CultureInfo.InvariantCulture)),
            _ => weapons.Any(w => Forms[w].Facts.Contains(need))
        };
        double Worth(Step n, HashSet<string> learned) => n.Pair != null || n.Call != null || n.Needs?.All(g => g.Any(e => Meets(e, learned))) == false ? 0
            : n.Kind switch { "Road" => 1, "Dash" => 1, "Small" => 1.5, "Keystone" => n.Id == "storm.shut" ? 0 : 6, _ => 3 };
        HashSet<string> best = []; double top = 0;
        foreach (string gate in Grove.Gates)
        {
            HashSet<string> learned = []; double sum = 0; var all = new Merits(Grove.Web.Points, Grove.Locks.Keys.ToHashSet(), false);
            while (learned.Count < Grove.Web.Points)
            {
                var next = Grove.Web.Nodes.Where(n => n.Kind != "Gate" && !learned.Contains(n.Id) && Grove.Against(gate, learned, n.Id, all) == "")
                    .Select(n => Grove.Road(gate, learned, n.Id)).Where(road => road.All(k => Grove.Steps[k].Kind != "Keystone" || k == road[^1]))
                    .Select(road => (road, worth: road.Sum(k => Worth(Grove.Steps[k], learned)))).OrderByDescending(x => x.worth / x.road.Count).ThenBy(x => x.road[^1], StringComparer.Ordinal).FirstOrDefault();
                if (next.road == null) break;
                learned.UnionWith(next.road); sum += next.worth;
            }
            if (sum > top) { top = sum; best = learned; }
        }
        return best;
    }
    // Every hero, the same four weapons in the same order with and without the tree, several fights each. Neither calls, One for Each and joined weapons nor the smithy take part.
    public static void Compare(int seed, int fights)
    {
        var total = new double[2, 5, 4];
        for (int h = 0; h < B.Heroes.Length; h++)
        {
            string[] weapons = [.. B.Heroes[h].Path.Select(x => x.Skill).Distinct()]; var tree = Fitting(weapons);
            Console.WriteLine($"{B.Heroes[h].Name}: {string.Join(", ", weapons)}. {tree.Count} steps: {string.Join(", ", tree.Where(k => Grove.Steps[k].Kind is "Keystone" or "Named" or "Crossing").Select(k => Grove.Steps[k].Name))}");
            foreach (int side in new[] { 0, 1 })
            {
                double[] sum = new double[4], late = new double[4]; List<string> fell = [];
                for (int n = 0; n < fights; n++)
                {
                    Run r = new(h, seed + n, nodes: side == 0 ? [] : tree, longFight: true); var dir = Vector2.UnitX; int first = 0; Dictionary<int, int> health = [];
                    while (r.Mode is State.Fight or State.Draft)
                    {
                        if (r.Mode == State.Draft) { Settle(r, weapons); continue; }
                        if (r.Tick % 10 == 0) dir = Steer(r);
                        var danger = r.Mobs.Any(e => e.Wind > r.Tick && e.Wind - r.Tick <= 10 && (Dist(e.P, r.P) < 2.5f || Dist(e.Aim, r.P) < 1.6f));
                        foreach (var e in r.Mobs) health[e.Id] = e.Hp;
                        var before = r.Mobs.ToArray(); int kills = r.Kills, had = r.Hp, mended = r.HealTotal; r.Advance(dir, danger);
                        double dealt = before.Sum(e => Math.Max(0, health[e.Id] - Math.Max(0, e.Hp))), wound = Math.Max(0, had + r.HealTotal - mended - r.Hp);
                        int part = Math.Min(4, (r.Tick - 1) / 10800); double[] now = [r.Kills - kills, dealt, wound, r.Mobs.Count / 10800d];
                        for (int j = 0; j < 4; j++) { total[side, part, j] += now[j]; sum[j] += now[j] / (j == 3 ? 5 : 1); if (part == 4) late[j] += now[j]; }
                        if (r.Mode != State.Lost && r.Hp * 2 < r.MaxHp) { if (first == 0) first = r.Tick; r.Hp = r.MaxHp; }
                    }
                    fell.Add($"{first / 3600f:F1}"); if (r.Mode != State.Won) Console.WriteLine("  this fight ended early, by one blow");
                }
                Console.WriteLine($"  {(side == 0 ? "no tree" : "tree   ")}  slain {sum[0] / fights,5:F0}  damage {sum[1] / fights / 1000,5:F0}k  health lost {sum[2] / fights,5:F0}  around {sum[3] / fights,3:F0}   last 3 min: slain {late[0] / fights,4:F0}  damage {late[1] / fights / 1000,4:F0}k  health lost {late[2] / fights,4:F0}  around {late[3] / fights,3:F0}   first below half at {string.Join(", ", fell)} min");
            }
        }
        int all = B.Heroes.Length * fights;
        for (int part = 0; part < 5; part++) for (int side = 0; side < 2; side++)
            Console.WriteLine($"ALL  {part * 3,2} to {part * 3 + 3,2} min  {(side == 0 ? "no tree" : "tree   ")}  slain {total[side, part, 0] / all,5:F0}  damage {total[side, part, 1] / all / 1000,5:F0}k  health lost {total[side, part, 2] / all,5:F0}  around {total[side, part, 3] / all,3:F0}");
    }
    // Every find brings the next weapon of the list, then a level for the lowest one. Of the ordinary cards he takes supports first.
    static void Settle(Run r, string[] weapons)
    {
        int At(params string[] kinds) => r.Options.FindIndex(o => kinds.Contains(o.Kind));
        if (r.Hailing) { r.Choose(r.Options.Count - 1); return; }
        if (r.Trading) { r.Choose(At("keep")); return; }
        if (r.Arming)
        {
            var next = weapons.FirstOrDefault(w => r.Slots.All(s => s.Id != w)); int low = Enumerable.Range(0, r.Slots.Count).MinBy(i => r.Slots[i].Level);
            if (next != null && r.Slots.Count < 4) r.Options = [new("weapon", next, r.Slots.Count, Arts[next].Name, "", "")];
            else if (!r.Slots[low].Full) r.Options = [new("level", r.Slots[low].Id, low, r.Slots[low].Skill.Name, "", "")];
            r.Choose(Math.Max(0, At("later", "weapon", "level"))); return;
        }
        r.Choose(Math.Max(0, At("link", "rise")));
    }
}
