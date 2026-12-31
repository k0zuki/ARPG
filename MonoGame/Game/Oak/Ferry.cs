using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// The ferryman's sign: a pole with a rag of Skirgaila's ochre and teal cloth. The pictures and their points come from Tools/signs.py.
// Without them plain lines are drawn.
public sealed partial class CrossingGame
{
    static readonly Color Ochre = new(201, 142, 45), River = new(38, 104, 112), Ash = new(134, 100, 66);
    // Points inside the pictures, in points of the 1280 × 720 screen. Sway: how far each of the cloth's pictures hangs to the side.
    record SignBook(int[] PoleFoot, int[] PoleTip, int[] PoleTie, int[] Cloth, int[] ClothTie, int[] Sway, int[] Lot);
    SignBook? signs;
    bool PoleDrawn => signs != null && Sheet("Signs/pole") != null && Sheet("Signs/binding") != null;
    // The cloth always hangs down. Of its pictures the one nearest to this sway is shown.
    void Binding(Vec at, float sway, float z, Color tint)
    {
        var g = signs!; int row = Enumerable.Range(0, g.Sway.Length).MinBy(i => Math.Abs(g.Sway[i] - sway));
        batch.Draw(Sheet("Signs/binding")!, new Vector2(at.X, at.Y), new Rectangle(0, row * g.Cloth[1], g.Cloth[0], g.Cloth[1]), tint, 0, new Vector2(g.ClothTie[0], g.ClothTie[1]), z, SpriteEffects.None, 0);
    }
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
        float sway = 4 * Sin(s.Tick * .05f);
        if (!PoleDrawn) { Pole(p, top, 1); Rag(top + new Vec(0, 3), 1, sway); return; }
        // The ground is drawn doubled here, so the pictures are halved and lie on whole points of the screen. The pole stands in the light of the hour like the boxes.
        var g = signs!; var foot = Double(p) / 2; var up = Unit(top - p); var tint = Dimmed(s, "box");
        batch.Draw(Sheet("Signs/pole")!, new Vector2(foot.X, foot.Y), null, tint, Angle(up) + MathF.PI / 2, new Vector2(g.PoleFoot[0], g.PoleFoot[1]), .5f, SpriteEffects.None, 0);
        Binding(Double(foot + up * ((g.PoleFoot[1] - g.PoleTie[1]) * .5f)) / 2, 2 * sway, .5f, tint);
    }
    // Whether a place lies outside the picture, and then where on its edge the way there begins. Inward leads back to the hero.
    bool Beyond(Vec place, out Vec edge, out Vec inward)
    {
        var at = Screen(place) * 2; Vec mid = new(640, 360), way = at - mid; inward = -Unit(way);
        float wide = 640 / Math.Max(.01f, Math.Abs(way.X)), high = 360 / Math.Max(.01f, Math.Abs(way.Y));
        edge = mid + way * Math.Min(wide, high);
        // Beside the panels in the corners, never under them.
        if (wide <= high) edge.Y = Math.Clamp(edge.Y, 190, 540); else edge = new(Math.Clamp(edge.X, 370, 910), way.Y < 0 ? 90 : 580);
        return at.X is not (> 30 and < 1250) || at.Y is not (> 110 and < 690);
    }
    // A weapon that was left behind: its picture in a gold frame at the edge of the screen, with a point towards it. Only the nearest one is shown.
    void WeaponSign(Run s)
    {
        if (s.Mode != State.Fight || s.Drops.Where(d => d.Weapon).MinBy(d => Dist(d.P, s.P)) is not { } left || !Beyond(left.P, out var edge, out var inward)) return;
        var at = edge + inward * 44;
        // The ferryman's pole keeps its place, the weapon moves aside.
        if (s.Calling && Beyond(Skuodas.Run.Landing, out var ferry, out var back) && Dist(ferry + back * 62, at) < 84)
            at += edge.X is < 1 or > 1279 ? new Vec(0, at.Y > 365 ? -96 : 96) : new Vec(at.X > 640 ? -110 : 110, 0);
        float beat = .5f + .5f * Sin(s.Tick * .1f); var side = Skuodas.Run.Cross(inward); var tip = at - inward * (37 + 3 * beat);
        Glow(at, 44, Gold * (.2f + .2f * beat));
        Box((int)at.X - 21, (int)at.Y - 21, 42, 42, Ink * .9f); Border(new((int)at.X - 21, (int)at.Y - 21, 42, 42), Gold);
        TileIcon(Offered(s), (int)at.X - 16, (int)at.Y - 16, 32);
        for (int i = -1; i <= 1; i += 2) { Line(tip, tip + inward * 9 + side * (9 * i), Ink, 6); Line(tip, tip + inward * 9 + side * (9 * i), Gold, 3); }
    }
    // At the edge of the screen while the landing is out of sight: the end of the pole. One tug on the cloth when the bell rings, then it hangs still.
    void FerrySign(Run s)
    {
        if (!s.Calling || !Beyond(Skuodas.Run.Landing, out var edge, out var inward)) return;
        var tip = edge + inward * 62; int age = s.Tick - s.Bell;
        float tug = age < 50 ? Sin(age * .45f) * 16 * (1 - age / 50f) : 0;
        if (PoleDrawn)
        {
            // Only the upper part of the pole reaches into the picture.
            var g = signs!; var pole = Sheet("Signs/pole")!; var end = P(tip);
            batch.Draw(pole, end, new Rectangle(0, 0, pole.Width, Math.Min(pole.Height, g.PoleTip[1] + 74)), Color.White, Angle(inward) + MathF.PI / 2, new Vector2(g.PoleTip[0], g.PoleTip[1]), 1, SpriteEffects.None, 0);
            Binding(new(end.X, end.Y), tug, 1, Color.White);
        }
        else { Pole(edge - inward * 12, tip, 2); Rag(tip, 2, tug); }
        Text(Clock(s.FerryUntil - s.Tick + 59), (int)tip.X, (int)tip.Y - 18, 0, Sand, 1);
    }
    // The marked stick of an omen that has moved on.
    void Twig(Vec at, float angle)
    {
        if (signs != null && Sheet("Signs/lot") is { } lot)
        {
            batch.Draw(lot, P(at), null, Color.White, angle, new Vector2(signs.Lot[0], signs.Lot[1]), 1, SpriteEffects.None, 0); return;
        }
        var half = Dir(angle) * 9;
        Line(at - half, at + half, Ink, 6); Line(at - half, at + half, Sand, 3); Line(at - half * .2f, at + half * .2f, Red, 3);
    }
}
