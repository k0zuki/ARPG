using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    static readonly string[][] Finds = [
        ["....oo..","...ojho.","..ojjjo.",".ohhhhhj","jmmmwwjm",".mggwmo.",".mgwmo..","..omo...","...o...."],
        ["...oo..","..oyyo.",".oyhaa.","oyyaao.","oyaaao.","oaamo..",".oao...","..o...."],
        ["...oooooo..","..ojhjjhjo.",".ojhwmhwwjo","ojhwwhwwmmo","omwwwwmmmo.",".ommmmmoo..","..ooooo...."],
        ["..ooooooooooo..",".omwwwwwwwwmmo.",".owhjhhjjhjjwo.",".ommmmmmmmmmmo.","ojhhjjhjjhhhjjo","ommmwmmwmmwmmmo","omwjwmmwmmwjwmo","omwjwmmwmmwjwmo","omwjwmmwmmwjwmo","ojhhhhjjjhhhjjo","ommmmmmmmmmmmmo","omwwjmwmwmjwomo","omwwjmwmwmjwomo",".omwjmwmwmjwmo.",".oowwmwmwmwmoo.","..ooooooooooo.."],
        ["...oooooooo...","..ohhwmmwhho..","..omwwwwwmmo..","...owjjjwmo...","..owhhjjjwmo..",".owhjjwjjwmmo.","owhjwwwwwwwmmo","owjwhwhwhwhwmo","owhwhwhwhwhwmo","owwwwwwwwwmmmo",".omwwwwwwmmmo.",".oowwwwwmmmoo.","..ommmmmmmoo..","...ooooooo...."],
        ["..oooooooooo...",".ojwjwjwjwjjo..","ohhhjhhjhhhhho.","ommmmmmmmmmmmo.","ojhmwmmwmmhjmo.","ojwhwmmwmhjwmo.","ojwmhjwmhjmwmo.","ojwmwhmhjwmwmo.","ojwmwmhjwmjwmo.","ojwmwhmhjwjwmo.","ojmwhwmwhjmwmo.","ojwhjwmwwhmwmo.","ojhjwwmwmwhwmo.","ohhhhhjhhjjjjo.","oooooooooooooo."]
    ];
    // Drawn finds: one row of four, from the smallest amount to the largest. Like the figures they go onto the fine frame. Heap is the stand-in.
    const int FindCell = 64;
    static readonly string[] Boxes = ["barrel", "pot", "crate"];
    // Boxes stand among the figures: a tree or a hut in front covers them, and they are as dark as the ground around them.
    void Chest(Run s, Cache c)
    {
        if (Sheet("Finds/" + Boxes[c.Kind]) is { } box)
            batch.Draw(box, P(Feet(c.P)), new Rectangle(0, 0, FindCell, FindCell), Dimmed(s, "box") * Quiet(c.P), 0, new Vector2(32, 56), 1, SpriteEffects.None, 0);
    }
    // Acorns, amber and bread, each at its own depth in the forest.
    IEnumerable<(float Y, Action Draw)> DrawnFinds(Run s)
    {
        foreach (var d in s.Drops) if (d.Kind is "acorn" or "amber" or "bread" && Sheet("Finds/" + d.Kind) is { } sheet)
            {
                // What was in a box is seen once the box has come apart.
                if (s.Tick - d.Born < 10 && s.Fx.Any(v => v.Id == "splinters" && v.P == d.P)) continue;
                var at = Double(Hop(s, d)); if (at.X < -40 || at.Y < -20 || at.X > 1320 || at.Y > 790) continue;
                yield return (d.P.Y, () =>
                {
                    Shine(d.Kind, d.Kind == "bread" ? 0 : T.Heaps.Size(d.Kind, d.Amount), at, Quiet(d.P));
                    batch.Draw(sheet, P(at), new Rectangle((d.Kind == "bread" ? 0 : T.Heaps.Size(d.Kind, d.Amount)) * FindCell, 0, FindCell, FindCell), Dimmed(s, d.Kind == "bread" ? "box" : "find") * Quiet(d.P), 0, new Vector2(32, 56), 1, SpriteEffects.None, 0);
                });
            }
    }
    // The small sign for acorns or amber beside a number.
    void Purse(int item, Vec at)
    {
        if (Sheet("Finds/" + (item == 0 ? "acorn" : "amber")) is { } sheet) batch.Draw(sheet, P(at), new Rectangle(0, 0, FindCell, FindCell), Color.White, 0, new Vector2(32, 56), 1, SpriteEffects.None, 0);
        else FindIcon(item, at, 2);
    }
    // A drop jumps once when it falls, then rocks gently.
    Vec Hop(Run s, Drop d)
    {
        float age = s.Tick - d.Born, jump = Math.Max(0, 1 - age / 16f);
        return Screen(d.P) - new Vec(0, MathF.Abs(Sin(jump * MathF.PI)) * 7 + 1 + Sin(age * .064f));
    }
    // The light under a drawn find, in points of the fine frame.
    void Shine(string kind, int size, Vec at, float alpha)
    {
        if (size == 3) { Glow(at - new Vec(0, 16), 40, Gold * (.4f * alpha)); Ring(at, 26, Gold * (.7f * alpha), .4f, 22, width: 2); }
        else Glow(at - new Vec(0, 8), 18 + 6 * size, (kind == "acorn" ? Green : Gold) * (.29f * alpha));
    }
    static readonly string[] Crumb = [".oo..", "oyao.", "oaamo", ".ooo."];
    void Heap(string kind, int size, Vec at)
    {
        if (Sheet("Finds/" + kind) != null) return;
        int zoom = size == 3 ? 2 : 1; bool acorn = kind == "acorn";
        if (size == 3) { Glow(at - new Vec(0, 8), 20, Gold * .4f); Ring(at, 13, Gold * .7f, .4f, 22); }
        else Glow(at - new Vec(0, 4), 9 + 3 * size, (acorn ? Green : Gold) * .29f);
        if (size == 0 && !acorn) { Pattern(Crumb, at); return; }
        // One, a pair, a heap of three, one great piece.
        if (size is 1 or 2 && (acorn || size == 2)) { FindIcon(acorn ? 0 : 1, at + new Vec(-4, -1)); FindIcon(acorn ? 0 : 1, at + new Vec(4, 0)); }
        if (size == 2) FindIcon(acorn ? 0 : 1, at + new Vec(0, 3));
        else if (size != 1 || !acorn) FindIcon(acorn ? 0 : 1, at, zoom);
    }
    void FindIcon(int item, Vec at, int zoom = 1)
        => Pattern(Finds[item], at, zoom);
    void Pattern(string[] lines, Vec at, int zoom = 1)
    {
        int x = Round(at.X) - lines[0].Length * zoom / 2, y = Round(at.Y) - lines.Length * zoom;
        for (int j = 0; j < lines.Length; j++) for (int i = 0; i < lines[j].Length; i++)
            {
                var c = lines[j][i]; if (c == '.') continue;
                var shade = c switch
                {
                    'o' => new Color(24, 18, 14),
                    'w' => new Color(117, 72, 37),
                    'm' => new Color(70, 44, 30),
                    'j' => new Color(171, 121, 68),
                    'h' => new Color(228, 186, 118),
                    'a' => new Color(245, 124, 21),
                    'y' => new Color(255, 215, 85),
                    'g' => new Color(178, 208, 129),
                    _ => Bronze
                };
                Box(x + i * zoom, y + j * zoom, zoom, zoom, shade);
            }
    }
    // The choice is still open, so a dropped weapon shows every weapon the hero does not hold, in turn. With four weapons it shows those that can still improve.
    static string Offered(Run s)
    {
        var shown = s.Slots.Count < 4 ? B.Skills.Where(a => s.Slots.All(z => z.Id != a.Id)).Select(a => a.Id).ToArray() : s.Slots.Where(z => !z.Full).Select(z => z.Id).ToArray();
        if (shown.Length == 0) shown = [.. s.Slots.Select(z => z.Id)];
        return shown[s.Tick / 24 % shown.Length];
    }
    void DrawFinds(Run s)
    {
        LandingPole(s);
        foreach (var c in s.Caches)
        {
            var p = Screen(c.P);
            if (p.X < -20 || p.Y < -20 || p.X > 660 || p.Y > 390) continue;
            batch.Draw(halo, new Rectangle((int)p.X - 17, (int)p.Y - 6, 34, 11), Color.Black * .85f);
            if (Sheet("Finds/" + Boxes[c.Kind]) == null) FindIcon(3 + c.Kind, p);
            if (Dist(s.P, c.P) < 5) { Ring(p, 11, Gold * .72f, .42f, 20); Diamond(p - new Vec(0, 22), 3, Sand); }
            else if ((s.Tick + (int)c.P.X * 23) % 180 < 20) Dot(p - new Vec(4, 11), Paper, 2);
        }
        string shown = Offered(s);
        foreach (var d in s.Drops)
        {
            var p = Screen(d.P);
            if (p.X < -22 || p.Y < -15 || p.X > 662 || p.Y > 407) continue;
            var pos = Hop(s, d);
            if (d.Weapon)
            {
                Glow(p, 29, Gold * .43f); Ring(p, 14, Sand, .39f, 22);
                Line(p, p - new Vec(0, 42), Gold * .58f); Diamond(p - new Vec(0, 42), 4, Gold, 2);
                TileIcon(shown, Round(pos.X) - 16, Round(pos.Y) - 34, 32);
            }
            else if (d.Kind == "bread") { if (Sheet("Finds/bread") == null) { Glow(pos - new Vec(0, 4), 9, Gold * .29f); FindIcon(2, pos); } }
            else Heap(d.Kind, T.Heaps.Size(d.Kind, d.Amount), pos);
        }
        if (s.RakeUntil > s.Tick && !Drawn("velnias-rake"))
        {
            float t = 1 - (s.RakeUntil - s.Tick) / (float)Frames(T.Rake.Seconds);
            float swing = t * 5;
            float a = swing * MathF.Tau;
            var dir = Dir(a); var cross = Skuodas.Run.Cross(dir);
            var end = Screen(s.P) + dir * (28 + 78 * (1 - swing % 1));
            var handle = end - dir * 47 - cross * 10;
            Line(end, handle, Ink, 5); Line(end, handle, new Color(159, 96, 44), 3); Line(end, handle, Sand);
            Glow(end, 21, Green * .34f);
            for (int j = -3; j <= 3; j++)
            {
                var tine = end + cross * (4 * j);
                Line(tine, tine - dir * 8, Ink, 3); Line(tine, tine - dir * 8, Gold);
            }
            Line(end - cross * 14, end + cross * 14, Bronze, 4); Line(end - cross * 14, end + cross * 14, Sand, 2);
        }
    }
}
