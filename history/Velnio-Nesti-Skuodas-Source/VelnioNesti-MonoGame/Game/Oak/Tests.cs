using Microsoft.Xna.Framework.Input;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    void OakTest()
    {
        void Press(params Keys[] keys) => OakInput(new KeyboardState(keys), default, default, true);
        void Test(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException(name);
            Console.WriteLine("PASS  " + name);
        }
        Press(Keys.T); memory.Points = 12; Press(Keys.Enter); Press(Keys.Right); Press(Keys.Enter);
        Test(memory.Nodes.SetEquals(["00", "01"]), "Grove navigation and learning");
        Press(Keys.Left); Press(Keys.Enter); Test(memory.Nodes.Count == 2, "Dependent talent prevents refund");
        Press(Keys.H, Keys.G); Test(memory.Spec[0] == 0 && memory.Patron == 1, "Mastery and patron");
        Press(Keys.Escape); Press(Keys.Tab, Keys.D2); Press(Keys.Enter);
        Test(oak!.Route && oak.Hero.Id == "smith", "Road and hero selection");
        Press(Keys.Space, Keys.D); var at = oak.P; Press(Keys.P); Press(Keys.A);
        Test(at == oak.P && pausedOak && oak.Dash > 0, "Dash and pause");
        Press(Keys.Escape); Press(); OakInput(default, default, default, false);
        Test(pausedOak, "Focus loss");
        Press(Keys.Escape); oak.Amber = oak.Need; Press(); Test(oak.Mode == State.Draft, "First level draft");
        Press(Keys.D1); Test(oak.Mode == State.Fight && oak.Slots[0].Links.Count == 1, "Support equips");
        Press(Keys.P); Press(Keys.R); Test(oak.Tick == 0 && oak.Level == 1, "Restart");
        Press(Keys.P); Press(Keys.Tab); Press(Keys.B); Press(Keys.Enter); Test(oak.Showcase && oak.Slots.Count == 2, "Build trials");
        Console.WriteLine("Skuodas input checks passed");
    }
    void OakSnapshot()
    {
        void Sim(int hero, int until, bool protect = true, int demo = -1)
        {
            pick = hero; examples = demo >= 0; example = Math.Max(0, demo); seed = 5001; StartOak(true);
            var s = oak!; var start = s.P;
            if (protect) s.Safe = until + 1;
            while (s.Tick < until && s.Mode is State.Fight or State.Draft)
            {
                if (s.Mode == State.Draft) { s.Choose(0); continue; }
                StepOak(Unit(start + new Vec(6 * MathF.Cos(s.Tick * .0105f), 4 * MathF.Sin(s.Tick * .0105f)) - s.P), false);
            }
            s.Safe = 0;
        }
        switch (renderCount)
        {
            case 0: break;
            case 1: Sim(0, 218, false); break;
            case 2: Sim(1, 600); while (oak!.Mode == State.Fight) StepOak(Vec.Zero, false); break;
            case 3: Sim(3, 2996); break;
            case 4: Sim(4, 6810); break;
            case 5: Sim(1, 8300, true, 0); break;
            case 6: pausedOak = true; break;
            case 7: oak = null; grove = true; memory.Points = 12; memory.Nodes = ["00", "05", "06", "07", "08"]; node = 8; break;
            case 8: grove = false; memory = new(); Sim(6, 14400, false); break;
            case 9: Sim(0, 14400, false); break;
            case 10: Sim(8, 12197); overview = true; break;
            case 11: oak = null; pick = 9; break;
            case 12: examples = true; example = 0; break;
            case 13: Sim(1, 11176, true, 1); break;
            case 14: oak = null; journal = true; company = 2; break;
            case 15: arsenal = true; tool = 1; seal = 8; break;
        }
    }
}
