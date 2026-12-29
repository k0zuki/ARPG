using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// The page the game opens with, the two sound sliders, and the settings that belong to the player's computer and not to the progress.
public sealed partial class CrossingGame
{
    sealed class Settings
    {
        // 0 to 100. 100 is the loudness every sound and piece was made for.
        public int Music { get; set; } = 100;
        public int Effects { get; set; } = 85;
        // 0 in the files of the first build with this page, where the effects began at 100.
        public int Edition { get; set; }
        public bool Flashes { get; set; } = true;
        public bool Fullscreen { get; set; }
        // The look that lies over the forest: firelight and woven linen.
        public bool Look { get; set; } = true;
    }
    static readonly string settingsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VelnioNesti", "settings.json");
    Settings settings = new();
    // Pictures and checks neither read nor write the settings of whoever runs them.
    bool Private => capture != null || args.Contains("--oak-check");
    void ReadSettings()
    {
        if (!Private && File.Exists(settingsFile))
            try
            {
                settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(settingsFile)) ?? new();
                if (settings.Edition == 0 && settings.Effects == 100) settings.Effects = 85;
                settings.Music = Math.Clamp(settings.Music, 0, 100); settings.Effects = Math.Clamp(settings.Effects, 0, 100);
            }
            catch (Exception) { settings = new(); }
        flashes = settings.Flashes; ApplyVolume();
        if (settings.Fullscreen && !Private) { wasFull = true; display.IsFullScreen = true; display.ApplyChanges(); }
    }
    void KeepSettings()
    {
        settings.Flashes = flashes; settings.Fullscreen = wasFull; settings.Edition = 1;
        if (Private) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(settingsFile)!);
            File.WriteAllText(settingsFile, JsonSerializer.Serialize(settings));
        }
        catch (Exception) { warning = "Could not save the settings. They last until exit."; }
    }
    // Squared, because half of a slider should also sound like half.
    static float Loudness(int slider) => slider * slider / 10000f;
    void ApplyVolume() { audio.Gain = Loudness(settings.Effects); if (music != null) music.Gain = Loudness(settings.Music); }

    void SwitchLook() { settings.Look = !settings.Look; KeepSettings(); }

    // The corner with the two sliders, and the switch of the look below them. The title page and the pause show it at the same place.
    static readonly Rectangle SoundCorner = new(990, 574, 250, 116), LookRow = new(1000, 656, 230, 28);
    const int RailLeft = 1072, RailLength = 106;
    static int RailY(int j) => SoundCorner.Y + 26 + j * 32;
    static Rectangle Rail(int j) => new(RailLeft - 12, RailY(j) - 14, RailLength + 24, 28);
    // The slider the mouse holds now, or -1.
    int grip = -1;
    void SetVolume(int j, int value)
    {
        value = Math.Clamp(value, 0, 100);
        if (j == 0) settings.Music = value; else settings.Effects = value;
        ApplyVolume();
    }
    int Volume(int j) => j == 0 ? settings.Music : settings.Effects;
    void Nudge(int j, int steps) { if (steps == 0) return; SetVolume(j, Volume(j) + steps * 5); LetGo(j); }
    // A sound shows how loud the effects are now. The music is heard anyway.
    void LetGo(int j) { KeepSettings(); if (!muted) audio.Cue(j == 1 && !audio.Knows("menu-click") ? "choose" : "menu-click"); }
    // True while the mouse is busy with a slider, so that the page under it does nothing.
    bool SoundInput(bool held, bool click)
    {
        foreach (var r in new[] { Rail(0), Rail(1), LookRow }) if (r.Contains(pointerX, pointerY)) { under = r; if (click) gesture = 2; }
        reaching |= grip >= 0 || Rail(0).Contains(pointerX, pointerY) || Rail(1).Contains(pointerX, pointerY) || LookRow.Contains(pointerX, pointerY);
        if (click) for (int j = 0; j < 2; j++) if (Rail(j).Contains(pointerX, pointerY)) { grip = j; if (muted && audio.Enabled) muted = false; }
        if (click && LookRow.Contains(pointerX, pointerY)) SwitchLook();
        if (grip < 0) return click && SoundCorner.Contains(pointerX, pointerY);
        if (held) SetVolume(grip, (int)MathF.Round((pointerX - RailLeft) * 20f / RailLength) * 5);
        else { LetGo(grip); grip = -1; }
        return true;
    }
    void SoundPanel(int focus = -1)
    {
        var r = SoundCorner; if (!Framed("panel", r, 24)) { Box(r.X, r.Y, r.Width, r.Height, Ink * .82f); Border(r, Bronze); }
        for (int j = 0; j < 2; j++)
        {
            int y = RailY(j), at = RailLeft + RailLength * Volume(j) / 100; bool hot = grip == j || focus == j || grip < 0 && Rail(j).Contains(pointerX, pointerY);
            Text(j == 0 ? "Music" : "Effects", r.X + 16, y, 0, hot ? Paper : Sand);
            Box(RailLeft, y - 1, RailLength, 3, Bronze * .75f); Box(RailLeft, y - 1, at - RailLeft, 3, muted ? Fog : Gold);
            for (int i = 0; i < 3; i++) Box(RailLeft + RailLength * i / 2, y - 4, 1, 9, Bronze);
            if (Sheet("Frames/knob") is { } knob) batch.Draw(knob, new Rectangle(at - 12, y - 12, 24, 24), muted ? Fog : hot ? Color.White : new Color(225, 225, 225));
            else { Diamond(new(at, y), 5, muted ? Fog : Gold, 5); Diamond(new(at, y), 9, hot ? Paper : muted ? Fog : Gold, 1); }
            Text(muted ? "off" : Volume(j).ToString(), r.Right - 13, y, 0, Fog, 2);
        }
        bool over = focus == 2 || LookRow.Contains(pointerX, pointerY); int row = LookRow.Center.Y;
        Text("Firelight look", r.X + 16, row, 0, over ? Paper : Sand); Text("L", RailLeft + 44, row, 0, Fog, 1);
        Diamond(new(r.Right - 52, row), 7, over ? Paper : settings.Look ? Gold : Bronze, 1); if (settings.Look) Diamond(new(r.Right - 52, row), 4, Gold, 4);
        Text(settings.Look ? "on" : "off", r.Right - 13, row, 0, settings.Look ? Gold : Fog, 2);
    }

    // The title page comes before the heroes. Whatever is opened from it leads back to it.
    bool title = true; int entry;
    static readonly string[] Entries = ["Into the forest", "Build trials", "Sacred grove", "Skill smithy", "Field guide", "Quit"];
    static readonly string[] Shortcuts = ["", "B", "T", "E", "J", ""];
    static Rectangle EntryRow(int j) => new(60, 282 + j * 46, 340, 40);
    string EntryNote(int j) => j switch
    {
        0 => "Choose a hero and walk",
        1 => $"{Plan.Builds.Length} finished builds to try out",
        2 => Points > memory.Learned.Count ? $"{Points - memory.Learned.Count} {(Points - memory.Learned.Count == 1 ? "point" : "points")} to place" : $"{memory.Learned.Count} of {Grove.Web.Points} steps learned",
        3 => FormattableString.Invariant($"{memory.Amber:N0} amber to spend"),
        4 => "Every enemy, weapon and support",
        5 => "The ferry waits",
        8 => "Firelight and woven linen over the forest",
        _ => "Left and right change the loudness"
    };
    void Enter(int j)
    {
        entry = j;
        switch (j)
        {
            case 0: title = examples = false; break;
            case 1: title = false; examples = true; break;
            case 2: grove = true; step = memory.Gate; break;
            case 3: grove = smithy = true; step = memory.Gate; break;
            case 4: journal = true; break;
            case 5: Exit(); break;
        }
    }
    void TitleInput(int vert, int delta, bool ok, bool back, bool click, Func<Keys, bool> tap)
    {
        // The two sliders and the switch follow the list, so that keys and a gamepad reach them too.
        if (delta != 0 && vert == 0 && entry < Entries.Length) gesture = 0;
        int places = Entries.Length + 3; entry = Cycle(entry + vert, places);
        if (entry == places - 1) { if (delta != 0 || ok) SwitchLook(); }
        else if (entry >= Entries.Length) Nudge(entry - Entries.Length, delta);
        bool moved = pointerX != hoverX || pointerY != hoverY; hoverX = pointerX; hoverY = pointerY;
        for (int j = 0; j < Entries.Length; j++) if (EntryRow(j).Contains(pointerX, pointerY))
            {
                reaching = true; under = EntryRow(j); if (click) gesture = 2; if (moved || click) entry = j;
                if (click) { Enter(j); return; }
            }
        for (int j = 0; j < Shortcuts.Length; j++) if (Shortcuts[j] != "" && tap(Enum.Parse<Keys>(Shortcuts[j]))) { Enter(j); return; }
        // Escape only points at the way out. A second press takes it.
        if (back) { if (entry == Entries.Length - 1) Exit(); else entry = Entries.Length - 1; return; }
        if ((ok || tap(Keys.Space)) && entry < Entries.Length) Enter(entry);
    }
    // What the duck on the helmet does: 0 looks ahead, 1 looks aside, 2 shakes off the rain, 3 sleeps. One round takes 40 seconds.
    static int DuckPose(int tick)
    {
        int t = tick % 2400;
        return t is >= 300 and < 420 or >= 1000 and < 1090 or >= 2200 and < 2290 ? 1 : t is >= 640 and < 700 or >= 1900 and < 1950 ? t / 8 % 2 * 2 : t is >= 1240 and < 1900 ? 3 : 0;
    }
    void TitlePage()
    {
        batch.End(); batch.Begin(samplerState: SamplerState.LinearClamp);
        if (Sheet("Title/back") is { } back)
        {
            // The painting lies in layers. The boat rises and sinks, and the reeds in front sway against the rest.
            void Layer(Texture2D art, float x, float y, float grow = 1)
            {
                float z = 1280f / art.Width * grow;
                batch.Draw(art, new Vector2(640 - art.Width * z / 2 + x, 360 - art.Height * z / 2 + y), null, Color.White, 0, Vector2.Zero, z, SpriteEffects.None, 0);
            }
            Layer(back, 0, 0);
            float swell = 3 * Sin(clock * .022f);
            if (Sheet("Title/boat") is { } boat) Layer(boat, 0, swell);
            if (Sheet("Title/duck") is { } duck) batch.Draw(duck, new Vector2(780, 116 + swell), new Rectangle(80 * DuckPose(clock), 0, 80, 68), Color.White);
            if (Sheet("Title/front") is { } front) Layer(front, 5 * Sin(clock * .013f), 0, 1.02f);
        }
        else
        {
            // The painting of the old crossing, moved aside for the list. Its left edge is mirrored into the free space.
            int free = 250, cut = ferry.Width * free / 1280;
            batch.Draw(ferry, new Rectangle(free, 0, 1280, 720), Color.White);
            batch.Draw(ferry, new Rectangle(0, 0, free, 720), new Rectangle(0, 0, cut, ferry.Height), Color.White, 0, Vector2.Zero, SpriteEffects.FlipHorizontally, 0);
        }
        batch.End(); Begin();
        // ChatGPT's painting leaves room for the list. The old one needs more shade under it.
        bool roomy = Sheet("Title/back") != null; int shade = roomy ? 480 : 760; float deep = roomy ? .7f : .96f;
        for (int i = 0; i < shade; i += 4) Box(i, 0, 4, 720, Ink * (deep * Math.Clamp((shade - i) / (shade * .55f), 0, 1)));
        for (int i = 560; i < 720; i += 4) Box(0, i, 1280, 4, Ink * ((roomy ? .5f : .75f) * (i - 560) / 160f));
        for (int j = 0; j < 110; j++) { Vec p = new((j * 471 + 100000 - clock % 60000) % 1280, (j * 153 + clock * (5 + j % 3)) % 740 - 12); Line(p, p + new Vec(-4, 12), Sand * .13f); }

        Label("Žemaitija   /   1259", 74, 64, Gold);
        if (Sheet("Title/lettering") is { } name) batch.Draw(name, new Vector2(64, 92), Color.White);
        else { Text("VELNIO", 68, 128, 5, Paper, 0, 4); Text("NEŠTI", 68, 204, 5, Paper, 0, 4); }
        Rule(74, 250, 330);
        for (int j = 0; j < Entries.Length; j++)
        {
            var r = EntryRow(j); bool on = j == entry;
            if (on)
            {
                if (!Framed("panel-chosen", new(r.X - 7, r.Y - 5, r.Width + 15, r.Height + 10), 24))
                {
                    for (int i = 0; i < r.Width; i += 4) Box(r.X + i, r.Y, 4, r.Height, Gold * (.2f * (1 - i / (float)r.Width)));
                    Box(r.X, r.Y, 3, r.Height, Gold);
                }
                Diamond(new(78, r.Center.Y), 5, Gold, 2);
            }
            Text(Entries[j], on ? 96 : 74, r.Center.Y, 3, on ? Gold : Paper);
            Text(Shortcuts[j], 388, r.Center.Y, 0, Fog, 2);
        }
        if (warning != "") Wrap(warning, 74, 594, 480, 1, Warn, 23); else Text(EntryNote(entry), 74, 594, 1, Sand);
        SoundPanel(entry - Entries.Length);
        Hints(74, 690, 0, ("F11   Fullscreen", Keys.F11), ("F   Lightning flash " + (flashes ? "on" : "off"), Keys.F), ("M   Sound " + (muted ? "off" : "on"), Keys.M));
        // The licence of the music asks for this credit. All pieces are listed in THIRD-PARTY.txt.
        if (music?.Playing is { } piece) Text($"Music    {piece.Name}    ·    {piece.By}    ·    CC BY 4.0", 1240, 40, 0, Fog, 2);
    }

    // A drawn frame around a panel or a button. The corners stay as drawn, the edges repeat between them, the middle is stretched.
    // Small places show only the outer part of the corners. False when the picture is missing.
    bool Framed(string key, Rectangle r, int corner)
    {
        if (classic || Sheet("Frames/" + key) is not { } art) return false;
        int c = Math.Min(corner, Math.Min(r.Width, r.Height) / 2), w = art.Width, h = art.Height, wide = w - 2 * corner, high = h - 2 * corner;
        void Piece(int x, int y, int a, int b, int sx, int sy, int sw, int sh) { if (a > 0 && b > 0) batch.Draw(art, new Rectangle(x, y, a, b), new Rectangle(sx, sy, sw, sh), Color.White); }
        Piece(r.X + c, r.Y + c, r.Width - 2 * c, r.Height - 2 * c, corner, corner, wide, high);
        for (int x = r.X + c; x < r.Right - c; x += wide) { int n = Math.Min(wide, r.Right - c - x); Piece(x, r.Y, n, c, corner, 0, n, c); Piece(x, r.Bottom - c, n, c, corner, h - c, n, c); }
        for (int y = r.Y + c; y < r.Bottom - c; y += high) { int n = Math.Min(high, r.Bottom - c - y); Piece(r.X, y, c, n, 0, corner, c, n); Piece(r.Right - c, y, c, n, w - c, corner, c, n); }
        Piece(r.X, r.Y, c, c, 0, 0, c, c); Piece(r.Right - c, r.Y, c, c, w - c, 0, c, c);
        Piece(r.X, r.Bottom - c, c, c, 0, h - c, c, c); Piece(r.Right - c, r.Bottom - c, c, c, w - c, h - c, c, c);
        return true;
    }
}
