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
        public int Points { get; set; }
        public HashSet<string> Nodes { get; set; } = [];
        public int[] Spec { get; set; } = Enumerable.Repeat(-1, 10).ToArray();
        public int Patron { get; set; }
    }
    readonly string profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VelnioNesti", "oak-v1.json");
    Memory memory = new();
    bool pact; int vow;
    bool classic, oakLoaded, grove, examples, overview, pausedOak, inspect, flashes = true, recorded;
    int span; // 0 the long fight, 1 the road, 2 the short fight
    int pick, example, branch, node, roll, swap, seed, pointerX, pointerY, earned;
    string warning = "";
    Run? oak;
    Fighter Chosen => B.Heroes[pick];
    Example Demo => Plan.Builds[example];
    Fighter Displayed => examples ? B.Heroes.Single(h => h.Id == Demo.Hero) : Chosen;
    static Rectangle HeroCard(int j) => new(52 + j * 119, 498, 106, 100);
    static Rectangle ChoiceCard(int j) => new(73 + j * 385, 224, 364, 317);
    static int TreeIndex(int b, int n) => n < 10 ? b * 10 + n : 60 + b * 2 + n - 10;
    static Rectangle TalentRect(int b, int n)
    {
        int y = 131 + b * 69;
        return n switch
        {
            0 => new(248, y - 16, 106, 32),
            9 => new(287, y + 21, 28, 26),
            10 => new(140, y - 15, 91, 30),
            11 => new(39, y - 15, 91, 30),
            _ => new(378 + (n - 1) % 4 * 114, y + (n < 5 ? -29 : 3), 104, 27)
        };
    }
    static Rectangle VowCard(int j) => new(82, 149 + j * 93, 1116, 82);
    void Save()
    {
        if (capture != null || args.Contains("--oak-check")) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(profile)!);
            string tmp = profile + ".new"; File.WriteAllText(tmp, JsonSerializer.Serialize(memory)); File.Move(tmp, profile, true);
        }
        catch (Exception) { warning = "Local save unavailable. Progress lasts until exit."; }
    }
    void Recall()
    {
        if (capture != null || args.Contains("--oak-check")) return;
        try
        {
            if (!File.Exists(profile)) return;
            var m = JsonSerializer.Deserialize<Memory>(File.ReadAllText(profile))!;
            if (m.Nodes == null || m.Spec.Length != 10 || m.Spec.Any(k => k < -1 || k > 2) || m.Patron is < 0 or > 4 || m.Points is < 0 or > 18 || m.Nodes.Count > m.Points ||
                m.Nodes.Any(k => !Talents.ContainsKey(k) || !Talents[k].Parents.All(m.Nodes.Contains))) throw new InvalidDataException();
            memory = m;
        }
        catch (Exception) { warning = "Could not read the grove save. Started with an empty grove."; }
    }
    void StartOak(bool repeat = false)
    {
        if (!repeat) seed = Random.Shared.Next(1, 9999999);
        oak = new(pick, seed, span == 1, memory.Nodes, memory.Spec[pick], Plan.Blessings[memory.Patron].Id, examples ? Demo : null, span == 0);
        roll = swap = earned = 0; recorded = pausedOak = overview = inspect = false;
        audio.Stop(); if (!muted) audio.Play("start", .36f);
        Jump();
    }
    void Jump() { foreach (var tree in forest) tree.Visibility = 1; camera = Terrain.Camera(oak!.P) * 16 - new Vec(320, 180); flock.Clear(); watchAt = 1450; flyAt = 250; watchEnd = 0; ambience = new Random(oak.Seed + oak.Room); }
    void Finish()
    {
        var s = oak!;
        if (recorded || s.Mode is not (State.Lost or State.Won)) return;
        recorded = true; if (s.Showcase) return;
        RewardPoints();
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
                state = s.Mode.ToString(),
                s.God,
                s.Mastery,
                s.Nodes,
                s.History,
                slots = s.Slots.Select(x => new { x.Id, x.Links })
            };
            Directory.CreateDirectory(Path.GetDirectoryName(profile)!);
            File.AppendAllText(Path.ChangeExtension(profile, "runs.ndjson"), JsonSerializer.Serialize(log) + Environment.NewLine);
        }
        catch (Exception) { warning = "Could not save this run."; }
    }
    void RewardPoints()
    {
        if (oak == null || oak.Showcase) return;
        int n = Math.Min(18 - memory.Points, Math.Max(0, (oak.Level + 1) / 4 - earned));
        earned += n; memory.Points += n; if (n > 0) Save();
    }
    void ToggleTalent()
    {
        var n = Plan.Nodes[TreeIndex(branch, node)]; var list = memory.Nodes;
        if (list.Contains(n.Id))
        {
            if (list.Any(k => Talents[k].Parents.Contains(n.Id))) return;
            list.Remove(n.Id);
        }
        else
        {
            if (list.Count >= memory.Points || n.Parents.Any(k => !list.Contains(k)) || n.Kind == "Keystone" && list.Count(k => Talents[k].Kind == "Keystone") >= 2) return;
            list.Add(n.Id);
        }
        Save();
    }
    (int slot, int index, string id)[] AllLinks() => oak!.Slots.SelectMany((s, i) => s.Links.Select((id, j) => (i, j, id))).ToArray();
    void StepOak(Vec move, bool dash)
    {
        var s = oak!; s.Advance(move, dash);
        var target = Vec.Clamp(s.P * 16 - new Vec(320, 199), Vec.Zero, new Vec(Map.Width * 16 - 640, Map.Height * 16 - 360));
        camera = Vec.Lerp(camera, target, .2f); AmbientStep(s);
        if (!muted && capture == null) foreach (string sound in s.Sounds)
            {
                if (sound == "thunder") audio.Play("rumble", .54f);
                else audio.Play(sound, sound switch { "hurt" => .52f, "drop" => .075f, "bolt" => .13f, _ => .25f });
            }
        if (!muted && capture == null && s.Tick % 4 == 0)
        {
            float distance = Map.Fires.Min(f => Dist(new(f[0], f[1]), s.P));
            audio.Forest(.105f + .025f * Sin(s.Tick * .006f), s.Rain ? .14f : 0, .14f * Math.Max(0, 1 - distance / 10));
        }
        if (s.Mode != State.Fight) { audio.Stop(); roll = 0; Finish(); }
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
                    tool = Cycle(tool + delta, 12); seal = Cycle(seal + vert, 42);
                    for (int i = 0; i < 12; i++) if (At(ToolCell(i))) tool = i;
                    for (int i = 0; i < 42; i++) if (At(SealCell(i))) seal = i;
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
            if (Tap(Keys.G) || Btn(Buttons.X) || At(grove ? new(647, 538, 560, 125) : new(1048, 129, 195, 53)))
            { examples = false; pact = true; vow = memory.Patron; return; }
            if (grove)
            {
                if (back || tab || Tap(Keys.T) || At(new(1050, 38, 190, 49))) { grove = false; return; }
                branch = Cycle(branch + vert, 6);
                node = Cycle(node + delta, 12);
                for (int b = 0; b < 6; b++) for (int n = 0; n < 12; n++)
                        if (At(TalentRect(b, n))) { ok = branch == b && node == n; branch = b; node = n; }
                if (ok) ToggleTalent();
                if (Tap(Keys.X)) { memory.Nodes.Clear(); Save(); }
                if (memory.Points > 0)
                {
                    if (Tap(Keys.H) || At(new(62, 538, 560, 125))) { memory.Spec[pick] = (memory.Spec[pick] + 2) % 4 - 1; Save(); }
                }
                return;
            }
            if (back && examples) { examples = false; return; }
            if (back || Tap(Keys.Q)) { Exit(); return; }
            if (Tap(Keys.C) || At(new(1048, 23, 195, 43))) { classic = true; return; }
            if (Tap(Keys.J) || At(new(1048, 76, 195, 43))) { journal = true; return; }
            if (Tap(Keys.T) || At(new(51, 623, 231, 53))) { grove = true; examples = false; return; }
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
            if (tab) { RewardPoints(); oak = null; return; }
            int count = s.Options.Count; roll = Cycle(roll + delta, count);
            for (int j = 0; j < count; j++) if (digit == j || At(ChoiceCard(j))) { roll = j; ok = true; }
            if (Tap(Keys.R) || At(new(493, 578, 294, 49))) { s.Reroll(); roll = 0; }
            else if (ok) { s.Choose(roll); roll = 0; if (!muted) audio.Play("start", .27f); }
            return;
        }
        if (s.Mode != State.Fight)
        {
            if (s.Mode == State.Rest && (ok || click)) { s.Cross(); Jump(); return; }
            if (back || tab) { RewardPoints(); oak = null; return; }
            if (ok || click || Tap(Keys.R)) StartOak(Tap(Keys.R));
            return;
        }
        if (pausedOak)
        {
            if (tab) { RewardPoints(); oak = null; pausedOak = false; return; }
            if (Tap(Keys.R)) { StartOak(true); return; }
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

