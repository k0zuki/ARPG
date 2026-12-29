using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using System.Text.Json;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;

namespace Velnio;

public sealed partial class CrossingGame
{
    sealed class Memory
    {
        // Amber waits to be spent in the grove. Points are the steps paid for, learned or given back.
        public int Amber { get; set; }
        public int Points { get; set; }
        // One tree for all heroes: the gate it begins at, and its learned steps.
        public string Gate { get; set; } = Grove.Gates[0];
        public HashSet<string> Learned { get; set; } = [];
        // The mastery of each hero, in the order of the hero list. New heroes go to the end of that list.
        public int[] Spec { get; set; } = Enumerable.Repeat(-1, B.Heroes.Length).ToArray();
        public int Patron { get; set; }
    }
    // Version 1 held the old grove. It is read once for its points and never changed, so the older build still works.
    static string SaveFile(int version) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VelnioNesti", $"oak-v{version}.json");
    readonly string profile = SaveFile(2);
    Memory memory = new();
    bool pact; int vow;
    bool classic, oakLoaded, grove, examples, overview, pausedOak, inspect, flashes = true, recorded;
    int span; // 0 the long fight, 1 the road, 2 the short fight
    int pick, example, roll, swap, seed, pointerX, pointerY, hoverX, hoverY, earned;
    string warning = "", step = Grove.Gates[0];
    Run? oak;
    Fighter Chosen => B.Heroes[pick];
    Example Demo => Plan.Builds[example];
    Fighter Displayed => examples ? B.Heroes.Single(h => h.Id == Demo.Hero) : Chosen;
    static Rectangle HeroCard(int j) => new(52 + j * 119, 498, 106, 100);
    static Rectangle ChoiceCard(int j) => new(73 + j * 385, 216, 364, 352);
    // After a fight the same seed and a new one are two equal buttons, 0 and 1. A defeat has a picture on the left, and the text moves aside.
    bool Lamented(Run s) => s.Mode == State.Lost && Sheet("Moments/same-bank") != null;
    int EndCentre(Run s) => Lamented(s) ? 935 : 640;
    Rectangle EndButton(Run s, int j) => new(EndCentre(s) - 296 + j * 302, 546, 290, 59);
    static readonly Rectangle MasteryCard = new(850, 446, 378, 94), PatronCard = new(850, 550, 378, 126);
    static int StepSize(Step n) => n.Kind switch { "Small" => 6, "Notable" => 10, "Crossing" => 9, "Keystone" => 15, _ => 13 };
    static Rectangle VowCard(int j) => new(82, 142 + j * 93, 470, 82);
    void Save()
    {
        if (capture != null || args.Contains("--oak-check")) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(profile)!);
            // A save that could not be read is put aside first and never replaced. It may hold everything the player has earned.
            if (unread && File.Exists(profile)) File.Move(profile, Path.ChangeExtension(profile, $"unread-{DateTime.UtcNow:yyyyMMdd-HHmmss}.json"));
            unread = false;
            string tmp = profile + ".new"; File.WriteAllText(tmp, JsonSerializer.Serialize(memory)); File.Move(tmp, profile, true);
        }
        catch (Exception) { warning = "Local save unavailable. Progress lasts until exit."; }
    }
    // True while the save on the disk is one that this start could not read.
    bool unread;
    // Another program may hold the file for a moment, so a failed read is tried again for half a second.
    static string Patiently(string file)
    {
        for (int left = 5; ; left--)
            try { return File.ReadAllText(file); }
            catch (IOException) when (left > 0) { System.Threading.Thread.Sleep(100); }
    }
    void Recall()
    {
        if (capture != null || args.Contains("--oak-check")) return;
        try
        {
            bool old = !File.Exists(profile); string file = old ? SaveFile(1) : profile;
            if (!File.Exists(file)) return;
            var m = JsonSerializer.Deserialize<Memory>(Patiently(file))!;
            if (m.Learned == null || m.Spec == null || m.Spec.Any(k => k < -1 || k > 2) || m.Patron is < 0 or > 4 || m.Points < 0 || m.Amber < 0) throw new InvalidDataException();
            m.Points = Math.Min(m.Points, Grove.Web.Points);
            // Heroes added since the last save begin without a mastery.
            m.Spec = [.. m.Spec, .. Enumerable.Repeat(-1, Math.Max(0, B.Heroes.Length - m.Spec.Length))];
            if (!Grove.Gates.Contains(m.Gate)) m.Gate = Grove.Gates[0];
            // The steps of the old grove stay paid for and are free to place again. So does a tree that no longer fits the web.
            bool lost = !Grove.Valid(m.Gate, m.Learned, m.Points);
            if (lost) m.Learned.Clear();
            memory = m;
            if (old && m.Points > 0 || lost) warning = "The grove has changed. Your steps stay paid for and are free to place again.";
        }
        catch (Exception) { unread = true; warning = "Could not read the grove save. The old file is kept. Started with an empty grove."; }
    }
    void StartOak(bool repeat = false)
    {
        if (!repeat) seed = Random.Shared.Next(1, 9999999);
        oak = new(pick, seed, span == 1, memory.Learned, memory.Spec[pick], Plan.Blessings[memory.Patron].Id, examples ? Demo : null, span == 0);
        roll = swap = earned = 0; recorded = pausedOak = overview = inspect = false;
        audio.Stop(); if (!muted) audio.Cue("begin");
        Jump();
    }
    void Jump() { foreach (var tree in forest) tree.Visibility = 1; camera = Terrain.Camera(oak!.P) * 16 - new Vec(320, 180); flock.Clear(); rescued = -1000; watchAt = 1450; flyAt = 250; watchEnd = 0; ambience = new Random(oak.Seed + oak.Room); }
    void Finish()
    {
        var s = oak!;
        if (recorded || s.Mode is not (State.Lost or State.Won)) return;
        recorded = true; if (capture == null) fell = clock;
        if (s.Showcase) return;
        BankAmber();
        if (capture != null || args.Contains("--oak-check")) return;
        try
        {
            var log = new
            {
                hero = s.Hero.Id,
                s.Seed,
                s.Route,
                s.Long,
                s.Room,
                s.Tick,
                s.Level,
                s.Hp,
                s.Kills,
                s.Amber,
                s.Collected,
                s.Broken,
                s.Leached,
                s.TrainingRanks,
                s.Peak,
                s.Hits,
                s.Attacks,
                s.Hp90,
                s.Hp180,
                s.FirstChoice,
                s.LastSource,
                s.Bell,
                state = s.Mode.ToString(),
                s.God,
                s.Mastery,
                s.Nodes,
                s.History,
                slots = s.Slots.Select(x => new { x.Id, x.Level, x.Links, x.Raised })
            };
            Directory.CreateDirectory(Path.GetDirectoryName(profile)!);
            File.AppendAllText(Path.ChangeExtension(profile, "runs.ndjson"), JsonSerializer.Serialize(log) + Environment.NewLine);
        }
        catch (Exception) { warning = "Could not save this run."; }
    }
    // What is left of the amber comes home from every run, also from a lost or abandoned one.
    void BankAmber()
    {
        if (oak == null || oak.Showcase) return;
        int n = Math.Max(0, oak.Amber - earned);
        earned += n; memory.Amber += n; if (n > 0) Save();
    }
    // Pay for the whole road to a step, or give one step back if nothing hangs on it. What was paid for once can be placed again for free. An empty tree may begin at any gate.
    void ToggleStep()
    {
        var n = Grove.Steps[step]; var list = memory.Learned;
        if (n.Kind == "Start")
        {
            if (list.Count > 0) return;
            memory.Gate = step;
        }
        else if (list.Remove(step))
        {
            if (!Grove.Connected(memory.Gate, list)) { list.Add(step); return; }
        }
        else
        {
            var road = Grove.Road(memory.Gate, list, step);
            int wanted = list.Count + road.Count, cost = Grove.Cost(memory.Points, wanted);
            if (road.Count == 0 || wanted > Grove.Web.Points || cost > memory.Amber || n.Kind == "Keystone" && Grove.Keystones(list) >= Grove.Web.Keystones) return;
            memory.Amber -= cost; memory.Points = Math.Max(memory.Points, wanted); list.UnionWith(road);
        }
        Save();
    }
    // Arrows move to the nearest step in that direction. Sideways distance counts double.
    void MoveStep(int x, int y)
    {
        if (x == 0 && y == 0) return;
        var at = Grove.Steps[step]; var dir = Vec.Normalize(new(x, y));
        var best = Grove.Web.Nodes.Select(n => (n, v: new Vec(n.X - at.X, n.Y - at.Y))).Where(t => Vec.Dot(t.v, dir) > 4)
            .OrderBy(t => Vec.Dot(t.v, dir) + 2 * Math.Abs(t.v.X * dir.Y - t.v.Y * dir.X)).Select(t => t.n).FirstOrDefault();
        if (best != null) step = best.Id;
    }
    Step? StepUnder()
    {
        float Gap(Step n) => Vec.Distance(new(n.X, n.Y), new(pointerX, pointerY));
        var n = Grove.Web.Nodes.MinBy(Gap)!; return Gap(n) <= StepSize(n) + 5 ? n : null;
    }
    (int slot, int index, string id)[] AllLinks() => oak!.Slots.SelectMany((s, i) => s.Links.Select((id, j) => (i, j, id))).ToArray();
    void StepOak(Vec move, bool dash)
    {
        var s = oak!; bool saved = s.RescueUsed; s.Advance(move, dash);
        if (s.RescueUsed && !saved) { rescued = s.Tick; rescueLeft = !s.Left; }
        var target = Vec.Clamp(s.P * 16 - new Vec(320, 199), Vec.Zero, new Vec(Map.Width * 16 - 640, Map.Height * 16 - 360));
        camera = Vec.Lerp(camera, target, .2f); AmbientStep(s);
        // The noise of the fight ends with the fight. What ended it is still heard: a level, a find, victory or defeat.
        if (s.Mode != State.Fight) audio.Stop();
        if (!muted && capture == null)
        {
            foreach (string sound in s.Sounds) audio.Cue(sound);
            if (s.Mode == State.Fight && s.Hp < s.MaxHp * audio.LowHealth) audio.Cue("heartbeat");
        }
        if (!muted && capture == null && s.Mode == State.Fight && s.Tick % 4 == 0)
        {
            float distance = Map.Fires.Min(f => Dist(new(f[0], f[1]), s.P));
            audio.Forest(.105f + .025f * Sin(s.Tick * .006f), s.Rain ? .14f : 0, .14f * Math.Max(0, 1 - distance / 10));
        }
        if (s.Mode != State.Fight) { roll = 0; Finish(); }
    }
    // Which music fits this moment. It draws back for a pause and a choice, and almost vanishes while a night spirit silences the acorns.
    void OakMusic()
    {
        var s = oak; bool off = muted || !IsActive;
        if (classic || s == null) { music?.Tick(classic ? "" : "title", off); return; }
        music?.Tick(s.Mode switch { State.Won => "won", State.Lost => "lost", _ => s.Night ? "night" : "day" }, off, pausedOak, s.Mode == State.Draft, s.Mode == State.Fight && s.Hushed);
    }
    static int Cycle(int x, int n) => (x % n + n) % n;
    void OakInput(KeyboardState k, MouseState m, GamePadState pad, bool active)
    {
        var prior = oldKeys; var prevPad = oldPad;
        bool Tap(Keys key) => k.IsKeyDown(key) && prior.IsKeyUp(key);
        bool Btn(Buttons b) => pad.IsButtonDown(b) && !prevPad.IsButtonDown(b);
        bool ok = Tap(Keys.Enter) || Btn(Buttons.A), back = Tap(Keys.Escape) || Btn(Buttons.B), tab = Tap(Keys.Tab) || Btn(Buttons.Y);
        int delta = (Tap(Keys.Right) || Tap(Keys.D) || Btn(Buttons.DPadRight) ? 1 : 0) - (Tap(Keys.Left) || Tap(Keys.A) || Btn(Buttons.DPadLeft) ? 1 : 0);
        int vert = (Tap(Keys.Down) || Tap(Keys.S) || Btn(Buttons.DPadDown) ? 1 : 0) - (Tap(Keys.Up) || Tap(Keys.W) || Btn(Buttons.DPadUp) ? 1 : 0);
        int digit = -1; for (int j = 0; j < 10; j++) if (Tap((Keys)((int)Keys.D0 + (j + 1) % 10))) digit = j;
        bool click = m.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released;
        var canvas = Canvas(); pointerX = 1280 * (m.X - canvas.Left) / canvas.Width; pointerY = 720 * (m.Y - canvas.Top) / canvas.Height;
        bool At(Rectangle r) => click && r.Contains(pointerX, pointerY);
        oldKeys = k; oldPad = pad; oldMouse = m; clock++;
        if (!active) { if (oak?.Mode == State.Fight) pausedOak = true; audio.Stop(); return; }
        if (Tap(Keys.F11)) { wasFull = !wasFull; display.IsFullScreen = wasFull; display.ApplyChanges(); }
        if (Tap(Keys.M)) { muted = !muted; if (muted) audio.Stop(); }
        if (Tap(Keys.F)) flashes = !flashes;
        IsMouseVisible = oak == null || pausedOak || oak.Mode != State.Fight;
        if (oak == null)
        {
            if (pact)
            {
                if (back || Tap(Keys.G) || At(new(1050, 38, 190, 49))) { pact = false; return; }
                vow = Cycle(vow + vert + delta, Plan.Blessings.Length);
                bool over = pointerX != hoverX || pointerY != hoverY; hoverX = pointerX; hoverY = pointerY;
                if (over) for (int j = 0; j < Plan.Blessings.Length; j++) if (VowCard(j).Contains(pointerX, pointerY)) vow = j;
                for (int j = 0; j < Plan.Blessings.Length; j++) if (digit == j || At(VowCard(j))) { vow = j; ok = true; }
                if (ok) { memory.Patron = vow; Save(); pact = false; }
                return;
            }
            if (journal)
            {
                if (back || Tap(Keys.J) || At(new(1050, 38, 190, 49))) { journal = false; return; }
                if (tab || At(new(787, 38, 234, 49))) arsenal = !arsenal;
                if (arsenal)
                {
                    tool = Cycle(tool + delta, 12); seal = Cycle(seal + vert, B.Supports.Length);
                    for (int i = 0; i < 12; i++) if (At(ToolCell(i))) tool = i;
                    for (int i = 0; i < B.Supports.Length; i++) if (At(SealCell(i))) seal = i;
                }
                else
                {
                    if (vert != 0) { company = Cycle(company + vert, 4); enemy = 0; }
                    for (int j = 0; j < 4; j++) if (At(FactionCell(j))) { company = j; enemy = 0; }
                    int count = guide.Factions[company].Order.Length;
                    enemy = Cycle(enemy + delta, count);
                    for (int j = 0; j < count; j++) if (At(RankCell(j))) enemy = j;
                }
                return;
            }
            if (Tap(Keys.G) || Btn(Buttons.X) || At(grove ? PatronCard : new(1048, 129, 195, 53)))
            { examples = false; pact = true; vow = memory.Patron; return; }
            if (grove)
            {
                if (back || tab || Tap(Keys.T) || At(new(1050, 38, 190, 49))) { grove = false; return; }
                MoveStep(delta, vert);
                bool moved = pointerX != hoverX || pointerY != hoverY; hoverX = pointerX; hoverY = pointerY;
                if ((moved || click) && StepUnder() is { } under) { step = under.Id; ok |= click; }
                if (ok) ToggleStep();
                if (Tap(Keys.X)) { memory.Learned.Clear(); Save(); }
                if (memory.Points > 0)
                {
                    if (Tap(Keys.H) || At(MasteryCard)) { memory.Spec[pick] = (memory.Spec[pick] + 2) % 4 - 1; Save(); }
                }
                return;
            }
            if (back && examples) { examples = false; return; }
            if (back || Tap(Keys.Q)) { Exit(); return; }
            if (Tap(Keys.C) || At(new(1048, 23, 195, 43))) { classic = true; return; }
            if (Tap(Keys.J) || At(new(1048, 76, 195, 43))) { journal = true; return; }
            if (Tap(Keys.T) || At(new(51, 623, 231, 53))) { grove = true; examples = false; step = memory.Gate; return; }
            if (Tap(Keys.B) || At(new(291, 623, 219, 53))) examples = !examples;
            if (tab || At(new(520, 623, 309, 53))) span = Cycle(span + 1, 3);
            if (examples) example = Cycle(example + delta, 8); else pick = digit >= 0 ? digit : Cycle(pick + delta, 10);
            for (int j = 0; j < (examples ? 8 : 10); j++) if (At(HeroCard(j))) { if (examples) example = j; else pick = j; }
            if (ok || Tap(Keys.Space) || At(new(850, 619, 378, 62))) StartOak();
            return;
        }
        var s = oak;
        if (s.Mode == State.Draft)
        {
            int count = s.Options.Count; roll = Cycle(roll + delta, count);
            for (int j = 0; j < count; j++) if (digit == j || At(ChoiceCard(j))) { roll = j; ok = true; }
            if (Tap(Keys.R) || At(new(493, 578, 294, 49))) { s.Reroll(); roll = 0; }
            else if (ok) { s.Choose(roll); roll = 0; if (!muted) audio.Cue("choose"); }
            return;
        }
        if (s.Mode != State.Fight)
        {
            // While the hero falls, any key brings the result at once. Only trying again needs no result.
            if (Falling(s) && !Tap(Keys.R) && !Btn(Buttons.X)) { if (ok || back || tab || click) fell = -1000; return; }
            if (s.Mode == State.Rest && (ok || click)) { s.Cross(); Jump(); return; }
            if (back || tab) { BankAmber(); oak = null; return; }
            if (Tap(Keys.R) || Btn(Buttons.X) || At(EndButton(s, 0))) StartOak(true);
            else if (ok || At(EndButton(s, 1))) StartOak();
            return;
        }
        if (pausedOak)
        {
            if (tab) { BankAmber(); oak = null; pausedOak = false; return; }
            if (Tap(Keys.R)) { BankAmber(); StartOak(true); return; }
            var links = AllLinks();
            if (links.Length > 0)
            {
                swap = Cycle(swap + vert + delta, links.Length);
                var a = links[swap];
                if (digit >= 0 && digit < s.Slots.Count) s.MoveLink(a.slot, a.index, digit, true);
            }
            if (back || ok || Tap(Keys.P) || Btn(Buttons.Start) || click) pausedOak = false;
            return;
        }
        if (back || Tap(Keys.P) || Btn(Buttons.Start)) { pausedOak = true; audio.Stop(); swap = 0; return; }
        if (Tap(Keys.E)) s.Eat();
        overview = k.IsKeyDown(Keys.Tab) || pad.IsButtonDown(Buttons.Y);
        inspect = k.IsKeyDown(Keys.V);
        bool Held(Keys a, Keys b) => k.IsKeyDown(a) || k.IsKeyDown(b);
        Vec move = new((Held(Keys.D, Keys.Right) ? 1 : 0) - (Held(Keys.A, Keys.Left) ? 1 : 0), (Held(Keys.S, Keys.Down) ? 1 : 0) - (Held(Keys.W, Keys.Up) ? 1 : 0));
        if (pad.ThumbSticks.Left.LengthSquared() > .08f) move = new(pad.ThumbSticks.Left.X, -pad.ThumbSticks.Left.Y);
        StepOak(move, Tap(Keys.Space) || Btn(Buttons.A));
    }
}

