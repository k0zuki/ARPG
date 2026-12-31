using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Text.Json;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    record Icon(int[] Rect);
    record Index(Dictionary<string, Icon> Supports);
    record SpriteCell(int[] Rect, int[] Origin);
    record Clip(float Duration, SpriteCell[] Frames);
    record BookFx(Dictionary<string, Clip> Clips);
    // One plant, stone or landmark. Everything about it is in points of the 1280 × 720 screen, 32 to a tile. Id: its number in the plant sheets, -1 for a landmark.
    record Prop(string Sheet, int Id, Rectangle From, Rectangle Box, bool Flip, float Shade, float Phase, float Foot) { public float Visibility = 1; }
    readonly Dictionary<string, byte[]> opacity = [];
    bool Covers(Prop p, Vec at)
    {
        var b = p.Box;
        if (at.Y >= p.Foot || b.Height < 64) return false;
        int x = Round(at.X), y = Round(at.Y);
        if (x < b.Left - 8 || x >= b.Right + 8 || y - 50 > b.Bottom || y - 18 < b.Top) return false;
        int covered = 0, wide = Picture(p.Sheet).Width; var mask = opacity[p.Sheet];
        for (int i = -8; i <= 8; i += 8) for (int j = 18; j <= 50; j += 8)
            {
                if (!b.Contains(x + i, y - j)) continue;
                int u = (x + i - b.X) * p.From.Width / b.Width, v = (y - j - b.Y) * p.From.Height / b.Height;
                if (p.Flip) u = p.From.Width - 1 - u;
                if (mask[(p.From.Y + v) * wide + p.From.X + u] > 122 && ++covered >= 5) return true;
            }
        return false;
    }
    readonly List<Prop> forest = [], nearby = [];
    readonly Dictionary<string, Texture2D> oakArt = [];
    string[] portraitFiles = null!;
    Index atlas = null!; BookFx vfx = null!;
    Texture2D mapTexture = null!;
    RenderTarget2D field = null!;
    Vec scroll;
    static Rectangle Rect(int[] p) => new(p[0], p[1], p[2], p[3]);
    Texture2D Picture(string key)
    {
        if (!oakArt.TryGetValue(key, out var tex))
        {
            using var file = File.OpenRead(Asset("Oak/" + key + ".png"));
            tex = Texture2D.FromStream(GraphicsDevice, file, DefaultColorProcessors.PremultiplyAlpha);
            oakArt.Add(key, tex);
        }
        return tex;
    }
    void LoadOak()
    {
        TDoc Load<TDoc>(string key) => JsonSerializer.Deserialize<TDoc>(File.ReadAllText(Asset("Oak/" + key + ".json")), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        atlas = Load<Index>("atlas"); vfx = Load<BookFx>("effects");
        figures = Load<FigureBook>("figures");
        if (File.Exists(Asset("Oak/Evolutions/sheets.json"))) joined = Load<JoinedArt>("Evolutions/sheets");
        if (File.Exists(Asset("Oak/Grove/grove.json"))) groveBook = Load<GroveBook>("Grove/grove");
        if (File.Exists(Asset("Oak/Symbols/symbols.json"))) symbols = Load<SymbolBook>("Symbols/symbols").Ids;
        portraitFiles = Directory.GetFiles(Asset("Oak"), "??-*.png").OrderBy(f => f).Select(f => Path.GetFileNameWithoutExtension(f)).ToArray();
        foreach (var k in new[] { "seals", "alder", "timber", "undergrowth", "effects-0" }) Picture(k);
        // Read now, so that no enemy makes the fight stutter when he first appears.
        foreach (var folder in new[] { "Figures", "Signals", "Icons", "Patrons", "Finds", "Effects", "Map", "Moments", "Title", "Frames", "Symbols", "Chart", "Pointer" }) if (Directory.Exists(Asset("Oak/" + folder)))
            foreach (var f in Directory.GetFiles(Asset("Oak/" + folder), "*.png")) Picture(folder + "/" + Path.GetFileNameWithoutExtension(f));
        mapTexture = new(GraphicsDevice, Map.Width, Map.Height);
        mapTexture.SetData(Map.Tiles.SelectMany(row => row.Select(c => c switch
        {
            '1' => new Color(15, 27, 25),
            '2' => new Color(37, 71, 79),
            '3' => new Color(89, 134, 137),
            '4' => Bronze,
            '5' => new Color(54, 48, 36),
            _ => new Color(99, 93, 68)
        })).ToArray());
        field = new(GraphicsDevice, 1280, 720); puddles = new(GraphicsDevice, 1280, 720); litter = new(GraphicsDevice, 1280, 720); flying = new(GraphicsDevice, 1280, 720);
        land = Load<Land>("Map/map"); Settle();
        oakLoaded = true; ReadSettings(); Recall(); LoadLook();
    }
    void UnloadOak() { foreach (var texture in oakArt.Values) texture.Dispose(); mapTexture?.Dispose(); field?.Dispose(); puddles?.Dispose(); litter?.Dispose(); flying?.Dispose(); UnloadLook(); }
    Vec Screen(Vec p) => p * 16 - scroll;
    static float Sin(float v) => MathF.Sin(v);
    static float Cos(float v) => MathF.Cos(v);
    static readonly Color Ice = new(155, 215, 223), Wine = new(147, 42, 30), Warn = new(255, 132, 81);
    record Bird(Vec P, int Start, float Speed, float Rise, float Phase);
    readonly List<Bird> flock = [];
    Random ambience = null!;
    int flyAt, watchAt, watchEnd;
    bool shadow;
    Vec eyes;
    void AmbientStep(Run s)
    {
        int t = s.Tick;
        if (t >= flyAt)
        {
            int side = ambience.Next(2) * 2 - 1;
            var at = camera + new Vec(side < 0 ? 668 : -28, ambience.Next(46, 235));
            int size = ambience.NextDouble() < .55 ? 1 : ambience.Next(2, 6);
            float speed = side * (.88f + ambience.NextSingle() * .65f), rise = ambience.NextSingle() * .25f - .12f;
            for (int i = 0; i < size; i++) flock.Add(new(at + new Vec(0, ambience.Next(-23, 23)), t + i * 20, speed, rise, ambience.NextSingle() * 7));
            flyAt = t + ambience.Next(845, 2260) + (s.Night ? 760 : 0);
        }
        flock.RemoveAll(q => t - q.Start > 900);
        steps.RemoveAll(q => t - q.Start >= 80 || t < q.Start);
        if (s.Moving && t % 18 == 0 && Terrain.Water(s.P)) steps.Add((s.P, t));
        if (t >= watchAt)
        {
            watchAt = t + 290;
            for (int i = 0; i < 80; i++)
            {
                int x = (int)camera.X / 16 + ambience.Next(1, 38), y = (int)camera.Y / 16 + ambience.Next(5, 20);
                if (Terrain.Tile(x, y) != '1' || Terrain.Tile(x, y - 1) != '1' || Dist(s.P, new(x, y)) < 6) continue;
                if (Terrain.Block(x + 3, y) && Terrain.Block(x - 3, y) && Terrain.Block(x, y + 3) && Terrain.Block(x, y - 3)) continue;
                if (x > 22 && x < 178 && y > 20 && y < 113) continue;
                eyes = new(x, y); watchEnd = t + 240; watchAt = t + ambience.Next(2600, 5200); shadow = ambience.Next(2) == 0; break;
            }
        }
    }
    static readonly Color NightAir = new(6, 16, 34), DuskAir = new(170, 77, 32);
    // How thickly the colours of the hour and of the rain lie over the ground.
    (float night, float dusk) Haze(double hour, float dark)
        => ((sky.DayHaze + dark * (sky.NightHaze - sky.DayHaze) + clouds * sky.RainHaze) / 100, .105f * Math.Max(0, 1 - Math.Abs((float)hour - 18) / 2.75f));
    // The same for things that stand on the ground but are drawn after it, such as boxes. Wood and clay are about this bright: 120, 90, 70.
    // Every kind of thing takes on its own share of it, set in figures.json.
    Color Dimmed(Run s, string kind)
    {
        var (night, dusk) = Haze(s.Hour, (float)(1 - s.Sun)); float kept = (1 - night) * (1 - dusk);
        float share = figures.Air[kind];
        float Part(int n, int d, float own) => 1 - share * (1 - Math.Min(1, kept + (n * night * (1 - dusk) + d * dusk) / own));
        return new Color(Part(NightAir.R, DuskAir.R, 120), Part(NightAir.G, DuskAir.G, 90), Part(NightAir.B, DuskAir.B, 70));
    }
    // How near the spirits are, 0 to 1. The edges of the screen close in with them.
    float dread;
    void Woodlands(Run s)
    {
        Grounds(s);
        int tick = s.Tick / 5 * 5; float t = tick / 60f;
        batch.End(); BeginDoubled();
        // Silhouettes sit below the weather, fog and dusk colour pass.
        if (watchEnd > tick)
        {
            var p = Screen(eyes);
            float a = Math.Clamp(Math.Min(watchEnd - tick, 240 - watchEnd + tick) / 64f, 0, 1);
            if (shadow) for (int j = 0; j < 26; j++)
                {
                    float w = j < 8 ? Math.Min(3, 1 + j) : Math.Min(7, 3 + (j - 7) * .8f);
                    int x = (int)p.X + Round(Sin(t * .9f + j * .14f)), y = (int)p.Y - 26 + j;
                    float alpha = .48f * a * Math.Min(1, (26 - j) / 13f);
                    Box(x - (int)w, y, 2 * (int)w, 1, Color.Black * alpha);
                    Box(x - (int)w - 1, y, 2 * (int)w + 2, 1, Color.Black * (alpha * .24f));
                }
            p.Y -= shadow ? 21 : 8;
            if (Math.Abs(watchEnd - tick - 120) > 6) for (int i = -1; i <= 1; i += 2)
                { Glow(p + new Vec(i * 2, 0), 4, Gold * (a * .18f)); Dot(p + new Vec(i * 2, 0), Sand * (.74f * a)); }
        }
        float dark = (float)(1 - s.Sun); var (night, dusk) = Haze(s.Hour, dark);
        Box(0, 0, 640, 360, NightAir * night); Box(0, 0, 640, 360, DuskAir * dusk);
        for (int i = 0; i < 10; i++)
        {
            int u = (int)(i * 137 - scroll.X * .95f + t * 6 + 3200 * 10) % 910 - 183, v = (int)(i * 131 - scroll.Y * .96f + 3000) % 420 - 36;
            batch.Draw(halo, new Rectangle(u - 147, v - 27, 300, 46), Ice * (.08f + .09f * dark));
        }
        batch.End(); Begin(); Fires(s); batch.End(); BeginDoubled();
        // A fire without a drawing of its own.
        for (int n = 0; n < Map.Fires.Length; n++)
        {
            var f = Map.Fires[n]; if (land.Fires.Any(a => a.Replaces == n && Sheet("Map/" + a.File) != null)) continue;
            var p = Screen(new(f[0], f[1])); if (p.X < -40 || p.X > 680 || p.Y < -40 || p.Y > 440) continue;
            float m = f[2];
            Glow(p, 33 * m, new Color(244, 108, 39) * (.30f + .04f * Sin(t * 18)));
            for (int i = 0; i < 7; i++)
            {
                float h = (5 + 3 * Sin(i + 13 * t)) * m;
                Line(p + new Vec(i - 3, 0) * m, p + new Vec(i - 3 + Sin(t * 7 + i), -h), i % 2 == 0 ? new Color(171, 65, 21) : new Color(216, 127, 59), 1.5f);
                float y = (i * 8 + t * 9) % 54;
                Glow(p + new Vec(y * .29f + Sin(i + t) * 3, -y - 5), 8 + y * .22f, Sand * (.15f * (1 - y / 54)));
            }
        }
        foreach (var b in flock)
        {
            int age = tick - b.Start; if (age < 0) continue;
            var p = b.P + new Vec(age * b.Speed, b.Rise * age + 9 * Sin(t * .9f + b.Phase)) - scroll;
            float wing = Sin(t * 2 + b.Phase) > .6f ? -1 : Sin(t * 11 + b.Phase) * 4;
            for (int k = -1; k <= 1; k += 2) { Line(p, p + new Vec(k * 4, wing), Color.Black, 2); Line(p + new Vec(k * 4, wing), p + new Vec(k * 8, wing + 1), Color.Black); }
            Dot(p, Ink, 3);
        }
        if (inspect || s.Tick - s.Wall < 45) foreach (var m in Map.Rims)
            {
                var pos = new Vec(m[0], m[1]); var at = Screen(pos);
                if (at.X < -9 || at.Y < -9 || at.X > 650 || at.Y > 370) continue;
                float a = inspect ? .75f : Math.Max(0, 1 - Dist(pos, s.Contact) / 3) * (1 - (s.Tick - s.Wall) / 45f);
                if (a > 0) Line(at, Screen(new(m[2], m[3])), (m[4] == 2 ? Ice : Gold) * a);
            }
        batch.End(); Begin();
    }
    void Weather(Run s)
    {
        if (s.Rain)
        {
            for (int j = 0; j < 225; j++)
            {
                Vec p = new((j * 373 + 72000 - s.Tick * 2) % 680 - 10, (j * 179 + s.Tick * (5 + j % 3)) % 390 - 18);
                Line(p, p + new Vec(-3, 9), Ice * (.15f + .045f * (j % 3)));
            }
            if (flashes)
            {
                int f = s.Tick % 6720 - 2880; if (f >= 0 && f < 20) Box(0, 0, 640, 360, Ice * (.24f * (1 - f / 20f)));
            }
        }
        batch.End(); Rays(s); BeginDoubled();
        batch.Draw(vignette, Vector2.Zero, Color.White * (1 - sky.ClearEdges / 100 * Bright(s)));
        if (!pausedOak && s.Mode == State.Fight) dread += ((s.Mobs.Any(e => e.Alive && e.D.Faction == "night" && Dist(e.P, s.P) < 16) ? 1 : 0) - dread) * .03f;
        if (dread > .02f) batch.Draw(vignette, Vector2.Zero, Color.White * (dread * .85f));
        if (s.Hurt > s.Tick) Box(0, 0, 640, 360, Red * ((s.Hurt - s.Tick) * .013f * (s.Mode == State.Lost ? Math.Clamp(1 - (clock - fell) / 30f, 0, 1) : 1)));
    }
}

