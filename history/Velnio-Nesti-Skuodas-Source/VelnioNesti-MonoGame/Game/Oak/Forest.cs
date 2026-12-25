using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Text.Json;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    record Icon(int[] Rect, int[] Grip, float Angle);
    record Actor(int Row, int[][] Hand);
    record Index(Dictionary<string, Icon> Weapons, Dictionary<string, Icon> Supports, Dictionary<string, Actor> Actors);
    record FoeIcon(string Id, int[] Source);
    record SpriteCell(int[] Rect, int[] Origin);
    record Clip(float Duration, SpriteCell[] Frames);
    record BookFx(Dictionary<string, Clip> Clips);
    record Prop(int Id, Rectangle From, Rectangle Box, bool Flip, float Shade, float Phase);
    readonly List<Prop> forest = [], nearby = [];
    readonly Dictionary<string, Texture2D> oakArt = [];
    readonly Dictionary<string, Rectangle> enemyArt = [];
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
            if (key is "alder" or "timber" or "undergrowth" or "effects-0" or "levies" or "command" or "night" or "plague")
            {
                Color[] data = new Color[tex.Width * tex.Height]; tex.GetData(data);
                for (int j = 0; j < data.Length; j++) if (data[j].A < 255) data[j] = Color.FromNonPremultiplied(data[j].ToVector4());
                tex.SetData(data);
            }
            oakArt.Add(key, tex);
        }
        return tex;
    }
    void LoadOak()
    {
        TDoc Load<TDoc>(string key) => JsonSerializer.Deserialize<TDoc>(File.ReadAllText(Asset("Oak/" + key + ".json")), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        atlas = Load<Index>("atlas"); vfx = Load<BookFx>("effects");
        foreach (var f in Load<FoeIcon[]>("foes")) enemyArt[f.Id] = Rect(f.Source);
        portraitFiles = Directory.GetFiles(Asset("Oak"), "??-*.png").OrderBy(f => f).Select(f => Path.GetFileNameWithoutExtension(f)).ToArray();
        foreach (var k in new[] { "actors", "weapons", "seals", "units", "vaidilute", "floor", "alder", "timber", "undergrowth", "effects-0" }) Picture(k);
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
                new(Round(p[1] * 16 - w * (flip ? 1 - a[4] : a[4])), Round(p[2] * 16 - h * a[5]), w, h), flip, p[5], forest.Count * 2.39f));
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
        int tick = s.Tick / 5 * 5;
        float t = tick / 60f;
        foreach (var p in nearby)
        {
            var b = p.Box; b.Offset(-view.X, -view.Y);
            bool hide = b.Contains(P(Screen(s.P) - new Vec(0, 12)).ToPoint()) || b.Height > 36 && s.Mobs.Any(e => b.Contains(P(Screen(e.P) - new Vec(0, 11)).ToPoint()));
            var tint = Color.White * (p.Shade * (hide ? .31f : 1));
            var tex = Picture(p.Id < 6 ? "alder" : p.Id < 12 ? "timber" : "undergrowth");
            var flip = p.Flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            float sway = p.Id <= 4 ? .012f * Sin(t * 1.65f + p.Phase) + .009f * Sin(t * .77f) : 0;
            var center = new Vector2(p.From.Width * .5f, p.From.Height * .94f);
            b.Offset(b.Width / 2, Round(.94 * b.Height));
            batch.Draw(tex, b, p.From, tint, sway, center, flip, 0);
            if (p.Id == 0 && !hide)
            {
                for (int j = 0; j < 20; j++) for (int k = 0; k < 2; k++)
                        Box(b.X + 37 + k * 5 + Round(Sin(t * 3 - j * .17f + k) * j * .13f), b.Y - 74 + j, 2, 1, k == 0 ? Wine : Sand);
            }
        }
        batch.End(); Begin();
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
        if (watchEnd > tick)
        {
            var p = Screen(eyes);
            float a = Math.Clamp(Math.Min(watchEnd - tick, 240 - watchEnd + tick) / 36f, 0, 1);
            if (shadow) for (int j = 0; j < 25; j++) { int w = j < 7 ? 3 : j < 14 ? 6 : 5; Box((int)p.X - w, (int)p.Y - 25 + j, 2 * w, 1, new Color(4, 10, 12) * (.86f * a)); }
            p.Y -= shadow ? 21 : 8;
            if (Math.Abs(watchEnd - tick - 120) > 6) for (int i = -1; i <= 1; i += 2) { Glow(p + new Vec(i * 2, 0), 5, Gold * (a * .3f)); Dot(p + new Vec(i * 2, 0), Paper * a); }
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
        if (s.Hurt > s.Tick) Box(0, 0, 640, 360, Red * ((s.Hurt - s.Tick) * .013f));
    }
}
