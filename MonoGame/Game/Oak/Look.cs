using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using Vec = System.Numerics.Vector2;
// The game has effects of its own, so MonoGame's word for such a program gets another name here.
using Shading = Microsoft.Xna.Framework.Graphics.Effect;
namespace Velnio;

// The look over the whole forest: firelight on woven linen. Everything in the fight is drawn into "plain" first and then passes through it.
// Texts and bars come afterwards and stay as they are. The paintings of the menus lie on the same linen, see BeginArt.
// The programs are Tools/look.glsl and Tools/linen.glsl, the switch is settings.Look.
public sealed partial class CrossingGame
{
    // Strengths in percent. LightAbove: how many pixels above the hero's feet the middle of the light is.
    // MenuLinen: the linen on everything painted that lies behind buttons. It is weaker than the one in the forest.
    record LookBook(float Firelight, float Linen, float MenuLinen, float LightAbove);
    LookBook lookBook = new(0, 0, 0, 0);
    Shading? look, weave;
    RenderTarget2D? plain;
    bool Lit => settings.Look && look != null;
    void LoadLook()
    {
        Shading? made = null, cloth = null;
        try
        {
            sky = JsonSerializer.Deserialize<SkyBook>(File.ReadAllText(Asset("Oak/Look/sky.json")))!; MakeRay();
            lookBook = JsonSerializer.Deserialize<LookBook>(File.ReadAllText(Asset("Oak/Look/look.json")))!;
            made = new Shading(GraphicsDevice, File.ReadAllBytes(Asset("Oak/Look/firelight.mgfx")));
            cloth = new Shading(GraphicsDevice, File.ReadAllBytes(Asset("Oak/Look/linen.mgfx")));
            plain = new(GraphicsDevice, 1280, 720);
            // The graphics card refuses a program only when it is first used. Better now than in the fight.
            GraphicsDevice.SetRenderTarget(frame);
            using var trial = new SpriteBatch(GraphicsDevice);
            Pass(trial, made, Vec.Zero, Vector4.One);
            cloth.Parameters["Strength"].SetValue(new Vector4(Math.Clamp(lookBook.MenuLinen / 100, 0, 1), 0, 0, 0));
            trial.Begin(effect: cloth); trial.Draw(pixel, new Rectangle(0, 0, 8, 8), Color.White); trial.End();
            look = made; weave = cloth;
        }
        // Without the look the game goes on, only without firelight, linen and the brighter day.
        catch (Exception e) { made?.Dispose(); cloth?.Dispose(); Console.WriteLine("The firelight look cannot be drawn here. " + e.Message); if (warning == "") warning = "This computer cannot draw the firelight look. The game runs without it."; }
        finally { GraphicsDevice.SetRenderTarget(null); }
    }
    void Pass(SpriteBatch brush, Shading program, Vec feet, Vector4 daylight)
    {
        // One step of the camera is two pixels.
        program.Parameters["Place"].SetValue(new Vector4(2 * scroll.X, 2 * scroll.Y, feet.X, feet.Y - lookBook.LightAbove));
        // The switch turns off firelight and linen. The day stays as bright as it is.
        program.Parameters["Strength"].SetValue(settings.Look ? new Vector4(Math.Clamp(lookBook.Firelight / 100, 0, 1), Math.Clamp(lookBook.Linen / 100, 0, 1), 0, 0) : Vector4.Zero);
        program.Parameters["Daylight"].SetValue(daylight);
        brush.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp, null, null, program);
        brush.Draw(plain, Vector2.Zero, Color.White);
        brush.End();
    }
    void PaintForest(Run s)
    {
        bool pass = look != null && (settings.Look || Bright(s) > 0);
        GraphicsDevice.SetRenderTarget(pass ? plain : frame); GraphicsDevice.Clear(Ink); Begin();
        batch.Draw(field, Vector2.Zero, Color.White); Fight(s); batch.End();
        if (!pass) return;
        GraphicsDevice.SetRenderTarget(frame); Pass(batch, look!, Screen(s.P) * 2, Daylight(s));
    }
    // For the paintings and portraits of the menus: whatever is drawn between this and End lies on linen, if the look is on.
    void BeginArt(SamplerState? sampler = null) => batch.Begin(samplerState: sampler ?? SamplerState.LinearClamp, effect: Lit ? weave : null);
    // The same for a single picture in the middle of a page.
    void Art(Texture2D art, Rectangle to, Color tint) { batch.End(); BeginArt(SamplerState.PointClamp); batch.Draw(art, to, tint); batch.End(); Begin(); }
    void UnloadLook() { look?.Dispose(); weave?.Dispose(); plain?.Dispose(); ray?.Dispose(); }
}
