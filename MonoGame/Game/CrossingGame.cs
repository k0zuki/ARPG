using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Crossing;
using Vec = System.Numerics.Vector2;

namespace Velnio;
public sealed partial class CrossingGame : Game
{
    readonly GraphicsDeviceManager display;
    readonly string[] args;
    SpriteBatch batch = null!;
    Texture2D cast = null!, ferry = null!, wood = null!, font = null!, pixel = null!, halo = null!, vignette = null!;
    RenderTarget2D ground = null!, frame = null!;
    Dictionary<string, int[]>[] chars = null!;
    Audio audio = null!;
    Music? music;
    KeyboardState oldKeys;
    MouseState oldMouse;
    GamePadState oldPad;
    int selected = 2, prize, clock, renderCount;
    bool paused, muted, rain = true, wasFull;
    Arena? run;
    Vec camera;
    static readonly Color Ink = new(11, 19, 21), Green = new(110, 206, 176), Teal = new(100, 211, 219), Paper = new(250, 235, 197), Sand = new(204, 195, 170), Gold = new(238, 175, 79), Red = new(228, 75, 47), Bronze = new(140, 106, 65);
    static readonly Color[] Accents = [new(246, 175, 89), new(114, 205, 232), new(243, 182, 89), new(252, 140, 68)];
    static string Asset(string name) => Path.Combine(AppContext.BaseDirectory, "Assets", name);
    string? capture;
    public CrossingGame(string[] command)
    {
        args = command;
        classic = command.Length > 0 && command[0] is "--classic" or "--check-input" or "--capture" or "--reel";
        display = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = 1280, PreferredBackBufferHeight = 720, HardwareModeSwitch = false, PreferMultiSampling = false };
        IsFixedTimeStep = true; TargetElapsedTime = TimeSpan.FromSeconds(1d / 60);
        Window.Title = "VELNIO NEŠTI   /   Skuodas";
        Window.AllowUserResizing = true; IsMouseVisible = true;
        if (args.Length >= 2 && args[0] is "--capture" or "--reel" or "--oak-shots" or "--oak-play")
        {
            capture = Path.GetFullPath(args[1]); Directory.CreateDirectory(capture);
            IsFixedTimeStep = false; display.SynchronizeWithVerticalRetrace = false;
        }
    }
    Texture2D Read(string name)
    {
        using var s = File.OpenRead(Asset(name));
        var tex = Texture2D.FromStream(GraphicsDevice, s);
        if (name == "Type.png")
        {
            Color[] cc = new Color[tex.Width * tex.Height]; tex.GetData(cc);
            for (int i = 0; i < cc.Length; i++) cc[i] = Color.White * (cc[i].A / 255f);
            tex.SetData(cc);
        }
        return tex;
    }
    protected override void LoadContent()
    {
        batch = new(GraphicsDevice);
        wood = Read("Wood.png"); ferry = Read("Ferry.png"); cast = Read("Cast.png"); font = Read("Type.png");
        chars = JsonSerializer.Deserialize<Dictionary<string, int[]>[]>(File.ReadAllText(Asset("Type.json")))!;
        pixel = new(GraphicsDevice, 1, 1); pixel.SetData(new[] { Color.White });
        halo = new(GraphicsDevice, 96, 96);
        var cc = new Color[96 * 96];
        for (int i = 0; i < cc.Length; i++) cc[i] = Color.White * MathF.Pow(Math.Max(0, 1 - new Vec(i % 96 - 48, i / 96 - 48).Length() / 48), 2);
        halo.SetData(cc);
        vignette = new(GraphicsDevice, 640, 360);
        var edges = new Color[640 * 360];
        for (int i = 0; i < edges.Length; i++)
        {
            var v = new Vec(i % 640 / 320f - 1, i / 640 / 180f - 1);
            edges[i] = new Color(4, 13, 22) * Math.Clamp((v.LengthSquared() - .43f) * .38f, 0, .60f);
        }
        vignette.SetData(edges);
        ground = new(GraphicsDevice, 640, 360); frame = new(GraphicsDevice, 1280, 720, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
        audio = new Audio(Asset);
        if (!audio.Enabled) muted = true;
        // Pictures, checks and the old crossing are made without music.
        if (audio.Enabled && capture == null && args.FirstOrDefault() is not ("--oak-check" or "--check-input")) music = new Music(Asset);
        if (!classic) LoadOak();
    }
    protected override void UnloadContent()
    {
        UnloadOak();
        reelAudio?.Dispose(); reelVideo?.Dispose(); music?.Dispose(); audio?.Dispose(); ground?.Dispose(); frame?.Dispose(); cast?.Dispose(); ferry?.Dispose(); wood?.Dispose(); font?.Dispose();
        pixel?.Dispose(); halo?.Dispose(); vignette?.Dispose(); batch?.Dispose();
    }
    void StartTrial(int id)
    {
        selected = id; run = new((PathId)id); paused = false; prize = 0;
        camera = run.Hero * 16 - new Vec(320, 180); audio.Stop();
        if (!muted) audio.Play("start", .44f);
    }
    Rectangle Canvas()
    {
        var pp = GraphicsDevice.PresentationParameters;
        int w = pp.BackBufferWidth, h = pp.BackBufferHeight;
        float z = Math.Min(w / 1280f, h / 720f);
        int a = Math.Max(1, (int)(1280 * z)), b = Math.Max(1, (int)(720 * z));
        return new((w - a) / 2, (h - b) / 2, a, b);
    }
    protected override void Update(GameTime gameTime)
    {
        if (!classic)
        {
            if (capture != null) { if (args[0] == "--oak-play" && !PlayStep()) SuppressDraw(); return; }
            if (args.FirstOrDefault() == "--oak-check") { OakTest(); Exit(); return; }
            OakInput(Keyboard.GetState(), Mouse.GetState(), GamePad.GetState(PlayerIndex.One), IsActive);
            OakMusic();
            base.Update(gameTime); return;
        }
        if (capture != null) { if (args[0] == "--reel") ReelStep(); else SnapshotStep(); return; }
        if (args.Length > 0 && args[0] == "--check-input") { CheckInput(); Exit(); return; }
        ApplyInput(Keyboard.GetState(), Mouse.GetState(), GamePad.GetState(PlayerIndex.One), IsActive);
        music?.Tick("", muted || !IsActive);
        base.Update(gameTime);
    }
    void ApplyInput(KeyboardState k, MouseState mouse, GamePadState pad, bool active)
    {
        clock++;
        // Keep the previous frame stable while evaluating taps after the focus check.
        var previousKeys = oldKeys; var previousPad = oldPad;
        bool Tap(Keys key) => k.IsKeyDown(key) && previousKeys.IsKeyUp(key);
        bool Pad(Buttons key) => pad.IsButtonDown(key) && !previousPad.IsButtonDown(key);
        bool ok = Tap(Keys.Enter) || Pad(Buttons.A);
        bool back = Tap(Keys.Escape) || Pad(Buttons.Start) || Pad(Buttons.B);
        int nav = (Tap(Keys.Right) || Tap(Keys.D) || Pad(Buttons.DPadRight) ? 1 : 0) - (Tap(Keys.Left) || Tap(Keys.A) || Pad(Buttons.DPadLeft) ? 1 : 0);
        int number = Tap(Keys.D1) ? 0 : Tap(Keys.D2) ? 1 : Tap(Keys.D3) ? 2 : Tap(Keys.D4) ? 3 : -1;
        var rect = Canvas();
        int mx = (mouse.X - rect.X) * 1280 / rect.Width, my = (mouse.Y - rect.Y) * 720 / rect.Height;
        bool click = mouse.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released;
        bool hover = mouse.Position != oldMouse.Position;
        oldKeys = k; oldPad = pad; oldMouse = mouse;
        if (!active) { if (run?.State == Phase.Fighting) paused = true; audio.Stop(); return; }
        if (Tap(Keys.F11))
        {
            wasFull = !wasFull; display.IsFullScreen = wasFull;
            display.PreferredBackBufferWidth = wasFull ? GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width : 1280;
            display.PreferredBackBufferHeight = wasFull ? GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height : 720;
            display.ApplyChanges();
        }
        if (Tap(Keys.M)) { muted = !muted; if (muted) audio.Stop(); }
        if (Tap(Keys.F)) rain = !rain;
        if (run == null)
        {
            if (Tap(Keys.Tab)) { if (!oakLoaded) LoadOak(); classic = false; return; }
            if (back || Tap(Keys.Q)) Exit();
            selected = (selected + nav + 4) % 4;
            if (number >= 0) selected = number;
            if (hover || click) for (int j = 0; j < 4; j++) if (Card(j).Contains(mx, my)) { selected = j; if (click) ok = true; }
            if (click && my >= 640 && mx >= 455 && mx <= 825) ok = true;
            if (ok || Tap(Keys.Space)) StartTrial(selected);
        }
        else if (run.State == Phase.Reward)
        {
            prize = (prize + nav + 3) % 3;
            if (number is >= 0 and < 3) { prize = number; ok = true; }
            if (hover || click) for (int i = 0; i < 3; i++) if (Reward(i).Contains(mx, my)) { prize = i; if (click) ok = true; }
            if (ok) { run.Choose((Boost)prize); prize = 0; if (!muted) audio.Play("start", .4f); }
        }
        else if (run.State != Phase.Fighting)
        {
            if (back || Tap(Keys.Tab) || Pad(Buttons.Y)) { run = null; audio.Stop(); }
            else if (ok || Tap(Keys.R) || click) StartTrial(selected);
        }
        else if (back || Tap(Keys.P))
        {
            paused = !paused; audio.Stop();
        }
        else if (paused)
        {
            if (Tap(Keys.Tab) || Pad(Buttons.Y)) { run = null; paused = false; }
            else if (ok || click) paused = false;
            else if (Tap(Keys.R)) StartTrial(selected);
        }
        else
        {
            bool Down(Keys a, Keys b) => k.IsKeyDown(a) || k.IsKeyDown(b);
            Vec move = new((Down(Keys.D, Keys.Right) ? 1 : 0) - (Down(Keys.A, Keys.Left) ? 1 : 0), (Down(Keys.S, Keys.Down) ? 1 : 0) - (Down(Keys.W, Keys.Up) ? 1 : 0));
            if (pad.ThumbSticks.Left.LengthSquared() > .08f) move = new(pad.ThumbSticks.Left.X, -pad.ThumbSticks.Left.Y);
            run.Advance(new(move, Tap(Keys.Space) || Pad(Buttons.A)));
            if (!muted) audio.Tick(run);
            MoveCamera();
        }
        IsMouseVisible = run == null || paused || run.State != Phase.Fighting;
    }
    void MoveCamera()
    {
        var c = Vec.Clamp(run!.Hero * 16 - new Vec(320, 180), Vec.Zero, new(640, 472));
        camera = Vec.Lerp(camera, c, .18f);
    }
    protected override void Draw(GameTime gameTime)
    {
        if (!classic) { if (capture != null && args[0] != "--oak-play") OakSnapshot(); PaintOak(); }
        else if (run != null)
        {
            GraphicsDevice.SetRenderTarget(ground); GraphicsDevice.Clear(Ink); Begin();
            World(run);
            batch.End();
        }
        if (classic)
        {
            GraphicsDevice.SetRenderTarget(frame); GraphicsDevice.Clear(Ink); Begin();
            if (run == null) { Menu(); Text("TAB    SKUODAS", 28, 25, 0, Sand); }
            else
            {
                batch.Draw(ground, new Rectangle(0, 0, 1280, 720), Color.White);
                Hud(run);
                if (paused) PausePanel(run);
                else if (run.State == Phase.Reward) Rewards(run);
                else if (run.State != Phase.Fighting) Results(run);
            }
            batch.End();
        }
        GraphicsDevice.SetRenderTarget(null); GraphicsDevice.Clear(Color.Black); Begin();
        batch.Draw(frame, Canvas(), Color.White); batch.End();
        if (capture == null) DrawPointer();
        if (reelVideo != null) WriteFrame();
        else if (capture != null)
        {
            // Wait for the completed DesktopGL blit before reading back an offscreen render target.
            rgba ??= new Color[1280 * 720];
            GraphicsDevice.GetBackBufferData(rgba);
            using var s = File.Create(Path.Combine(capture, $"frame-{renderCount++:00}.png"));
            frame.SaveAsPng(s, 1280, 720);
            // --oak-shots folder 89 100 takes only those pictures, so that the work can be shared.
            if (renderCount >= (classic ? 9 : args[0] == "--oak-shots" && args.Length >= 4 ? int.Parse(args[3]) + 1 : 146)) Exit();
        }
        base.Draw(gameTime);
    }
    void Begin() => batch.Begin(samplerState: SamplerState.PointClamp);
    void SnapshotStep()
    {
        if (renderCount == 0) return;
        if (renderCount <= 4)
        {
            StartTrial(renderCount - 1);
            int steps = new[] { 0, 960, 920, 840, 1200 }[renderCount];
            for (int i = 0; i < steps; i++)
            {
                TestStep();
                if (selected == 2) { if (run!.Tick >= 475) break; continue; }
                if (run!.Tick > 420 && run.Effects.Any(q => q.Born == run.Tick - 6 && q.Kind == (selected == 0 ? Fx.Slam : selected == 1 ? Fx.Thunder : Fx.Fire))) break;
            }
        }
        else if (renderCount == 5) { StartTrial(2); while (run!.State == Phase.Fighting) TestStep(false); }
        else if (renderCount == 6) { run!.Choose(Boost.Might); paused = true; }
        else if (renderCount == 7) { StartTrial(0); while (run!.State == Phase.Fighting || run.State == Phase.Reward) TestStep(); }
        else { StartTrial(2); run!.Hurt(120, run.Hero); run.Advance(default); }
        clock = run!.Tick;
    }
    void TestStep(bool resolve = true)
    {
        var a = run!;
        if (resolve && a.State == Phase.Reward) a.Choose(a.HP < 65 ? Boost.Remedy : Boost.Might);
        float t = a.Tick * .009f;
        a.Advance(new(Arena.UnitVec(Arena.Start + new Vec(10 * MathF.Cos(t), 7 * MathF.Sin(t)) - a.Hero)));
        if (!muted) audio.Tick(a);
        MoveCamera();
    }
}

