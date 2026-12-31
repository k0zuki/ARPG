using Microsoft.Xna.Framework.Input;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    void OakTest()
    {
        void Press(params Keys[] keys) => OakInput(new KeyboardState(keys), default, default, true);
        void Test(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException(name);
            Console.WriteLine("PASS  " + name);
        }
        // The title page: the list, both sliders, and every page opened from it leads back to it.
        Test(title, "The game opens with the title page");
        Press(Keys.J); Test(journal, "The guide opens from the title page"); Press(); Press(Keys.Escape); Test(title && !journal, "Back to the title page"); Press();
        Press(Keys.E); Test(smithy && grove, "The smithy opens from the title page"); Press(); Press(Keys.Escape); Test(title && !grove && !smithy, "The smithy leads back"); Press();
        Press(Keys.U); Test(beyond && sight == 0, "The upcoming maps open from the title page"); Press(Keys.Left); Test(sight == sights.Length - 1, "The places go round"); Press(); Press(Keys.Space); Test(moonlit, "A place by night");
        Press(); Press(Keys.Escape); Test(title && !beyond, "The upcoming maps lead back"); moonlit = false; sight = 0; Press();
        int loud = settings.Effects; entry = 0; for (int i = 0; i <= Entries.Length; i++) { Press(Keys.Down); Press(); }
        Press(Keys.Left); Test(settings.Effects == loud - 5 && settings.Music == 100 && audio.Gain < 1, "Keys change the effects slider"); Press();
        void Mouse(int x, int y, bool held) { var c = Canvas(); OakInput(default, new MouseState(c.X + x * c.Width / 1280, c.Y + y * c.Height / 720, 0, held ? ButtonState.Pressed : ButtonState.Released, default, default, default, default), default, true); }
        Mouse(RailLeft + RailLength, RailY(0), true); Mouse(RailLeft + RailLength / 2, 300, true); Test(settings.Music == 50 && title, "The mouse holds a slider");
        Mouse(RailLeft, 300, false); Mouse(RailLeft, 300, false); Test(settings.Music == 50 && grip < 0, "Letting go keeps the value");
        entry = Entries.Length + 1; Press(Keys.Down); Test(entry == 0 && title, "The list ends with the sliders"); Press(); Press(Keys.L); Test(Lit || look == null, "The firelight look has no switch"); Press();
        // A click on a key named in a line of help does what the key does. The places come from the picture drawn last.
        void Click(Keys key) { PaintOak(); var at = spots.Last(z => z.Key == key).At.Center; Mouse(at.X, at.Y, false); Test(reaching, "The pointer lights up over " + key); Mouse(at.X, at.Y, true); Mouse(at.X, at.Y, false); }
        bool quiet = muted; Click(Keys.M); Test(muted != quiet && title, "The sound can be switched with a click"); Click(Keys.M); Test(muted == quiet, "And back again");
        Mouse(3, 3, false); Test(!reaching && PointerShown, "Nothing to click in an empty corner");
        entry = 0; Press(Keys.Escape); Test(entry == Entries.Length - 1, "Escape points at the way out first"); Press();
        entry = 0; Press(Keys.Enter); Test(!title && oak == null, "Into the hero page"); Press(); Press(Keys.Escape); Test(title, "And back"); Press(); Press(Keys.Enter); Press();
        Press(Keys.T); memory.Xp = Grove.Total(3); Press(Keys.Down); Test(Grove.Steps[step].Kind != "Gate", "Grove navigation");
        string gate = memory.Gate, one = Grove.Next[gate][0], other = Grove.Gates.First(k => k != gate);
        string two = Grove.Next[one].First(k => Grove.Steps[k].Kind == "Road"), far = Grove.Web.Nodes.First(n => n.Kind == "Keystone" && n.Deed == null).Id;
        step = two; Press(); Press(Keys.Enter); Test(memory.Learned.SetEquals([one, two]), "Learning a whole road");
        step = one; Press(); Press(Keys.Enter); Test(memory.Learned.Count == 2, "Dependent step prevents refund");
        step = far; Press(); Press(Keys.Enter); Test(memory.Learned.Count == 2, "A road without enough points is refused");
        step = other; Press(); Press(Keys.Enter); Test(memory.Gate == gate, "A grown tree keeps its gate");
        step = two; Press(); Press(Keys.D3); Test(memory.Roads[two] == "area" && memory.Roads[one] == "power", "A road step changes what it gives");
        Press(); Press(Keys.Enter); Test(!memory.Learned.Contains(two) && !memory.Roads.ContainsKey(two) && Points == 3, "A step given back frees its point");
        Press(); Press(Keys.X); Test(memory.Learned.Count == 1, "Clearing the tree asks first"); Press(); Press(Keys.X); step = other; Press(); Press(Keys.Enter); Test(memory.Gate == other && memory.Learned.Count == 0, "An empty tree begins anywhere");
        // The mouse needs no Enter: pointing shows a step, one click learns it, and it stays shown on the way to the panel.
        var near = Grove.Steps[Grove.Next[other][0]]; var card = RoadCard(1).Center;
        for (int i = 0; i < Settles; i++) Mouse(near.X, near.Y, false);
        Test(step == near.Id && memory.Learned.Count == 0, "Pointing at a step only shows it");
        Mouse(near.X, near.Y, true); Test(memory.Learned.SetEquals([near.Id]), "One click learns a step");
        Mouse(Grove.Steps[other].X, Grove.Steps[other].Y, false); Test(step == other, "Another step is shown on the way"); Mouse(card.X, card.Y, false); Test(step == near.Id, "The panel shows the clicked step");
        Mouse(card.X, card.Y, true); Test(memory.Roads[near.Id] == "speed", "A click changes what a road step gives");
        Mouse(near.X, near.Y, false); Mouse(near.X, near.Y, true); Test(memory.Learned.Count == 0, "One click gives a step back"); Mouse(3, 3, false);
        string locked = Grove.Locks.Values.First().Id; memory.Xp = Grove.Total(Grove.Web.Points);
        step = locked; Press(); Press(Keys.Enter); Test(memory.Learned.Count == 0, "A locked keystone is refused");
        memory.Deeds.Add(Grove.Steps[locked].Deed!.Enemy); Press(); Press(Keys.Enter); Test(memory.Learned.Contains(locked), "A felled enemy opens its keystone");
        Press(); Press(Keys.X); Press(); Press(Keys.X);
        // The smithy: Enter or one click buys, and too little amber buys nothing.
        int[] prices = Smithy.Book.Prices; string trade = Smithy.Book.Lines[1].Id; memory.Amber = prices[0] + prices[1] - 1;
        Press(Keys.E); Test(smithy && grove, "The smithy opens from the grove");
        Press(); Press(Keys.Down); Press(Keys.Enter); Test(memory.Smithy[trade] == 1 && memory.Amber == prices[1] - 1, "Training costs amber");
        Press(); Press(Keys.Enter); Test(memory.Smithy[trade] == 1 && memory.Amber == prices[1] - 1, "Too little amber buys nothing");
        memory.Amber = prices.Sum(); for (int i = 0; i < 9; i++) { Press(); Press(Keys.Enter); }
        Test(memory.Smithy[trade] == prices.Length && memory.Amber == prices[0] && memory.Smithy.Count == 1, "A complete line takes no more amber");
        int whole = memory.Amber + Smithy.Paid(memory.Smithy);
        Press(); Press(Keys.X); Test(memory.Smithy.Count == 1, "Taking the amber back asks first"); Press(); Press(Keys.X); Test(memory.Smithy.Count == 0 && memory.Amber == whole, "All the amber comes back");
        var third = CraftRow(2).Center; string line = Bench[2].Id; memory.Amber = prices[0];
        for (int i = 0; i < Settles; i++) Mouse(third.X, third.Y, false);
        Test(craft == 2 && memory.Amber == prices[0], "Pointing at a line only shows it");
        Mouse(third.X, third.Y, true); Test(memory.Smithy[line] == 1 && memory.Amber == 0, "One click trains a line"); Mouse(third.X, third.Y, false);
        Mouse(third.X, CraftRow(5).Center.Y, false); Test(craft == 5, "Another line is shown on the way"); Mouse(BuyButton.Center.X, BuyButton.Center.Y, false); Test(craft == 2, "The panel shows the clicked line");
        memory.Smithy = new() { [trade] = 5, ["redraw"] = 1, ["burn"] = 2, ["keep"] = 1, ["purse"] = 1 };
        Press(); Press(Keys.Right); for (int i = 0; Bench[craft].Id != "order" && i < 20; i++) { Press(); Press(Keys.Down); }
        string before = memory.Ordered; Press(); Press(Keys.C); Test(bench == 1 && memory.Ordered != before, "Another weapon is ordered");
        Press(); Press(Keys.Q); Test(!smithy && grove, "Back to the grove"); memory.Amber = 0; Press();
        Press(Keys.H); Press(Keys.G); Press(Keys.D2); Test(pact && memory.Patron == 0, "A patron is only looked at first"); Press(Keys.Enter); Press(); Test(memory.Spec[0] == 0 && memory.Patron == 1, "Mastery and patron");
        Press(Keys.Escape); Press(Keys.Tab, Keys.D2); Press(Keys.Enter);
        Test(oak!.Route && oak.Hero.Id == "smith", "Road and hero selection");
        Test(oak.Armour == oak.Hero.Armour + Smithy.Body(memory.Smithy)[trade], "Training reaches the hero");
        Click(Keys.Tab); Test(chart && overview, "A click opens the map"); Click(Keys.Tab); Test(!chart, "Another click closes it");
        Click(Keys.P); Test(pausedOak, "A click pauses"); Mouse(ResumeButton.Center.X, ResumeButton.Center.Y, true); Test(!pausedOak, "And goes on"); Press();
        Press(Keys.Space, Keys.D); var at = oak.P; Press(Keys.P); Press(Keys.A);
        Test(at == oak.P && pausedOak && oak.Dash > 0, "Dash and pause");
        Press(Keys.Escape); Press(); OakInput(default, default, default, false);
        Test(pausedOak, "Focus loss");
        Press(Keys.Escape); oak.Xp = oak.Need; Press(); Test(oak.Mode == State.Draft, "First level draft");
        Press(Keys.Tab); Test(oak?.Mode == State.Draft, "Tab does not end the run on the gift screen"); Press();
        string first = oak!.Options[0].Id; Press(Keys.X); Test(oak.Burns == 1 && oak.Options.Count == 3 && oak.Options.All(o => o.Id != first), "A card is thrown away");
        Press(); Press(Keys.C); Test(oak.Keeps == 0 && oak.Aside == oak.Options[0], "A card is set aside"); Press(); Press(Keys.C); Test(oak.Keeps == 1 && oak.Aside == null, "And put back"); Press();
        Press(Keys.D1); Test(oak!.Mode == State.Fight && oak.Slots[0].Links.Count == 1, "Support equips");
        Press(Keys.P); Press(Keys.R); Test(oak.Tick == 0 && oak.Level == 1, "Restart");
        oak.Amber = oak.Purse + 7; oak.Gathered = 9; int had = memory.Xp; Press(Keys.P); Press(Keys.Tab); Test(oak != null && parting, "Ending a run asks once more"); Press(Keys.Escape); Test(oak != null && pausedOak && !parting, "Escape takes it back"); Press(Keys.Tab); Press(); Press(Keys.Tab); Test(oak == null && memory.Amber == 7 && memory.Xp == had + 9, "Amber and experience come home from an abandoned run"); Press(); Press(Keys.B); Press(Keys.V); Test(!examples && !title && oak == null, "No key leads to a try-out"); Press();
        // Two weapons at their last level: nothing opens by itself, the next find offers the new one beside others, and whoever leaves it sees it again.
        void Idle(int n) { for (int i = 0; i < n && oak!.Mode == State.Fight; i++) { oak.Safe = oak.Tick + 99; Press(); } }
        void Lying() { oak!.Drops.Add(new("weapon", oak.P, 1, oak.Tick)); Idle(60); }
        StartOak(true); oak!.WaveIndex = oak.Arrivals.Length; oak.Slots.Clear();
        foreach (string id in Evolutions[0].From) { var w = new Slot(id); while (!w.Full) w.Rise(); oak.Slots.Add(w); }
        Idle(30); Test(oak.Mode == State.Fight, "Two weapons at their last level open nothing"); Lying(); Test(oak.Offering && oak.Options.Count == 3, "The next find offers what they become");
        Press(Keys.D2); Test(oak.Mode == State.Fight && oak.Made == "" && oak.Slots.Count == 3, "Another card leaves both weapons"); Press(); Lying(); Test(oak.Offering, "The find after it offers it again");
        Press(Keys.D1); Test(oak.Made == Evolutions[0].Id && oak.Slots.Count == 2, "Two weapons became one"); Press();
        // The duck of the title page keeps a page of joined weapons. Such a run begins with those chosen, leads back to the page and brings nothing home.
        Press(Keys.P); Press(Keys.Tab); Press(); Press(Keys.Tab); Press(); Press(Keys.Escape); Press(); Test(title && oak == null, "Back to the title page from a run");
        void Touch(Microsoft.Xna.Framework.Rectangle r) { Mouse(r.Center.X, r.Center.Y, false); Mouse(r.Center.X, r.Center.Y, true); Mouse(r.Center.X, r.Center.Y, false); }
        Mouse(Duck.Center.X, Duck.Center.Y, false); Test(!reaching, "Nothing gives the duck away"); Touch(Duck); Test(secret, "The duck opens its page"); Press(Keys.Enter); Press(); Test(oak == null, "Without a weapon no run begins");
        for (int i = 0; i < 5; i++) Touch(SecretCard(i)); Test(chosen.Count == 4, "Four weapons at most"); Touch(SecretCard(0)); Touch(SecretCard(1)); Test(chosen.SequenceEqual([Evolutions[2].Id, Evolutions[3].Id]), "A second click lays a weapon back");
        int purse = memory.Amber, lasting = memory.Xp; Touch(StartButton); Test(oak!.Practice && oak.Slots.Select(w => w.Id).SequenceEqual(chosen), "A run with the chosen weapons");
        Press(Keys.P); Press(Keys.R); Press(); Test(oak.Practice && oak.Slots.Count == 2, "The same again"); oak.Amber = oak.Purse + 50; oak.Gathered = 80;
        Press(Keys.P); Press(Keys.Tab); Press(); Press(Keys.Tab); Press(); Test(oak == null && secret && memory.Amber == purse && memory.Xp == lasting, "It leads back to the page and brings nothing home");
        Press(Keys.Escape); Press(); Test(title && !secret, "And back to the title page"); Press(Keys.Enter); Press(); Press(Keys.Enter); Press(); Test(!oak!.Practice && oak.Slots.Count == 1, "An ordinary run again");
        // Harder nights: closed until a long run is survived, then each step opens the next one.
        Press(Keys.P); Press(Keys.Tab); Press(); Press(Keys.Tab); Press(); memory.Survived = false; memory.Harder = memory.Hardest = 0; span = 0;
        Press(Keys.N); Press(); Test(memory.Harder == 0 && Nights == 0, "Harder nights are closed at first");
        void Cross() { Press(Keys.Enter); Press(); oak!.Mode = State.Won; Finish(); }
        Cross(); Test(Nights == 1 && unlocked == 1, "A survived run opens the first step"); Press(Keys.Tab); Press();
        Touch(NightCard); Test(memory.Harder == 1, "One click makes the night harder"); Press(Keys.N); Press(); Test(memory.Harder == 0, "And back to an ordinary one"); Press(Keys.N); Press();
        Cross(); Test(oak!.Harder == 1 && memory.Hardest == 1 && Nights == 2 && unlocked == 2, "Surviving a step opens the next"); Press(Keys.Tab); Press();
        Cross(); Test(Nights == 2 && unlocked == 0, "The same step opens nothing twice"); Press(Keys.Tab); Press(); memory.Harder = 0; Press(Keys.Enter); Press();
        // A lost run: the hero falls first, any key brings the result at once, and trying again needs neither.
        void Lose() { oak = new Run(0, 5001, god: "death", longFight: true) { Tick = 9000 }; recorded = false; oak.Quarry = oak.Spawn(Ranks["livonian.knight"], oak.P + new Vec(9, 0)); oak.RescueUntil = 9001; Press(); }
        Lose(); var lost = oak; Test(oak.Mode == State.Lost && Falling(oak), "The hero falls before the result");
        Press(Keys.Enter); Test(oak == lost && !Falling(oak), "A key brings the result"); Press(); Press(Keys.Enter); Test(oak != lost && oak!.Mode == State.Fight, "A new seed");
        Lose(); Press(Keys.R); Test(oak!.Tick == 0 && oak.Mode == State.Fight, "Trying again during the fall");
        Lose(); for (int i = 0; i < FallTicks; i++) Press(); Test(oak!.Mode == State.Lost && !Falling(oak), "The result comes by itself");
        Console.WriteLine("Skuodas input checks passed");
    }
    void Parade(bool warn)
    {
        pick = 1; span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = 900;
        for (int i = 0; i < B.Enemies.Length; i++)
        {
            var e = s.Spawn(B.Enemies[i], s.P + new Vec(i % 9 * 4 - 16, i / 9 * 5 - 5.6f)); e.Hp = e.Max * 2 / 3;
            e.Face = i % 9 < 5 ? Vec.UnitX : -Vec.UnitX; e.Moving = e.Treads = true; e.Walk = i * .4f;
            if (warn) { e.Aim = e.P + e.Face * Skuodas.Run.Reach(e.Role); e.Wind = s.Tick + 12; }
        }
        s.Spawn(B.Enemies[0], s.P + new Vec(3, 7), true);
        s.Slots[0].Cast = warn ? s.Tick : -100;
    }
    void Moments()
    {
        pick = 0; span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = 14 * 60;
        Soldier Put(string id, float x, float y) { var e = s.Spawn(B.Enemies.Single(d => d.Id == id), s.P + new Vec(x, y)); e.Face = x < 0 ? Vec.UnitX : -Vec.UnitX; return e; }
        var charge = Put("livonian.knight", -14, -4); charge.Charging = true; charge.Aim = charge.P + charge.Face * 10; charge.Wind = s.Tick + 20;
        Put("teutonic.knight", -9, 3).Rush = s.Tick + 20; Put("livonian.knight", -5, 5).Spent = s.Tick + 500;
        var priest = Put("teutonic.priest", 8, -4); priest.Pray = s.Tick - 75;
        for (int i = 0; i < 4; i++) { var e = Put("teutonic.spear", 5 + 2 * i, -6 + i % 2 * 4); e.Hp /= 2; e.Blessed = s.Tick + 20; }
        Put("livonian.priest", 13, 2).Broken = s.Tick + Frames(Ways.PrayerBroken) - 4;
        var quarry = Put("teutonic.master", 5, 4); s.Quarry = quarry; s.RescueUntil = s.Tick + 1700;
        var grain = Put("plague.grain", 17, 7); grain.Aim = s.P + new Vec(10, 7); grain.Wind = s.Tick + 30;
        var sheet = s.P + new Vec(-10, 8);
        s.Areas.Add(new("plague", sheet - new Vec(3.2f, 0), .85f, s.Tick - 20, 240) { End = sheet + new Vec(3.2f, 0) });
        s.Slots.Add(new("omen") { Cast = s.Tick - 2, Aim = Vec.UnitX });
    }
    // Spirits as they warn and as they strike, enemies behind the trees nearby, and every size of acorn and amber.
    void Dread(bool strike)
    {
        pick = 0; span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = 100 * 60; dread = 1;
        string[] kinds = ["wraith", "vele", "kaukas", "zaltys"];
        for (int i = 0; i < 4; i++)
        {
            var e = s.Spawn(B.Enemies.Single(d => d.Id == "night." + kinds[i]), s.P + new Vec(i * 7 - 12, -5));
            e.Face = Vec.UnitY; e.Aim = e.P + e.Face * (i == 0 ? 4 : Skuodas.Run.Reach(kinds[i]));
            if (strike) s.Show("spirit-" + kinds[i], i is 0 or 2 ? e.Aim : e.P, 24, Angle(e.Face), end: i == 3 ? e.Aim : null); else e.Wind = s.Tick + 30;
        }
        if (strike) s.Tick += 10;
        foreach (var p in forest.Where(p => p.Box.Height >= 48 && Dist(new(p.Box.Center.X / 16f, p.Foot / 16), s.P) < 18))
            s.Spawn(B.Enemies[1], new(p.Box.Center.X / 16f, p.Foot / 16 - .6f)).Face = Vec.UnitX;
        int[] sizes = [1, 2, 5, 10];
        for (int i = 0; i < 4; i++) foreach (var (kind, y) in new[] { ("acorn", 3), ("amber", 5) }) s.Drops.Add(new(kind, s.P + new Vec(i * 2 - 3, y), sizes[i], s.Tick - 60));
    }
    // Every effect at once, laid out in rows, at the middle of its life. Nothing here is played.
    void Gallery(string[] ids, int hero, params string[] links)
    {
        pick = hero; span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = 900; s.Slots[0].Links.AddRange(links); s.Slots[0].Cast = -100;
        for (int i = 0; i < ids.Length; i++)
        {
            var at = s.P + new Vec(i % 7 * 5.4f - 16, i / 7 * 4.6f - 5.5f); string id = ids[i];
            s.Show(id, at, 30, end: id is "arc" or "dart" or "shard" or "copy" ? at + new Vec(4, 1) : null);
        }
        s.Tick += 9;
    }
    void Conditions()
    {
        Parade(false); var s = oak!; int i = 0;
        foreach (var e in s.Mobs)
        {
            int until = s.Tick + 40; e.Moving = e.Treads = false;
            switch (i++ % 9)
            {
                case 0: e.Mark = e.Curse = e.Burn = until; break;
                case 1: e.Poison.Add(until); e.Bleed = until; break;
                case 2: e.Ice = until; break;
                case 3: e.Pin = until; e.Shock = until; break;
                case 4: e.Stunned = until; e.Charges = 2; break;
                case 5: e.Impale = 2; e.Slow = until; break;
                case 6: e.Confuse = until; e.Wet = until; break;
                case 7: e.Armour = 0; e.Charges = 3; break;
                case 8: e.Mark = e.Curse = e.Burn = e.Shock = e.Wet = e.Slow = until; break;
            }
        }
        var cast = new Cast(s.Slots[0], 1, s.P, 1); var song = new Cast(new Slot("song"), 2, s.P, 1);
        s.Waves.Add(new(s.P, song, 0, 9, 4, 1) { R = 5 }); s.Waves.Add(new(s.P, song, 1, 9, 4, 1) { R = 7 }); s.Waves.Add(new(s.P, song, -1, 9, 4, 1) { R = 3 });
        s.Waves.Add(new(s.P + new Vec(12, 0), new Cast(new Slot("drum"), 3, s.P, 1), 0, 9, 4, 1) { R = 5 });
        s.Areas.Add(new("wet", s.P + new Vec(-14, 6), 3, s.Tick - 30, 200)); s.Areas.Add(new("altar", s.P + new Vec(-7, 7), 3, s.Tick - 30, 200)); s.Areas.Add(new("coals", s.P + new Vec(8, 7), 2, s.Tick - 30, 200));
        s.Areas.Add(new("nightmare", s.P + new Vec(14, 6), 1.45f, s.Tick - 40, 80));
    }
    // A place on the map at an hour of the day.
    void Frightened()
    {
        Visit(0, 130); var s = oak!; s.Mobs.Clear();
        for (int i = 0; i < 14; i++) s.Spawn(B.Enemies.Single(d => d.Id == (i % 2 == 0 ? "livonian.levy" : "teutonic.levy")), s.P + Dir(i * 2.4f) * (4 + i * .3f)).Ready = s.Tick + 400;
        s.Spawn(B.Enemies.Single(d => d.Id == "night.vele"), s.P + new Vec(7, 0)).Ready = s.Tick + 400;
        s.Safe = s.Tick + 400; for (int i = 0; i < 100; i++) StepOak(Vec.Zero, false);
    }
    void Watched(int who)
    {
        var tree = watching.Places[who * 2]; var w = watching.Figures[who];
        Visit(0, who == 2 ? 130 : 20); oak!.P = oak.Nav.Reachable(new(tree.Tile[0] + 9, tree.Tile[1] + 4)); Jump();
        hiding = tree; watcher = w.File; entrance = who; watchEnd = oak.Tick + 100;
    }
    void Visit(int site, int second)
    {
        pick = 1; span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = second * 60; s.P = s.Nav.Reachable(Pos(site) + new Vec(0, 3)); Jump();
    }
    // A harder stage opens: its name on the screen and its first wave.
    void Herald()
    {
        pick = 1; span = 0; examples = false; seed = 5001; StartOak(true);
        var s = oak!; int second = T.Long.Phases[1].From; s.Tick = second * 60 - 1; s.WaveIndex = Array.IndexOf(s.Arrivals, second); s.Safe = 99999;
        for (int i = 0; i < 90; i++) StepOak(Vec.Zero, false);
    }
    // A marshal's find with so many weapons in hand: two new ones and a level, or three levels.
    void Better(int held)
    {
        pick = 1; span = 0; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Safe = 99999;
        foreach (string id in new[] { "song", "drum", "jar" }.Take(held - 1)) s.Slots.Add(new(id));
        s.Slots[1].Rise(); for (int i = 0; i < 3; i++) s.Slots[0].Rise();
        s.Drops.Add(new("weapon", s.P, 1, 0)); for (int j = 0; j < 40; j++) StepOak(Vec.Zero, false);
    }
    // A find for a hero who has learned the calls, or who has gained two levels with a pair of One for Each.
    void Marshalled(bool pair)
    {
        memory = new() { Learned = pair ? ["forge.anvil"] : [.. Grove.Web.Nodes.Where(n => n.Call != null).Select(n => n.Id)] };
        pick = 1; span = 0; examples = false; seed = 5001; StartOak(true);
        var s = oak!; if (pair) { s.Slots.Clear(); foreach (string id in new[] { "hammer", "altar", "bow", "song" }) s.Slots.Add(new(id)); }
        for (int i = 0; pair && i < 2; i++) { s.Safe = s.Tick + 999; s.Mobs.Clear(); s.Xp = s.Need; StepOak(Vec.Zero, false); s.Choose(s.Options.Count - 1); }
        for (int i = 0; i < 12 && (i == 0 || pair && s.Options.All(o => o.Kind != "level" || o.Old == "")); i++)
        {
            if (s.Mode == State.Draft) s.Choose(0);
            s.Safe = s.Tick + 999; s.Mobs.Clear(); s.Drops.Add(new("weapon", s.P, 1, 0)); for (int j = 0; j < 40; j++) StepOak(Vec.Zero, false);
        }
    }
    // A level-up that offers a level for a support, beside a new one.
    void Growth()
    {
        pick = 7; span = 0; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Slots[0].Links.AddRange(["pierce", "volley", "haste"]); s.Slots[0].Raised["pierce"] = 2;
        for (int i = 0; i < 40; i++)
        {
            s.Safe = s.Tick + 999; s.Mobs.Clear(); s.Xp = s.Need; StepOak(Vec.Zero, false);
            if (s.Mode != State.Draft || s.Options.Any(o => o.Kind == "rise")) break;
            s.Choose(2);
        }
    }
    // A real blow at one enemy: 0 straight up, 1 straight down, 2 up to the left, 3 down to the right, 4 while the weapon is still being raised.
    void Strike(int which)
    {
        (string hero, float x, float y) = which switch { 0 => ("smith", 0f, -1f), 1 => ("rider", 0, 1), 2 => ("farmer", -.7f, -.7f), 3 => ("boatman", .7f, .7f), _ => ("smith", .7f, -.7f) };
        pick = Array.FindIndex(B.Heroes, h => h.Id == hero); span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; var own = s.Slots[0]; int began = own.Cast;
        for (int i = 0; i < 400; i++)
        {
            s.Safe = s.Tick + 999; s.Mobs.Clear(); s.Spawn(Ranks["teutonic.shield"], s.P + new Vec(x, y) * 1.9f).Face = new Vec(-x, -y);
            if (which == 4 ? s.Poised(own, 4) : own.Cast != began && s.Tick - own.Cast == 9) break;
            StepOak(Vec.Zero, false);
        }
        s.Safe = 0;
    }
    // The hero's fire under a blow that is about to land: 0 far from the hero, so the fire burns on, 1 on the hero, so it gives way.
    void Hearthside(int which)
    {
        pick = Array.FindIndex(B.Heroes, h => h.Id == "priest"); span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = 30 * 60; s.Areas.Add(new("altar", s.P + new Vec(1, 0), 3.4f, s.Tick - 60, 600));
        var e = s.Spawn(Ranks["teutonic.levy"], s.P + new Vec(which == 0 ? 7 : 2, 0)); e.Face = -Vec.UnitX; e.Aim = s.P; e.Wind = s.Tick + 6;
    }
    // What came after the round table: 0 a broken bargain, 1 the ferryman's sign, 2 his landing, 3 his offer, 4 the row of shields and two moved omens.
    void Crossings(int which)
    {
        pick = 0; span = 0; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = 500 * 60; s.Slots.Add(new("bow")); s.Slots[1].Links.AddRange(["pierce", "volley"]); s.Amber = 55; s.WaveIndex = s.Arrivals.Length;
        if (which == 0)
        {
            s = oak = new Run(0, 5001, god: "death", longFight: true) { Tick = 9000 }; s.Quarry = s.Spawn(Ranks["livonian.knight"], s.P + new Vec(9, 0)); s.RescueUntil = 9001; StepOak(Vec.Zero, false); return;
        }
        if (which == 4)
        {
            s.WaveIndex = Array.IndexOf(s.Arrivals, T.Long.Wall.Second); s.Safe = 99999; StepOak(Vec.Zero, false);
            foreach (var e in s.Mobs) e.P = s.P + (e.P - s.P) * .4f;
            foreach (var e in s.Mobs.Take(2)) { e.News = 2; e.Doom = s.Tick + 200; }
            s.Show("news", s.P + new Vec(-6, 3), 32, end: s.P + new Vec(-2, 4)); s.Show("stare", s.P + new Vec(-6, -2), 40); return;
        }
        s.Tick--; StepOak(Vec.Zero, false);
        if (which == 1) { for (int i = 0; i < 8; i++) StepOak(Vec.Zero, false); return; }
        s.P = Skuodas.Run.Landing + new Vec(which == 2 ? 6 : 1, 0); Jump(); StepOak(Vec.Zero, false);
    }
    // Everything of art orders A-004 and A-005, posed: 0 wounds of the living, 1 the dying by what killed them, 2 all enemies as they fall, 3 boxes, 4 the hero's fall.
    void Wounds(int which)
    {
        pick = 0; span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; s.Tick = 900; int now = s.Tick;
        Fighter Who(string id) => B.Enemies.Single(d => d.Id == id);
        string[] crowd = ["teutonic.levy", "livonian.levy", "teutonic.shield", "livonian.spear", "teutonic.bow", "livonian.priest", "teutonic.knight"];
        void Lay(Fighter d, float x, float y, string cause, int age, bool bled = false, bool left = false) => s.Dead.Add(new(d, s.Dead.Count, s.P + new Vec(x, y), now - age, cause, left, left ? 0 : MathF.PI, bled));
        if (which == 0)
        {
            for (int row = 0; row < 7; row++) for (int i = 0; i < 7; i++)
                {
                    var e = s.Spawn(Who(crowd[i]), s.P + new Vec(i * 5 - 16, row * 3 - 9)); e.Face = i < 4 ? Vec.UnitX : -Vec.UnitX; e.Hp = e.Max * 2 / 3;
                    switch (row)
                    {
                        case 0: e.Burn = now + 60; break;
                        case 1: e.Rime = now + 60; break;
                        case 2: e.Shock = now + 60; break;
                        case 3: e.Poison.Add(now + 60); break;
                        case 4: e.Bleed = now + 60; break;
                        case 5: e.Reeled = now - (i % 2 == 0 ? 2 : 6); e.Cut = true; e.Recoil = i < 4 ? MathF.PI : 0; break;
                        case 6: if (i < 2) { e.Glance = now - 30; e.Ghost = new(B.Enemies.First(d => d.Faction == "night"), 0, e.P - e.Face * 4, 1, now); } else e.Stunned = now + 60; break;
                    }
                }
        }
        if (which == 1)
        {
            string[] causes = ["physical", "fire", "cold", "lightning", "poison", "spirit", "blunt"]; int[] ages = [2, 8, 15, 22, 32, 44, 200];
            for (int row = 0; row < 7; row++) for (int i = 0; i < 7; i++) Lay(Who(crowd[row % 2]), i * 5 - 14, row * 3 - 9, causes[row], ages[i], row == 0 && i % 2 == 1);
        }
        if (which == 2) for (int i = 0; i < B.Enemies.Length; i++) for (int j = 0; j < 2; j++) Lay(B.Enemies[i], i % 8 * 4.6f - 17 + j * 2.3f, i / 8 * 6 - 7 + j * 2.5f, "physical", j == 0 ? 8 : 24, left: i % 2 == 1);
        if (which == 3)
        {
            for (int i = 0; i < 3; i++)
            {
                s.Caches.Add(new(s.P + new Vec(i * 3 - 12, -4), i, "acorn"));
                for (int j = 0; j < 4; j++) s.Fx.Add(new("splinters", s.P + new Vec(j * 4 - 3, i * 4 - 6), now - 2 - j * 6, 25, 0, i, null, ""));
            }
            s.Drops.Add(new("bread", s.P + new Vec(-12, 0), 18, now - 60));
            for (int j = 0; j < 8; j++) s.Fx.Add(new("dust", s.P + new Vec(j * 2 - 15, 5 + j % 2), now - 3 * j, 27, 0, 1, null, ""));
        }
        if (which == 4) { s.Spawn(Who("livonian.levy"), s.P + new Vec(4, 0)).Face = -Vec.UnitX; s.Hp = 0; s.Mode = State.Lost; fell = clock - 45; }
    }
    // A joined weapon in a crowd, so many ticks into the fight. The dash comes when it helps the weapon.
    void Joined(int which, int ticks, string link = "", bool night = false, int wet = -1)
    {
        pick = 1; span = 2; examples = false; seed = 5001; StartOak(true);
        var s = oak!; var e = Evolutions[which]; s.WaveIndex = 99; s.Tick = night ? 90 * 60 : wet >= 0 ? 45 * 60 : 12 * 60; if (wet >= 0) { s.P = s.Nav.Reachable(Pos(wet) + new Vec(0, 3)); Jump(); } s.Slots.Clear(); s.Slots.Add(new(e.Id)); if (link != "") s.Slots[0].Links.Add(link); s.Safe = 99999; Unpack(e.Id);
        string[] kinds = ["teutonic.levy", "livonian.levy", "teutonic.spear", "livonian.shield", "teutonic.bow", "livonian.priest"];
        void Fill() { int foes = s.Mobs.Count; for (int i = foes; i < 22; i++) { var m = s.Spawn(Ranks[kinds[i % kinds.Length]], s.Nav.Reachable(s.P + Dir(i * 2.4f + s.Tick) * (4 + i % 5))); } if (s.Mobs.All(m => !m.Boss)) s.Spawn(Ranks["teutonic.master"], s.Nav.Reachable(s.P + new Vec(6, 2))); }
        var start = s.P; int end = s.Tick + ticks;
        while (s.Tick < end)
        {
            if (s.Mode == State.Draft) { s.Choose(s.Options.Count - 1); continue; }
            s.Xp = 0; if (s.Tick % 60 == 0) Fill(); foreach (var m in s.Mobs) m.Hp = m.Max;
            StepOak(Unit(start + new Vec(6 * MathF.Cos(s.Tick * .0105f), 4 * MathF.Sin(s.Tick * .0105f)) - s.P), e.Id is "wheel" or "aitvaras" && s.Tick % 150 == 0);
        }
        s.Safe = 0;
    }
    void Burned(int which)
    {
        Joined(6, 40); var s = oak!; bool Reached() => which == 3 ? s.Fx.Any(v => v.Id == "ash" && s.Tick - v.Start > 12) : s.Works.Any(w => w.Kind == "wheel" && w.Phase == 1 && w.Number >= new[] { 4, 9, 11 }[which]);
        for (int i = 0; i < 700 && !Reached(); i++) { if (s.Mode == State.Draft) { s.Choose(0); continue; } s.Safe = s.Tick + 99; s.Xp = 0; foreach (var m in s.Mobs) m.Hp = m.Max; StepOak(Vec.Zero, false); }
        s.Safe = 0;
    }
    // Every element of a joined weapon on ordinary soldiers and on a commander.
    void Elements()
    {
        pick = 0; span = 2; examples = false; seed = 5001; StartOak(true); var s = oak!; s.Tick = 900; Unpack("mead"); Unpack("sash"); Unpack("plough"); s.Slots.Add(new("plough"));
        string[] kinds = ["fire", "cold", "lightning", "spirit", "poison", "wet"], who = ["teutonic.levy", "livonian.levy", "teutonic.spear", "teutonic.master", "plague.sheet"];
        for (int k = 0; k < 6; k++) for (int i = 0; i < 5; i++)
            {
                var e = s.Spawn(Ranks[who[i]], s.P + new Vec(k * 5.6f - 16.5f + i % 2 * 2.3f, i * 2.4f - 5.5f)); e.Face = i % 2 == 0 ? Vec.UnitX : -Vec.UnitX; e.Element = kinds[k]; e.Lit = s.Tick + 120; int until = s.Tick + 120;
                if (k == 0) e.Burn = until; if (k == 1) e.Rime = until; if (k == 2) e.Shock = until; if (k == 3) e.Curse = until; if (k == 4) { e.Poison.Add(until); e.Mired = until; } if (k == 5) e.Wet = until;
                if (i == 1) { e.Drunk = until; e.Notches = 1 + k; }
            }
    }
    // The joining: 0 its card among those of a find, 1 an exchange, 2 the trade of the fourth weapon, 3 the pause of someone who could join.
    void Joinery(int which)
    {
        pick = 1; span = 0; examples = false; seed = 5001; StartOak(true); var s = oak!; s.WaveIndex = s.Arrivals.Length;
        void Give(string id, bool full, params string[] links) { var z = new Slot(id); while (full && !z.Full) z.Rise(); z.Links.AddRange(links); s.Slots.Add(z); }
        void Wait(Func<bool> until) { for (int i = 0; i < 90 && !until(); i++) { s.Safe = s.Tick + 99; StepOak(Vec.Zero, false); } }
        void Lie() { s.Drops.Add(new("weapon", s.P, 1, 0)); Wait(() => s.Mode == State.Draft); }
        s.Slots.Clear();
        if (which == 0) { foreach (string id in Evolutions[3].From) Give(id, true); Lie(); return; }
        if (which == 2) { foreach (string id in new[] { "hammer", "song", "swarm", "bow" }) Give(id, false); Lie(); return; }
        Give("hammer", true, "heavy", "fracture", "shards", "after"); Give("altar", true, "embers", "warm", "fed"); Give("song", false, "aidas"); if (which == 1) Give("drum", false);
        if (which == 1) { Lie(); s.Choose(0); Wait(() => s.Mode == State.Draft); return; }
        StepOak(Vec.Zero, false); pausedOak = true;
    }
    void OakSnapshot()
    {
        void Sim(int hero, int until, bool protect = true, int demo = -1)
        {
            pick = hero; span = 2; examples = demo >= 0; example = Math.Max(0, demo); seed = 5001; StartOak(true);
            var s = oak!; var start = s.P;
            if (protect) s.Safe = until + 1;
            while (s.Tick < until && s.Mode is State.Fight or State.Draft)
            {
                if (s.Mode == State.Draft) { s.Choose(0); continue; }
                StepOak(Unit(start + new Vec(6 * MathF.Cos(s.Tick * .0105f), 4 * MathF.Sin(s.Tick * .0105f)) - s.P), false);
            }
            s.Safe = 0;
        }
        if (renderCount == 0 && args.Length >= 3) renderCount = int.Parse(args[2]);
        switch (renderCount)
        {
            case 0: break;
            case 1: title = false; Sim(0, 476, false); break;
            case 2: Sim(1, 600); oak!.Xp = oak.Need; StepOak(Vec.Zero, false); break;
            case 3: Sim(3, 2996); break;
            case 4: Sim(4, 6810); break;
            case 5: Sim(1, 8300, true, 0); break;
            case 6: pausedOak = true; break;
            case 7: oak = null; grove = true; memory.Xp = 30000; memory.Amber = 12400; memory.Gate = "forge.gate"; memory.Learned = [.. Grove.Road("forge.gate", [], "forge.open")]; pick = 0; step = "forge.shut"; break;
            case 8: grove = false; memory = new(); Sim(6, 14400, false); break;
            case 9: Sim(0, 14400, false); break;
            case 10: Sim(8, 12197); overview = true; break;
            case 11: oak = null; pick = 9; break;
            case 12: examples = true; example = 0; break;
            case 13: Sim(1, 11176, true, 1); break;
            case 14: oak = null; journal = true; company = 2; break;
            case 15: arsenal = true; tool = 1; seal = 8; break;
            case 16: journal = false; pact = true; vow = 2; break;
            case 17: pact = false; Sim(7, 1109); break;
            case 18: oak = null; pick = 7; break;
            case 19: Sim(4, 3200); break;
            case 20: Sim(8, 693); oak!.Caches.Add(new(oak.P, 1, "rake")); for (int j = 0; j < 25; j++) StepOak(Vec.Zero, false); break;
            case 21: Sim(0, 825); oak!.Caches.Add(new(oak.P, 0, "empty")); for (int j = 0; j < 16; j++) StepOak(Vec.Zero, false); break;
            case 22: Sim(0, 0); oak!.P = oak.Nav.Reachable(new(94, 63)); Jump(); for (int j = 0; j < 20; j++) StepOak(Vec.Zero, false); break;
            case 23: Sim(0, 0); oak!.P = oak.Nav.Reachable(new(94, 68)); Jump(); for (int j = 0; j < 20; j++) StepOak(Vec.Zero, false); break;
            case 24: Sim(1, 0); oak!.P = Pos(1); Jump(); for (int j = 0; j < 20; j++) StepOak(Vec.Zero, false); break;
            // Posed, not played: every enemy walking, then warning, then the special moments.
            case 26: Parade(false); break;
            case 27: Parade(true); break;
            case 28: Moments(); break;
            case 29: Moments(); oak!.Tick += 400; rescued = oak.Tick - 20; break;
            case 30: Dread(false); break;
            case 31: Dread(true); break;
            case 32: Gallery(["hammer", "sweep", "spear", "fork", "omen", "eye", "splash", "hit-iron", "hit-bolt", "hit-frost", "hit-fire", "hit-eye", "hit-song", "hit-drum", "hit-bone", "hit-bow", "hit-honey", "hit-water", "dust", "critical", "chip"], 1); break;
            case 33: Gallery(["lightning", "discharge", "bell", "last-word", "rain", "wax", "tithe", "lifting", "knot", "darnumas", "discord", "store", "banked-hit", "price", "shade", "arc", "shard", "copy", "dart", "steam", "shatter", "break", "speed", "hammer-after"], 1, "bolt"); break;
            case 34: Conditions(); break;
            case 35: Visit(1, 10); break;
            case 36: Visit(2, 50); break;
            case 37: Visit(3, 10); break;
            case 38: Visit(4, 130); break;
            case 39: Visit(5, 10); break;
            case 40: Visit(6, 165); break;
            case 41: Visit(0, 40); break;
            case 42 or 43 or 44 or 45 or 46: Crossings(renderCount - 42); break;
            case 47 or 48 or 49 or 50 or 51: Wounds(renderCount - 47); break;
            case 52: fell = -1000; Visit(4, 12); oak!.P = oak.Nav.Reachable(new(35, 71)); Jump(); break;
            case 53: Herald(); break;
            case 54: Better(2); break;
            case 55: Better(4); break;
            case 56: Growth(); break;
            case 57 or 58 or 59 or 60 or 61: Strike(renderCount - 57); break;
            case 62 or 63: Hearthside(renderCount - 62); break;
            // The smithy with some training, and with a line that is complete.
            case 64: oak = null; examples = false; grove = smithy = true; craft = 5; memory = new() { Amber = 1830, Smithy = new() { ["health"] = 3, ["dash"] = 1, ["reach"] = 2, ["sap"] = 5 } }; break;
            case 65: craft = 6; memory.Amber = 90; break;
            // The hero page with a patron and a mastery, the pause that asks once more, a victory, and the title page with a slider chosen.
            case 66: grove = smithy = false; pick = 0; memory.Xp = Grove.Total(9); memory.Patron = 1; memory.Spec[0] = 0; break;
            case 67: Sim(1, 6000); pausedOak = parting = true; break;
            case 68: Sim(0, 600); oak!.Mode = State.Won; Finish(); break;
            case 69: oak = null; title = true; entry = Entries.Length + 1; settings.Music = 60; break;
            // The second page of the smithy, a choice with all its buttons, a card that was set aside, and the marshal's weapons.
            case 80: oak = null; examples = false; grove = smithy = true; bench = 1; craft = 4; memory = new() { Amber = 2400, Smithy = new() { ["redraw"] = 1, ["burn"] = 2, ["keep"] = 1, ["word"] = 1, ["order"] = 2 } }; break;
            case 81: grove = smithy = false; Sim(1, 600); oak!.Xp = oak.Need; StepOak(Vec.Zero, false); oak.Keep(1); hand = 1; break;
            case 82: hand = 0; oak!.Choose(0); oak.Xp = oak.Need; StepOak(Vec.Zero, false); break;
            case 83: oak!.Choose(0); oak.Drops.Add(new("weapon", oak.P, 1, 0)); for (int j = 0; j < 40; j++) StepOak(Vec.Zero, false); break;
            // The same moment with the firelight look and without it.
            case 84: Sim(8, 6000); break;
            case 85: lookOn = false; break;
            // The three watchers, each behind a tree of his own and in the middle of another entrance.
            case 86 or 87 or 88: lookOn = true; Watched(renderCount - 86); break;
            // The joined weapons, one after the other, then their elements and the joining itself.
            case >= 89 and <= 100: { int n = renderCount - 89; Joined(n, new[] { 105, 330, 420, 520, 34, 80, 45, 1000, 34, 150, 120, 420 }[n]); break; }
            case 101: Joined(1, 150); break;
            case 102: Joined(6, 205); break;
            case 103: Joined(8, 340, "", true); break;
            case 104: Elements(); break;
            case 105 or 106 or 107 or 108: Joinery(renderCount - 105); break;
            case 109: pausedOak = false; oak = null; pick = 0; break;
            case 110: Joined(8, 66); break;
            // Footmen around a spirit, a weapon that was left behind, and the same on the map.
            case 111: Frightened(); break;
            case 112: Visit(0, 40); oak!.Drops.Add(new("weapon", oak.P + new Vec(-30, 4), 1, 0)); break;
            case 113: overview = true; break;
            // The hidden page, a pause of its run, and the wheel burning down: charred, breaking, embers, fading ash.
            case 114: overview = false; oak = null; secret = true; pick = 3; chosen.Clear(); chosen.AddRange(["wheel", "cuckoo", "net"]); break;
            case 115: StartOak(true); for (int j = 0; j < 90; j++) StepOak(Vec.Zero, false); pausedOak = true; break;
            case 116 or 117 or 118 or 119: secret = pausedOak = false; Burned(renderCount - 116); break;
            // The page before the marshal's cards with every call learned, and a level that counts for two weapons.
            case 120 or 121: oak = null; Marshalled(renderCount == 121); break;
            // All twelve joined weapons at night, and at dusk in the rain among trees.
            case >= 122 and <= 145:
                int which = (renderCount - 122) % 12, spell = new[] { 105, 330, 420, 520, 34, 80, 45, 1000, 34, 150, 120, 420 }[which];
                Joined(which, spell, "", renderCount < 134, renderCount < 134 ? -1 : which % 2 == 0 ? 3 : 5); break;
            // The entry for the upcoming maps, and their six places, every second one by night.
            case 146: oak = null; secret = overview = pausedOak = false; title = true; entry = 4; break;
            case >= 147 and <= 152: beyond = true; sight = renderCount - 147; moonlit = sight % 2 == 1; break;
            // The hero page with a harder night chosen, and the end of that run, which opens the next step.
            case 153: beyond = title = false; oak = null; pick = 1; span = 0; memory = new() { Survived = true, Hardest = 1, Harder = 2 }; break;
            case 154: StartOak(true); oak!.Mode = State.Won; Finish(); break;
            case 25: Sim(1, 0); oak!.Drops.Add(new("weapon", oak.P, 1, 0)); for (int j = 0; j < 40; j++) StepOak(Vec.Zero, false); break;
        }
    }
}

