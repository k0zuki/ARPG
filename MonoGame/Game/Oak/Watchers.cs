using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// Rarely something looks back from the woods: only eyes, or one of three figures behind a tree. It does nothing, makes no sound and is never an enemy.
// The figures are ChatGPT's (G-001). The trees and the odds come from Tools/watchers.py.
public sealed partial class CrossingGame
{
    // Tile: the ground that counts for the rules below. At: the edge of the trunk, in points of the whole map, 32 to a tile.
    record WatchTree(int[] Tile, int[] At);
    record Watcher(string File, int Share);
    // Wait: seconds between two looks at the forest. Eyes and shares: percent of the sightings. Entrances: the first picture of leaning out, rising and turning.
    record WatchBook(double Chance, int[] Wait, int Eyes, Watcher[] Figures, int[] Cell, int[] Anchor, int Columns, int[] Entrances, int Frames, WatchTree[] Places);
    // Without the file only the eyes appear.
    WatchBook watching = new(1 / 3d, [43, 87], 100, [], [96, 96], [24, 88], 12, [0], 48, []);
    const int WatchTicks = 240, TicksPerPose = 5;
    int watchAt, watchEnd, entrance = -1;
    // Who stands there. Null: only eyes.
    string? watcher;
    Vec eyes; WatchTree? hiding;
    // One clock for the whole forest. A miss waits as long as a sighting, so more trees never mean more sightings.
    void Watch(Run s)
    {
        if (s.Tick < watchAt) return;
        watchAt = s.Tick + ambience.Next(watching.Wait[0] * 60, watching.Wait[1] * 60);
        if (ambience.NextDouble() >= watching.Chance) return;
        int lot = ambience.Next(100) - watching.Eyes;
        if (lot < 0) { Glimpse(s); return; }
        string? who = null;
        foreach (var w in watching.Figures) { if (lot < w.Share) { who = w.File; break; } lot -= w.Share; }
        // The whole figure must fit on the screen.
        var view = View; view.Inflate(-60, -100);
        var free = watching.Places.Where(p => view.Contains(p.At[0], p.At[1]) && Edge(s, p.Tile[0], p.Tile[1])).ToArray();
        if (who == null || free.Length == 0 || Sheet("Watchers/" + who) == null) return;
        // Never the same entrance twice in a row.
        var ways = Enumerable.Range(0, watching.Entrances.Length).Where(i => i != entrance).ToArray();
        entrance = ways.Length == 0 ? 0 : ways[ambience.Next(ways.Length)];
        hiding = free[ambience.Next(free.Length)]; watcher = who; watchEnd = s.Tick + WatchTicks;
    }
    // Eyes alone, at any edge of the forest in the picture.
    void Glimpse(Run s)
    {
        for (int i = 0; i < 80; i++)
        {
            int x = (int)camera.X / 16 + ambience.Next(1, 38), y = (int)camera.Y / 16 + ambience.Next(5, 20);
            if (!Edge(s, x, y)) continue;
            eyes = new(x, y); watcher = null; watchEnd = s.Tick + WatchTicks; return;
        }
    }
    // Forest here and one step further back, open ground three steps away on at least one side, and not close to the hero.
    static bool Edge(Run s, int x, int y) => Terrain.Tile(x, y) == '1' && Terrain.Tile(x, y - 1) == '1' && Dist(s.P, new(x, y)) >= 6
        && !(Terrain.Block(x + 3, y) && Terrain.Block(x - 3, y) && Terrain.Block(x, y + 3) && Terrain.Block(x, y - 3));
    // After the trees and before the haze, so that night and fog lie over it. The eyes, the blink and the fading are in the pictures.
    void DrawWatcher(Run s)
    {
        if (watchEnd <= s.Tick || watcher == null || hiding == null || Sheet("Watchers/" + watcher) is not { } sheet) return;
        int pose = Math.Clamp((WatchTicks - watchEnd + s.Tick) / TicksPerPose, 0, watching.Frames - 1) + watching.Entrances[entrance];
        int w = watching.Cell[0], h = watching.Cell[1]; var view = View;
        batch.Draw(sheet, new Vector2(hiding.At[0] - view.X, hiding.At[1] - view.Y), new Rectangle(pose % watching.Columns * w, pose / watching.Columns * h, w, h),
            Color.White, 0, new Vector2(watching.Anchor[0], watching.Anchor[1]), 1, SpriteEffects.None, 0);
    }
    // The same for the eyes, on the doubled ground.
    void DrawEyes(Run s)
    {
        int tick = s.Tick / 5 * 5; if (watchEnd <= tick || watcher != null) return;
        var p = Screen(eyes) - new Vec(0, 8); float a = Math.Clamp(Math.Min(watchEnd - tick, WatchTicks - watchEnd + tick) / 64f, 0, 1);
        if (Math.Abs(watchEnd - tick - 120) > 6) for (int i = -1; i <= 1; i += 2)
            { Glow(p + new Vec(i * 2, 0), 4, Gold * (a * .18f)); Dot(p + new Vec(i * 2, 0), Sand * (.74f * a)); }
    }
}
