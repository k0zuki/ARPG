using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Skuodas;
namespace Velnio;

// The mouse: the game draws its own pointer, and every key named in a line of help can also be clicked.
public sealed partial class CrossingGame
{
    // Where the mouse is in the window, when it last moved, and whether something that can be clicked lies under it.
    Point mouseAt; int stirred = -1000; bool reaching, holding;
    // In the fight the pointer shows only while the mouse moves, and for two and a half seconds after.
    bool PointerShown => oak == null || pausedOak || oak.Mode != State.Fight || clock - stirred < 150;
    // The computer's own pointer stayed invisible on the director's Windows. A drawn one shows wherever the game shows. Without the picture the computer's pointer returns.
    void DrawPointer()
    {
        if (classic || !PointerShown || Sheet("Pointer/arrow") is not { } art) return;
        // The pictures lie side by side in square cells: plain, over something to click, and, if it is drawn, while the button is held.
        int cell = art.Height, pose = holding && art.Width >= 3 * cell ? 2 : reaching ? 1 : 0;
        float z = 40f / cell * Math.Max(.8f, Canvas().Width / 1280f);
        batch.Begin(samplerState: SamplerState.LinearClamp);
        batch.Draw(art, new Vector2(mouseAt.X, mouseAt.Y), new Rectangle(pose * cell, 0, cell, cell), Color.White, 0, new Vector2(cell / 16f), z, SpriteEffects.None, 0);
        batch.End();
    }
    // What lies under the pointer, and what the last step did on a page: 1 moved the choice, 2 pressed or went back.
    Rectangle under; int gesture;
    void OakInput(KeyboardState k, MouseState m, GamePadState pad, bool active)
    {
        // In the fight itself the pages are silent.
        bool page = oak == null || pausedOak || oak.Mode != State.Fight; var before = under; int said = audio.Cued;
        gesture = 0; under = Rectangle.Empty; HandleOak(k, m, pad, active);
        if (!active || muted || capture != null || !page || audio.Cued != said) return;
        // A step that already had its own sound, such as taking a card, gets no second one.
        if (gesture >= 2) audio.Cue("menu-click");
        else if (gesture == 1 || under != before && under != Rectangle.Empty && stirred == clock - 1) audio.Cue("menu-hover");
    }
    // The places on the screen that stand for a key. Filled anew with every picture.
    readonly List<(Rectangle At, Keys Key)> spots = [];
    // The map and the edges can also be switched on and off with a click.
    bool chart, edges;
    // A line of help. Whatever names a key can be clicked and does the same.
    void Hints(int x, int y, int align, params (string Text, Keys Key)[] list)
    {
        const string gap = "    ·    ";
        x -= (list.Sum(h => Width(h.Text, 0)) + (list.Length - 1) * Width(gap, 0)) * align / 2;
        for (int j = 0; j < list.Length; j++)
        {
            var (text, key) = list[j]; int w = Width(text, 0); var spot = new Rectangle(x - 8, y - 15, w + 16, 30);
            bool over = key != Keys.None && spot.Contains(pointerX, pointerY);
            if (key != Keys.None) spots.Add((spot, key));
            Text(text, x, y, 0, over ? Gold : key == Keys.None ? Fog : Sand);
            if (over) Box(x, y + 7, w, 1, Gold);
            x += w; if (j < list.Length - 1) Text(gap, x, y, 0, Fog); x += Width(gap, 0);
        }
    }
}
