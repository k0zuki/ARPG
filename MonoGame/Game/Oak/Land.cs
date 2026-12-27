using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// The land around Skuodas: ground, water, trees, landmarks and fires. Pictures and places come from Tools/map.py, in points of the
// 1280 × 720 screen. Where one can walk is decided only by scene.json.
public sealed partial class CrossingGame
{
    record Placed(string File, int X, int Y);
    record Water(Placed Bed, Placed Bank, string Current, int[] Cell, int[][] Bands, int[][] Rain);
    record Landmark(string File, int X, int Y, int Foot);
    record Flame(string File, int Replaces, int X, int Y, int[] Cell, int[] Anchor, bool Wet, float[][] Glows, float[] Gain);
    record Fall(int Life, float[][] Paths);
    record Smoke(string File, int X, int Y, int[] Size, int[] Cell);
    record Flag(string File, int X, int Y, string Parent, int[] Cell, int[] Anchor);
    record Land(Placed[] Ground, Water[] Water, Placed[] Beds, Placed[] Details, float[][] Contacts, Landmark[] Props, Flame[] Fires, Fall[] Leaves, float[][] Glints, Smoke Plume, Flag Pennon, float[][] Plants);
    Land land = null!;
    // Rings in the shallows where the hero stepped.
    readonly List<(Vec P, int Start)> steps = [];

