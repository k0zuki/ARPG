using Microsoft.Xna.Framework;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// The ferryman's sign: a pole with a rag of Skirgaila's ochre and teal cloth. Plain stand-ins until the pole is drawn.
public sealed partial class CrossingGame
{
    static readonly Color Ochre = new(201, 142, 45), River = new(38, 104, 112), Ash = new(134, 100, 66);
    // Two strips of cloth that hang from a point.
    void Rag(Vec at, int size, float sway)
    {
        var mid = at + new Vec(sway * .5f, 8 * size); var low = at + new Vec(sway, 15 * size);
        Line(at, mid, Ink, 5 * size); Line(mid, low, Ink, 5 * size);
        Line(at, mid, Ochre, 3 * size); Line(mid, low, Ochre, 3 * size);
        var side = new Vec(3 * size, 0); Line(at + side, mid + side, River, 2 * size); Line(mid + side, low + side * .7f, River, 2 * size);
    }
    void Pole(Vec from, Vec to, int size) { Line(from, to, Ink, 5 * size); Line(from, to, Ash, 3 * size); }
    // At the landing itself, on the ground picture. When the offer ends the pole is lowered into the boat.
    void LandingPole(Run s)
    {
        int gone = s.Tick - s.FerryUntil; if (s.Bell < 0 || gone > 70) return;
        var p = Screen(Skuodas.Run.Landing); if (p.X < -60 || p.Y < -20 || p.X > 700 || p.Y > 430) return;
        float down = Math.Clamp(gone / 60f, 0, 1); var top = p + new Vec(-34 * down, -48 + 42 * down);
        if (s.Calling) { Glow(p, 40, Ochre * .3f); Ring(p, T.Ferry.Reach * 16, Ochre * .6f, 1, 40, width: 2); }
        Pole(p, top, 1); Rag(top + new Vec(0, 3), 1, 4 * Sin(s.Tick * .05f));
    }
    // At the edge of the screen while the landing is out of sight: the end of the pole. One tug on the cloth when the bell rings, then it hangs still.
    void FerrySign(Run s)
    {
        if (!s.Calling) return;
        var at = Screen(Skuodas.Run.Landing) * 2; if (at.X is > 30 and < 1250 && at.Y is > 110 and < 690) return;
        Vec mid = new(640, 360), way = at - mid;
        float wide = 640 / Math.Max(.01f, Math.Abs(way.X)), high = 360 / Math.Max(.01f, Math.Abs(way.Y));
        var edge = mid + way * Math.Min(wide, high);
        // Beside the panels in the corners, never under them.
        if (wide <= high) edge.Y = Math.Clamp(edge.Y, 190, 540); else edge = new(Math.Clamp(edge.X, 370, 910), way.Y < 0 ? 90 : 580);
        var inward = -Unit(way); var tip = edge + inward * 62; int age = s.Tick - s.Bell;
        Pole(edge - inward * 12, tip, 2);
        Rag(tip, 2, age < 50 ? Sin(age * .45f) * 16 * (1 - age / 50f) : 0);
        Text(Clock(s.FerryUntil - s.Tick + 59), (int)tip.X, (int)tip.Y - 18, 0, Sand, 1);
    }
    // The marked stick of an omen that has moved on.
    void Twig(Vec at, float angle)
    {
        var half = Dir(angle) * 9;
        Line(at - half, at + half, Ink, 6); Line(at - half, at + half, Sand, 3); Line(at - half * .2f, at + half * .2f, Red, 3);
    }
}
