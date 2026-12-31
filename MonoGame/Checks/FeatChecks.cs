using Skuodas;
using System.Numerics;
using static Skuodas.Data;

// The 52 steps of the tree with an effect of their own (160): each is staged once with a weapon and a few enemies who stand still.
static class FeatChecks
{
    static void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
    const int Whole = 100000;
    static Vector2 way, side;
    // Enemies stand at X tiles in front of the hero and Y beside him. They do not walk or strike.
    static (Run R, Soldier[] E) Stage(string steps, string weapon, params (string Rank, float X, float Y)[] foes)
    {
        var r = new Run(1, nodes: steps.Split(' ', StringSplitOptions.RemoveEmptyEntries)) { WaveIndex = 26 }; r.Caches.Clear(); r.Slots.Clear();
        foreach (string w in weapon.Split(' ')) r.Slots.Add(new(w) { Due = 2 });
        way = Enumerable.Range(0, 64).Select(i => Dir(i * MathF.Tau / 64)).First(v => Terrain.Sight(r.P, r.P + v * 8, .9f)); side = Run.Cross(way);
        return (r, [.. foes.Select(f => { var e = r.Spawn(Ranks[f.Rank], r.P + way * f.X + side * f.Y); e.Hp = Whole; e.Ready = e.Pin = 999999; return e; })]);
    }
    static void Go((Run R, Soldier[] E) s, int ticks, Vector2 move = default, Action? each = null)
    {
        for (int i = 0; i < ticks; i++) { s.R.Mobs.RemoveAll(e => !s.E.Contains(e)); s.R.Xp = 0; s.R.Safe = s.R.Tick + 9; s.R.Advance(move); each?.Invoke(); }
    }
    static int Lost(Soldier e) => Whole - e.Hp;
    static bool Like(double a, double b) => Math.Abs(a - b) <= 2;
    static void Slay(Run r, Soldier e, bool direct = true) { e.Hp = 1; r.Damage(e, 500, "physical", new Cast(r.Slots[0], 9000 + e.Id, r.P, 1), direct: direct); }

