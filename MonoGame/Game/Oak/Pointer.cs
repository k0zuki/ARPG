using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Skuodas;
namespace Velnio;

// The mouse: the game draws its own pointer, and every key named in a line of help can also be clicked.
public sealed partial class CrossingGame
{
    // Where the mouse is in the window, when it last moved, and whether something that can be clicked lies under it.
    Point mouseAt; int stirred = -1000; bool reaching;
    // In the fight the pointer shows only while the mouse moves, and for two and a half seconds after.
    bool PointerShown => oak == null || pausedOak || oak.Mode != State.Fight || clock - stirred < 150;
    // The computer's own pointer stayed invisible on the director's Windows. A drawn one shows wherever the game shows. Without the picture the computer's pointer returns.
    void DrawPointer()
    {
        if (classic || !PointerShown || Sheet("Pointer/arrow") is not { } art) return;
        float z = Math.Max(.5f, .62f * Canvas().Width / 1280f);
        batch.Begin(samplerState: SamplerState.LinearClamp);
        batch.Draw(art, new Vector2(mouseAt.X, mouseAt.Y), new Rectangle(reaching ? 64 : 0, 0, 64, 64), Color.White, 0, new Vector2(4, 4), z, SpriteEffects.None, 0);
        batch.End();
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
