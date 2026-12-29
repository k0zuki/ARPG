using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using Vec = System.Numerics.Vector2;
// The game has effects of its own, so MonoGame's word for such a program gets another name here.
using Shading = Microsoft.Xna.Framework.Graphics.Effect;
namespace Velnio;

// The look over the whole forest: firelight on woven linen. Everything in the fight is drawn into "plain" first and then passes through it.
// Texts, bars and menus come afterwards and stay as they are. The program is Tools/look.glsl, the switch is settings.Look.
public sealed partial class CrossingGame
{
    // Strengths in percent. LightAbove: how many pixels above the hero's feet the middle of the light is.
    record LookBook(float Firelight, float Linen, float LightAbove);
    LookBook lookBook = new(0, 0, 0);
    Shading? look;
    RenderTarget2D? plain;
    bool Lit => settings.Look && look != null;
    void LoadLook()
    {
        Shading? made = null;
        try
        {
            lookBook = JsonSerializer.Deserialize<LookBook>(File.ReadAllText(Asset("Oak/Look/look.json")))!;
            made = new Shading(GraphicsDevice, File.ReadAllBytes(Asset("Oak/Look/firelight.mgfx")));
            plain = new(GraphicsDevice, 1280, 720);
            // The graphics card refuses a program only when it is first used. Better now than in the fight.
            GraphicsDevice.SetRenderTarget(frame);
            using var trial = new SpriteBatch(GraphicsDevice);
            Pass(trial, made, Vec.Zero);
            look = made;
        }
        // Without the look the game is as it was before.
        catch (Exception e) { made?.Dispose(); Console.WriteLine("The firelight look cannot be drawn here. " + e.Message); if (warning == "") warning = "This computer cannot draw the firelight look. The game runs without it."; }
        finally { GraphicsDevice.SetRenderTarget(null); }
    }
    void Pass(SpriteBatch brush, Shading program, Vec feet)
    {
        // One step of the camera is two pixels.
        program.Parameters["Place"].SetValue(new Vector4(2 * scroll.X, 2 * scroll.Y, feet.X, feet.Y - lookBook.LightAbove));
        program.Parameters["Strength"].SetValue(new Vector4(Math.Clamp(lookBook.Firelight / 100, 0, 1), Math.Clamp(lookBook.Linen / 100, 0, 1), 0, 0));
        brush.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp, null, null, program);
        brush.Draw(plain, Vector2.Zero, Color.White);
        brush.End();
    }
    void PaintForest(Run s)
    {
        GraphicsDevice.SetRenderTarget(Lit ? plain : frame); GraphicsDevice.Clear(Ink); Begin();
        batch.Draw(field, Vector2.Zero, Color.White); Fight(s); batch.End();
        if (!Lit) return;
        GraphicsDevice.SetRenderTarget(frame); Pass(batch, look!, Screen(s.P) * 2);
    }
    void UnloadLook() { look?.Dispose(); plain?.Dispose(); }
}