    public static void Verify()
    {
        var web = Grove.Web;
        Check(web.Nodes.All(n => !n.Soon) && web.Nodes.Count(n => n.Call != null) == 6 && web.Nodes.Count(n => n.Pair != null) == 6 && web.Nodes.All(n => n.Call == null || n.Asks?.Length > 5), "all 150 steps work");
        bool Suits(string weapon, string kind) => kind[0] == '#' ? Forms[weapon].Tags.Contains(kind[1..]) : Forms[weapon].Facts.Contains(kind);
        Check(B.Skills.All(a => web.Nodes.Any(n => n.Call != null && n.Call.Any(k => Suits(a.Id, k)))), "a weapon that no call can bring");
        Blows(); Fires(); Feet(); Deaths(); Calls(); Twins();
        Console.WriteLine("PASS  the steps with an effect of their own, the calls and One for Each");
    }
    static void Blows()
    {
        var plain = Stage("", "bow", ("teutonic.levy", 4, 0), ("teutonic.levy", 5.2f, 0)); Go(plain, 40); int arrow = Lost(plain.E[0]); Check(arrow > 0 && Lost(plain.E[1]) == 0 && plain.E[1].Stagger == 0, "one arrow, one man");
        var row = Stage("song.choir1", "bow", ("teutonic.levy", 4, 0), ("teutonic.levy", 5.2f, 0)); Go(row, 40); Check(row.E[1].Stagger == 15 && Lost(row.E[1]) == 0, "Second Row");
        var jump = Stage("storm.shut", "bow", ("teutonic.levy", 4, 0), ("teutonic.levy", 4, 2)); jump.R.Slots[0].Due = 70; Go(jump, 110); int near = jump.E.Max(e => Lost(e)), far = jump.E.Min(e => Lost(e)); Check(Like(near, arrow * .85) && Like(far, near * .5), $"Firm Footing: {near} and {far} of {arrow}");
        var walk = Stage("storm.shut", "bow", ("teutonic.levy", 4, 0), ("teutonic.levy", 4, 2)); walk.R.Slots[0].Due = 5; Go(walk, 30); Check(walk.E.Min(e => Lost(e)) == 0, "Firm Footing needs a second of rest");
        var dry = Stage("storm-river", "bow", ("teutonic.levy", 4, 0)); dry.E[0].Wet = 60; Go(dry, 40); Check(Like(Lost(dry.E[0]), arrow * 1.5) && dry.E[0].Wet == 0, "Dry Shot");
        var wet = Stage("river.rain4", "bow", ("teutonic.levy", 4, 0)); wet.R.Slots[0].Due = 12; wet.R.Areas.Add(new("wet", wet.E[0].P, 1, 0, 400)); Go(wet, 40); Check(wet.E[0].Stagger == 20 && !wet.E[0].Fresh, "Weight of Water");
        int Pierced(string steps) { var s = Stage(steps, "spear", ("teutonic.levy", 2, 0)); s.E[0].Stunned = 500; Go(s, 10); return Lost(s.E[0]); }
        Check(Like(Pierced("forge-song"), Pierced("") * 1.5), "A Crack in the Beat");
        int Sung(string steps, int stacks) { var s = Stage(steps, "song", ("teutonic.levy", 2, 0)); s.E[0].Curse = 900; s.E[0].Stacks = 2; Go(s, 50); Check(s.E[0].Stacks == stacks, "layers of the curse"); return Lost(s.E[0]); }
        Check(Like(Sung("song-graves", 1), Sung("", 2) * 1.4), "Sung Loose");
        var fan = Stage("forge.breaker", "hammer", ("teutonic.levy", 2, 0), ("teutonic.levy", 5, 0), ("teutonic.levy", -4, 0)); fan.E[0].Armour = 0; Go(fan, 20); Check(Lost(fan.E[1]) > 0 && Lost(fan.E[2]) == 0, "Iron Fan strikes those behind him");
        var drive = Stage("forge.anvil1", "hammer", ("teutonic.shield", 2, 0)); Go(drive, 20); Check(Dist(drive.E[0].P, drive.R.P) is > 2.7f and < 3.4f, "Driving Blow");
        var bees = Stage("forge.anvil2", "swarm", ("teutonic.marshal", 3, 0)); int whole = bees.E[0].Armour; Go(bees, 260); Check(bees.E[0].Armour == whole - 10, "Loose Plates, once");
        // The smith adds a stagger of his own to every blow, so only the difference counts.
        int Shaken(string steps) { var s = Stage(steps, "fork", ("teutonic.marshal", 2, 0)); int most = 0; Go(s, 160, default, () => most = Math.Max(most, s.E[0].Stagger)); return most; }
        int twice = Shaken("song.choir4"), once = Shaken(""); Check(once > 0 && twice == once + 20, $"Twice the Same: {twice} instead of {once}");
        var beak = Stage("storm.feather4", "bow", ("teutonic.shield", 4, 0)); beak.E[0].Face = way; Go(beak, 14, default, () => beak.E[0].Face = way); Check(beak.E[0].Bared > beak.R.Tick, "Sharp Beak from behind");
        var name = Stage("graves.eye2", "bow", ("livonian.marshal", 4, 0)); Go(name, 30); Check(name.E[0].Curse > name.R.Tick && name.E[0].Stacks == 1, "A Name on the List");
        var look = Stage("graves.eye1", "eye", ("teutonic.master", 4, 0)); bool marked = false; Go(look, 130, default, () => marked |= look.E[0].Mark > look.R.Tick); Check(marked, "Hard Look");
        var light = Stage("storm.arrow4", "bow", ("teutonic.levy", 1.8f, 0)); Go(light, 12); Check(Dist(light.E[0].P, light.R.P) > 2.6f, "Light Hands");
        var spark = Stage("storm.lightning1", "bow", ("teutonic.levy", 4, 0)); spark.R.Slots[0].Due = 5; Go(spark, 20); Check(spark.E[0].Shock == 0, "Static needs eight tiles");
        var pale = Stage("graves.moon1", "spear", ("teutonic.levy", 2, 0)); pale.R.Tick = 6000; pale.R.Slots[0].Due = 6005; Go(pale, 10); Check(pale.R.Night && pale.E[0].Mark > pale.R.Tick, "Pale Light");
        var knight = Stage("river.current4", "bow", ("teutonic.knight", 6, 0)); knight.E[0].Face = -way; knight.E[0].Began = knight.R.Tick; knight.E[0].Rush = knight.R.Tick + 40; Go(knight, 28); Check(knight.E[0].Spent > 0, "Undertow");
        // Shoves: into another man, wet, and out of a puddle.
        var crash = Stage("river.current river-forge", "sweep", ("teutonic.levy", 2, 0), ("teutonic.levy", 4, 0)); crash.E[0].Wet = 60; Go(crash, 8); Check(crash.E[0].Mark > crash.R.Tick && crash.E[1].Wet > crash.R.Tick && Lost(crash.E[1]) > 0, "Against the Wall and Splash");
        int Swept(string steps) { var s = Stage(steps, "sweep", ("teutonic.levy", 2, 0)); s.R.Areas.Add(new("wet", s.E[0].P, 1, 0, 400)); Go(s, 8); return Lost(s.E[0]); }
        Check(Swept("forge.anvil3") > Swept(""), "Hard Landing");
        // One beat for two weapons of different speed.
        var beat = Stage("song.shut", "spear hammer", ("teutonic.master", 2, 0)); int uneven = 0; Go(beat, 900, default, () => { beat.E[0].P = beat.R.P + way * 2; uneven += beat.R.Slots[0].Count != beat.R.Slots[1].Count ? 1 : 0; });
        double span = beat.R.Slots.Average(s => beat.R.Interval(s)) * 60; Check(uneven == 0 && Math.Abs(beat.R.Slots[0].Count - 900 / span) <= 1.5, $"On One Beat: {beat.R.Slots[0].Count} strikes together, {uneven} ticks apart");
        // The answer starts from the man whom the call has met.
        var lone = Stage("song.voice", "drum", ("teutonic.levy", 2, 0)); bool there = false; Go(lone, 80, default, () => there |= lone.R.Waves.Any(w => w.Voice == 1 && Dist(w.P, lone.E[0].P) < .1f)); Check(there, "A Choir of One");
    }
    static void Fires()
    {
        var scald = Stage("forge.anvil4", "bow", ("teutonic.levy", 3, 0)); scald.R.Slots[0].Due = 9999; scald.E[0].Wet = scald.E[0].Burn = 60; Go(scald, 6); Check(scald.E[0].Wet == 0 && Dist(scald.E[0].P, scald.R.P) > 3.8f, "Scald");
        var wide = Stage("hive.embers1", "hammer", ("teutonic.levy", 2, -1.2f), ("teutonic.levy", 2, -.4f), ("teutonic.levy", 2, .4f), ("teutonic.levy", 2, 1.2f)); Go(wide, 6); Check(wide.E.All(e => Lost(e) > 0) && wide.E.Count(e => e.Burn > wide.R.Tick) == 1, $"Broad Hearth: {wide.E.Count(e => Lost(e) > 0)} struck, {wide.E.Count(e => e.Burn > wide.R.Tick)} burn");
        var wood = Stage("hive.embers4", "bow", ("teutonic.levy", 1.5f, 0)); wood.R.Slots[0].Due = 9999; wood.R.Caches.Add(new(wood.R.P, 0, "bread")); Go(wood, 3); Check(wood.E[0].Burn > wood.R.Tick, "Good Wood");
        var full = Stage("hive.embers2", "bow", ("teutonic.levy", 4, 0)); full.R.Slots[0].Due = 25; full.R.Drops.Add(new("acorn", full.R.P, 1, 0)); Go(full, 45); Check(full.E[0].Burn > full.R.Tick, "Full Belly");
        int Burnt(string steps) { var s = Stage(steps, "altar", ("teutonic.levy", 4, 0)); s.R.Slots[0].Due = 2; Go(s, 4); s.R.Slots[0].Due = 9999; Go(s, 320, default, () => { s.R.Slots[0].Due = 9999; s.E[0].Burn = 0; }); return Lost(s.E[0]); }
        Check(Burnt("hive.hearth1") > Burnt(""), "Banked Fire");
        var leave = Stage("hive.embers", "bow", ("teutonic.levy", 3, 0), ("teutonic.levy", 6, 0)); leave.R.Slots[0].Due = 9999; Go(leave, 1); leave.E[0].Burn = 200; Slay(leave.R, leave.E[0]); Go(leave, 6); Check(leave.R.Areas.Any(a => a.Kind == "sparks") && leave.E[1].Burn == 0, "What the Fire Leaves");
        leave.E[1].P = leave.E[0].P; Go(leave, 6); Check(leave.E[1].Burn > leave.R.Tick && leave.R.Areas.All(a => a.Kind != "sparks"), "the embers catch one man");
    }
    static void Feet()
    {
        var hands = Stage("graves.candle4", "spear"); hands.R.Slots[0].Due = 1000; Go(hands, 1); hands.R.Drops.Add(new("acorn", hands.R.P, 1, hands.R.Tick)); Go(hands, 14); Check(hands.R.Slots[0].Due < 100, "Quick Hands");
        int Struck(string steps, bool again)
        {
            var s = Stage(steps, "spear", ("teutonic.levy", 6, 0)); Go(s, 80); s.R.Hp = 100; s.R.Safe = 0; s.R.Impact(s.E[0], 30, status: false); int first = 100 - s.R.Hp; s.R.Hp = 100; s.R.Safe = 0; s.R.Impact(s.E[0], 30, status: false); return again ? 100 - s.R.Hp : first;
        }
        Check(Struck("graves.candle1", false) == Struck("", false) - 5 && Struck("graves.candle1", true) == Struck("", true), "Steady Flame, once");
        var wind = Stage("storm.feather1", "bow", ("teutonic.spear", 3, 0)); wind.R.Slots[0].Due = 1000; var foe = wind.E[0]; foe.Face = -way; foe.Aim = wind.R.P - way; foe.Wind = 60; foe.Fixed = true; Go(wind, 30, side); Check(foe.Wind > wind.R.Tick && wind.R.Slots[0].Due < 200, "Tailwind");
        var shake = Stage("river.ford1", "bow", ("teutonic.levy", 0, 1.6f)); shake.R.Slots[0].Due = 9999; shake.R.Areas.Add(new("wet", shake.R.P, .6f, 0, 400)); Go(shake, 14, side); Check(shake.E[0].Wet > shake.R.Tick, "Shake It Off");
        // On foot to a man eight tiles away and more.
        var spark = Stage("storm.lightning1", "spear", ("teutonic.levy", 0, 60)); for (int i = 0; i < 8; i++) Go(spark, 12, i % 2 == 0 ? way : -way); spark.E[0].P = spark.R.P + way * 2; Go(spark, 90); Check(spark.E[0].Shock > 0, "Static");
    }
    static void Deaths()
    {
        var elbow = Stage("song.choir2 graves.eye4", "bow", ("teutonic.levy", 1.5f, 0), ("teutonic.levy", -1.5f, 0), ("teutonic.levy", 0, 1.6f), ("teutonic.levy", 0, -1.7f)); elbow.R.Slots[0].Due = 9999; Go(elbow, 1); elbow.R.Hp = 10; Slay(elbow.R, elbow.E[0]); Go(elbow, 1);
        Check(Dist(elbow.E[1].P, elbow.R.P) > 2.2f, "Elbow Room"); Check(elbow.E.Any(e => e.Hobbled > elbow.R.Tick), "Not So Close");
        var straw = Stage("hive.hearth4", "bow", ("teutonic.levy", 3, 0), ("teutonic.levy", 4, 0)); straw.R.Slots[0].Due = 9999; Go(straw, 1); Slay(straw.R, straw.E[0]); Go(straw, 1); Check(straw.E[1].Burn > straw.R.Tick, "Dry Straw");
        var sky = Stage("storm.lightning4", "bow", ("teutonic.levy", 3, 0), ("teutonic.levy", 4, 0)); sky.R.Tick = 2400; sky.R.Slots[0].Due = 9999; Go(sky, 1); Slay(sky.R, sky.E[0]); Go(sky, 1); Check(sky.R.Rain && sky.E[1].Shock > sky.R.Tick, "Wide Sky");
        var coal = Stage("graves-hive", "bow", ("teutonic.levy", 3, 0), ("teutonic.levy", 4.5f, 0)); coal.R.Slots[0].Due = 9999; Go(coal, 1); coal.E[0].Burn = 200; Slay(coal.R, coal.E[0]); Go(coal, 1); Check(Lost(coal.E[1]) > 0, "A Coal Goes Out");
        var shadow = Stage("graves.moon4", "bow", ("teutonic.levy", 7, 0)); shadow.R.Slots[0].Due = 9999; Go(shadow, 1); Slay(shadow.R, shadow.E[0]); Go(shadow, 40); Check(shadow.R.Drops.Any(d => d.Kind == "acorn" && Math.Abs(Dist(d.P, shadow.R.P) - 3.5f) < .8f), "Long Shadow");
        var hum = Stage("hive.bees4", "bow", ("teutonic.levy", 4.3f, 0), ("teutonic.levy", 4.3f, 1)); hum.R.Slots[0].Due = 9999; Go(hum, 1); Slay(hum.R, hum.E[0]); Slay(hum.R, hum.E[1]); Go(hum, 40); Check(hum.R.Stats.Reach < 4 && hum.R.Drops.All(d => d.Kind != "acorn"), "Hum");
        var jelly = Stage("hive.bees1", "swarm", ("teutonic.levy", 3, 0), ("teutonic.levy", 5, 0)); jelly.E[0].Hp = 1; bool sweet = false; Go(jelly, 120, default, () => sweet |= jelly.R.Bees.Any(b => b.Sweet)); Check(sweet && Lost(jelly.E[1]) > 0, "Royal Jelly");
    }
    static Run Find(Run r)
    {
        r.Mobs.Clear(); r.Drops.Clear(); r.Drops.Add(new("weapon", r.P, 1, r.Tick)); for (int i = 0; i < 40 && r.Mode == State.Fight; i++) { r.Xp = 0; r.Mobs.Clear(); r.Advance(default); }
        Check(r.Arming || r.Hailing, "a find opens"); return r;
    }
    static void Calls()
    {
        for (int seed = 0; seed < 24; seed++)
        {
            var r = new Run(seed % B.Heroes.Length, seed, nodes: ["river.rain", "graves.moon"]) { WaveIndex = 26 }; r.Caches.Clear();
            Find(r); Check(r.Hailing && !r.Arming && r.Options.Count == 3, "two calls and the way without"); r.Reroll(); Check(r.Hailing, "a call is no choice of gifts");
            r.Choose(2); Check(r.Arming && !r.Called, "looked without calling"); r.Choose(0); Check(r.Mode == State.Fight, "chosen");
            Find(r); Check(r.Hailing, "the call was kept"); string id = r.Options[0].Id; r.Choose(0);
            Check(r.Called && r.Arming && r.Options.Any(o => o.Kind == "weapon" && Grove.Steps[id].Call!.Any(k => Forms[o.Id].Facts.Contains(k)) && r.Slots.All(s => s.Id != o.Id)), "the weapon that was called for"); r.Choose(0);
            Find(r); Check(!r.Hailing, "one call in a run");
        }
    }
    static void Twins()
    {
        for (int seed = 0; seed < 12; seed++)
        {
            var r = new Run(1, seed, nodes: ["forge.anvil"]) { WaveIndex = 26 }; r.Caches.Clear(); r.Slots.Clear(); foreach (string w in new[] { "hammer", "altar", "eye", "bow" }) r.Slots.Add(new(w));
            void Level() { r.Mobs.Clear(); r.Safe = r.Tick + 9; r.Xp = r.Need; r.Advance(default); Check(r.Mode == State.Draft, "a level"); r.Choose(r.Options.Count - 1); }
            Level(); Find(r); Check(r.Options.All(o => o.Old == "" || o.Kind != "level"), "one level is not enough"); int hold = r.Options.FindIndex(o => o.Kind == "level" && o.Id is "eye" or "bow"); r.Choose(hold < 0 ? 0 : hold);
            Level(); Find(r); int at = r.Options.FindIndex(o => o.Kind == "level" && o.Old != ""); if (at < 0) continue;
            var card = r.Options[at]; Check(card.Id is "hammer" or "altar" && card.Old is "hammer" or "altar" && card.Id != card.Old, "the pair it names"); var before = r.Slots.ToDictionary(s => s.Id, s => s.Level);
            r.Choose(at); Check(r.Doubled && r.Slots.All(s => s.Level == before[s.Id] + (s.Id == card.Id || s.Id == card.Old ? 1 : 0)), "One for Each raises both");
            Find(r); Check(r.Options.All(o => o.Kind != "level" || o.Old == ""), "once in a run");
        }
    }
}
