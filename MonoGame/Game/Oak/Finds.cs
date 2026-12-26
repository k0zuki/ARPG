using Microsoft.Xna.Framework;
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
    void FindIcon(int item, Vec at, int zoom = 1)
    {
        string[] lines = Finds[item];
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
    void DrawFinds(Run s)
    {
        foreach (var c in s.Caches)
        {
            var p = Screen(c.P);
            if (p.X < -20 || p.Y < -20 || p.X > 660 || p.Y > 390) continue;
            batch.Draw(halo, new Rectangle((int)p.X - 17, (int)p.Y - 6, 34, 11), Color.Black * .85f);
            FindIcon(3 + c.Kind, p);
            if (Dist(s.P, c.P) < 5) { Ring(p, 11, Gold * .72f, .42f, 20); Diamond(p - new Vec(0, 22), 3, Sand); }
            else if ((s.Tick + (int)c.P.X * 23) % 180 < 20) Dot(p - new Vec(4, 11), Paper, 2);
        }
        // The choice is still open, so a dropped weapon shows every weapon the hero does not hold, in turn.
        var unknown = B.Skills.Where(a => s.Slots.All(z => z.Id != a.Id)).ToArray();
        foreach (var d in s.Drops)
        {
            var p = Screen(d.P);
            if (p.X < -22 || p.Y < -15 || p.X > 662 || p.Y > 407) continue;
            float age = s.Tick - d.Born;
            float jump = Math.Max(0, 1 - age / 16f);
            var pos = p - new Vec(0, MathF.Abs(Sin(jump * MathF.PI)) * 7 + 1 + Sin(age * .064f));
            if (d.Weapon)
            {
                Glow(p, 29, Gold * .43f); Ring(p, 14, Sand, .39f, 22);
                Line(p, p - new Vec(0, 42), Gold * .58f); Diamond(p - new Vec(0, 42), 4, Gold, 2);
                TileIcon(unknown[s.Tick / 24 % unknown.Length].Id, Round(pos.X) - 13, Round(pos.Y) - 29, 27);
            }
            else
            {
                int item = d.Kind == "acorn" ? 0 : d.Kind == "amber" ? 1 : 2;
                Glow(pos - new Vec(0, 4), 9, (item == 0 ? Green : Gold) * .29f);
                FindIcon(item, pos);
                if (item == 0 && d.Amount > 1) Dot(pos - new Vec(0, 8), Green, 2);
            }
        }
        if (s.RakeUntil > s.Tick)
        {
            float t = 1 - (s.RakeUntil - s.Tick) / 168f;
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
    void ShortBow(Vec grip, int side, float z, int pose, Color tint, float? drawAngle = null)
    {
        // The stave bends away from the archer. The nock stays on the string.
        float angle = drawAngle ?? (pose is 1 or 2 ? 0 : .29f);
        Vec A(float x, float y) => grip + new Vec(side * (x * Cos(angle) - y * Sin(angle)), y * Cos(angle) + x * Sin(angle)) * z;
        var nock = A(pose == 1 ? -13 : -6, 0);
        for (int i = -1; i <= 1; i += 2)
        {
            Vec[] points = [grip, A(-.6f, i * 5), A(-3, i * 10), A(-6, i * 14), A(-5.3f, i * 16)];
            Line(nock, points[^1], Sand * .88f, z * .8f);
            for (int j = 0; j < points.Length - 1; j++)
            {
                Line(points[j], points[j + 1], new Color(38, 21, 14), 3 * z);
                Line(points[j], points[j + 1], j == 1 ? Gold : new Color(192, 119, 57), 1.35f * z);
            }
        }
        Line(A(0, -2), A(0, 2), Wine, 3 * z);
        if (pose is 2 or 3) return;
        var tip = A(pose == 1 ? 7 : 13, 0);
        Line(nock, tip, Sand, z);
        var left = Unit(tip - nock); var normal = Skuodas.Run.Cross(left);
        Line(nock, nock + left * 4 * z, Wine, 3 * z);
        for (int i = -1; i <= 1; i += 2) Line(tip, tip + (normal * i * 2 - left * 3) * z, tint, z);
    }
}

