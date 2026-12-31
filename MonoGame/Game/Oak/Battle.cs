using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    // Weapons have a drawing for each of two sizes. It is never stretched, only centred in the space given.
    void TileIcon(string id, int x, int y, int size)
    {
        if (atlas.Supports.TryGetValue(id, out var seal)) { batch.Draw(Picture("seals"), new Rectangle(x, y, size, size), Rect(seal.Rect), Color.White); return; }
        int own = size > 48 ? 64 : 32; x += (size - own) / 2; y += (size - own) / 2;
        if (Sheet($"Icons/{id}-{own}") is { } icon) batch.Draw(icon, new Rectangle(x, y, own, own), Color.White);
        else Diamond(new(x + own / 2, y + own / 2), own / 3, Gold, 2);
    }
    void ArtFx(string key, Vec at, float time, float angle = 0, float z = 1, float alpha = 1)
    {
        if (!vfx.Clips.TryGetValue(key, out var clip)) return;
        var f = clip.Frames[Math.Clamp((int)(time * clip.Frames.Length), 0, clip.Frames.Length - 1)];
        batch.Draw(Picture("effects-0"), P(at), Rect(f.Rect), Color.White * alpha, angle, new Vector2(f.Origin[0], f.Origin[1]), z, SpriteEffects.None, 0);
    }
    void Warning(Run s, Soldier e, Vec p)
    {
        int left = e.Wind - s.Tick;
        if (left <= 0) return;
        // A drawn warning takes the place of these plain lines.
        if (SignalOf(e) != null) return;
        var k = e.Role; var target = Screen(e.Aim);
        var tint = (e.D.Faction switch { "night" => Ice, "plague" => new Color(188, 209, 95), _ => e.Role switch { "bow" => new Color(255, 195, 114), "priest" => new Color(241, 162, 200), "shield" => new Color(225, 169, 95), "spear" => new Color(233, 92, 65), "marshal" or "master" => new Color(255, 66, 47), _ => Warn } }) * (left <= Skuodas.Run.Lock(e) ? 1 : .64f);
        float t = Math.Clamp(1 - left / (float)Frames(e.Charging ? Ways.ChargeTell : e.Second ? e.D.Attack.Delay : e.D.Attack.Tell), 0, 1);
        var d = Skuodas.Run.Cross(e.Face);
        void Lane(Vec a, Vec b, float width, Vec side)
        {
            Line(a, b, tint * .13f, width * 2);
            foreach (var sign in new[] { -1, 1 }) Line(a + side * width * sign, b + side * width * sign, tint);
            Line(Vec.Lerp(a, b, t) - side * width, Vec.Lerp(a, b, t) + side * width, tint);
        }
        if (e.Charging) Lane(p, target, 18, d);
        else if (k == "sheet") Lane(target - d * 52, target + d * 52, 14, e.Face);
        else if (k == "bow" && e.D.Faction == "livonian")
        {
            for (int j = -1; j <= 1; j += 2)
            {
                var ray = Dir(Angle(e.Face) + j * .095f); Lane(p, p + ray * 240, 5, Skuodas.Run.Cross(ray));
            }
        }
        else if (Skuodas.Run.LineAttack(k)) Lane(p, target, Skuodas.Run.Lane(k) * 16, d);
        else if (Skuodas.Run.SpotAttack(k))
        {
            for (int j = 0; j < (k == "grain" ? 3 : 1); j++)
            {
                var a = k == "grain" ? Screen(Skuodas.Run.Patch(e, j)) : target;
                Ring(a, k == "grain" ? 18 : 21, tint, width: k == "wraith" ? 2 : 1); Ring(a, 21 * (1 - t), tint * .8f);
            }
        }
        else
        {
            float r = Skuodas.Run.Reach(k) * 16, theta = Angle(e.Face), arc = Skuodas.Run.Arc(k);
            for (int j = -1; j <= 1; j += 2) Line(p, p + Dir(theta + j * arc) * r, tint);
            Ring(p, r, tint, 1, 26, false, theta - arc, 2 * arc);
            Ring(p, r * t, tint * .8f, 1, 26, false, theta - arc, 2 * arc, 2);
            if (k == "vele") Ring(p, 12, tint, 1, 20);
        }
    }
    // What an enemy lays on the ground.
    void Footing(Run s, Soldier e, Vec p)
    {
        Shadow(p);
        if (e.Role == "banner") Ring(p, Ways.BannerRadius * 16, Cloth(e) * .3f, 1, 64);
        // The bright edge is the side nothing gets through.
        if (e.Role == "shield" && s.Guards(e, e.P + e.Face)) Ring(p, 19, e.Wind > s.Tick ? Gold : Cloth(e) * .8f, .6f, 14, false, Angle(e.Face) - 1.18f, 2.36f, 3);
        if (e.Pray > 0)
        {
            // The circle opens with the prayer. Then a thin ring runs outward with each healing.
            float reach = e.D.Attack.HealRadius * 16, open = Math.Clamp((s.Tick - e.Pray) / (float)Frames(Ways.PrayerStart), 0, 1);
            Glow(p, (int)(reach * open), Green * .1f); Ring(p, reach * open, Green * .8f, 1, 64, width: 2);
            if (open >= 1) Ring(p, reach * ((s.Tick - e.Pray) % 30 / 30f), Green * .35f, 1, 48);
        }
        // Whoever is being healed stands in the same green.
        if (e.Blessed > s.Tick) Glow(p, 20, Green * .35f);
        if (e.Spent > s.Tick) Glow(p, 22, Gold * .3f);
        if (e.D.Faction == "night")
        {
            // Cold light under a spirit. It swells while the blow is being drawn.
            float drawn = e.Wind > s.Tick ? Math.Clamp(1 - (e.Wind - s.Tick) / (float)Telling(e), 0, 1) : 0;
            Glow(p, 20 + 18 * drawn, Ice * (.2f + .3f * drawn));
        }
        if (e.Wet > s.Tick) Ring(p, 13, Ice * .68f, .4f, 14);
        Warning(s, e, p);
    }
    Soldier[] Visible(Run s) => s.Mobs.Where(e => Math.Abs(Screen(e.P).X - 320) < 400 && Math.Abs(Screen(e.P).Y - 180) < 240).OrderBy(e => e.P.Y).ToArray();
    void GroundBattle(Run s)
    {
        Woodlands(s); batch.Draw(puddles, Vector2.Zero, Color.White); Nightmares(s);
        batch.End(); BeginDoubled();
        DrawFinds(s);
        foreach (var e in Visible(s)) Footing(s, e, Screen(e.P));
        Shadow(Screen(s.P));
    }
    void PaintOak()
    {
        spots.Clear();
        if (oak != null)
        {
            Layers(oak); GraphicsDevice.SetRenderTarget(field); GraphicsDevice.Clear(Ink); Begin(); GroundBattle(oak); batch.End();
            PaintForest(oak); Begin(); DisplayRun(oak); batch.End();
            return;
        }
        GraphicsDevice.SetRenderTarget(frame); GraphicsDevice.Clear(Ink); Begin();
        if (pact) PatronScreen(); else if (beyond) PlacesPage(); else if (smithy) SmithyScreen(); else if (grove) GroveScreen(); else if (secret && !journal) SecretPage(); else if (title && !journal) TitlePage(); else HeroMenu();
        batch.End();
    }
}

