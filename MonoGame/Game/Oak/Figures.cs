using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// Heroes, enemies and their marks. They are drawn straight onto the 1280 × 720 frame, one pixel of the art to one pixel of the frame.
// Small marks on the ground and the weather are half as fine: 640 × 360, doubled.
// The sheets are made by Tools/figures.py. Which pose is shown when is set in figures.json.
public sealed partial class CrossingGame
{
    record Beat(int Lead, int After);
    // Before: the poses that lead up to the blow. After: the poses from the blow on, each for an equal share of the time.
    record Swing(int First, int[] Before, int[] After);
    // Bar and Intent: heights over the feet. Crown, Mouth and Fallen: where the head is, standing and in each cell of the .hurt sheet.
    record Spot(int Bar, int Intent, int[]? Crown = null, int[]? Mouth = null, int[][]? Fallen = null);
    record SignalCell(int[] Tile, int[] Anchor);
    // Air: how much of the night and the weather each kind of thing takes on, from 0 to 1. The ground takes all of it. Warnings, flames and ordinary weapon effects are missing here: they stay bright. Joined, water and embers belong to the joined weapons.
    // Turn: from how many degrees above or below the horizontal the hero strikes on the diagonal, and from how many straight up or down.
    record FigureBook(float Stride, int[] Idle, Beat Still, Beat Moving, float[] Turn, Dictionary<string, float> Air, Dictionary<string, Swing> Actions, Dictionary<string, Spot> Foes, Dictionary<string, SignalCell> Signals, Dictionary<string, Strip> Effects);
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

