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
        // Amber pays for the skill smithy. Xp is the lasting experience of all runs, and it alone says how many points the tree has (decision 105).
        public int Amber { get; set; }
        public int Xp { get; set; }
        // The levels bought in the skill smithy, by the names of its lines. Lines without a level are missing.
        public Dictionary<string, int> Smithy { get; set; } = [];
        // The weapon the marshal is asked to bring, if that line has a level.
        public string Ordered { get; set; } = B.Skills[0].Id;
        // One tree for all heroes: the gate it begins at, and its learned steps.
        public string Gate { get; set; } = Grove.Gates[0];
        public HashSet<string> Learned { get; set; } = [];
        // What each learned road step gives, and what the next ones will give.
        public Dictionary<string, string> Roads { get; set; } = [];
        public string Road { get; set; } = Grove.Choices[0];
        // The large enemies felled once, by their names in the data, and whether a run of fifteen minutes was survived. Both count for good.
        public HashSet<string> Deeds { get; set; } = [];
        public bool Survived { get; set; }
        // Harder nights: the step chosen for the next run, and the hardest one survived. The step after that is open, the first one once a long run was survived.
        public int Harder { get; set; }
        public int Hardest { get; set; }
        // Whether the save of an older version has been brought over, or there was none.
        public bool Carried { get; set; }
        // The mastery of each hero, in the order of the hero list. New heroes go to the end of that list.
        public int[] Spec { get; set; } = Enumerable.Repeat(-1, B.Heroes.Length).ToArray();
        public int Patron { get; set; }
    }
    // What the saves of older versions still tell. Points were steps paid for, in version 1 with levels and in version 2 with amber.
    sealed class Earlier
    {
        public int Amber { get; set; }
        public int Points { get; set; }
        public int[] Spec { get; set; } = [];
        public int Patron { get; set; }
    }
    // Versions 1 and 2 held older trees. They are read once and never changed, so the older builds still work.
    static string SaveFile(int version) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VelnioNesti", $"oak-v{version}.json");
    readonly string profile = SaveFile(3);
    Memory memory = new();
    bool pact; int vow;
    bool classic, oakLoaded, grove, examples, overview, pausedOak, inspect, flashes = true, recorded, parting, clearing;
    int span; // 0 the long fight, 1 the road, 2 the short fight
    int pick, example, roll, swap, seed, pointerX, pointerY, hoverX, hoverY;
    // What this run has already brought home: amber, lasting experience and new points.
    int earned, grown, ripe;
    string warning = "", step = Grove.Gates[0];
    Run? oak;
    Fighter Chosen => B.Heroes[pick];
    Example Demo => Plan.Builds[example];
    Fighter Displayed => examples ? B.Heroes.Single(h => h.Id == Demo.Hero) : Chosen;
    static Rectangle HeroCard(int j) => new(52 + j * 119, 498, 106, 100);
    // The hero page: what the hero takes along, how long the run is, and the ways out.
    static readonly Rectangle GiftCard = new(52, 244, 700, 138);
    static readonly Rectangle PactCard = new(52, 388, 250, 96), MasteryPick = new(312, 388, 440, 96), StartButton = new(850, 626, 378, 62);
    static readonly Rectangle TitleButton = new(1048, 38, 192, 45), GroveButton = new(1048, 91, 192, 45), SmithyButton = new(1048, 144, 192, 45);
    static readonly (string Name, string Length)[] Spans = [("Split Oak", "15 min"), ("Four fights", "16 min"), ("Short fight", "4 min")];
    static Rectangle SpanCard(int j) => new(52 + j * 184, 638, 176, 48);
    // The pause: its three buttons, and the place of a support under its weapon.
    static readonly Rectangle ResumeButton = new(61, 628, 250, 56), RetryButton = new(323, 628, 190, 56), LeaveButton = new(525, 628, 240, 56);
    static Rectangle LinkRow(int slot, int i) => new(66 + slot * 293, 238 + i * 39, 268, 34);
    // Two cards alone stand in the middle, and those about joined weapons are taller.
    Rectangle ChoiceCard(int j) => oak!.Hailing ? new(340, 236 + j * 56, 600, 46) : new(73 + (oak!.Options.Count == 2 ? 192 : 0) + j * 385, 216, 364, oak.Joining || oak.Offering ? 410 : 352);
    // A build trial counts for nothing. Since decision 140 no button leads to one, only the checks and pictures use them.
    static bool Counts(Run s) => !s.Showcase && !s.Practice;
    // After a fight the same seed and a new one are two equal buttons, 0 and 1. Below them 2 leads to the heroes and 3 to the title page.
    // An end has a picture on the left, and the text moves aside.
    Texture2D? Ending(Run s) => s.Mode == State.Lost ? Sheet("Moments/same-bank") : s.Mode == State.Won ? Sheet("Moments/other-bank") : null;
    int EndCentre(Run s) => Ending(s) != null ? 935 : 640;
    Rectangle EndButton(Run s, int j) => new(EndCentre(s) - 296 + j % 2 * 302, j < 2 ? 546 : 616, 290, j < 2 ? 59 : 42);
    static readonly Rectangle MasteryCard = new(850, 446, 378, 102), PatronCard = new(850, 558, 378, 118);
    // The three things a road step can give, in the panel of the grove.
    static Rectangle RoadCard(int j) => new(874 + j * 111, 262, 105, 42);
    int Points => Grove.Earned(memory.Xp);
    // How many steps of the harder nights are open. Unlocked: the one that the run just survived has opened, or 0.
    int Nights => memory.Survived ? Math.Min(T.Harder.Steps, memory.Hardest + 1) : 0;
    int unlocked;
    static readonly Rectangle NightCard = new(612, 638, 226, 48);
    Merits Merit => new(Points, memory.Deeds, memory.Survived);
    // The page of the patrons: five cards in a row at the bottom, and the pledge under the text about the one looked at.
    static Rectangle VowCard(int j) => new(52 + j * 238, 572, 224, 90);
    static readonly Rectangle PledgeButton = new(52, 492, 420, 58);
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
            if (File.Exists(profile))
            {
                var m = JsonSerializer.Deserialize<Memory>(Patiently(profile))!;
                if (m.Learned == null || m.Roads == null || m.Deeds == null || m.Smithy == null || m.Spec == null || m.Spec.Any(k => k < -1 || k > 2) || m.Patron is < 0 or > 4 || m.Xp < 0 || m.Amber < 0) throw new InvalidDataException();
                m.Spec = Trained(m.Spec);
                if (!Grove.Choices.Contains(m.Road)) m.Road = Grove.Choices[0];
                if (B.Skills.All(k => k.Id != m.Ordered)) m.Ordered = B.Skills[0].Id;
                if (!Grove.Gates.Contains(m.Gate)) m.Gate = Grove.Gates[0];
                m.Hardest = Math.Clamp(m.Hardest, 0, T.Harder.Steps);
                memory = m; memory.Harder = Math.Clamp(m.Harder, 0, Nights);
            }
        }
        catch (Exception) { unread = true; warning = "Could not read the grove save. The old file is kept. Started with an empty grove."; }
        // After a failed read this waits for the next start, so that nothing touches the unread file now.
        if (!memory.Carried && !unread) CarryOver();
        // If the tree has changed since, nothing is lost: all points are free to place again.
        if (Grove.Valid(memory.Gate, memory.Learned, Merit)) return;
        memory.Learned.Clear(); memory.Roads.Clear(); warning = "The grove has changed. All your points are free to place again.";
    }
    // Heroes added since the last save begin without a mastery.
    static int[] Trained(int[] spec) => [.. spec, .. Enumerable.Repeat(-1, Math.Max(0, B.Heroes.Length - spec.Length))];
    // Once, from the newest older save: every step that was paid for becomes a free point, and the amber paid for it comes back for the smithy.
    // Points from version 1 cannot be told apart from bought ones in version 2, so they are paid back too. If the file cannot be read, the next start tries again.
    void CarryOver()
    {
        int version = File.Exists(SaveFile(2)) ? 2 : File.Exists(SaveFile(1)) ? 1 : 0;
        if (version == 0) { memory.Carried = true; return; }
        try
        {
            var old = JsonSerializer.Deserialize<Earlier>(Patiently(SaveFile(version)))!;
            if (old.Points < 0 || old.Amber < 0) throw new InvalidDataException();
            int points = Math.Min(old.Points, Grove.Web.Points), amber = old.Amber + (version == 2 ? Grove.Refund(points) : 0);
            memory.Xp += Grove.Total(points); memory.Amber += amber; memory.Carried = true;
            if (memory.Spec.All(k => k < 0) && old.Spec != null && old.Spec.All(k => k is >= -1 and <= 2)) memory.Spec = Trained(old.Spec);
            if (memory.Patron == 0 && old.Patron is > 0 and <= 4) memory.Patron = old.Patron;
            if (points > 0) warning = FormattableString.Invariant($"A new grove. Your {points} steps are free points now, and you hold {memory.Amber:N0} amber for the smithy.");
            Save();
        }
        catch (Exception) { warning = "Could not read the older grove save. It is kept, and the next start tries again."; }
    }
    void StartOak(bool repeat = false)
    {
        if (!repeat) seed = Random.Shared.Next(1, 9999999);
        oak = new(pick, seed, span == 1, memory.Learned, memory.Spec[pick], Plan.Blessings[memory.Patron].Id, examples ? Demo : null, span == 0, memory.Roads, Smithy.Body(memory.Smithy), memory.Ordered, secret ? [.. chosen] : null, examples || secret ? 0 : memory.Harder);
        foreach (var w in oak.Slots) Unpack(w.Id);
        hand = roll = swap = earned = grown = ripe = unlocked = 0; recorded = pausedOak = overview = inspect = chart = edges = parting = title = false;
        audio.Stop(); if (!muted) audio.Cue("begin");
        Jump();
    }
    void Jump() { foreach (var tree in forest) tree.Visibility = 1; camera = Terrain.Camera(oak!.P) * 16 - new Vec(320, 180); flock.Clear(); rescued = -1000; watchAt = 1450; flyAt = 250; watchEnd = 0; ambience = new Random(oak.Seed + oak.Room); }
    void Finish()
    {
        var s = oak!;
        if (recorded || s.Mode is not (State.Lost or State.Won)) return;
        recorded = true; if (capture == null) fell = clock;
        if (!Counts(s)) return;
        if (s.Mode == State.Won && (s.Long || s.Route))
        {
            int open = Nights; memory.Survived = true; memory.Hardest = Math.Max(memory.Hardest, s.Harder); if (Nights > open) unlocked = Nights;
        }
        Bank();
        if (capture != null || args.Contains("--oak-check")) return;
        try
        {
            var log = new
            {
                hero = s.Hero.Id,
                s.Seed,
                s.Route,
                s.Long,
                s.Harder,
                s.Room,
                s.Tick,
                s.Level,
                s.Hp,
                s.Kills,
                s.Amber,
                s.Collected,
                s.Gathered,
                s.Felled,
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
                memory.Smithy,
                s.History,
                slots = s.Slots.Select(x => new { x.Id, x.Level, x.Links, x.Raised })
            };
            Directory.CreateDirectory(Path.GetDirectoryName(profile)!);
            File.AppendAllText(Path.ChangeExtension(profile, "runs.ndjson"), JsonSerializer.Serialize(log) + Environment.NewLine);
        }
        catch (Exception) { warning = "Could not save this run."; }
    }
    // The experience of every acorn and what is left of the amber come home from every run, also from a lost or abandoned one.
    void Bank()
    {
        if (oak == null || !Counts(oak)) return;
        int amber = Math.Max(0, oak.Amber - oak.Purse - earned), xp = Math.Max(0, oak.Gathered - grown), had = Points;
        earned += amber; memory.Amber += amber; grown += xp; memory.Xp += xp; ripe += Points - had;
        if (amber + xp > 0 || oak.Mode == State.Won) Save();
    }
    // A large enemy that falls for the first time breaks the lock of its keystone at once, whatever becomes of the run.
    void Unlock(Run s)
    {
        if (!Counts(s)) return;
        foreach (string foe in s.Felled)
            if (memory.Deeds.Add(foe)) { s.Notify("A lock in the grove breaks   /   " + Grove.Locks[foe].Name); Save(); }
    }
    // What a road step gives. It can be changed at any time, for nothing. Roads learned later begin with the last choice.
    void ChooseRoad(int j)
    {
        if (Grove.Steps[step].Kind != "Road" || j < 0 || j >= Grove.Choices.Length) return;
        memory.Road = Grove.Choices[j]; if (memory.Learned.Contains(step)) memory.Roads[step] = memory.Road;
        Save();
    }
    // Learn the whole road to a step, or give one step back if nothing hangs on it. Its point is free again. An empty tree may begin at any gate.
    void ToggleStep()
    {
        var n = Grove.Steps[step]; var list = memory.Learned;
        if (n.Kind == "Gate")
        {
            if (list.Count > 0) return;
            memory.Gate = step;
        }
        else if (list.Remove(step))
        {
            if (!Grove.Connected(memory.Gate, list)) { list.Add(step); return; }
            memory.Roads.Remove(step);
        }
        else
        {
            var road = Grove.Road(memory.Gate, list, step);
            if (road.Count == 0 || Grove.Against(memory.Gate, list, step, Merit) != "") return;
            if (!muted) audio.Cue("menu-choose");
            list.UnionWith(road);
            foreach (string k in road) if (Grove.Steps[k].Kind == "Road") memory.Roads[k] = memory.Road;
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
        var n = Grove.Web.Nodes.MinBy(Gap)!; return Gap(n) <= StepSize(n) + 8 ? n : null;
    }
    (int slot, int index, string id)[] AllLinks() => oak!.Slots.SelectMany((s, i) => s.Links.Select((id, j) => (i, j, id))).ToArray();
    void StepOak(Vec move, bool dash)
    {
        var s = oak!; bool saved = s.RescueUsed; s.Advance(move, dash);
        Unlock(s);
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
    void HandleOak(KeyboardState k, MouseState m, GamePadState pad, bool active)
    {
        var prior = oldKeys; var prevPad = oldPad;
        bool click = m.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released;
        var canvas = Canvas(); pointerX = 1280 * (m.X - canvas.Left) / canvas.Width; pointerY = 720 * (m.Y - canvas.Top) / canvas.Height;
        if (m.Position != oldMouse.Position) stirred = clock;
        mouseAt = m.Position; reaching = false; holding = m.LeftButton == ButtonState.Pressed;
        // A click on a key named in a line of help counts as that key.
        Keys struck = Keys.None;
        foreach (var spot in spots) if (spot.At.Contains(pointerX, pointerY)) { reaching = true; under = spot.At; if (click) struck = spot.Key; }
        bool pressed = click; if (struck != Keys.None) click = false;
        bool Tap(Keys key) => key == struck || k.IsKeyDown(key) && prior.IsKeyUp(key);
        bool Btn(Buttons b) => pad.IsButtonDown(b) && !prevPad.IsButtonDown(b);
        bool ok = Tap(Keys.Enter) || Btn(Buttons.A), back = Tap(Keys.Escape) || Btn(Buttons.B), tab = Tap(Keys.Tab) || Btn(Buttons.Y);
        int delta = (Tap(Keys.Right) || Tap(Keys.D) || Btn(Buttons.DPadRight) ? 1 : 0) - (Tap(Keys.Left) || Tap(Keys.A) || Btn(Buttons.DPadLeft) ? 1 : 0);
        int vert = (Tap(Keys.Down) || Tap(Keys.S) || Btn(Buttons.DPadDown) ? 1 : 0) - (Tap(Keys.Up) || Tap(Keys.W) || Btn(Buttons.DPadUp) ? 1 : 0);
        int digit = -1; for (int j = 0; j < 10; j++) if (Tap((Keys)((int)Keys.D0 + (j + 1) % 10))) digit = j;
        bool At(Rectangle r) { bool over = r.Contains(pointerX, pointerY); if (over) { reaching = true; under = r; } if (click && over) gesture = 2; return click && over; }
        oldKeys = k; oldPad = pad; oldMouse = m; clock++;
        gesture = back || ok || tab || digit >= 0 || pressed && struck != Keys.None ? 2 : delta != 0 || vert != 0 ? 1 : 0;
        if (!active) { if (oak?.Mode == State.Fight) pausedOak = true; audio.Stop(); return; }
        if (Tap(Keys.F11)) { wasFull = !wasFull; display.IsFullScreen = wasFull; display.ApplyChanges(); KeepSettings(); }
        if (Tap(Keys.M)) { muted = !muted; if (muted) audio.Stop(); }
        if (Tap(Keys.F)) { flashes = !flashes; KeepSettings(); }
        IsMouseVisible = Sheet("Pointer/arrow") == null && PointerShown;
        if (oak == null)
        {
            if (pact)
            {
                if (back || Tap(Keys.G) || At(new(1050, 38, 190, 49))) { pact = false; return; }
                vow = Cycle(vow + vert + delta, Plan.Blessings.Length);
                // A card only shows its patron. The button, Enter or a second click on the card makes the pledge.
                for (int j = 0; j < Plan.Blessings.Length; j++) if (digit == j || At(VowCard(j))) { ok |= vow == j && vow != memory.Patron; vow = j; }
                if (ok || At(PledgeButton)) { memory.Patron = vow; Save(); pact = false; if (!muted) audio.Cue("menu-choose"); }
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
            if (beyond) { PlacesInput(delta + vert, digit, ok, back, tab, Tap, At); return; }
            if (smithy) { SmithyInput(Tap, Btn, At, ok, back || tab, vert, delta, digit); return; }
            if (secret) { SecretInput(delta, digit, ok, back, tab, click, Tap, At); return; }
            if (title && !grove)
            {
                if (!SoundInput(m.LeftButton == ButtonState.Pressed, click)) TitleInput(vert, delta, ok, back, click, Tap);
                return;
            }
            if (Tap(Keys.G) || Btn(Buttons.X) || (grove || !examples) && At(grove ? PatronCard : PactCard))
            { examples = false; pact = true; vow = memory.Patron; return; }
            if (grove)
            {
                bool settled = Settled();
                if (back || tab || Tap(Keys.T) || At(LeaveGrove)) { grove = clearing = false; kept = ""; return; }
                if (Tap(Keys.Q) || Tap(Keys.E) || Btn(Buttons.LeftShoulder) || At(ToSmithy)) { smithy = true; return; }
                MoveStep(delta, vert); if (delta != 0 || vert != 0) kept = step;
                // Pointing at a step shows it, and one click learns the road to it or gives it back.
                bool moved = Moved();
                if (StepUnder() is { } under)
                {
                    reaching = true; this.under = new(under.X, under.Y, 1, 1); if (click) gesture = 2;
                    if (moved || click) { step = under.Id; ok |= click && settled; }
                    if (step == under.Id) Linger(step, click);
                }
                else if (moved && pointerX >= MasteryCard.X && Grove.Steps.ContainsKey(kept)) step = kept;
                if (ok) ToggleStep();
                for (int j = 0; j < Grove.Choices.Length; j++) if (digit == j || At(RoadCard(j))) ChooseRoad(j);
                if (Btn(Buttons.RightShoulder)) ChooseRoad((Array.IndexOf(Grove.Choices, memory.Roads.GetValueOrDefault(step, memory.Road)) + 1) % Grove.Choices.Length);
                // Clearing the whole tree asks once more. Anything else in between takes it back.
                if (Tap(Keys.X))
                {
                    if (!clearing && memory.Learned.Count > 0) clearing = true;
                    else { memory.Learned.Clear(); memory.Roads.Clear(); clearing = false; Save(); }
                }
                else if (ok || click || delta != 0 || vert != 0) clearing = false;
                if (Points > 0)
                {
                    if (Tap(Keys.H) || At(MasteryCard)) { memory.Spec[pick] = (memory.Spec[pick] + 2) % 4 - 1; Save(); }
                }
                return;
            }
            if (back || At(TitleButton)) { title = true; examples = false; entry = 0; return; }
            if (Tap(Keys.J)) { journal = true; return; }
            if (Tap(Keys.T) || At(GroveButton)) { grove = true; examples = false; step = memory.Gate; return; }
            if (Tap(Keys.E) || At(SmithyButton)) { grove = smithy = true; examples = false; step = memory.Gate; return; }
            if (tab) span = Cycle(span + 1, 3);
            for (int j = 0; j < 3; j++) if (At(SpanCard(j))) span = j;
            if (!examples && (Tap(Keys.N) || Btn(Buttons.LeftShoulder) || At(NightCard)) && Nights > 0) { memory.Harder = Cycle(memory.Harder + 1, Nights + 1); Save(); }
            if (!examples && Points > 0 && (Tap(Keys.H) || Btn(Buttons.RightShoulder) || At(MasteryPick))) { memory.Spec[pick] = (memory.Spec[pick] + 2) % 4 - 1; Save(); }
            if (examples) example = Cycle(example + delta, 8); else pick = digit >= 0 ? digit : Cycle(pick + delta, 10);
            for (int j = 0; j < (examples ? 8 : 10); j++) if (At(HeroCard(j))) { if (examples) example = j; else pick = j; }
            if (ok || Tap(Keys.Space) || At(StartButton)) StartOak();
            return;
        }
        var s = oak;
        if (s.Mode == State.Draft)
        {
            int count = s.Options.Count; roll = Cycle(roll + delta + (s.Hailing ? vert : 0), count);
            for (int j = 0; j < count; j++) if (digit == j || At(ChoiceCard(j))) { roll = j; ok = !Handed(s, j); }
            if (ChoiceInput(s, Tap, Btn, At, back)) { }
            else if (ok && !Handed(s, roll)) { s.Choose(roll); roll = 0; if (!muted) audio.Cue("menu-choose"); }
            return;
        }
        if (s.Mode != State.Fight)
        {
            // While the hero falls, any key brings the result at once. Only trying again needs no result.
            if (Falling(s) && !Tap(Keys.R) && !Btn(Buttons.X)) { if (ok || back || tab || click) fell = -1000; return; }
            if (s.Mode == State.Rest && (ok || click)) { s.Cross(); Jump(); return; }
            if (back || tab || s.Mode != State.Rest && (At(EndButton(s, 2)) || At(EndButton(s, 3)))) { title = back || At(EndButton(s, 3)); entry = 0; examples &= !title; secret &= !title; Bank(); oak = null; return; }
            if (Tap(Keys.R) || Btn(Buttons.X) || At(EndButton(s, 0))) StartOak(true);
            else if (ok || At(EndButton(s, 1))) StartOak();
            return;
        }
        if (pausedOak)
        {
            if (SoundInput(m.LeftButton == ButtonState.Pressed, click)) return;
            // Ending a run takes two presses. Anything else in between takes the first one back.
            if (tab || At(LeaveButton) || parting && ok) { if (parting) { Bank(); oak = null; pausedOak = false; } parting = !parting; return; }
            if (Tap(Keys.R) || At(RetryButton)) { Bank(); StartOak(true); return; }
            if (parting && (back || click)) { parting = false; return; }
            var links = AllLinks();
            if (links.Length > 0)
            {
                swap = Cycle(swap + vert + delta, links.Length);
                for (int j = 0; j < links.Length; j++) if (At(LinkRow(links[j].slot, links[j].index))) swap = j;
                var a = links[swap];
                if (digit >= 0 && digit < s.Slots.Count) s.MoveLink(a.slot, a.index, digit, true);
            }
            if (back || ok || Tap(Keys.P) || Btn(Buttons.Start) || At(ResumeButton)) pausedOak = parting = false;
            return;
        }
        if (back || Tap(Keys.P) || Btn(Buttons.Start)) { pausedOak = true; parting = false; audio.Stop(); swap = 0; return; }
        if (Tap(Keys.E)) s.Eat();
        // Held keys show the map and the edges. A click switches them on, and the next one off.
        if (struck == Keys.Tab) chart = !chart; else if (Tap(Keys.Tab)) chart = false;
        if (struck == Keys.V) edges = !edges; else if (Tap(Keys.V)) edges = false;
        overview = chart || k.IsKeyDown(Keys.Tab) || pad.IsButtonDown(Buttons.Y);
        inspect = edges || k.IsKeyDown(Keys.V);
        bool Held(Keys a, Keys b) => k.IsKeyDown(a) || k.IsKeyDown(b);
        Vec move = new((Held(Keys.D, Keys.Right) ? 1 : 0) - (Held(Keys.A, Keys.Left) ? 1 : 0), (Held(Keys.S, Keys.Down) ? 1 : 0) - (Held(Keys.W, Keys.Up) ? 1 : 0));
        if (pad.ThumbSticks.Left.LengthSquared() > .08f) move = new(pad.ThumbSticks.Left.X, -pad.ThumbSticks.Left.Y);
        StepOak(move, Tap(Keys.Space) || Btn(Buttons.A));
    }
}

