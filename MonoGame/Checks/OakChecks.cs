using Skuodas;
using System.Numerics;
using static Skuodas.Data;
static class OakChecks
{
    public record Case(string Source, string Target, string Type, int Raw, int Damage, int Hits);
    public record TestData(Case[] Skills, Case[] Enemies);
    static void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
    static void Play(Run run, int end = 14400, bool immune = false, bool motion = true)
    {
        var start = run.P;
        while (run.Tick < end && run.Mode is State.Fight or State.Draft)
        {
            if (run.Mode == State.Draft)
            {
                Check(run.Options.Count > 0, "empty draft");
                run.Choose(0); Check(run.Legal(), "illegal draft"); continue;
            }
            if (immune) run.Safe = end + 1;
            var target = start + new Vector2(6 * MathF.Cos(run.Tick * .0105f), 4 * MathF.Sin(run.Tick * .0105f));
            run.Advance(motion ? Unit(target - run.P) : default);
            Check(Terrain.Free(run.P), "Hero outside walkable floor");
            Check(run.Hp >= 0 && run.Hp <= run.MaxHp, "bad health");
        }
    }
    public static void Verify()
    {
        var tests = Read<TestData>("fixtures");
        foreach (var t in tests.Skills.Concat(tests.Enemies))
        {
            var d = Ranks.GetValueOrDefault(t.Target) ?? B.Heroes.Single(s => s.Id == t.Target);
            var (raw, kind) = Arts.TryGetValue(t.Source, out var skill) ? (skill.Raw, skill.Type) : (Ranks[t.Source].Attack.Raw, Ranks[t.Source].Attack.Type);
            int hit = Packet(raw, kind, d);
            Check(hit == t.Damage && Math.Ceiling(d.Hp / (double)hit) == t.Hits, t.Source + " vs " + t.Target);
        }
        Check(new Terrain().Fill(Pos(0)) == 14689, "forest connectivity");
        Console.WriteLine($"PASS  {tests.Skills.Length + tests.Enemies.Length} damage fixtures and 14,689 walkable tiles");
        Specials();
        Clashes();
        Fitting();
        Habits();
        Surges();
        Prices();
        Rungs(); Nights();
        Climbs();
        Rewards();
        Roads();
        Conditions();
        Dashes();
        Lessons();
        Says();
        Newcomers();
        Bargains();
        Fires();
        Limits();
        Voices();
        EvolutionChecks.Verify();
        FeatChecks.Verify();
        var gate = new Run(0);
        var sheet = gate.Spawn(Ranks["plague.sheet"], gate.P + Vector2.UnitX);
        gate.Tick = 1; gate.Impact(sheet, 10); int hp = gate.Hp; gate.Impact(sheet, 10); Check(gate.Hp == hp && gate.Sick > 0, "grace");
        gate.Mobs.Clear(); gate.WaveIndex = 26; gate.Hp = 1; Play(gate, 362, true, false); Check(gate.Hp == 1, "sickness killed player");
        foreach (var h in B.Heroes)
        {
            var test = new Run(Array.IndexOf(B.Heroes, h));
            test.Slots.Clear();
            for (int lv = 1; lv <= 19; lv++)
            {
                foreach (var s in h.Path)
                {
                    if (s.Level == lv) test.Slots.Add(new(s.Skill));
                    if (lv == s.LinkLevel) test.Slots.Single(z => z.Id == s.Skill).Links.Add(s.Link);
                    if (s.More.TryGetValue(lv, out var id)) test.Slots.Single(z => z.Id == s.Skill).Links.Add(id);
                }
                Check(test.Legal(), h.Id + " link at L" + lv);
            }
        }
        Console.WriteLine("PASS  ten planner paths through level 19, hit immunity and non-lethal Sickness");
        var saved = new Run(0, god: "death"); var blow = saved.Spawn(Ranks["livonian.levy"], saved.P + Vector2.UnitX);
        saved.Tick = 1; saved.Sick = 9999; saved.Hp = 1; saved.Impact(blow, 500);
        Check(saved.RescueUsed && saved.Hp == 1 + Round(.4 * saved.MaxHp), "Giltinė heals in full during Sickness");
        Check(new Run(0, god: "earth").CanEat && !new Run(0).CanEat, "only Žemyna offers bread");
        Console.WriteLine("PASS  Giltinė's full heal and Žemyna's bread");
        for (int i = 0; i < 10; i++)
        {
            var r = new Run(i, 5001); Play(r);
            Console.WriteLine($"{r.Hero.Id}  t={r.Tick / 60}  HP {r.Hp}  L{r.Level}  first {r.FirstChoice / 60f:F1}  {r.Kills}/{r.Spawned}  hit {r.Hits}/{r.Attacks}  peak {r.Peak}");
        }
        var repeat = new Run(0, 5001); Play(repeat);
        var replay = new Run(0, 5001); Play(replay);
        Check(repeat.Hp == replay.Hp && repeat.Kills == replay.Kills && repeat.History.SequenceEqual(replay.History) && repeat.Tick == replay.Tick, "seed drift");
        Console.WriteLine("PASS  replayed movement and draft, identical outcome");
        var idle = new Run(0, 5001); Play(idle, motion: false); Check(idle.Mode == State.Lost, "standing still should be dangerous");
        foreach (var b in Plan.Builds)
        {
            var r = new Run(0, 5001, example: b); Play(r, 3900, true);
            Check(r.Kills > 0, "showcase " + b.Name);
        }
        Console.WriteLine("PASS  all 8 planner builds run with valid links");
        var route = new Run(1, 5001, true);
        for (int i = 0; i < 4; i++)
        {
            Play(route, 14400, true);
            Check(route.Mode == (i < 3 ? State.Rest : State.Won) && route.WaveIndex == 26 && route.TimeLeft == 0, "four fight route");
            Console.WriteLine($"PASS  {route.Stage.Name}  t={route.Tick / 60}  L{route.Level}  spawned {route.Spawned}  kills {route.Kills}  peak {route.Peak}  immunity enabled");
            route.Cross();
        }
        var vigil = new Run(1, 5001, longFight: true); HashSet<string> met = [];
        while (vigil.Mode is State.Fight or State.Draft)
        {
            if (vigil.Mode == State.Draft) { vigil.Choose(0); continue; }
            vigil.Safe = vigil.Limit + 1;
            vigil.Advance(Unit(Pos(0) + new Vector2(6 * MathF.Cos(vigil.Tick * .0105f), 4 * MathF.Sin(vigil.Tick * .0105f)) - vigil.P));
            met.UnionWith(vigil.Mobs.Select(e => e.D.Id));
        }
        Check(vigil.Mode == State.Won && vigil.Tick == 54000 && vigil.WaveIndex == vigil.Arrivals.Length, "long fight");
        Check(met.Count == B.Enemies.Length, "long fight misses " + string.Join(",", B.Enemies.Select(e => e.Id).Except(met)));
        Console.WriteLine($"PASS  long fight  t={vigil.Tick / 60}  L{vigil.Level}  spawned {vigil.Spawned}  kills {vigil.Kills}  amber {vigil.Amber}  peak {vigil.Peak}  all {met.Count} enemy types, immunity enabled");
    }
    static void Clashes()
    {
        var r = new Run(1); r.Slots[0].Links = ["bolt"]; r.Slots.Add(new("bow"));
        Check(r.Legal() && r.Fits(1, "pierce") && !r.Fits(1, "frost") && !r.Fits(0, "frost"), "one conversion in the whole build");
        r = new Run(3); Check(!r.Fits(0, "rain") && r.Fits(0, "coals"), "fire and rain on one weapon");
        r = new Run(7); r.Slots[0].Links = ["homing"]; Check(r.Fits(0, "pierce") && !r.Fits(0, "orbit"), "homing cannot orbit");
        r.Slots[0].Links.Clear(); r.Slots.Add(new("jar")); Check(r.Fits(0, "orbit") && !r.Fits(1, "orbit"), "arrows orbit, a jar does not");
        r = new Run(1); r.Slots.Add(new("omen")); Check(!r.Fits(1, "mark"), "a mark nobody uses");
        r.Slots.Add(new("bow")); Check(r.Fits(1, "mark") && !r.Fits(0, "mark"), "a mark for the bow, but not from a hammer");
        r = new Run(1, nodes: ["00", "01", "02", "03", "04"]); Check(!r.Fits(0, "aidas"), "Wrong Choir without a voice");
        r.Slots.Add(new("drum")); Check(r.Fits(0, "aidas"), "Wrong Choir with the drum");
        Console.WriteLine("PASS  one conversion, fire against rain, homing, marks and Wrong Choir");
    }
    static void Surges()
    {
        var w = T.Long.Surge; var stages = T.Long.Phases;
        Check(w.Growth > 1 && w.Pour < w.Every && stages[0].From == 0 && stages.All(p => p.From % w.Every == 0 && 2 * p.Trained <= w.Pour), "the plan of the waves");
        Check(stages.Zip(stages.Skip(1), (a, b) => b.From > a.From && b.Hp > a.Hp && b.Hit > a.Hit && b.Trained > a.Trained).All(x => x), "every stage is harder than the one before");
        var r = new Run(1, 5001, longFight: true); r.Slots[0].Due = 99999; int[] born = new int[w.Every]; List<float> from = [];
        for (int i = 0; i < w.Every * 60 - 1; i++)
        {
            int had = r.Spawned; r.Safe = r.Tick + 100; r.Advance(default); born[r.Tick / 60] += r.Spawned - had;
            if (r.Spawned > had && r.Tick < w.Pour * 60) from.AddRange(r.Mobs.TakeLast(r.Spawned - had).Select(e => Angle(e.P - r.P)));
        }
        int body = born.Take(w.Pour + 1).Sum(), ebb = born.Skip(w.Pour + 1).Sum();
        Check(body > 3 * ebb && ebb > 0 && Math.Abs(body + ebb - w.First) < 6, $"a wave comes and ebbs  {body} and {ebb}");
        float side = Angle(from.Aggregate(Vector2.Zero, (sum, a) => sum + Dir(a)));
        Check(from.Count(a => MathF.Abs(MathF.IEEERemainder(a - side, MathF.Tau)) < 1) > from.Count * .6f, "the first wave comes from one side");
        r.Mobs.Clear(); r.Tick = stages[1].From * 60 - 1; r.WaveIndex = Array.IndexOf(r.Arrivals, stages[1].From); r.Advance(default);
        Check(r.Stage == stages[1] && r.Wave == stages[1].From / w.Every + 1 && r.Mobs.Any(e => e.Role == "marshal"), "a stage opens with its commander");
        Console.WriteLine($"PASS  waves of the long fight: {body} soldiers, then {ebb}, and {stages.Length} stages");
    }
    static void Habits()
    {
        Vector2 Open(Run r) => Enumerable.Range(0, 64).Select(i => Dir(i * MathF.Tau / 64)).First(v => Terrain.Sight(r.P, r.P + v * 10, .5f));
        void Wait(Run r, int ticks) { for (int i = 0; i < ticks && r.Mode == State.Fight; i++) r.Advance(default); }
        var a = new Run(1) { WaveIndex = 26 }; var way = Open(a);
        var shield = a.Spawn(Ranks["livonian.shield"], a.P + way * 6); shield.Face = -way;
        Check(a.Guards(shield, a.P) && !a.Guards(shield, a.P + way * 9), "shield covers only the front");
        shield.Stunned = a.Tick + 60; Check(!a.Guards(shield, a.P), "stagger opens the shield");
        a.Mobs.Clear();
        a.Spawn(Ranks["teutonic.banner"], a.P + way * 9); var led = a.Spawn(Ranks["teutonic.levy"], a.P + way * 8); var other = a.Spawn(Ranks["livonian.levy"], a.P + way * 8);
        Wait(a, 16); Check(led.Standard > a.Tick && other.Standard == 0, "standard drives its own side");
        var b = new Run(1) { WaveIndex = 26 }; int full = b.Hp;
        var knight = b.Spawn(Ranks["livonian.knight"], b.P + way * 7); knight.Ready = 0;
        Wait(b, 3); Check(knight.Charging && knight.Wind > b.Tick, "knight announces his charge");
        Wait(b, 105); Check(knight.Struck && b.Hp < full, "charge strikes a standing hero");
        foreach (string id in new[] { "livonian.marshal", "night.zaltys", "night.kaukas" })
            foreach (bool aside in new[] { false, true })
            {
                var l = new Run(1) { WaveIndex = 26, Tick = 6000 }; l.Slots[0].Due = 99999; l.Caches.Clear(); int whole = l.Hp;
                var chief = l.Spawn(Ranks[id], l.P + way * 4.5f); chief.Ready = 0; float most = 0;
                for (int i = 0; i < 130 && chief.Released < 0; i++) { var was = chief.P; l.Advance(default); most = MathF.Max(most, Dist(was, chief.P)); }
                if (aside) l.P += Run.Cross(way) * 2;
                for (int i = 0; i < 30; i++) { var was = chief.P; l.Advance(default); most = MathF.Max(most, Dist(was, chief.P)); }
                Check(most < .25f, $"{id} jumps {most} tiles at once");
                if (id != "night.kaukas") Check(aside == (l.Hp == whole), id + (aside ? " strikes beside his lane" : " misses a standing hero"));
            }
        var c = new Run(1) { WaveIndex = 26 };
        var priest = c.Spawn(Ranks["livonian.priest"], c.P + way * 9);
        Soldier[] hurt = [c.Spawn(Ranks["livonian.shield"], c.P + way * 8), c.Spawn(Ranks["livonian.levy"], c.P + way * 7), c.Spawn(Ranks["teutonic.levy"], c.P + way * 6)];
        foreach (var e in hurt) { e.Hp = 40; e.Pin = 1000; }
        Wait(c, 125); Check(hurt[0].Hp > 40 && hurt[1].Hp > 40 && hurt[2].Hp == 40, "a prayer heals everyone of its Order"); Check(hurt.Take(2).All(e => e.Hp - 40 >= Round(e.Max * .1)), "a prayer gives a share of the full health");
        priest.Stunned = c.Tick + 10; Wait(c, 2); Check(priest.Pray == 0 && priest.Broken > c.Tick, "a stagger breaks the prayer");
        var d = new Run(1) { WaveIndex = 26 }; var archer = d.Spawn(Ranks["teutonic.bow"], d.P + way * 4);
        Wait(d, 150); Check(Dist(archer.P, d.P) > 6.5f && d.Attacks > 0, "crossbowman takes a place at a distance and shoots");
        Check(archer.Post is { } post && Terrain.Sight(post, d.P, .3f), "crossbowman chooses open ground");
        var n = new Run(1, 5001, longFight: true); n.Slots[0].Due = 99999; List<Soldier> spirits = [];
        foreach (int second in T.Long.Spirits)
        {
            n.Mobs.Clear(); n.WaveIndex = Array.IndexOf(n.Arrivals, second); n.Tick = second * 60 - 1; n.Safe = n.Tick + 100; n.Advance(default);
            spirits.AddRange(n.Mobs.Where(e => e.D.Faction == "night"));
        }
        Check(spirits.Count == T.Long.Spirits.Length && spirits.Select(e => e.D.Id).Distinct().Count() == 4 && spirits[^1].Role == "wraith", "spirits come one at a time, and every kind comes");
        Check(spirits.All(e => e.Boss && e.Elite && e.Max > 4 * e.D.Hp && e.Might > 1.5) && spirits[3].Max > 2 * spirits[0].Max, "spirits are small bosses and grow with the night");
        n.Damage(spirits[^1], 99999, "physical", null); n.Advance(default); Check(n.Mode == State.Draft && n.Options.Count == 3, "a spirit leaves a gift");
        Check(Enumerable.Range(1, 12).Select(amount => T.Heaps.Size("acorn", amount)).SequenceEqual([0, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 3]) && T.Heaps.Size("amber", 5) == 2 && T.Heaps.Size("amber", 10) == 3, "bigger finds look bigger");
        Console.WriteLine("PASS  shield front, standard, knight's charge, the healing circle, crossbowman's place and spirits as small bosses");
    }
    static void Training()
    {
        Run Trained(string id, int ranks)
        {
            var r = new Run(1) { WaveIndex = 26 }; r.Caches.Clear();
            for (int i = 0; i < ranks; i++) { r.Mode = State.Draft; r.Options = [T.Training.Single(t => t.Id == id).Card]; r.Choose(0); }
            return r;
        }
        Check(T.Training.Select(t => t.Id).Distinct().Count() == T.Training.Length && T.Training.All(t => !t.Card.Detail.Contains('{')), "texts of the hero's upgrades");
        Run Finds(Run r, string kind) { for (int i = 0; i < 20; i++) r.Drops.Add(new(kind, r.P, 1, -20)); r.Advance(default); return r; }
        Check(Finds(Trained("wisdom", 1), "acorn").Collected == 22 && Finds(Trained("fortune", 2), "amber").Amber == 24, "more experience and more amber");
        var plain = new Run(1); var quick = Trained("dash", 2); var safe = Trained("ward", 1);
        Check(quick.DashWait == plain.DashWait - 60 && safe.Ward == plain.Ward + 4, "a faster dash and protection");
        var mended = Trained("mend", 1); mended.Hp = 50; int before = mended.HealTotal;
        while (mended.Tick < 1800) { mended.Mobs.Clear(); mended.Safe = mended.Tick + 100; mended.Advance(default); if (mended.Mode == State.Draft) mended.Choose(2); }
        Check(mended.HealTotal - before >= 5, "healing over time");
        Check(Trained("keen", 3).Keen == 15 && Trained("speed", 1).Stats.Speed == plain.Stats.Speed + 8 && Trained("health", 1).MaxHp == plain.MaxHp + 10, "values of the upgrades");
        Console.WriteLine($"PASS  {T.Training.Length} upgrades for the hero");
    }
    // Harder nights: every enemy has more health and more amber comes home, in equal steps, and nothing else changes (113).
    static void Nights()
    {
        var h = T.Harder; Check(h.Steps > 1 && h.Hp > 0 && h.Amber > 0, "the steps of the harder nights");
        for (int step = 0; step <= h.Steps; step++)
        {
            var plain = new Run(1, 7); var hard = new Run(1, 7, harder: step);
            foreach (string id in new[] { "teutonic.levy", "teutonic.master", "night.wraith" })
            {
                var a = plain.Spawn(Ranks[id], plain.P + new Vector2(9, 0)); var b = hard.Spawn(Ranks[id], hard.P + new Vector2(9, 0));
                Check(Math.Abs(b.Max - a.Max * (1 + h.Hp * step / 100d)) <= 1.5 && a.Might == b.Might, id + " at step " + step);
            }
            hard.Drops.Clear(); hard.Mobs.Clear(); int had = hard.Amber; for (int i = 0; i < 20; i++) hard.Drops.Add(new("amber", hard.P, 5, -20)); hard.Advance(default);
            Check(hard.Amber - had == 100 + h.Amber * step, "more amber at step " + step);
        }
        Check(new Run(1, harder: 99).Harder == h.Steps, "no step beyond the last"); Console.WriteLine($"PASS  {h.Steps} steps of harder nights");
    }
    // A weapon climbs to its peak in one run, and a marshal is worth hunting until every weapon is there (decision 88).
    static void Rungs()
    {
        var w = B.Weapons; int top = w.Top;
        Check(top > 1 && w.Rungs[^1].Peak && w.Rungs.Count(r => r.Peak) == 1, "the peak is the last level");
        foreach (var a in B.Skills)
        {
            Check(w.At(a, 1) == a, a.Id + " changed at level 1"); var p = a.Peak!;
            Check(p.Text != "" && p.Raw + p.Stagger + p.Reach + p.Radius + p.Targets + p.Push + p.Lasts > 0, a.Id + " has no peak");
            for (int l = 2; l <= top; l++) { var x = w.At(a, l); var y = w.At(a, l - 1); Check(x != y && x.Raw >= y.Raw && x.Period <= y.Period, a.Id + " gains nothing"); }
            var r = new Run(1) { WaveIndex = 26 }; r.Slots.Clear(); r.Slots.Add(new(a.Id));
            while (!r.Slots[0].Full) r.Slots[0].Rise();
            Check(Arts[a.Id] == a && r.Slots[0].Id == a.Id, "a level leaked into the next run");
            r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 2); Play(r, 245, true, false); Check(r.Slots[0].Count > 0, a.Id + " did not cast at its peak");
        }
        var run = new Run(1) { WaveIndex = 26 }; int finds = 0, all = 3 + 4 * (top - 1), whole = all + 1 + top;
        Check(run.Wanting == 3 + top - 1, "three places and the levels of one weapon");
        void Find() { run.Mobs.Clear(); run.Drops.Clear(); run.Safe = run.Tick + 999; run.Drops.Add(new("weapon", run.P, 1, run.Tick)); for (int i = 0; i < 40 && run.Mode == State.Fight; i++) run.Advance(default); }
        for (Find(); run.Mode == State.Draft && finds <= whole; Find())
        {
            finds++; Check(run.Arming, "a find is no level-up"); int held = run.Slots.Count, wanting = run.Wanting;
            // Two weapons that can become one come first. They are left lying until nothing else is of use, then taken. That frees a place for one more weapon with all its levels.
            int joins = run.Options.Count(o => o.Kind == "join"), others = run.Options.Count(o => o.Kind is "weapon" or "level"), lower = run.Slots.Count(s => !s.Full);
            Check(run.Offering == (joins > 0) && joins == Math.Min(2, run.Ripe.Length), "what two weapons become lies among the cards"); if (others == 0) { Check(run.Options[^1].Kind == "later", "one can leave it"); run.Choose(0); continue; }
            Check(run.Options.Count(o => o.Kind == "level") == (held >= 4 ? others : held >= w.MixFrom ? Math.Min(1, lower) : 0) && run.Options.Select(o => o.Id).Distinct().Count() == run.Options.Count, "new weapons and levels are mixed");
            // Two weapons that belong together are taken when they lie there. So no fourth weapon has to be given away.
            int pair = run.Options.FindIndex(o => o.Kind == "weapon" && run.Made == "" && Evolutions.Any(e => e.From.Contains(o.Id) && run.Slots.Any(s => s.Id == e.Partner(o.Id)))); run.Choose(pair >= 0 ? pair : joins + finds % others);
            for (int i = 0; i < 3 && run.Mode == State.Fight; i++) { run.Safe = run.Tick + 999; run.Advance(default); } Check(run.Mode == State.Fight, "a level opens nothing by itself");
            Check(run.Wanting <= wanting + top - 2 && run.Legal(), "a find is used up");
        }
        Check(finds == whole && run.Made != "" && run.Slots.Count == 4 && run.Slots.All(s => s.Full) && run.Wanting == 0 && run.Amber == 5, "every weapon reaches its peak, then a find gives amber");
        Console.WriteLine($"PASS  12 weapons climb to level {top}, {finds} finds fill a run");
    }
    // Every support grows by one number, its price does not, and a level comes only for a support that is carried (decision 89).
    static void Climbs()
    {
        foreach (var l in B.Supports)
        {
            Check(l.Top > 1 && l.Grows(1, 2) != l.Grows(2, l.Top) && !l.Grows(1, l.Top).Contains('{'), l.Id + " cannot grow");
            for (int i = 2; i <= l.Top; i++) Check(l.Id == "heavy" ? l.At(i) < l.At(i - 1) : l.At(i) > l.At(i - 1), l.Id + " gains nothing");
            // At its highest level it still works in a fight, on the first weapon that takes it.
            var user = B.Skills.Select(a => { var t = new Run(1) { WaveIndex = 26 }; t.Slots.Clear(); t.Slots.Add(new(a.Id)); return t; }).FirstOrDefault(t => t.Fits(0, l.Id));
            if (user == null) continue;
            var s = user.Slots[0]; s.Links.Add(l.Id); double before = user.Power(s); s.Raised[l.Id] = l.Top;
            Check(s.Grown(l.Id) && (l.Climb!.Damage ? user.Power(s) > before : user.Power(s) == before), l.Id + " price");
            for (int i = 0; i < 3; i++) user.Spawn(Ranks["teutonic.master"], user.P + new Vector2(2, i - 1)); Play(user, 245, true, false); Check(s.Count > 0, l.Id + " at its highest level");
        }
        int offers = 0, rises = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var r = new Run(7, seed);
            for (int k = 0; k < 24; k++)
            {
                r.Mobs.Clear(); r.Safe = r.Tick + 99; r.Xp = r.Need; r.Advance(default); if (r.Mode != State.Draft) break;
                offers++; int at = r.Options.FindIndex(o => o.Kind == "rise");
                Check(r.Options.Count == 3 && r.Options.Select(o => o.Kind + o.Id).Distinct().Count() == 3, "three different cards");
                foreach (var o in r.Options.Where(o => o.Kind == "rise")) Check(r.Slots[o.Slot].Has(o.Id) && !r.Slots[o.Slot].Grown(o.Id), "a level for a support that is carried");
                if (at < 0) { r.Choose(0); continue; }
                var c = r.Options[at]; int was = r.Slots[c.Slot].Rank(c.Id); rises++; r.Choose(at); Check(r.Slots[c.Slot].Rank(c.Id) == was + 1 && r.Legal(), "the support rises");
            }
        }
        Check(rises > offers / 5, $"only {rises} levels in {offers} choices");
        var m = new Run(7); m.Slots.Add(new("spear")); m.Slots[0].Links = ["bleed"]; m.Slots[0].Raised["bleed"] = 2;
        Check(m.MoveLink(0, 0, 1, true) && m.Slots[1].Rank("bleed") == 2 && m.Slots[0].Rank("bleed") == 1, "a moved support keeps its level");
        Console.WriteLine($"PASS  {B.Supports.Length} supports grow, {rises} levels in {offers} choices");
    }
    static void Prices()
    {
        var r = new Run(1); double Pay(string id) => r.Power(new("bow") { Links = [id] });
        Check(B.Supports.All(l => l.Power > 0) && Pay("volley") == 1, "a support that kills the weapon");
        foreach (string id in new[] { "pierce", "chain", "split" }) Check(Pay(id) is > .5 and < 1, id + " is free");
        Check(T.Waves.Share(1) == 1 && T.Waves.Share(T.Waves.FullTargets) == 1 && T.Waves.Share(T.Waves.FullTargets + 1) < 1 && T.Waves.Share(100) == T.Waves.Least, "a front fades in a crowd");
        Console.WriteLine("PASS  Pierce, Chain and Split Shot cost damage, fronts fade in a crowd");
    }
    static void Roads()
    {
        var web = Grove.Web; string[] stats = ["area", "speed", "walk", "power", "health", "armour", "dash", "reach", "ward", "leech", "push", "frail"];
        var masters = new Merits(web.Points, Grove.Locks.Keys.ToHashSet(), true); var fresh = new Merits(web.Points, new HashSet<string>(), false);
        Check(web.Nodes.All(n => n.Links.All(Grove.Steps.ContainsKey)), "tree links");
        Check(web.Nodes.Where(n => n.Stats != null).All(n => n.Stats!.Keys.All(stats.Contains)), "tree stats");
        Check(web.Nodes.Where(n => n.Needs != null).All(n => n.Needs!.All(g => g.All(e => Grove.Sources(e).Any())) && Grove.Wants(n).Length > 3), "a step that nothing can wake");
        Check(web.Nodes.All(n => n.Kind is "Gate" or "Road" || n.Soon != (n.Stats != null || n.Boons != null || n.Rule != null)), "a step that says nothing about whether it works");
        Check(Enumerable.Range(1, web.Points - 1).All(k => Grove.Price(k + 1) > Grove.Price(k)) && Grove.Earned(0) == 0 && Grove.Earned(int.MaxValue) == web.Points, "each point is dearer than the last");
        Check(Enumerable.Range(1, web.Points).All(k => Grove.Earned(Grove.Total(k)) == k && Grove.Earned(Grove.Total(k) - 1) == k - 1), "experience and points");
        int farthest = 0;
        Check(Grove.Gates.Length == 6 && !B.Heroes.Any(h => Grove.Steps.ContainsKey(h.Id)), "the tree knows no heroes");
        foreach (string gate in Grove.Gates)
        {
            foreach (var n in web.Nodes.Where(n => n.Kind != "Gate"))
            {
                var road = Grove.Road(gate, [], n.Id); farthest = Math.Max(farthest, road.Count);
                Check(road.Count > 0 && road[^1] == n.Id && Grove.Connected(gate, [.. road]), $"no road from {gate} to {n.Id}");
                Check(Grove.Against(gate, [], n.Id, masters) == "" && Grove.Valid(gate, [.. road], masters), $"{n.Id} cannot be learned from {gate}");
                if (n.Kind == "Keystone" && n.Branch == Grove.Steps[gate].Branch) Check(road.SkipLast(1).All(k => Grove.Steps[k].Needs == null), "weapon step on the road to " + n.Name);
            }
        }
        // Keystones come in pairs. One of the two is free, a large enemy guards the other.
        var keys = web.Nodes.Where(n => n.Kind == "Keystone").ToArray();
        Check(keys.All(n => Grove.Steps[n.Rival!].Rival == n.Id && n.Deed == null != (Grove.Steps[n.Rival!].Deed == null)) && Grove.Locks.Keys.All(Ranks.ContainsKey), "pairs of keystones");
        string start = Grove.Gates[0]; HashSet<string> Way(params string[] goals) { HashSet<string> all = []; foreach (string g in goals) all.UnionWith(Grove.Road(start, all, g)); return all; }
        foreach (var n in keys)
        {
            Check(Grove.Against(start, [], n.Id, fresh) == "" == (n.Deed == null), n.Name + " lock");
            Check(Grove.Against(start, Way(n.Rival!), n.Id, masters) != "", n.Name + " beside its rival");
        }
        var open = keys.Where(n => n.Deed == null).Take(3).Select(n => n.Id).ToArray(); var two = Way(open[0], open[1]);
        Check(Grove.Against(start, two, open[2], fresh) != "" && Grove.Against(start, two, open[2], masters) == "", "the third keystone needs a survived run");
        Check(Grove.Against(start, [], open[0], masters with { Points = 1 }) != "" && !Grove.Valid(start, two, masters with { Points = two.Count - 1 }), "steps without points");
        Check(!Grove.Connected(start, ["song.road1"]), "a step without a road");
        // Numbers and rules of the steps reach the hero. A road step gives what the player chose, damage if nothing was chosen.
        var plain = new Run(1); string first = "river.road1", wide = "river.road2";
        var taught = new Run(1, nodes: [first, wide, "river.current1", "river.ford3"], roads: new Dictionary<string, string> { [wide] = "area" });
        Check(taught.BonusPower == plain.BonusPower + web.Road && taught.Stats.Area > plain.Stats.Area && taught.N(Grove.Steps["river.ford3"].Rule!) && !plain.N(Grove.Steps["river.ford3"].Rule!), "learned steps count");
        Console.WriteLine($"PASS  {web.Nodes.Length} steps and gates, longest road {farthest}, locks, rivals and points");
    }
    static Vector2 Clear(Run r) => Enumerable.Range(0, 64).Select(i => Dir(i * MathF.Tau / 64)).First(v => Terrain.Sight(r.P, r.P + v * 7, .5f));
    // The steps that change a number under a condition: every word is known, and samples of them reach the blow.
    static void Conditions()
    {
        string[] gives = ["power", "speed", "area", "reach", "tiles", "flight", "stagger", "seam", "audience", "sooner", "grudge", "brisk", "heels", "lure", "smoke", "spark",
            // Each of these is a step with an effect of its own, see Feats.cs and Marshals.cs.
            "undertow", "pressed", "weight", "shake", "fan", "drive", "plates", "landing", "scald", "beat", "lone", "row", "elbow", "twice", "look", "name", "hobble", "pale", "shadow", "brace", "hands",
            "broad", "belly", "wood", "leave", "jelly", "hum", "banked", "straw", "footing", "firm", "light", "tailwind", "beak", "static", "sky", "splash", "crack", "loose", "coal", "dry", "call", "rivets"];
        string[] when = ["", "still", "walking", "dashed", "crowded", "unwatched", "hurt", "healthy", "zone", "water", "starved", "wave", "melee", "nth", "strode", "rested", "shield", "flown",
            "wet", "unhurt", "dying", "alone", "poised", "wounded", "close", "slow", "fast"];
        var boons = Grove.Web.Nodes.SelectMany(n => n.Boons ?? []).ToArray();
        Check(boons.Length > 30 && boons.All(b => gives.Contains(b.Gives) && when.Contains(b.When) && b.Amount != 0), "a condition that the game does not know");

        // One thrust at one strong enemy.
        int Thrust(string[] steps, int health = 100)
        {
            var r = new Run(1, nodes: steps) { WaveIndex = 26 }; r.Caches.Clear(); r.Slots.Clear(); r.Slots.Add(new("spear") { Due = 0 });
            var foe = r.Spawn(Ranks["teutonic.master"], r.P + Clear(r) * 2); foe.Ready = 99999; foe.Hp = foe.Max * health / 100; int had = foe.Hp;
            r.Advance(default); Check(foe.Hp < had, "the spear struck"); return had - foe.Hp;
        }
        bool Like(int hit, double wanted) => Math.Abs(hit - wanted) <= 1;
        int plain = Thrust([]);
        Check(Like(Thrust(["forge.horn2"]), plain * 1.08) && Thrust(["forge.horn2"], 90) == Thrust([], 90), "First Blood only against the unhurt");
        Check(Like(Thrust(["forge.horn2", "storm.arrow2"]), plain * 1.16), "two conditions add up");
        Check(Like(Thrust(["hive.hearth3"], 30), Thrust([], 30) * 1.08) && Thrust(["hive.hearth3"]) == plain, "Last Drop below a third");
        Check(Like(Thrust(["storm.lightning3"]), plain * 1.06) && Thrust(["song.rhythm3"]) == plain, "slow and fast weapons");

        // One minute on the same spot, with an enemy who never dies.
        int Strikes(params string[] steps)
        {
            var r = new Run(1, nodes: steps) { WaveIndex = 26 }; r.Caches.Clear(); r.Slots.Clear(); r.Slots.Add(new("spear") { Due = 0 });
            var foe = r.Spawn(Ranks["teutonic.master"], r.P + Clear(r) * 2); var at = foe.P;
            // A level-up would stop the minute, so nobody else stays and nothing is learned.
            for (int i = 0; i < 3600; i++) { r.Mobs.RemoveAll(x => x != foe); r.Xp = 0; foe.P = at; foe.Hp = foe.Max; foe.Ready = r.Tick + 99; r.Safe = r.Tick + 9; r.Advance(default); }
            return r.Slots[0].Count;
        }
        int calm = Strikes(), set = Strikes("forge.horn3"); Check(set > calm && set <= calm * 1.06 + 1, $"Set Feet: {set} strikes instead of {calm}");
        var whole = new Run(1); var candle = new Run(1, nodes: ["graves.shut"]);
        Check(candle.MaxHp == Round(whole.MaxHp * .5) && candle.Hp == candle.MaxHp && candle.DashWait == whole.DashWait - 60 && Like(Thrust(["graves.shut"]), plain * 1.25), "The Last Candle");
        Console.WriteLine($"PASS  {boons.Length} numbers under a condition, they add up and reach the blow");
    }
    // One dash with all six steps learned.
    static void Dashes()
    {
        var r = new Run(1, nodes: Grove.Web.Nodes.Where(n => n.Kind == "Dash").Select(n => n.Id)) { WaveIndex = 26 }; r.Caches.Clear(); r.Slots[0].Due = 1000;
        var start = r.P; var way = Clear(r); var side = Run.Cross(way);
        Soldier Put(string id, Vector2 at) { var e = r.Spawn(Ranks[id], at); e.Ready = 0; return e; }
        var levy = Put("teutonic.levy", start - way * 3); var bow = Put("teutonic.bow", start - way * 2 + side * 2); var near = Put("livonian.levy", start + way * 2.5f + side);
        var spear = Put("teutonic.spear", start - way * 2); spear.Aim = start; spear.Face = way; spear.Wind = 60;
        foreach (var e in new[] { levy, near, spear }) e.Ready = 999;
        r.Advance(way, true);
        Check(levy.Lured == 1 + 36 && levy.Lure == start && bow.Ready == 1 + 30, "Left Behind and Smoke");
        Check(r.Areas.Any(a => a.Kind == "wet" && a.Includes(start)), "Wet Footprints");
        for (int i = 0; i < 14; i++) r.Advance(way);
        Check(near.Stagger is >= 20 and < 40 && levy.Stagger == 0, "Loud Heels shake each one once");
        Check(r.Slots[0].Due == 1000 - 15, "Spark"); Check(r.Brisk > r.Tick, "Clean Escape");
        var dull = new Run(1) { WaveIndex = 26 }; dull.Slots[0].Due = 1000; for (int i = 0; i < 15; i++) dull.Advance(way, i == 0);
        Check(dull.Slots[0].Due == 1000 && dull.Brisk == 0 && dull.Areas.Count == 0, "an unlearned dash is a plain dash");
        Console.WriteLine("PASS  six steps of the dash");
    }
    // The skill smithy: prices, and every line reaches the hero, but not the build trials.
    static void Lessons()
    {
        var book = Smithy.Book; var body = book.Lines.Where(l => l.Page == 0).ToArray(); var none = new Dictionary<string, int>(); var all = body.ToDictionary(l => l.Id, l => l.Top); var each = book.Lines.ToDictionary(l => l.Id, l => l.Top);
        Check(body.Length == 8 && book.Lines.All(l => l.Costs.Zip(l.Costs.Skip(1), (a, b) => b >= 2 * a).All(x => x)), "each level costs at least twice as much as the last");
        Check(Smithy.Price(none, "health") == book.Prices[0] && Smithy.Price(all, "health") == 0 && Smithy.Body(none).Values.All(v => v == 0) && Smithy.Paid(none) == 0 && Smithy.Paid(each) == book.Lines.Sum(l => l.Costs.Sum()), "prices of the smithy");
        Check(book.Lines.All(l => l.Step != 0 && Enumerable.Range(1, l.Top).All(n => l.Sum(n) > 0 && !l.Says(n).Contains('{'))), "texts of the smithy");
        var a = new Run(1); var b = new Run(1, body: Smithy.Body(all)); double Full(string id) => book.Lines.Single(l => l.Id == id) is var l ? l.Sum(l.Top) : 0;
        Check(b.MaxHp == a.MaxHp + Full("health") && b.Hp == b.MaxHp && b.Armour == a.Armour + Full("armour") && b.Ward == a.Ward + Full("ward") && b.Stats.Walk == a.Stats.Walk + Full("walk")
            && b.DashWait == a.DashWait - Frames(Full("dash")) && Math.Abs(b.Stats.Reach - a.Stats.Reach - Full("reach")) < .001 && Math.Abs(b.Lifesteal - Full("sap")) < .001 && b.Wisdom == a.Wisdom + Full("wisdom"), "training reaches the hero");
        Check(new Run(1, example: Plan.Builds[0], body: Smithy.Body(all)).MaxHp == new Run(1, example: Plan.Builds[0]).MaxHp, "a build trial takes no training");
        // A tenth of a percent: one health for a thousand damage.
        var r = new Run(0, body: new Dictionary<string, double> { ["sap"] = .1 }) { WaveIndex = 26, Hp = 50 }; var foe = r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 6); var cast = new Cast(r.Slots[0], 1, r.P, 1);
        int dealt = 0, last = 0; while (r.Leached == 0 && dealt < 5000) { foe.Hp = foe.Max; r.Damage(foe, 100, "spirit", cast, direct: true); last = foe.Max - foe.Hp; dealt += last; }
        Check(r.Leached == 1 && dealt >= 1000 && dealt - last < 1000, $"one level of lifesteal healed after {dealt} damage");
        Console.WriteLine($"PASS  {book.Lines.Length} lines of the smithy, {Smithy.Paid(each)} amber for all of them");
    }
    // The second page of the smithy: what is thrown away stays away, what is set aside comes back, and the marshal brings what was ordered.
    static void Says()
    {
        static Dictionary<string, double> Has(params (string, double)[] lines) => lines.ToDictionary(l => l.Item1, l => l.Item2);
        static void Next(Run r) { r.Mobs.Clear(); r.Safe = r.Tick + 99; r.Xp = r.Need; r.Advance(default); Check(r.Mode == State.Draft, "a choice opens"); }
        for (int seed = 0; seed < 40; seed++)
        {
            var r = new Run(seed % B.Heroes.Length, seed, body: Has(("redraw", 2), ("burn", 3), ("keep", 2), ("purse", 20)));
            Check(r.Amber == 20 && r.Purse == 20, "the purse"); Next(r);
            r.Reroll(); r.Reroll(); r.Reroll(); Check(r.Amber == 20 && r.Redraws == 0 && r.RollCost == T.RedrawPrice, "three redraws cost nothing"); r.Reroll(); Check(r.Amber == 20 - T.RedrawPrice, "the fourth costs amber");
            HashSet<string> gone = [];
            for (int i = 0; i < 3; i++)
            {
                int at = r.Options.FindIndex(o => o.Kind != "heal"); var o = r.Options[at]; var rest = r.Options.Where(x => x != o).ToArray();
                r.Burn(at); gone.Add(o.Kind + o.Id); Check(r.Options.Count == 3 && rest.All(r.Options.Contains) && !r.Options.Contains(o), "only the burnt card is replaced");
            }
            Check(r.Burns == 0 && !r.CanBurn(0), "three cards burnt");
            for (int i = 0; i < 12; i++)
            {
                Check(r.Options.All(o => !gone.Contains(o.Kind + o.Id)) && r.Options.Select(o => o.Kind + o.Id).Distinct().Count() == r.Options.Count, "a burnt card stays away, and none comes twice");
                int hold = r.Options.FindIndex(o => o.Kind != "heal"), take = hold == 0 ? 1 : 0; if (!r.CanKeep(hold)) { r.Choose(0); Next(r); continue; }
                var kept = r.Options[hold]; r.Keep(hold); r.Choose(take); Check(r.Legal(), "a legal build"); bool fits = kept.Kind != "link" || r.Fits(kept.Slot, kept.Id); Next(r);
                Check(!fits || r.Options.Any(o => o.Kind == kept.Kind && o.Id == kept.Id), "the card set aside comes back");
                if (fits) { r.Reroll(); if (r.Amber >= r.RollCost) Check(r.Options.Any(o => o.Id == kept.Id), "and stays when the others are redrawn"); }
            }
        }
        // The marshal's weapons.
        for (int seed = 0; seed < 30; seed++)
        {
            string wish = B.Skills[seed % B.Skills.Length].Id; var r = new Run(1, seed, body: Has(("order", 2), ("word", 1)), order: wish) { WaveIndex = 26 }; r.Caches.Clear();
            void Find() { r.Mobs.Clear(); r.Drops.Clear(); r.Drops.Add(new("weapon", r.P, 1, r.Tick)); for (int i = 0; i < 40 && r.Mode == State.Fight; i++) r.Advance(default); Check(r.Arming, "a choice of weapons"); }
            r.Bearers = 1; Find(); var shown = r.Options.Select(o => o.Id).ToArray(); r.Word(); Check(r.Words == 0 && r.Options.Count == 3 && r.Options.All(o => !shown.Contains(o.Id)), "three other weapons"); r.Options.Clear(); r.Mode = State.Fight;
            r.Bearers = 2; Find(); Check(r.Slots[0].Id == wish || r.Options.Any(o => o.Id == wish), "the ordered weapon comes");
        }
        var g = new Run(3, body: Has(("gift", 1))); g.Advance(default); Check(g.Mode == State.Draft && g.Options.Count == 3 && g.Options.All(o => o.Kind == "link"), "the first gift"); g.Choose(0); Check(g.Slots[0].Links.Count == 1 && g.Legal(), "a support from the start");
        g.Advance(default); Check(g.Mode == State.Fight, "only one first gift");
        Console.WriteLine("PASS  redraw, throw away, set aside, the marshal's word, the ordered weapon, the purse and the first gift");
    }
    // Every weapon has its own supports, and an offer always names a weapon that is held and that it fits (decision 55).
    static void Fitting()
    {
        foreach (var l in B.Supports) Check(B.Skills.Any(a => l.Suits(Forms[a.Id].Tags)) && !B.Skills.All(a => l.Suits(Forms[a.Id].Tags)), l.Id + " fits no weapon or all of them");
        foreach (var a in B.Skills)
        {
            var r = new Run(1); r.Slots.Clear(); r.Slots.Add(new(a.Id));
            int alone = B.Supports.Count(l => r.Fits(0, l.Id));
            Check(a.Raw > 0 && a.Period > 0 && a.Reach > 0, a.Id + " lacks its numbers");
            Check(alone >= 6, $"{a.Id} has only {alone} supports of its own");
            Console.WriteLine($"{a.Id}  {alone} supports alone, {B.Supports.Count(l => l.Suits(Forms[a.Id].Tags))} in all");
        }
        int seen = 0;
        for (int hero = 0; hero < B.Heroes.Length; hero++) for (int seed = 1; seed <= 20; seed++)
        {
            var r = new Run(hero, seed); r.Slots.Add(new(B.Skills[(hero + seed) % B.Skills.Length].Id == r.Slots[0].Id ? "jar" : B.Skills[(hero + seed) % B.Skills.Length].Id));
            for (int k = 0; k < 10; k++)
            {
                r.Xp = r.Need; r.Advance(default);
                if (r.Mode != State.Draft) break;
                foreach (var o in r.Options.Where(o => o.Kind == "link"))
                {
                    Check(Links[o.Id].Suits(Forms[r.Slots[o.Slot].Id].Tags), $"{o.Id} offered for {r.Slots[o.Slot].Id}"); seen++;
                }
                r.Choose(0);
            }
        }
        Check(seen > 1000, $"only {seen} offers seen");
        Console.WriteLine($"PASS  no support fits every weapon, {seen} offers fit the weapon they name");
    }
    // Stand-ins for weapons that do not exist yet. The tree must take them by their kind alone (decision 46).
    static void Newcomers()
    {
        Arts["reed"] = Arts["song"] with { Id = "reed" }; Forms["reed"] = new("reed", ["wave", "area"], ["spirit", "crossing"]);
        Arts["rats"] = Arts["swarm"] with { Id = "rats" }; Forms["rats"] = new("rats", ["minion", "sharp"], ["physical", "poison"]);
        var r = new Run(1, nodes: ["04"]); Check(!r.Fits(0, "aidas"), "Wrong Choir without a voice");
        r.Slots.Add(new("reed")); Check(r.Fits(0, "aidas"), "Wrong Choir with a new voice");
        r = new Run(1, nodes: ["38", "48"]) { WaveIndex = 26 }; r.Slots.Clear(); r.Slots.Add(new("rats"));
        Check(r.Fits(0, "pierce") && r.Fits(0, "heavy"), "a new swarm takes the keystones of the Hive and the Storm");
        r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 2);
        // The first two live until tick 241 and the next two hatch at 251, so look before that.
        Play(r, 200, true, false); Check(r.Bees.Count == 2, $"a new swarm keeps the limit of The Wrong Rod, {r.Bees.Count} alive");
        foreach (string id in new[] { "reed", "rats" }) { Arts.Remove(id); Forms.Remove(id); }
        Console.WriteLine("PASS  a new voice and a new swarm fit the tree");
    }
    // The ferryman, the row of shields, the two curses and Giltinė's bargain.
    static void Bargains()
    {
        Run Rich(int hero = 7)
        {
            var r = new Run(hero, 5001, longFight: true) { Tick = T.Ferry.From * 60 + 59 }; r.WaveIndex = r.Arrivals.Length; r.Slots[0].Links = ["pierce", "volley"]; r.Amber = T.Ferry.Price; return r;
        }
        void Step(Run r) { r.Safe = r.Tick + 100; r.Mobs.Clear(); r.Advance(default); }
        var a = Rich(); Check(Terrain.Free(Run.Landing) && Dist(a.P, Run.Landing) <= T.Ferry.Within, "the landing can be reached from the oak");
        Step(a); Check(a.Calling && a.Bell == a.Tick, "the ferryman calls");
        a.P = Run.Landing; Step(a); Check(a.Trading && a.Options.Count == 3 && a.Options[^1].Kind == "keep" && a.Options.Take(2).All(o => o.Kind == "swap"), "two offers and the way out");
        var shown = a.Options.ToArray(); a.Reroll(); Check(a.Options.SequenceEqual(shown), "the ferryman's offer has no redraw");
        a.Choose(0); Check(a.Legal() && a.Amber == 0 && !a.Calling && a.Slots[0].Has(shown[0].Id) && !a.Slots[0].Has(shown[0].Old) && a.Slots[0].Links.Count == 2, "a support for a support");
        Step(a); Check(a.Mode == State.Fight && !a.Calling, "he calls only once");
        var kept = Rich(); Step(kept); kept.P = Run.Landing; Step(kept); kept.Choose(2); Check(kept.Amber == T.Ferry.Price && kept.Slots[0].Links.SequenceEqual(["pierce", "volley"]), "keeping costs nothing");
        var poor = Rich(); poor.Amber--; Step(poor); var empty = Rich(); empty.Slots[0].Links.Clear(); Step(empty);
        Check(poor.Bell < 0 && empty.Bell < 0, "no bell without amber or without a support");

        var w = new Run(1, 5001, longFight: true); w.WaveIndex = Array.IndexOf(w.Arrivals, T.Long.Wall.Second); w.Tick = T.Long.Wall.Second * 60; w.Advance(default);
        int count = T.Long.Wall.Front.Length; var patrol = w.Mobs.TakeLast(count + 1).ToArray(); var row = patrol[..count]; var bow = patrol[count];
        Check(row.All(e => e.Role == "shield") && bow.Role == "bow" && w.Mobs.All(e => !w.InView(e.P)) && row.Average(e => Dist(e.P, w.P)) < Dist(bow.P, w.P), "shields in front, the crossbow behind, all out of sight");

        var v = new Run(8) { WaveIndex = 26 }; v.Slots[0].Links = ["stare"]; Check(v.Legal() && !new Run(6).Fits(0, "stare") && !v.Fits(0, "news"), "each curse has its own support");
        var way = Enumerable.Range(0, 64).Select(i => Dir(i * MathF.Tau / 64)).First(d => Terrain.Sight(v.P, v.P + d * 10, .5f));
        var archer = v.Spawn(Ranks["teutonic.bow"], v.P + way * 7); archer.Curse = 9999; archer.Stare = 1; archer.Ready = 0; archer.Post = archer.P; archer.Scout = 9999; v.Slots[0].Due = 9999;
        for (int i = 0; i < 10 && archer.Wind == 0; i++) v.Advance(default);
        var aim = archer.Aim; for (int i = 0; i < 20; i++) v.Advance(Vector2.UnitY);
        Check(archer.Fixed && archer.Stare == 2 && archer.Aim == aim, "a stare fixes the aim");

        var lots = new Run(6) { WaveIndex = 26 }; lots.Slots[0].Links = ["news"]; Check(lots.Legal(), "Omens carry the news"); lots.Slots[0].Due = 9999;
        var one = lots.Spawn(Ranks["livonian.levy"], lots.P + Vector2.UnitX * 6); var two = lots.Spawn(Ranks["livonian.levy"], lots.P + Vector2.UnitX * 7); var three = lots.Spawn(Ranks["livonian.levy"], lots.P + Vector2.UnitX * 8);
        one.Doom = 9999; one.News = 1; lots.Damage(one, 9999, "spirit", null); lots.Advance(default); Check(two.Doom > lots.Tick && two.News == 2, "the omen moves on");
        lots.Damage(two, 9999, "spirit", null); lots.Advance(default); Check(three.Doom == 0, "but only once");

        var g = new Run(0, god: "death") { WaveIndex = 26 }; g.Quarry = g.Spawn(Ranks["livonian.knight"], g.P + Vector2.UnitX * 12); g.RescueUntil = 1; g.Advance(default);
        Check(g.Mode == State.Lost && g.Result.StartsWith("Giltinė") && g.LastSource == "bargain", "a missed bargain is not a blow");
        Console.WriteLine("PASS  the ferryman, a row of shields, Staring Match, Bad News Travels and the missed bargain");
    }
    // The supports that only a standing fire takes, and the acorns that fall silent.
    static void Fires()
    {
        string[] own = ["guest", "embers", "warm", "fed"];
        foreach (string id in own) Check(new Run(3).Fits(0, id) && B.Skills.Where(s => s.Id != "altar").All(s => !Links[id].Suits(Forms[s.Id].Tags)), id + " belongs to a fire");
        (Run r, Area fire) Lit(string id)
        {
            var r = new Run(3) { WaveIndex = 26 }; r.Slots[0].Links = [id]; r.Slots[0].Due = 9999;
            var fire = new Area("altar", r.P + Vector2.UnitX * 6, 3, 0, 600, new Cast(r.Slots[0], 1, r.P, 1)) { Next = 9999 }; r.Areas.Add(fire); return (r, fire);
        }
        var (a, hearth) = Lit("guest"); var old = a.Spawn(Ranks["teutonic.levy"], hearth.P); a.Advance(default);
        var guest = a.Spawn(Ranks["teutonic.levy"], hearth.P + Vector2.UnitY); a.Advance(default);
        Check(guest.Stunned > a.Tick && old.Stunned == 0 && hearth.Welcomed, "the guest stops, whoever was there fights on");
        var (b, large) = Lit("embers"); var man = b.Spawn(Ranks["teutonic.levy"], large.P + Vector2.UnitX * 5); man.Burn = 9999; man.Wound = large.C;
        b.Damage(man, 9999, "fire", large.C); b.Advance(default); Check(b.Areas.Count(z => z.Kind == "coals") == 1, "a burning man carries the fire out");
        var (c, home) = Lit("warm"); bool cold = c.Warm; c.P = home.P; Check(!cold && c.Warm, "warm only inside the fire");
        var (d, fed) = Lit("fed"); int until = fed.Until;
        for (int i = 0; i < 10; i++) d.Damage(d.Spawn(Ranks["teutonic.levy"], fed.P), 9999, "fire", null);
        d.Advance(default); Check(fed.Until == until + Frames(Links["fed"].At(1)), "a fed fire burns longer, up to its limit");
        var n = new Run(1) { WaveIndex = 26, Tick = 6000 }; var ghost = n.Spawn(Ranks["night.vele"], n.P + Vector2.UnitX * 6); n.Slots[0].Due = 99999; n.Advance(default);
        Check(n.Night && n.Hushed, "a spirit takes the sound of the acorns"); ghost.Released = n.Tick + 1; Check(!n.Hushed, "until it has struck");
        foreach (string id in new[] { "night.wraith", "night.vele", "night.kaukas", "night.zaltys" })
        {
            var f = new Run(1) { WaveIndex = 26, Tick = 6000 }; f.Slots[0].Due = 99999; f.Mobs.Clear();
            for (int i = 0; i < 12; i++) f.Spawn(Ranks["teutonic.levy"], f.P + Dir(i * 2.4f) * 4).Ready = f.Tick;
            // The spirit itself does not strike, so that only its presence counts.
            f.Spawn(Ranks[id], f.P + Vector2.UnitX * 5).Ready = 99999; HashSet<int> afraid = [];
            for (int i = 0; i < 400; i++)
            {
                f.Hp = f.MaxHp; f.Advance(default);
                foreach (var e in f.Mobs) if (f.Looking(e)) { afraid.Add(e.Id); Check(e.Wind <= f.Tick, id + ": who is afraid does not strike"); }
            }
            Check(afraid.Count > 1 && afraid.Count <= T.Fear.Most, id + " frightens " + afraid.Count);
        }
        Console.WriteLine("PASS  four supports for a fire, silent acorns, and all four spirits frighten");
    }
    // What song, drum and Blood Price may no longer do, the example on two cards and the last blows (decisions 91 to 95).
    static void Limits()
    {
        Vector2 Open(Run r) => Enumerable.Range(0, 64).Select(i => Dir(i * MathF.Tau / 64)).First(v => Terrain.Sight(r.P, r.P + v * 10, .5f));
        var r = new Run(0) { WaveIndex = 26 }; var slot = r.Slots[0]; slot.Due = 99999;
        var foe = r.Spawn(Ranks["teutonic.levy"], r.P + Vector2.UnitX * 4);
        int stops = 0; List<int> ends = [];
        // Call and answer meet on him once a second, far more often than a real weapon could.
        for (int i = 0; i < 600; i++)
        {
            foe.P = r.P + Vector2.UnitX * 4; foe.Hp = foe.Max; foe.Ready = r.Tick + 99; r.Hp = r.MaxHp;
            if (i % 60 == 0) { var c = new Cast(slot, 90000 + i, r.P, .01); foreach (int voice in new[] { 0, 1 }) r.Waves.Add(new(r.P, c, voice, 6, 4, .01)); }
            int before = foe.Stunned; r.Advance(default);
            if (before <= r.Tick && foe.Stunned > r.Tick) { stops++; ends.Add(r.Tick); }
        }
        Check(stops is > 1 and < 6 && ends.Zip(ends.Skip(1), (a, b) => b - a).All(gap => gap >= Frames(T.Waves.Steady)), $"a crossing stops the same soldier {stops} times in ten seconds");

        (Run run, int paid) Pay(int hp)
        {
            var b = new Run(1) { WaveIndex = 26 }; b.Slots[0].Links = ["blood"]; b.Slots[0].Due = 0; b.Hp = hp;
            var target = b.Spawn(Ranks["teutonic.levy"], b.P + Open(b) * 1.5f); target.Ready = 99999; b.Advance(default);
            Check(b.Slots[0].Count == 1, "the weapon was used"); return (b, hp - b.Hp);
        }
        int full = new Run(1).MaxHp, floor = (int)Math.Ceiling(full * T.Blood.Floor / 100);
        Check(Pay(full).paid == Round(full * T.Blood.Price / 100) && Pay(floor).paid == 0 && Pay(floor + 1).paid == 0, "Blood Price stops at a third of the health");

        var v = new Run(0); foreach (string id in new[] { "darna", "silence" })
        {
            var card = new Option("link", id, 0, "", "", ""); Check(v.InNumbers(card).StartsWith("Example"), id + " has an example");
        }
        Check(v.InNumbers(new("link", "silence", 0, "", "", "")).Contains("48, 0 and 125") && v.InNumbers(new("link", "aidas", 0, "", "", "")) == "", "the example shows this weapon");
        var h = new Run(1) { WaveIndex = 26 }; h.Slots[0].Due = 99999; var foot = h.Spawn(Ranks["teutonic.levy"], h.P + Vector2.UnitX * 9);
        for (int i = 0; i < 6; i++) { h.Safe = 0; h.Hp = h.MaxHp; h.Impact(foot, 10); }
        Check(h.Blows.Count == 4 && h.Blows[^1].Left == h.Hp && h.Blows[^1].Damage == h.MaxHp - h.Hp, "the last four blows are kept");
        var late = new Run(1, god: "death") { WaveIndex = 26 }; var killer = late.Spawn(Ranks["teutonic.levy"], late.P + Vector2.UnitX * 9);
        for (int i = 0; i < 2; i++) { late.Safe = 0; late.Hp = 3; late.Impact(killer, 500); }
        Check(late.Mode == State.Lost && late.Blows.Count == 2 && late.Blows[0].Saved && late.Blows[0].Left > 0 && !late.Blows[1].Saved && late.Blows.All(b => b.Damage == 3), "a rescue is not shown as a death");
        Console.WriteLine("PASS  no second stop at once, Blood Price has a floor, examples and last blows");
    }
    // The voices belong to Vaidilutė alone, and one use of the song curses the same soldier once (decision 120).
    static void Voices()
    {
        (int mark, int stacks) Sung(int hero, int uses)
        {
            var r = new Run(hero) { WaveIndex = 26, Level = 7 }; r.Caches.Clear(); r.Slots.Clear(); r.Slots.Add(new("song") { Due = 99999 });
            var foe = r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 3);
            for (int i = 0; i < uses; i++)
            {
                var c = new Cast(r.Slots[0], 90000 + i, r.P, .01); foreach (int voice in new[] { 0, 1, 2 }) r.Waves.Add(new(r.P, c, voice, 6, 4, .01));
                for (int k = 0; k < 90; k++) { foe.P = r.P + Vector2.UnitX * 3; foe.Ready = r.Tick + 99; r.Safe = r.Tick + 9; r.Advance(default); }
            }
            return (foe.Mark, foe.Stacks);
        }
        Check(Sung(1, 1) == (0, 0), "the voices of Vaidilutė for another hero");
        Check(Sung(0, 1) is { mark: > 0, stacks: 1 } && Sung(0, 2).stacks == 2 && Sung(0, 3).stacks == 0, "three fronts, one curse, and the third use bursts it");
        var a = Arts["song"]; var top = B.Weapons.At(a, B.Weapons.Top); Check(top.Raw > a.Raw && top.Reach > a.Reach, "the song still grows");
        Console.WriteLine("PASS  the voices belong to Vaidilutė, and one use curses once");
    }
    static void Rewards()
    {
        Run r = new Run(0, 5001, nodes: ["50"], body: new Dictionary<string, double> { ["leech"] = 2 }) { WaveIndex = 26 };
        Check(r.Lifesteal == 1, "two ranks");
        var mob = r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 5);
        var cast = new Cast(r.Slots[0], 1, r.P, 1);
        void Strike(int raw, string kind, bool direct = true) => r.Damage(mob, raw, kind, cast, direct: direct);
        Strike(300, "fire");
        r.Hp = 50; Strike(500, "spirit", false);
        Check(r.Leached == 0 && r.Hp == 50, "full health / secondary damage");
        mob.Hp = 1; Strike(1000, "fire"); Check(r.Leached == 0, "overkill");
        mob = r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 6);
        for (int i = 0; i < 5; i++) Strike(12, "physical");
        Check(r.Leached == 0, "fractional healing");
        Strike(100, "lightning"); Check(r.Leached == 1, "pooled recovery");
        Strike(200, "spirit"); Strike(100, "fire"); Check(r.Leached == 2, "shared cap");
        r.Tick = 59; Strike(150, "spirit"); Check(r.Leached == 2, "rolling cap");
        r.Tick = 60; mob = r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 6);
        Strike(180, "physical"); Check(r.Leached == 3, "sliding recovery");
        r = new Run(0, 5001, body: new Dictionary<string, double> { ["leech"] = 1 }) { WaveIndex = 26, Hp = 50 }; mob = r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 6); cast = new(r.Slots[0], 1, r.P, 1);
        Strike(700, "fire"); Check(r.Lifesteal == .5 && r.Leached == 1, "one rank restores one HP at a time");
        var drop = new Run(2) { WaveIndex = 26 };
        var at = drop.P;
        var carrier = drop.Spawn(Ranks["livonian.marshal"], at, true);
        drop.Damage(carrier, 500, "physical", null);
        Check(drop.Slots.Count == 1 && drop.Xp == 0 && drop.Amber == 0 && drop.Drops.Count(d => d.Weapon) == 1, "loot on ground");
        while (drop.Tick < 20 && drop.Mode == State.Fight) drop.Advance(default);
        Check(drop.Arming && drop.Options.Count == 3 && drop.Options.Select(o => o.Id).Append(drop.Slots[0].Id).Distinct().Count() == 4, "three new weapons");
        drop.Amber += 5; drop.Reroll(); Check(drop.Arming && drop.Amber >= 5, "weapon choice has no redraw"); drop.Amber -= 5;
        string wanted = drop.Options[2].Id; drop.Choose(2); Check(drop.Slots[1].Id == wanted, "chosen weapon");
        Play(drop, 20, true, false);
        Check(drop.Slots.Count == 2 && drop.Xp == 6 && drop.Amber == 2 && drop.Legal(), "collect and equip");
        drop.Caches.Add(new(at, 0, "empty"));
        var foe = drop.Spawn(Ranks["livonian.levy"], at + Vector2.UnitX * 2);
        drop.Advance(default);
        Check(drop.Sounds.Contains("roar") && foe.Stunned > drop.Tick && drop.Broken == 1, "empty cache dazes");
        drop.Caches.Add(new(at, 1, "rake"));
        drop.Drops.Add(new("acorn", at + Vector2.UnitX * 48, 1, 0));
        drop.Advance(default); Check(drop.RakeUntil > drop.Tick && drop.Drops.Any(d => d.Flying), "rake pulls");
        drop.Amber = 5; drop.Xp = drop.Need; drop.Advance(default);
        drop.Reroll(); Check(drop.Amber == 5, "first redraw free");
        drop.Reroll(); Check(drop.Amber == 0 && drop.Options.All(x => x.Kind != "skill"), "paid redraw");
        var options = drop.Options.ToArray(); drop.Reroll(); Check(drop.Options.SequenceEqual(options), "cannot overdraw");
        drop.Amber = 10; drop.Reroll(); Check(drop.Amber == 0 && drop.RollCost == 20, "each redraw in one choice costs twice as much");
        var calm = new Run(2) { WaveIndex = 26 }; calm.Caches.Clear(); calm.Drops.Add(new("acorn", calm.P + Vector2.UnitX * 15, 1, 0));
        calm.Caches.Add(new(calm.P, 1, "rake")); float gap = 15; int ticks = 0;
        while (calm.Drops.Count(d => d.Kind == "acorn") > 0 && ticks++ < 600)
        {
            calm.Safe = 9999; calm.Advance(default); var fly = calm.Drops.FirstOrDefault(d => d.Kind == "acorn"); if (fly == null) break;
            float left = Vector2.Distance(fly.P, calm.P); Check(gap - left < .28f, "the rake is too fast to watch"); gap = left;
        }
        Check(ticks is > 75 and < 200, $"a raked acorn takes {ticks} ticks");
        var lord = new Run(2) { WaveIndex = 26 }; var first = lord.Spawn(Ranks["livonian.marshal"], lord.P + Vector2.UnitX * 18, true);
        lord.Bearers = 9; var later = lord.Spawn(Ranks["livonian.marshal"], lord.P + Vector2.UnitX * 18, true);
        Check(later.Max > 4 * first.Max && later.Might > 1.5 * first.Might, "the marshal returns stronger");
        Check(T.Boxes.Bag.Count(p => p == "rake") / (double)T.Boxes.Bag.Length is >= .1 and <= .15 && T.Boxes.Bag.Length >= 10, "the rake is a rare find");
        var bare = new Run(2) { WaveIndex = 26 }; bare.Caches.Clear();
        for (int i = 0; i < 1800 && bare.Mode != State.Lost; i++)
        {
            if (bare.Mode == State.Draft) { bare.Choose(0); continue; }
            int had = bare.Caches.Count; bare.Safe = 9999; bare.Advance(default);
            if (bare.Caches.Count > had) Check(!bare.InView(bare.Caches[^1].P), "a box appears in sight");
        }
        Check(bare.Caches.Count is >= 2 and <= 6, $"{bare.Caches.Count} new boxes in half a minute");
        var archer = new Run(7);
        Check(archer.Excludes(0, "pierce").Contains("Chain") && archer.Excludes(0, "bolt").Contains(Links["frost"].Name) && archer.Excludes(0, "bolt").Contains(Links["bleed"].Name) && archer.Excludes(0, "blood") == "", "what a card rules out");
        var nav = new Terrain();
        foreach (var center in Enumerable.Range(0, Map.Sites.Length).Select(Pos).Concat(new[] { navPoint(0, 0), navPoint(199, 134) }))
        {
            nav.Fill(center);
            for (int i = 0; i < 48; i++)
            {
                var spot = nav.Spawn(center, i * MathF.Tau / 48, 20);
                var delta = Vector2.Abs(spot - Terrain.Camera(center));
                Check(Terrain.Free(spot) && (delta.X >= 22.8f || delta.Y >= 16), "inside viewport");
            }
        }
        Vector2 navPoint(int x, int y) { nav.Fill(Pos(0)); return nav.Reachable(new(x, y)); }
        var steps = new Run(0); int[] costs = [.. Enumerable.Range(1, 30).Select(l => { steps.Level = l; return steps.Need; })];
        Check(costs[0] == 7 && costs.Zip(costs.Skip(1), (a, b) => b / (double)a).All(x => x is > 1.2 and < 1.45), "exponential levels");
        Console.WriteLine("PASS  pooled lifesteal, rolling cap, overkill, the marshal and his loot, XP, redraws, roar, a rake to watch, new boxes, what a card rules out, and 432 spawn checks");
    }
    static void Specials()
    {
        var h = new Run(1) { WaveIndex = 26 };
        h.Slots[0].Links = ["shards", "fracture", "heavy", "echo"];
        Check(h.Legal(), "order-independent support resolution");
        var target = h.Spawn(Ranks["livonian.shield"], h.P + new Vector2(2, 0)); target.Face = Vector2.UnitX; target.Pin = 21;
        Play(h, 20, false, false);
        Check(target.Hp == target.Max - 71 && target.Armour == 0 && target.Stunned > 0 && h.Shield == 10, $"post-hit armour break  {target.Hp} HP, {target.Armour} armour, stunned until {target.Stunned}, shield {h.Shield}");
        h.Slots[0].Links = ["fracture"];
        Check(!h.Legal(), "missing stagger source");
        var lance = new Run(5); lance.Slots[0].Links = ["bleed"]; Check(lance.Legal(), "a spear draws blood");
        lance.Slots[0].Links = ["bolt", "bleed"];
        Check(!lance.Legal(), "converted hit still qualifies as physical");
        var control = new Run(7) { WaveIndex = 26 };
        control.Tick = 2099; Check(!control.Rain, "too early rain"); control.Tick++;
        Check(control.Rain && control.Sky("lightning") == 10 && !control.Night, "rain bonus");
        control.Tick = 4800; Check(control.Night && control.Sky("spirit") == 8 && control.Sky("fire") == 0, "night boundary");
        var ghost = control.Spawn(Ranks["night.wraith"], control.P + new Vector2(6, 0));
        control.Impact(ghost, 12); var hp = control.Hp;
        Check(control.Nightmare == control.Tick + 240, "Nightmare duration");
        control.Mobs.Clear(); control.Advance(Vector2.UnitY, true);
        Play(control, 4880, false, false);
        Check(control.Hp == hp, "Nightmare echo followed dash");
        var fresh = new Run(2);
        fresh.Xp = fresh.Need; fresh.Advance(default);
        Check(fresh.Options.Count == 3, "first support count");
        fresh.Choose(0); fresh.Xp = fresh.Need; fresh.Advance(default);
        Check(fresh.Options[0].Kind == "link" && fresh.Options[2].Kind == "trait", "trait draft");
        fresh.Choose(2); Check(fresh.Slots.Count == 1 && fresh.Legal(), "narrow build");
        Training();
        Console.WriteLine("PASS  order-independent links, conversion, live break, shield, rain, night, Nightmare dodge and narrow build");
        var links = new HashSet<string>();
        foreach (var a in B.Skills)
        {
            var r = new Run(1) { WaveIndex = 26 };
            r.Slots.Clear(); r.Slots.Add(new(a.Id));
            foreach (var l in B.Supports) if (r.Fits(0, l.Id)) links.Add(l.Id);
            r.Spawn(Ranks["teutonic.master"], r.P + Vector2.UnitX * 2);
            Play(r, 245, true, false); Check(r.Slots[0].Count > 0, a.Id + " did not cast");
        }
        foreach (var demo in Plan.Builds) foreach (var x in demo.Slots) links.UnionWith(x.Links);
        var beam = new Run(5); beam.Slots[0].Links = ["bolt", "charge", "release"];
        Check(beam.Legal(), "charge chain"); links.UnionWith(beam.Slots[0].Links);
        var cross = new Run(0); cross.Slots.Add(new("swarm") { Links = ["heir"] });
        Check(!cross.Legal(), "curse offered before the fifth voice"); cross.Level = 5;
        Check(cross.Legal(), "global curse"); links.Add("heir");
        Check(links.Count == B.Supports.Length, "missing support " + string.Join(",", B.Supports.Select(l => l.Id).Except(links)));
        Console.WriteLine($"PASS  12 skills cast, all {links.Count} supports reachable");
    }
}