    // Yield: how much the lower half gives way to a warning on the ground, 0 to 1. The head and the hands always stay.
    void Cell(string key, int cell, Vec feet, bool left, Color tint, float yield = 0)
    {
        if (Sheet("Figures/" + key) is not { } sheet)
        {
            Box((int)feet.X - 13, (int)feet.Y - 50, 26, 50, Bronze); Box((int)feet.X - 8, (int)feet.Y - 68, 16, 16, Sand); return;
        }
        int columns = sheet.Width / CellWidth;
        void Part(int top, int height, float alpha) => batch.Draw(sheet, P(feet), new Rectangle(cell % columns * CellWidth, cell / columns * CellHeight + top, CellWidth, height), tint * alpha, 0,
            new Vector2(left ? CellWidth - FootX : FootX, FootY - top), 1, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        if (yield <= 0) { Part(0, CellHeight, 1); return; }
        Part(0, 64, 1);
        for (int y = 64; y < CellHeight; y += 8) Part(y, 8, 1 - .85f * yield * Math.Min(1, (y - 56) / 20f));
    }
    void Signal(string key, int cell, Vec at, float angle = 0, float alpha = 1)
    {
        if (Sheet("Signals/" + key) is not { } sheet) return;
        var s = figures.Signals[key]; int w = s.Tile[0], h = s.Tile[1], columns = sheet.Width / w;
        batch.Draw(sheet, P(at), new Rectangle(cell % columns * w, cell / columns * h, w, h), Color.White * alpha, angle, new Vector2(s.Anchor[0], s.Anchor[1]), 1, SpriteEffects.None, 0);
    }
    int Rest(int tick)
    {
        int t = tick % figures.Idle.Sum(), cell = 0;
        while (t >= figures.Idle[cell]) t -= figures.Idle[cell++];
        return cell;
    }
    int Step(float walked) => 4 + (int)(walked / figures.Stride * 8) % 8;

    // The rows of a .hammer, .sweep, .spear or .fork sheet. Its cells are taller than the others, because the weapon reaches farther up and down.
    enum Way { Up, UpSide, DownSide, Down, Side }
    const int TallCell = 144, TallFoot = 112;
    Way Turned(Vec aim)
    {
        float steep = MathF.Atan2(Math.Abs(aim.Y), Math.Abs(aim.X)) * 180 / MathF.PI; bool up = aim.Y < 0;
        return steep < figures.Turn[0] ? Way.Side : steep < figures.Turn[1] ? up ? Way.UpSide : Way.DownSide : up ? Way.Up : Way.Down;
    }
    // The hero with a melee weapon, struck in one of eight directions. False when the blow goes to the side or the sheet is missing.
    bool Blow(string hero, string weapon, Way way, int pose, Vec feet, bool left, Color tint)
    {
        if (way == Way.Side || Sheet($"Figures/{hero}.{weapon}") is not { } sheet) return false;
        batch.Draw(sheet, P(feet), new Rectangle(pose * CellWidth, (int)way * TallCell, CellWidth, TallCell), tint, 0,
            new Vector2(left ? CellWidth - FootX : FootX, TallFoot), 1, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        return true;
    }

    // The starting weapon always shows its swing. Another weapon shows its own only while the starting weapon rests.
    int HeroPose(Run s, out bool left, out string weapon, out Way way)
    {
        left = s.Left; weapon = ""; way = Way.Side;
        var beat = s.Moving ? figures.Moving : figures.Still;
        var own = s.Slots.FirstOrDefault(a => a.Id == s.Hero.Starter) ?? s.Slots[0];
        foreach (var a in s.Slots.OrderByDescending(a => a == own ? int.MaxValue : a.Cast))
        {
            // A joined weapon has no poses of its own. Whatever is thrown or sent out leaves the hero with empty hands for a moment.
            if (a.Joined && a.Id is not ("cuckoo" or "wolf" or "procession" or "plough") && s.Tick - a.Cast < beat.After)
            {
                if (Math.Abs(a.Aim.X) > .1f) left = a.Aim.X < 0;
                var throwing = figures.Actions["jar"]; return throwing.First + throwing.After[^1];
            }
            if (!figures.Actions.TryGetValue(a.Id, out var act)) continue;
            int age = s.Tick - a.Cast; bool melee = a.Id is "hammer" or "sweep" or "spear" or "fork";
            if (age < beat.After)
            {
                if (Math.Abs(a.Aim.X) > .1f) left = a.Aim.X < 0;
                if (melee) { weapon = a.Id; way = Turned(a.Aim); }
                return act.First + act.After[age * act.After.Length / beat.After];
            }
            if (a == own && s.Poised(a, beat.Lead))
            {
                // The turn towards the enemy belongs to the raising of the weapon.
                if (melee && s.Aiming(a) is { } aim) { if (Math.Abs(aim.X) > .1f) left = aim.X < 0; weapon = a.Id; way = Turned(aim); }
                return act.First + act.Before[(beat.Lead - (a.Due - s.Tick)) * act.Before.Length / beat.Lead];
            }
        }
        return s.Moving ? Step(s.Walk) : Rest(s.Tick);
    }
    (string sheet, int cell) FoePose(Run s, Soldier e)
    {
        string id = e.D.Id; int left = e.Wind - s.Tick;
        if (e.Leap > s.Tick) return (id, Attack + 3);
        bool stunned = e.Stunned > s.Tick, frozen = e.Ice > s.Tick && !stunned;
        // A stun is seen at once, also in the middle of his own blow.
        if (left <= 0 && !frozen && (stunned || s.Tick - e.Released >= 18) && e.Role != "knight" && Shaken(s, e) is { } shaken) return shaken;
        if (e.Role == "knight")
        {
            string charge = id + ".charge";
            if (e.Rush > s.Tick) return (charge, 1 + s.Tick / 5 % 2);
            if (e.Spent > s.Tick || e.Stunned > s.Tick) return (charge, frozen ? 3 : 3 + s.Tick / 15 % 2);
            if (e.Charging && left > 0) return (charge, 0);
        }
        // Ice holds one pose until it breaks.
        if (frozen) return (id, e.Treads ? Step(e.Walk) : 0);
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
        if (left <= 0 && e.Role == "knight" && Shaken(s, e) is { } reeling) return reeling;
        int age = s.Tick - e.Released;
        if (age < 18) return (id, Attack + (age < 8 ? 3 : 4));
        return (id, e.Treads ? Step(e.Walk) : Rest(s.Tick + e.Id * 37));
    }
    static int Telling(Soldier e) => Frames(e.Charging ? Ways.ChargeTell : e.Second ? e.D.Attack.Delay : e.D.Attack.Tell);
    // The drawn warning of this attack, if there is one. Without it Battle.cs draws plain lines.
    string? SignalOf(Soldier e)
    {
        string? key = e.Charging ? "charge" : e.Role switch
        {
            "sheet" => "plague.sheet", "grain" => "plague.grain", "priest" or "wraith" => "warn-spot", "shield" => "warn-levy",
            "spear" or "zaltys" or "marshal" or "bow" or "vele" or "kaukas" => e.Role, var role => "warn-" + role
        };
        return figures.Signals.ContainsKey(key) && Sheet("Signals/" + key) != null ? key : null;
    }
    // Over how many ticks the thorns grow. A charge, a spirit and the plague never move their aim, so theirs grow from the beginning.
    static int Span(Soldier e, string key) => key == "charge" || key.StartsWith("plague") || e.D.Faction == "night" ? Telling(e) : Math.Min(Telling(e), Skuodas.Run.Lock(e));
    // All warnings lie on the ground, under the figures. Until the aim is fixed the first of them follows it faintly.
    void WarningSignal(Run s, Soldier e)
    {
        int left = e.Wind - s.Tick;
        if (left <= 0 || SignalOf(e) is not { } key) return;
        int span = Span(e, key), count = key.StartsWith("plague") ? 8 : 4; bool set = left <= span;
        int cell = set ? Math.Min(count - 1, (span - left) * count / span) : 0;
        float angle = Angle(e.Face), alpha = set ? 1 : .42f;
        switch (key)
        {
            case "plague.sheet": Signal(key, cell, Feet(e.Aim), Angle(Skuodas.Run.Cross(e.Face))); break;
            case "plague.grain": for (int j = 0; j < 3; j++) Signal(key, cell, Feet(Skuodas.Run.Patch(e, j))); break;
            case "kaukas": Signal(key, cell, Feet(e.Aim)); break;
            case "warn-spot": Signal(key, cell + (e.Role == "wraith" ? 4 : 0), Feet(e.Aim), 0, alpha); break;
            case "bow" when e.D.Faction == "livonian": for (int j = -1; j <= 1; j += 2) Signal(key, cell, Feet(e.P), angle + j * .095f, alpha); break;
            default: Signal(key, cell, Feet(e.P), angle, alpha); break;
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
        var q = Feet(e.P); bool left = e.Left; if (e.Drunk > s.Tick) q.X += MathF.Round(4 * Sin((s.Tick + e.Id * 23) * .09f));
        var tint = e.Flash > s.Tick ? new Color(255, 152, 113) : e.Ice > s.Tick ? Ice : Dimmed(s, e.D.Faction == "night" ? "spirit" : "enemy");
        var (sheet, cell) = FoePose(s, e);
        float yield = Yield(s, e);
        Kindled(s, e, q, left, yield, true); Clasped(s, e, q, false);
        Cell(sheet, cell, q, left, e.Flash > s.Tick ? tint : Coloured(s, e, tint), yield);
        Suffering(s, e, q, left, yield); Kindled(s, e, q, left, yield, false); Clasped(s, e, q, true);
        if (e.Pin > s.Tick) { if (Drawn("pin")) Cycle("pin", q, s.Tick); else ArtFx("pin", q, .3f, z: 2); }
        if (e.Ice > s.Tick && Drawn("frozen")) Once("frozen", q, Math.Clamp(1 - (e.Ice - s.Tick) / 60f, 0, 1), alpha: .85f);
    }
    void Marks(Run s, Soldier e)
    {
        var q = Feet(e.P); var spot = figures.Foes.GetValueOrDefault(e.D.Id) ?? new(-90, -103);
        int side = e.Left ? -1 : 1, x = (int)q.X, bar = (int)q.Y + spot.Bar, intent = (int)q.Y + spot.Intent, w = e.Boss ? 80 : e.Elite ? 52 : 36;
        bool warns = e.Wind > s.Tick, hurt = e.Hp < e.Max;
        if (e.Burn > s.Tick) Glow(q, 32, Warn * (.65f * Among(s) * (1 - .85f * Yield(s, e))));
        if (e.News == 2 && e.Doom > s.Tick) Twig(q + new Vec(-16, 3), .3f);
        if (hurt || e.Elite)
        {
            Box(x - w / 2 - 2, bar - 2, w + 4, 8, Ink); Box(x - w / 2, bar, Math.Max(2, w * e.Hp / e.Max), 4, e.Elite ? Gold : Red);
            if (e.Stagger > 0) Box(x - w / 2, bar + 4, w * e.Stagger / 100, 2, Sand);
        }
        Badges(s, e, x + w / 2 + 12, bar + 2); Tallies(s, e, q, spot.Bar);
        if (e.Blessed > s.Tick)
        {
            int t = s.Tick % 30; Signal("heal", t < 8 ? 0 : t < 15 ? 1 : t < 23 ? 2 : 3, new(x - w / 2 - 11, bar + 2));
        }
        if (warns) Signal("intent", e.Wind - s.Tick <= Skuodas.Run.Lock(e) ? 1 : 0, new(x, intent));
        else if (e.Broken > s.Tick) Diamond(new(x, intent), 6, Fog, 2);
        if (e.Bearer) { Diamond(new(x, intent - 24), 14, Gold, 4); Diamond(new(x, intent - 24), 6, Paper, 2); }
        if (s.Quarry == e)
        {
            int age = Math.Max(0, s.Tick - (s.RescueUntil - Skuodas.Run.RescueFrames));
            Signal("patron.giltine", age < 16 ? age / 2 : 8 + (age - 16) / 6 % 8, new(x, intent - 24));
        }
        if (e.Stunned > s.Tick) { if (Drawn("stun")) Cycle("stun", new(x, bar + 16), s.Tick); else Ring(new(x, bar + 16), 14, Paper, .32f, 16, width: 2); }
        if (e.Spent > s.Tick) Ring(new(x, bar + 34), 18, Gold, .32f, 16, width: 3);
        if (e.Standard > s.Tick)
        {
            // A small pennon: this one is driven by a standard.
            var pin = new Vec(x - side * 18, bar + 14);
            Line(pin, pin + new Vec(0, 16), Bronze, 2); Line(pin + new Vec(0, 2), pin + new Vec(-side * 10, 5), Cloth(e), 4);
        }
        if (e.Order > s.Tick) Line(q + new Vec(-11, 4), q + new Vec(11, 4), Cloth(e), 3);
    }
    void Foes(Run s)
    {
        var visible = Visible(s);
        Hazards(s);
        foreach (var e in visible) WarningSignal(s, e);
        batch.Draw(litter, Vector2.Zero, Color.White);
        Among(s, visible);
        foreach (var e in visible) Marks(s, e);
    }
    // The enemies from far to near, with the trees and huts between them. What stands in front of an enemy covers part of him.
    void Among(Run s, Soldier[] visible)
    {
        // The dead and the boxes lie among the living, each at its own depth.
        bool Near(Vec at) => Feet(at) is { X: > -120 and < 1400, Y: > -40 and < 860 };
        var all = visible.Select(e => (Y: e.P.Y, At: e.P, Room: Body(e.P * 32), Draw: (Action)(() => Foe(s, e))))
            .Concat(s.Dead.Where(d => s.Tick - d.Tick < 60 && Near(d.P)).Select(d => (Y: d.P.Y, At: d.P, Room: Body(d.P * 32), Draw: (Action)(() => Body(s, d))))
            .Concat(s.Caches.Where(c => Near(c.P)).Select(c => (Y: c.P.Y, At: c.P, Room: Body(c.P * 32), Draw: (Action)(() => Chest(s, c)))))
            .Concat(Standing(s).Where(v => Feet(v.At) is { X: > -220 and < 1500, Y: > -120 and < 960 }))).OrderBy(v => v.Y).ToArray();
        int next = 0; List<Prop> front = [];
        foreach (var p in nearby.Where(p => p.Box.Height >= 64 && all.Any(v => v.At.Y * 32 < p.Foot && p.Box.Intersects(v.Room))).OrderBy(p => p.Foot))
        {
            if (next < all.Length && all[next].Y * 32 < p.Foot)
            {
                Veil(s, front, .62f); front.Clear();
                while (next < all.Length && all[next].Y * 32 < p.Foot) all[next++].Draw();
            }
            front.Add(p);
        }
        Veil(s, front, .62f);
        while (next < all.Length) all[next++].Draw();
    }
    static Rectangle Body(Vec at) => new(Round(at.X) - 48, Round(at.Y) - 100, 96, 104);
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
        area.Inflate(12, 12); area.Offset(-2 * (int)scroll.X, -2 * (int)scroll.Y);
        area = Rectangle.Intersect(area, new(0, 0, 1280, 720));
        if (only is { } part) area = Rectangle.Intersect(area, part);
        if (area.IsEmpty) return;
        batch.End();
        batch.Begin(blendState: SetAlpha); batch.Draw(pixel, area, Color.Transparent); batch.End();
        batch.Begin(blendState: MostAlpha, samplerState: SamplerState.PointClamp);
        foreach (var p in front) Plant(p, Color.White * strength, s.Tick);
        batch.End();
        batch.Begin(blendState: ByAlpha, samplerState: SamplerState.PointClamp); batch.Draw(field, area, area, Color.White); batch.End();
        batch.Begin(blendState: SetAlpha); batch.Draw(pixel, area, Color.White); batch.End();
        Begin();
    }
    void Hero(Run s)
    {
        var q = Feet(s.P); int age = s.Tick - rescued;
        if (age >= 0 && age < RescueTicks)
            Cell("patron.giltine", Attack + age * 5 / RescueTicks, q + new Vec(rescueLeft ? 76 : -76, -8), rescueLeft, Color.White * Math.Clamp((RescueTicks - age) / 16f, 0, 1));
        int pose = HeroPose(s, out bool left, out string weapon, out var way);
        var hurt = HeroShaken(s, pose);
        var tint = s.Safe > s.Tick && s.Tick % 8 < 3 ? Ice : Dimmed(s, "hero");
        if (hurt != null || weapon == "" || !Blow(s.Hero.Id, weapon, way, pose - figures.Actions[weapon].First, q, left, tint))
            Cell(hurt == null ? s.Hero.Id : s.Hero.Id + ".hurt", hurt ?? pose, q, left, tint);
        // The hero is covered far less than the enemies. One must never lose sight of him.
        var body = Body(s.P * 32); body.Offset(-2 * (int)scroll.X, -2 * (int)scroll.Y);
        Veil(s, nearby.Where(p => p.Box.Height >= 64 && Before(p, s.P * 32)).ToList(), .3f, body);
    }
    void Fight(Run s)
    {
        Foes(s); Air(s); Hero(s); batch.End();
        BeginDoubled();
        if (s.Shield > 0) Ring(Screen(s.P) - new Vec(0, 18), 24, Ice * .8f);
        Weather(s); batch.End();
        Begin();
    }
}
