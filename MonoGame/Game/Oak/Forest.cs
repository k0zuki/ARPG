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
    record Prop(int Id, Rectangle From, Rectangle Box, bool Flip, float Shade, float Phase, float Foot) { public float Visibility = 1; }
    readonly Dictionary<Texture2D, byte[]> opacity = [];
    static bool Covers(Prop p, Rectangle b, Texture2D sheet, byte[] mask, Vec at)
    {
        if (at.Y >= p.Foot || b.Height < 32) return false;
        int x = Round(at.X), y = Round(at.Y);
        if (x < b.Left - 4 || x >= b.Right + 4 || y - 25 > b.Bottom || y - 9 < b.Top) return false;
        int covered = 0;
        for (int i = -4; i <= 4; i += 4) for (int j = 9; j <= 25; j += 4)
            {
                if (!b.Contains(x + i, y - j)) continue;
                int u = (x + i - b.X) * p.From.Width / b.Width, v = (y - j - b.Y) * p.From.Height / b.Height;
                if (p.Flip) u = p.From.Width - 1 - u;
                if (mask[(p.From.Y + v) * sheet.Width + p.From.X + u] > 122 && ++covered >= 5) return true;
            }
        return false;
    }
    readonly List<Prop> forest = [], nearby = [];
    readonly Dictionary<string, Texture2D> oakArt = [];
    string[] portraitFiles = null!;
    Index atlas = null!; BookFx vfx = null!;
    Texture2D mapTexture = null!;
    Vec scroll;
    static Rectangle Rect(int[] p) => new(p[0], p[1], p[2], p[3]);
    Texture2D Picture(string key)
    {
        if (!oakArt.TryGetValue(key, out var tex))
        {
            tex = Read("Oak/" + key + ".png");
            if (key is "alder" or "timber" or "undergrowth" or "effects-0" or "levies" or "command" or "night" or "plague" || key.StartsWith("Signals/") || key.StartsWith("Finds/"))
            {
                Color[] data = new Color[tex.Width * tex.Height]; tex.GetData(data);
                for (int j = 0; j < data.Length; j++) if (data[j].A < 255) data[j] = Color.FromNonPremultiplied(data[j].ToVector4());
                tex.SetData(data);
                if (key is "alder" or "timber" or "undergrowth") opacity.Add(tex, Array.ConvertAll(data, c => c.A));
            }
            oakArt.Add(key, tex);
        }
        return tex;
    }
    void LoadOak()
    {
        TDoc Load<TDoc>(string key) => JsonSerializer.Deserialize<TDoc>(File.ReadAllText(Asset("Oak/" + key + ".json")), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        atlas = Load<Index>("atlas"); vfx = Load<BookFx>("effects");
        figures = Load<FigureBook>("figures");
        portraitFiles = Directory.GetFiles(Asset("Oak"), "??-*.png").OrderBy(f => f).Select(f => Path.GetFileNameWithoutExtension(f)).ToArray();
        foreach (var k in new[] { "seals", "floor", "alder", "timber", "undergrowth", "effects-0" }) Picture(k);
        // Read now, so that no enemy makes the fight stutter when he first appears.
        foreach (var folder in new[] { "Figures", "Signals", "Icons", "Patrons", "Finds" }) if (Directory.Exists(Asset("Oak/" + folder)))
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
        foreach (var p in Map.Sprites)
        {
            int id = (int)p[0]; var a = Map.Boxes[id]; int w = Round(16 * p[3]), h = Round(w * a[3] / a[2]); bool flip = p[4] > 0;
            forest.Add(new(id, new((int)a[0] + id % 3 * 512, (int)a[1] + id % 6 / 3 * 512, (int)a[2], (int)a[3]),
                new(Round(p[1] * 16 - w * (flip ? 1 - a[4] : a[4])), Round(p[2] * 16 - h * a[5]), w, h), flip, p[5], forest.Count * 2.39f, p[2] * 16));
        }
        oakLoaded = true; Recall();
    }
    void UnloadOak() { foreach (var texture in oakArt.Values) texture.Dispose(); mapTexture?.Dispose(); }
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
    Texture2D Leaves(Prop p) => Picture(p.Id < 6 ? "alder" : p.Id < 12 ? "timber" : "undergrowth");
    // Draws a tree, hut or bush where it stands on the screen, and returns the place of its foot.
    Rectangle Plant(Prop p, Color tint, float t)
    {
        var b = p.Box; b.Offset(-(int)scroll.X, -(int)scroll.Y);
        float sway = p.Id <= 4 ? .012f * Sin(t * 1.65f + p.Phase) + .009f * Sin(t * .77f) : 0;
        b.Offset(b.Width / 2, Round(.94 * b.Height));
        batch.Draw(Leaves(p), b, p.From, tint, sway, new Vector2(p.From.Width * .5f, p.From.Height * .94f), p.Flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        return b;
    }
    // How near the spirits are, 0 to 1. The edges of the screen close in with them.
    float dread;
    void Woodlands(Run s)
    {
        scroll = new Vec(MathF.Round(camera.X), MathF.Round(camera.Y)); var view = new Rectangle((int)scroll.X, (int)scroll.Y, 640, 360);
        batch.Draw(Picture("floor"), new Rectangle(0, 0, 640, 360), view, Color.White);
        nearby.Clear();
        foreach (var p in forest) if (p.Box.Intersects(view))
            {
                nearby.Add(p);
                var b = p.Box; int w = b.Width;
                batch.Draw(halo, new Rectangle(b.X - view.X - w / 3, b.Y - view.Y + b.Height * 8 / 10, w * 2, w / 3), new Color(4, 12, 15) * .64f);
            }
        batch.End(); batch.Begin(samplerState: SamplerState.LinearClamp);
        Verge(view);
        int tick = s.Tick / 5 * 5;
        float t = tick / 60f;
        foreach (var p in nearby)
        {
            var tex = Leaves(p);
            // Only the hero makes a tree fade. Enemies stay half hidden behind it.
            float target = Covers(p, p.Box, tex, opacity[tex], s.P * 16) ? .58f : 1;
            if (!pausedOak && s.Mode == State.Fight) p.Visibility += (target - p.Visibility) * .16f;
            var b = Plant(p, Color.White * (p.Shade * p.Visibility), t);
            if (p.Id == 0)
            {
                for (int j = 0; j < 20; j++) for (int k = 0; k < 2; k++)
                        Box(b.X + 37 + k * 5 + Round(Sin(t * 3 - j * .17f + k) * j * .13f), b.Y - 74 + j, 2, 1, (k == 0 ? Wine : Sand) * p.Visibility);
            }
        }
        batch.End(); Begin();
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
        float dark = (float)(1 - s.Sun);
        Box(0, 0, 640, 360, new Color(8, 21, 43) * (.075f + dark * .48f + (s.Rain ? .08f : 0)));
        Box(0, 0, 640, 360, new Color(170, 77, 32) * (.105f * Math.Max(0, 1 - Math.Abs((float)s.Hour - 18) / 2.75f)));
        for (int i = 0; i < 10; i++)
        {
            int u = (int)(i * 137 - scroll.X * .95f + t * 6 + 3200 * 10) % 910 - 183, v = (int)(i * 131 - scroll.Y * .96f + 3000) % 420 - 36;
            batch.Draw(halo, new Rectangle(u - 147, v - 27, 300, 46), Ice * (.08f + .09f * dark));
        }
        foreach (var f in Map.Fires)
        {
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
    }
    void Verge(Rectangle view)
    {
        // The contour normal always points into the solid side. Offset and vary the brush
        // inside that line so the profile follows collisions without outlining a tile grid.
        foreach (var m in Map.Rims)
        {
            var a = new Vec(m[0] * 16 - view.X, m[1] * 16 - view.Y);
            if (a.X < -24 || a.Y < -24 || a.X > 664 || a.Y > 394) continue;
            var d = new Vec(m[2] - m[0], m[3] - m[1]); var n = Unit(Skuodas.Run.Cross(d));
            int seed = (int)(m[0] * 83 + m[1] * 491);
            if (m[4] == 2)
            {
                if (seed % 4 == 0) Line(a + n * 3, a + d * 9 + n * 3, Ice * .35f);
                continue;
            }
            bool wood = m[4] == 1;
            var at = a + 8 * d + n * ((wood ? 4 : 6) + seed % 4);
            var tex = Picture("undergrowth");
            int id = wood ? (seed % 10) switch { 0 => 16, 1 or 2 => 14, 3 => 12, _ => 17 } : seed % 4 == 0 ? 14 : seed % 3 == 0 ? 15 : 17;
            int width = wood ? 19 + seed % 18 : 10 + seed % 8;
            var src = Map.Boxes[id];
            var dest = new Rectangle((int)at.X - width / 2, (int)at.Y - width / 2, width, width * 2 / 3);
            var crop = new Rectangle((int)src[0] + id % 3 * 512, (int)src[1] + id % 6 / 3 * 512, (int)src[2], (int)src[3]);
            batch.Draw(halo, new Rectangle(dest.X - 3, dest.Y + width / 4, width + 6, width / 2), Ink * .6f);
            batch.Draw(tex, dest, crop, new Color(175, 177, 154) * (wood ? .95f : .85f), 0, Vector2.Zero, seed % 2 == 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
        }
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
        batch.Draw(vignette, Vector2.Zero, Color.White);
        if (!pausedOak && s.Mode == State.Fight) dread += ((s.Mobs.Any(e => e.Alive && e.D.Faction == "night" && Dist(e.P, s.P) < 16) ? 1 : 0) - dread) * .03f;
        if (dread > .02f) batch.Draw(vignette, Vector2.Zero, Color.White * (dread * .85f));
        if (s.Hurt > s.Tick) Box(0, 0, 640, 360, Red * ((s.Hurt - s.Tick) * .013f));
    }
}

