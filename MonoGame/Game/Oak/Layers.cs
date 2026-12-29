using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// What trees and huts cover besides the figures: finds, weapon effects, fires, puddles and blood. Each kind is painted on a clear sheet of its own,
// the parts behind a tree are rubbed out there, and the sheet is then laid into the picture. So nothing underneath is covered twice.
public sealed partial class CrossingGame
{
    // Puddles: everything flat on the ground. Litter: acorns, amber and bread. Flying: the hero's weapon effects.
    RenderTarget2D puddles = null!, litter = null!, flying = null!;
    // How much of a thing a tree in front of it takes away. Soldiers lose as much as finds and effects.
    const float CoversThings = .62f, CoversGround = .8f;
    static readonly BlendState RubOut = new()
    {
        ColorSourceBlend = Blend.Zero, AlphaSourceBlend = Blend.Zero, ColorDestinationBlend = Blend.InverseSourceAlpha, AlphaDestinationBlend = Blend.InverseSourceAlpha
    };
    // Painted before the ground and the figures, because a sheet loses its picture when the drawing moves to another one and back.
    void Layers(Run s)
    {
        scroll = new Vec(MathF.Round(camera.X), MathF.Round(camera.Y)); FollowSky(s);
        nearby.Clear(); nearby.AddRange(forest.Where(p => p.Box.Intersects(View)));
        Threats(s, Visible(s));
        GraphicsDevice.SetRenderTarget(puddles); GraphicsDevice.Clear(Color.Transparent); Begin();
        // Whatever stands on a puddle or behind it hides the part that lies further back, and that is all it touches.
        Stains(s); Pools(s); Rub(s, nearby, CoversGround);
        batch.End();
        Sheltered(s, litter, DrawnFinds(s)); Sheltered(s, flying, Flying(s));
    }
    // From far to near, like the figures. A tree rubs out only what is behind its foot.
    void Sheltered(Run s, RenderTarget2D sheet, IEnumerable<(float Y, Action Draw)> things)
    {
        GraphicsDevice.SetRenderTarget(sheet); GraphicsDevice.Clear(Color.Transparent); Begin();
        var all = things.OrderBy(v => v.Y).ToArray(); int next = 0; List<Prop> front = [];
        // The forest is kept in the order of its feet.
        foreach (var p in nearby.Where(p => p.Box.Height >= 64))
        {
            if (next < all.Length && all[next].Y * 32 < p.Foot)
            {
                Rub(s, front, CoversThings); front.Clear();
                while (next < all.Length && all[next].Y * 32 < p.Foot) all[next++].Draw();
            }
            if (next > 0) front.Add(p);
        }
        Rub(s, front, CoversThings);
        while (next < all.Length) all[next++].Draw();
        batch.End();
    }
    // A tree that has become see-through for the hero hides less.
    void Rub(Run s, List<Prop> front, float strength)
    {
        if (front.Count == 0) return;
        batch.End(); batch.Begin(blendState: RubOut, samplerState: SamplerState.PointClamp);
        foreach (var p in front) Plant(p, Color.White * (strength * p.Visibility), s.Tick);
        batch.End(); Begin();
    }
}