    void Settle()
    {
        foreach (var r in land.Plants)
        {
            int id = (int)r[0]; var a = Map.Boxes[id];
            forest.Add(new(id < 6 ? "alder" : id < 12 ? "timber" : "undergrowth", id, new((int)a[0] + id % 3 * 512, (int)a[1] + id % 6 / 3 * 512, (int)a[2], (int)a[3]),
                new((int)r[2], (int)r[3], (int)r[4], (int)r[5]), r[6] > 0, Math.Min(1, r[7]), forest.Count * 2.39f, r[1]));
        }
        foreach (var p in land.Props) if (Sheet("Map/" + p.File) is { } art)
                forest.Add(new("Map/" + p.File, -1, art.Bounds, new(p.X, p.Y, art.Width, art.Height), false, 1, 0, p.Foot));
        forest.Sort((a, b) => a.Foot.CompareTo(b.Foot));
        foreach (var key in forest.Select(p => p.Sheet).Distinct())
        {
            var art = Picture(key); var data = new Color[art.Width * art.Height]; art.GetData(data);
            opacity[key] = Array.ConvertAll(data, c => c.A);
        }
    }
    Rectangle View => new(2 * (int)scroll.X, 2 * (int)scroll.Y, 1280, 720);
    void Lay(Placed p)
    {
        var view = View;
        if (Sheet("Map/" + p.File) is { } art && new Rectangle(p.X, p.Y, art.Width, art.Height).Intersects(view)) batch.Draw(art, new Vector2(p.X - view.X, p.Y - view.Y), Color.White);
    }
    // One cell of a moving sheet, read from left to right and then down. Width: draw only its first points.
    void Moving(string file, int[] cell, int index, Vec at, Vec anchor, float alpha = 1, float angle = 0, int width = 0)
    {
        if (at.X < -300 || at.Y < -300 || at.X > 1580 || at.Y > 1020 || Sheet("Map/" + file) is not { } art) return;
        int columns = art.Width / cell[0];
        batch.Draw(art, new Vector2(MathF.Round(at.X), MathF.Round(at.Y)), new Rectangle(index % columns * cell[0], index / columns * cell[1], width > 0 ? Math.Min(width, cell[0]) : cell[0], cell[1]),
            Color.White * alpha, angle, new Vector2(anchor.X, anchor.Y), 1, SpriteEffects.None, 0);
    }
    static readonly int[] RippleCell = [32, 16], FootCell = [80, 32], GlintCell = [26, 48], LeafCell = [10, 8];
    // Draws a tree, stone or landmark where it stands on the screen.
    void Plant(Prop p, Color tint, int tick)
    {
        var b = p.Box; var view = View; float t = tick / 5 * 5 / 60f;
        if (p.Id < 0)
        {
            batch.Draw(Picture(p.Sheet), new Vector2(b.X - view.X, b.Y - view.Y), tint);
            var flag = land.Pennon;
            if (p.Sheet == "Map/" + flag.Parent) Moving(flag.File, flag.Cell, tick / 5 % 32, new(flag.X - view.X, flag.Y - view.Y), new(flag.Anchor[0], flag.Anchor[1]), tint.A / 255f);
            return;
        }
        float sway = p.Id <= 4 ? .012f * Sin(t * 1.65f + p.Phase) + .009f * Sin(t * .77f) : 0;
        b.Offset(b.Width / 2 - view.X, Round(.94 * b.Height) - view.Y);
        batch.Draw(Picture(p.Sheet), b, p.From, tint, sway, new Vector2(p.From.Width * .5f, p.From.Height * .94f), p.Flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
    }
    void Grounds(Run s)
    {
        var view = View; var corner = new Vec(view.X, view.Y); int beat = s.Tick / 5;
        foreach (var g in land.Ground)
        {
            // Without its picture a piece of ground shows the colours of the small map.
            if (Sheet("Map/" + g.File) != null) Lay(g);
            else if (new Rectangle(g.X, g.Y, 1280, 1088).Intersects(view)) batch.Draw(mapTexture, new Rectangle(g.X - view.X, g.Y - view.Y, 1280, 1088), new Rectangle(g.X / 32, g.Y / 32, 40, 34), Color.White);
        }
        void Drop(float x, float y, int phase, float alpha = 1)
        {
            int frame = (beat + phase) % (phase % 3 == 0 ? 24 : 48);
            if (frame < 12) Moving("rain-ripple", RippleCell, frame, new Vec(x, y) - corner, new(16, 8), alpha);
        }
        foreach (var w in land.Water)
        {
            Lay(w.Bed);
            if (Sheet("Map/" + w.Current) is { } current)
            {
                int cell = beat % 24, left = cell % 6 * w.Cell[0], top = cell / 6 * w.Cell[1];
                foreach (var b in w.Bands) if (new Rectangle(b[4], b[5], b[2], b[3]).Intersects(view))
                        batch.Draw(current, new Vector2(b[4] - view.X, b[5] - view.Y), new Rectangle(left + b[0], top + b[1], b[2], b[3]), Color.White);
            }
            if (s.Rain) foreach (var r in w.Rain) if (view.Contains(r[0], r[1])) Drop(r[0], r[1], r[2]);
            foreach (var (p, start) in steps) Moving("foot-ripple", FootCell, Math.Clamp((s.Tick - start) / 5, 0, 15), p * 32 - corner, new(40, 16));
            Lay(w.Bank);
        }
        foreach (var bed in land.Beds) Lay(bed);
        foreach (var g in land.Glints) if (view.Contains(g[0], g[1]))
            {
                Moving("burnt-cottage-glint", GlintCell, (beat + (int)g[2]) % 48, new Vec(g[0], g[1]) - corner, new(2, 3), g[4], 0, (int)g[3] + 2);
                if (s.Rain) Drop(g[0], g[1], (int)g[2], .79f);
            }
        nearby.Clear();
        foreach (var p in forest) if (p.Box.Intersects(view))
            {
                nearby.Add(p); var b = p.Box; int w = b.Width;
                if (p.Id >= 0) batch.Draw(halo, new Rectangle(b.X - view.X - w / 3, b.Y - view.Y + b.Height * 8 / 10, w * 2, w / 3), new Color(4, 12, 15) * .64f);
            }
        foreach (var c in land.Contacts)
        {
            var at = new Vec(c[0], c[1]) - corner; if (at.X < -300 || at.Y < -200 || at.X > 1580 || at.Y > 920) continue;
            batch.Draw(halo, new Vector2(at.X, at.Y), null, new Color(4, 12, 15) * c[4], c[5], new Vector2(48, 48), new Vector2(c[2] / 96, c[3] / 96), SpriteEffects.None, 0);
        }
        foreach (var g in land.Details) Lay(g);
        foreach (var p in nearby)
        {
            // Only the hero makes a tree fade. Enemies stay half hidden behind it.
            float target = Covers(p, s.P * 32) ? .58f : 1;
            if (!pausedOak && s.Mode == State.Fight) p.Visibility += (target - p.Visibility) * .16f;
            Plant(p, new Color(p.Shade, p.Shade, p.Shade) * p.Visibility, s.Tick);
        }
        foreach (var f in land.Leaves) for (int i = 0; i < f.Paths.Length; i++)
            {
                var p = f.Paths[i]; float a = (beat + p[0]) % f.Life / f.Life;
                var at = new Vec(p[1] + p[2] * a + 18 * Sin(i + 11 * a), p[3] + 240 * a + 6 * Sin(i + 17 * a)) - corner;
                int turn = (int)MathF.Round((i + 14 * a) / MathF.Tau * 8) % 8;
                Moving("split-oak-leaf", LeafCell, turn + 8 * (int)p[4], at, new(2, 3), .79f * MathF.Pow(Math.Max(0, Sin(MathF.PI * a)), 1.74f));
            }
    }
    // Smoke, firelight and flames, over the colours of the hour.
    void Fires(Run s)
    {
        var view = View; int beat = s.Tick / 5; var m = land.Plume;
        if (new Rectangle(m.X, m.Y, m.Size[0], m.Size[1]).Intersects(view) && Sheet("Map/" + m.File) is { } smoke)
        {
            int cell = beat % 48; batch.End(); batch.Begin(samplerState: SamplerState.LinearClamp);
            batch.Draw(smoke, new Rectangle(m.X - view.X, m.Y - view.Y, m.Size[0], m.Size[1]), new Rectangle(cell % 8 * m.Cell[0], cell / 8 * m.Cell[1], m.Cell[0], m.Cell[1]), Color.White);
            batch.End(); Begin();
        }
        foreach (var f in land.Fires)
        {
            var at = new Vec(f.X - view.X, f.Y - view.Y); if (at.X < -200 || at.Y < -200 || at.X > 1480 || at.Y > 920) continue;
            float light = f.Gain.Length == 0 ? 0 : f.Gain[beat % 24] * (1.11f - .18f * (float)s.Sun) * (s.Rain ? .79f : 1);
            foreach (var g in f.Glows)
                batch.Draw(halo, new Rectangle((int)(g[0] - g[2]) - view.X, (int)(g[1] - g[3]) - view.Y, (int)(2 * g[2]), (int)(2 * g[3])), new Color((int)g[4], (int)g[5], (int)g[6]) * Math.Min(1, g[7] * light));
            Moving(f.File, f.Cell, beat % 24 + (s.Rain && f.Wet ? 24 : 0), at, new(f.Anchor[0], f.Anchor[1]));
        }
    }
}
