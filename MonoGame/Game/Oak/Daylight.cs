using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// Day and night in the forest: how thick the dark lies, how bright the day is, and the light that falls through the trees.
// Only pictures. The hours at which the rules change are in Run.cs. All numbers are in Assets/Oak/Look/sky.json.
public sealed partial class CrossingGame
{
    // In percent. The three hazes: how much of the night's colour lies over the ground by day, in full night, and more in rain.
    // Daylight: how much brighter red, green and blue are under a clear sky. DaylightInRain: the share of it that is left in rain.
    // ClearEdges: how much of the dark edges of the screen goes away by day. Rays: how strong the light between the trees is.
    // Passing: how much of a ray a passing cloud takes away. PassingShade: how much of the extra brightness of the day it takes. Sway: how far a ray moves, in pixels.
    record SkyBook(float DayHaze, float NightHaze, float RainHaze, float[] Daylight, float DaylightInRain, float ClearEdges, float Rays, float Passing, float PassingShade, float Sway);
    SkyBook sky = new(7.5f, 55.5f, 8, [0, 0, 0], 0, 0, 0, 0, 0, 0);
    // How far the rain has closed the sky, 0 to 1. It follows the rain within about two seconds.
    float clouds;
    float Bright(Run s) => (float)s.Sun * (1 - clouds * (1 - sky.DaylightInRain / 100));
    void FollowSky(Run s) => clouds = capture != null ? s.Rain ? 1 : 0 : clouds + ((s.Rain ? 1 : 0) - clouds) * .025f;
    // White clouds of a dry day drift over the forest from west to east, small ones faster than large ones. 1 is the middle of a cloud, 0 clear sky.
    // The place is on the map, in pixels. The clouds follow the time of the fight, so they stand still in a pause.
    static float Passing(float x, float t)
    {
        float n = .5f + .3f * Sin((x - 38 * t) / 260) + .2f * Sin((x - 61 * t) / 143 + 1.7f), k = Math.Clamp((n - .42f) / .4f, 0, 1);
        return k * k * (3 - 2 * k);
    }
    Vector4 Daylight(Run s)
    {
        // The ground under a cloud is a little darker, all of it at once and slowly.
        float t = s.Tick / 60f, shade = .5f + .3f * Sin(t * .146f) + .2f * Sin(t * .087f + 1.7f);
        float b = Bright(s) * (1 - sky.PassingShade / 100 * shade) / 100;
        return new(1 + sky.Daylight[0] * b, 1 + sky.Daylight[1] * b, 1 + sky.Daylight[2] * b, 0);
    }

    const float RayLean = .46f; const int RayCount = 9, RayRoom = 2080;
    Texture2D? ray;
    // One beam with finer streaks in it. It begins softly at the top and is gone before its end.
    void MakeRay()
    {
        const int w = 128, h = 256; var cc = new Color[w * h];
        for (int i = 0; i < cc.Length; i++)
        {
            float u = (i % w + .5f) / w, v = (i / w + .5f) / h, start = Math.Clamp(v / .1f, 0, 1);
            float across = MathF.Pow(Sin(u * MathF.PI), 1.2f) * (.55f + .45f * Sin(u * 23 + 1.3f * Sin(u * 9)));
            // Without opacity of its own the beam only adds light.
            cc[i] = new Color(new Vector4(new Vector3(across * start * start * (3 - 2 * start) * MathF.Pow(1 - v, .9f)), 0));
        }
        ray = new(GraphicsDevice, w, h); ray.SetData(cc);
    }
    void Rays(Run s)
    {
        float strength = sky.Rays / 100 * (float)s.Sun * (1 - clouds);
        if (ray == null || strength < .005f) return;
        // Towards evening and in the early morning the light is redder.
        float low = Math.Clamp(1.4f * (1 - (float)s.Sun), 0, 1), t = s.Tick / 60f;
        var tone = Vector4.Lerp(new(1, .89f, .65f, 0), new(1, .66f, .36f, 0), low);
        batch.Begin(samplerState: SamplerState.LinearClamp);
        // All of them grow and fade together over about a minute.
        strength *= .85f + .15f * Sin(t * .105f);
        for (int i = 0; i < RayCount; i++)
        {
            // Each beam stays at its place on the ground while the camera moves. One that leaves on one side returns on the other.
            float x = i * 487 + i * 7919 % 150 - 2 * scroll.X + 2 * scroll.Y * MathF.Tan(RayLean);
            x = (x % RayRoom + RayRoom) % RayRoom - 630;
            float wide = 90 + i * 5237 % 190, breath = .7f + .3f * Sin(t * .17f + i * 2.1f);
            // A cloud covers one after the other, and each comes back when it has passed.
            breath *= 1 - sky.Passing / 100 * Passing(x + 2 * scroll.X - 2 * scroll.Y * MathF.Tan(RayLean), t);
            if (breath < .01f) continue;
            // Two beams, the second one mirrored and narrower. They sway against each other, so the streaks in the light move.
            void Beam(float share, float size, float at, float lean, SpriteEffects side)
                => batch.Draw(ray, new Vector2(x + at, -60), null, new Color(tone * (strength * breath * share)), -RayLean + lean, new Vector2(64, 0), new Vector2(wide * size / 128, 1000 / 256f), side, 0);
            float sway = Sin(t * .23f + i * 1.3f);
            Beam(.65f, 1, sky.Sway * sway, .012f * Sin(t * .13f + i), SpriteEffects.None);
            Beam(.5f, .7f, -1.6f * sky.Sway * sway, .012f * Sin(t * .19f + i * 2.7f), SpriteEffects.FlipHorizontally);
        }
        batch.End();
    }
}
