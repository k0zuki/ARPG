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
        Press(Keys.Up); Press(Keys.Enter); Press(Keys.Left); Press(); Press(Keys.Left); Press(Keys.Enter);
        Test(memory.Nodes.Contains("70"), "Grove lifesteal trait");
        Press(Keys.H); Press(Keys.G); Press(Keys.D2); Test(memory.Spec[0] == 0 && memory.Patron == 1, "Mastery and patron");
        Press(Keys.Escape); Press(Keys.Tab, Keys.D2); Press(Keys.Enter);
        Test(oak!.Route && oak.Hero.Id == "smith" && oak.Lifesteal == .5, "Road and hero selection");
        Press(Keys.Space, Keys.D); var at = oak.P; Press(Keys.P); Press(Keys.A);
        Test(at == oak.P && pausedOak && oak.Dash > 0, "Dash and pause");
        Press(Keys.Escape); Press(); OakInput(default, default, default, false);
        Test(pausedOak, "Focus loss");
        Press(Keys.Escape); oak.Xp = oak.Need; Press(); Test(oak.Mode == State.Draft, "First level draft");
        Press(Keys.D1); Test(oak.Mode == State.Fight && oak.Slots[0].Links.Count == 1, "Support equips");
        Press(Keys.P); Press(Keys.R); Test(oak.Tick == 0 && oak.Level == 1, "Restart");
        Press(Keys.P); Press(Keys.Tab); Press(Keys.B); Press(Keys.Enter); Test(oak.Showcase && oak.Slots.Count == 2, "Build trials");
        Console.WriteLine("Skuodas input checks passed");
    }
    void OakSnapshot()
    {
        void Sim(int hero, int until, bool protect = true, int demo = -1)
        {
            pick = hero; span = 2; examples = demo >= 0; example = Math.Max(0, demo); seed = 5001; StartOak(true);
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
            case 1: Sim(0, 476, false); break;
            case 2: Sim(1, 600); oak!.Xp = oak.Need; StepOak(Vec.Zero, false); break;
            case 3: Sim(3, 2996); break;
            case 4: Sim(4, 6810); break;
            case 5: Sim(1, 8300, true, 0); break;
            case 6: pausedOak = true; break;
            case 7: oak = null; grove = true; memory.Points = 12; memory.Nodes = ["00", "05", "06", "07", "08"]; branch = 5; node = 10; break;
            case 8: grove = false; memory = new(); Sim(6, 14400, false); break;
            case 9: Sim(0, 14400, false); break;
            case 10: Sim(8, 12197); overview = true; break;
            case 11: oak = null; pick = 9; break;
            case 12: examples = true; example = 0; break;
            case 13: Sim(1, 11176, true, 1); break;
            case 14: oak = null; journal = true; company = 2; break;
            case 15: arsenal = true; tool = 1; seal = 8; break;
            case 16: journal = false; pact = true; vow = 2; break;
            case 17: pact = false; Sim(7, 1109); break;
            case 18: oak = null; pick = 7; break;
            case 19: Sim(4, 3200); break;
            case 20: Sim(8, 693); oak!.Caches.Add(new(oak.P, 1, "rake")); for (int j = 0; j < 25; j++) StepOak(Vec.Zero, false); break;
            case 21: Sim(0, 825); oak!.Caches.Add(new(oak.P, 0, "empty")); for (int j = 0; j < 16; j++) StepOak(Vec.Zero, false); break;
            case 22: Sim(0, 0); oak!.P = oak.Nav.Reachable(new(94, 63)); Jump(); for (int j = 0; j < 20; j++) StepOak(Vec.Zero, false); break;
            case 23: Sim(0, 0); oak!.P = oak.Nav.Reachable(new(94, 68)); Jump(); for (int j = 0; j < 20; j++) StepOak(Vec.Zero, false); break;
            case 24: Sim(1, 0); oak!.P = Pos(1); Jump(); for (int j = 0; j < 20; j++) StepOak(Vec.Zero, false); break;
            case 25: Sim(1, 0); oak!.Drops.Add(new("weapon", oak.P, 1, 0)); for (int j = 0; j < 40; j++) StepOak(Vec.Zero, false); break;
        }
    }
}

