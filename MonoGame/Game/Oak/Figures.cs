using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// Heroes, enemies and their marks. They are drawn straight onto the 1280 × 720 frame, one pixel of the art to one pixel of the frame.
// The ground, the effects and the weather are half as fine: 640 × 360, doubled.
// The sheets are made by Tools/figures.py. Which pose is shown when is set in figures.json.
public sealed partial class CrossingGame
{
    record Beat(int Lead, int After);
    // Before: the poses that lead up to the blow. After: the poses from the blow on, each for an equal share of the time.
    record Swing(int First, int[] Before, int[] After);
    record Spot(int Bar, int Intent);
    record SignalCell(int[] Tile, int[] Anchor);
    record FigureBook(float Stride, int[] Idle, Beat Still, Beat Moving, Dictionary<string, Swing> Actions, Dictionary<string, Spot> Foes, Dictionary<string, SignalCell> Signals);
    FigureBook figures = null!;
    readonly HashSet<string> missing = [];
    const int CellWidth = 160, CellHeight = 112, FootX = 64, FootY = 96;
    const int Attack = 12;
    // When Giltinė stepped in, and on which side of the hero she stands.
    int rescued = -1000; bool rescueLeft;
    const int RescueTicks = 61;

    // Null when a picture is missing. The caller then draws something plain, and the game goes on.
    Texture2D? Sheet(string key)
    {
        if (missing.Contains(key)) return null;
        if (oakArt.ContainsKey(key) || File.Exists(Asset("Oak/" + key + ".png"))) return Picture(key);
        missing.Add(key); Console.WriteLine("Missing picture   " + key); return null;
    }
    static Vec Double(Vec p) => new(MathF.Round(p.X * 2), MathF.Round(p.Y * 2));
    Vec Feet(Vec p) => Double(Screen(p));
    void BeginDoubled() => batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateScale(2));
    void Shadow(Vec p) => batch.Draw(halo, new Rectangle((int)p.X - 17, (int)p.Y - 6, 34, 11), Color.Black * .85f);

    void Cell(string key, int cell, Vec feet, bool left, Color tint)
    {
        if (Sheet("Figures/" + key) is not { } sheet)
        {
            Box((int)feet.X - 13, (int)feet.Y - 50, 26, 50, Bronze); Box((int)feet.X - 8, (int)feet.Y - 68, 16, 16, Sand); return;
        }
        int columns = sheet.Width / CellWidth;
        batch.Draw(sheet, P(feet), new Rectangle(cell % columns * CellWidth, cell / columns * CellHeight, CellWidth, CellHeight), tint, 0,
            new Vector2(left ? CellWidth - FootX : FootX, FootY), 1, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
    }
    void Signal(string key, int cell, Vec at, float angle = 0)
    {
        if (Sheet("Signals/" + key) is not { } sheet) return;
        var s = figures.Signals[key]; int w = s.Tile[0], h = s.Tile[1], columns = sheet.Width / w;
        batch.Draw(sheet, P(at), new Rectangle(cell % columns * w, cell / columns * h, w, h), Color.White, angle, new Vector2(s.Anchor[0], s.Anchor[1]), 1, SpriteEffects.None, 0);
    }
    int Rest(int tick)
    {
        int t = tick % figures.Idle.Sum(), cell = 0;
        while (t >= figures.Idle[cell]) t -= figures.Idle[cell++];
        return cell;
    }
    int Step(float walked) => 4 + (int)(walked / figures.Stride * 8) % 8;

    // The starting weapon always shows its swing. Another weapon shows its own only while the starting weapon rests.
    int HeroPose(Run s, out bool left)
    {
        left = s.Left;
        var beat = s.Moving ? figures.Moving : figures.Still;
        var own = s.Slots.FirstOrDefault(a => a.Id == s.Hero.Starter) ?? s.Slots[0];
        foreach (var a in s.Slots.OrderByDescending(a => a == own ? int.MaxValue : a.Cast))
        {
            if (!figures.Actions.TryGetValue(a.Id, out var act)) continue;
            int age = s.Tick - a.Cast;
            if (age < beat.After)
            {
                if (Math.Abs(a.Aim.X) > .1f) left = a.Aim.X < 0;
                return act.First + act.After[age * act.After.Length / beat.After];
            }
            if (a == own && s.Poised(a, beat.Lead)) return act.First + act.Before[(beat.Lead - (a.Due - s.Tick)) * act.Before.Length / beat.Lead];
        }
        return s.Moving ? Step(s.Walk) : Rest(s.Tick);
    }
    (string sheet, int cell) FoePose(Run s, Soldier e)
    {
        string id = e.D.Id; int left = e.Wind - s.Tick;
        if (e.Role == "knight")
        {
            string charge = id + ".charge";
            if (e.Rush > s.Tick) return (charge, 1 + s.Tick / 5 % 2);
            if (e.Spent > s.Tick || e.Stunned > s.Tick) return (charge, 3 + s.Tick / 15 % 2);
            if (e.Charging && left > 0) return (charge, 0);
        }
        if (e.Role == "priest")
        {
            if (e.Pray > 0) return (id + ".prayer", (s.Tick - e.Pray) / 15 % 4);
            if (e.Broken - s.Tick > Frames(Ways.PrayerBroken) - 9) return (id + ".prayer", 4);
        }
        if (left > 0)
        {
            // The third pose is held for as long as the aim is fixed.
            int all = Telling(e), held = Skuodas.Run.Lock(e);
            return (id, Attack + (left <= held ? 2 : all - left < (all - held) * .45f ? 0 : 1));
        }
        int age = s.Tick - e.Released;
        if (age < 18) return (id, Attack + (age < 8 ? 3 : 4));
        return (id, e.Moving ? Step(e.Walk) : e.Ice > s.Tick ? 0 : Rest(s.Tick + e.Id * 37));
    }
    static int Telling(Soldier e) => Frames(e.Charging ? Ways.ChargeTell : e.Second ? e.D.Attack.Delay : e.D.Attack.Tell);
    // The drawn warning of this attack, if there is one. The other attacks keep their plain lines.
    string? SignalOf(Soldier e)
    {
        string? key = e.Charging ? "charge" : e.Role switch { "sheet" => "plague.sheet", "grain" => "plague.grain", "spear" or "zaltys" or "marshal" or "bow" or "vele" or "kaukas" => e.Role, _ => null };
        return key != null && Sheet("Signals/" + key) != null ? key : null;
    }
    static bool WholeWarning(string key) => key is "charge" or "plague.sheet" or "plague.grain";
    // A spirit never moves its aim, so its warning is shown from the beginning.
    static bool Whole(Soldier e, string key) => WholeWarning(key) || e.D.Faction == "night";

    void WarningSignal(Run s, Soldier e, bool ground)
    {
        int left = e.Wind - s.Tick;
        if (left <= 0 || SignalOf(e) is not { } key || WholeWarning(key) != ground) return;
        int span = Whole(e, key) ? Telling(e) : Skuodas.Run.Lock(e);
        if (left > span) return;
        int count = key.StartsWith("plague") ? 8 : 4, cell = Math.Min(count - 1, (span - left) * count / span);
        float angle = Angle(e.Face);
        switch (key)
        {
            case "plague.sheet": Signal(key, cell, Feet(e.Aim), Angle(Skuodas.Run.Cross(e.Face))); break;
            case "plague.grain": for (int j = 0; j < 3; j++) Signal(key, cell, Feet(Skuodas.Run.Patch(e, j))); break;
            case "kaukas": Signal(key, cell, Feet(e.Aim)); break;
            case "bow" when e.D.Faction == "livonian": for (int j = -1; j <= 1; j += 2) Signal(key, cell, Feet(e.P), angle + j * .095f); break;
            default: Signal(key, cell, Feet(e.P), angle); break;
        }
    }
    void Hazards(Run s)
    {
        foreach (var a in s.Areas) if (a.Kind == "plague")
            {
                string key = a.End == a.P ? "plague.grain" : "plague.sheet";
                Signal(key, a.Start > s.Tick ? 7 : 8 + (s.Tick - a.Start) / 5 % 8, Feet((a.P + a.End) / 2), a.End == a.P ? 0 : Angle(a.End - a.P));
            }
    }
    static Color Cloth(Soldier e) => e.D.Faction == "livonian" ? new Color(190, 54, 30) : new Color(218, 215, 193);
    void Foe(Run s, Soldier e)
    {
        var q = Feet(e.P); bool left = e.Face.X < 0; int side = left ? -1 : 1;
        if (e.Bearer)
        {
            // The great sword on the back of the marshal who carries a weapon.
            var hilt = q + new Vec(-side * 26, -70); var point = q + new Vec(side * 8, -14); var along = Unit(point - hilt); var across = Skuodas.Run.Cross(along);
            Line(hilt, point, Ink, 9); Line(hilt + along * 14, point, Sand, 5); Line(hilt, hilt + along * 14, Bronze, 5);
            Line(hilt + along * 14 - across * 10, hilt + along * 14 + across * 10, Gold, 5);
        }
        var tint = e.Flash > s.Tick ? new Color(255, 152, 113) : e.Ice > s.Tick ? Ice : e.Stunned > s.Tick ? Sand : Color.White;
        var (sheet, cell) = FoePose(s, e);
        Cell(sheet, cell, q, left, tint);
        if (e.Pin > s.Tick) ArtFx("pin", q, .3f, z: 2);
    }
    void Marks(Run s, Soldier e)
    {
        var q = Feet(e.P); var spot = figures.Foes.GetValueOrDefault(e.D.Id) ?? new(-90, -103);
        int side = e.Face.X < 0 ? -1 : 1, x = (int)q.X, bar = (int)q.Y + spot.Bar, intent = (int)q.Y + spot.Intent, w = e.Boss ? 80 : e.Elite ? 52 : 36;
        bool warns = e.Wind > s.Tick, hurt = e.Hp < e.Max;
        if (e.Burn > s.Tick) Glow(q, 32, Warn * .65f);
        if (e.Shock > s.Tick) Glow(q - new Vec(0, 24), 32, Teal * .38f);
        if (hurt || e.Elite)
        {
            Box(x - w / 2 - 2, bar - 2, w + 4, 8, Ink); Box(x - w / 2, bar, Math.Max(2, w * e.Hp / e.Max), 4, e.Elite ? Gold : Red);
            if (e.Stagger > 0) Box(x - w / 2, bar + 4, w * e.Stagger / 100, 2, Sand);
        }
        if (e.Mark > s.Tick) Diamond(new(x - w / 2 - 11, bar + 2), 6, Gold, 2);
        if (e.Blessed > s.Tick)
        {
            int t = s.Tick % 30; Signal("heal", t < 8 ? 0 : t < 15 ? 1 : t < 23 ? 2 : 3, new(x + w / 2 + 11, bar + 2));
        }
        if (warns) Signal("intent", e.Wind - s.Tick <= Skuodas.Run.Lock(e) ? 1 : 0, new(x, intent));
        else if (e.Broken > s.Tick) Diamond(new(x, intent), 6, Fog, 2);
        if (e.Bearer) { Diamond(new(x, intent - 24), 14, Gold, 4); Diamond(new(x, intent - 24), 6, Paper, 2); }
        if (s.Quarry == e)
        {
            int age = Math.Max(0, s.Tick - (s.RescueUntil - Skuodas.Run.RescueFrames));
            Signal("patron.giltine", age < 16 ? age / 2 : 8 + (age - 16) / 6 % 8, new(x, intent - 24));
        }
        if (e.Stunned > s.Tick) Ring(new(x, bar + 16), 14, Paper, .32f, 16, width: 2);
        if (e.Spent > s.Tick) Ring(new(x, bar + 34), 18, Gold, .32f, 16, width: 3);
        if (e.Standard > s.Tick)
        {
            // A small pennon: this one is driven by a standard.
            var pin = new Vec(x - side * 18, bar + 14);
            Line(pin, pin + new Vec(0, 16), Bronze, 2); Line(pin + new Vec(0, 2), pin + new Vec(-side * 10, 5), Cloth(e), 4);
        }
        if (e.Order > s.Tick) Line(q + new Vec(-11, 4), q + new Vec(11, 4), Cloth(e), 3);
        if (e.Curse > s.Tick) for (int j = 0; j < e.Stacks; j++) Dot(new(x + 20, bar + 16 + j * 8), new Color(233, 145, 204), 5);
        if (e.Poison.Count > 0) Dot(q - new Vec(20, 6), Green, 6);
    }
    void Foes(Run s)
    {
        var visible = Visible(s);
        DrawnFinds(s); Hazards(s);
        foreach (var e in visible) WarningSignal(s, e, true);
        Among(s, visible);
        foreach (var e in visible) WarningSignal(s, e, false);
        foreach (var e in visible) Marks(s, e);
    }
    // The enemies from far to near, with the trees and huts between them. What stands in front of an enemy covers part of him.
    void Among(Run s, Soldier[] visible)
    {
        int next = 0; List<Prop> front = [];
        foreach (var p in nearby.Where(p => p.Box.Height >= 32 && visible.Any(e => Before(p, e.P * 16))).OrderBy(p => p.Foot))
        {
            if (next < visible.Length && visible[next].P.Y * 16 < p.Foot)
            {
                Veil(s, front, .62f); front.Clear();
                while (next < visible.Length && visible[next].P.Y * 16 < p.Foot) Foe(s, visible[next++]);
            }
            front.Add(p);
        }
        Veil(s, front, .62f);
        while (next < visible.Length) Foe(s, visible[next++]);
    }
    static Rectangle Body(Vec at) => new(Round(at.X) - 24, Round(at.Y) - 50, 48, 52);
    static bool Before(Prop p, Vec at) => at.Y < p.Foot && p.Box.Intersects(Body(at));
    static readonly BlendState
        SetAlpha = new() { ColorWriteChannels = ColorWriteChannels.Alpha, ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.Zero, AlphaSourceBlend = Blend.One, AlphaDestinationBlend = Blend.Zero },
        MostAlpha = new() { ColorWriteChannels = ColorWriteChannels.Alpha, ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.One, AlphaSourceBlend = Blend.One, AlphaDestinationBlend = Blend.One, AlphaBlendFunction = BlendFunction.Max },
        ByAlpha = new() { ColorWriteChannels = ColorWriteChannels.Red | ColorWriteChannels.Green | ColorWriteChannels.Blue, ColorSourceBlend = Blend.DestinationAlpha, ColorDestinationBlend = Blend.InverseDestinationAlpha, AlphaSourceBlend = Blend.One, AlphaDestinationBlend = Blend.Zero };
    // Lays the finished ground over the figures again, but only where these trees and huts are painted on it. Night, fog and rain light stay right,
    // and where nobody stands behind them nothing changes. The alpha of the frame serves as the stencil and is full again afterwards.
    void Veil(Run s, List<Prop> front, float strength, Rectangle? only = null)
    {
        if (front.Count == 0) return;
        var area = front.Select(p => p.Box).Aggregate(Rectangle.Union);
        area.Inflate(6, 6); area.Offset(-(int)scroll.X, -(int)scroll.Y);
        area = Rectangle.Intersect(area, new(0, 0, 640, 360));
        if (only is { } part) area = Rectangle.Intersect(area, part);
        if (area.IsEmpty) return;
        var wide = new Rectangle(area.X * 2, area.Y * 2, area.Width * 2, area.Height * 2);
        batch.End();
        batch.Begin(blendState: SetAlpha); batch.Draw(pixel, wide, Color.Transparent); batch.End();
        batch.Begin(blendState: MostAlpha, samplerState: SamplerState.LinearClamp, transformMatrix: Matrix.CreateScale(2));
        foreach (var p in front) Plant(p, Color.White * strength, s.Tick / 5 * 5 / 60f);
        batch.End();
        batch.Begin(blendState: ByAlpha, samplerState: SamplerState.PointClamp); batch.Draw(ground, wide, area, Color.White); batch.End();
        batch.Begin(blendState: SetAlpha); batch.Draw(pixel, wide, Color.White); batch.End();
        Begin();
    }
    void Hero(Run s)
    {
        var q = Feet(s.P); int age = s.Tick - rescued;
        if (age >= 0 && age < RescueTicks)
            Cell("patron.giltine", Attack + age * 5 / RescueTicks, q + new Vec(rescueLeft ? 76 : -76, -8), rescueLeft, Color.White * Math.Clamp((RescueTicks - age) / 16f, 0, 1));
        int pose = HeroPose(s, out bool left);
        Cell(s.Hero.Id, pose, q, left, s.Safe > s.Tick && s.Tick % 8 < 3 ? Ice : Color.White);
        // The hero is covered far less than the enemies. One must never lose sight of him.
        var body = Body(s.P * 16); body.Offset(-(int)scroll.X, -(int)scroll.Y);
        Veil(s, nearby.Where(p => p.Box.Height >= 32 && Before(p, s.P * 16)).ToList(), .3f, body);
    }
    void Fight(Run s)
    {
        Foes(s); batch.End();
        BeginDoubled(); Air(s); batch.End();
        Begin(); Hero(s); batch.End();
        BeginDoubled();
        if (s.Shield > 0) Ring(Screen(s.P) - new Vec(0, 18), 24, Ice * .8f);
        Weather(s); batch.End();
        Begin();
    }
}
