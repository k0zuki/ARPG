using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// Weapons, hits, conditions and supports, drawn one point of the art to one point of the 1280 × 720 frame.
// The sheets come from Tools/figures.py. Their cells, anchors and lengths are in figures.json. Without a sheet the older, coarser clip is shown.
public sealed partial class CrossingGame
{
    record Strip(int[] Tile, int[] Anchor, int Frames, int Ticks, bool Loop);
    bool Drawn(string key) => figures.Effects.ContainsKey(key) && Sheet("Effects/" + key) != null;
    // The art faces right. Turned to the left it is mirrored, so that it never stands on its head.
    void Stamp(string key, int cell, int row, Vec at, float angle, Vec scale, Color tint)
    {
        var a = figures.Effects[key]; int w = a.Tile[0], h = a.Tile[1]; bool over = Cos(angle) < -.01f;
        batch.Draw(Sheet("Effects/" + key)!, new Vector2(at.X, at.Y), new Rectangle(cell * w, row * h, w, h), tint, angle,
            new Vector2(a.Anchor[0], over ? h - a.Anchor[1] : a.Anchor[1]), new Vector2(scale.X, scale.Y), over ? SpriteEffects.FlipVertically : SpriteEffects.None, 0);
    }
    // Plays once: time runs from 0 to 1.
    void Once(string key, Vec at, float time, float angle = 0, int row = 0, float z = 1, float alpha = 1, Color? tint = null)
    {
        int n = figures.Effects[key].Frames;
        Stamp(key, Math.Clamp((int)(time * n), 0, n - 1), row, at, angle, new(z, z), (tint ?? Color.White) * alpha);
    }
    int Turn(string key, int tick) { var a = figures.Effects[key]; return tick % a.Ticks * a.Frames / a.Ticks; }
    void Cycle(string key, Vec at, int tick, float angle = 0, int row = 0, float z = 1, float alpha = 1) => Stamp(key, Turn(key, tick), row, at, angle, new(z, z), Color.White * alpha);

    // A growing ring is laid from short joined pieces, with their upper edge outward.
    void Hoop(string key, Vec at, float r, int tick, float alpha)
    {
        if (r < 14) return;
        float round = MathF.Tau * r; int n = Math.Max(8, (int)(round / 32)), cell = Turn(key, tick);
        var scale = new Vec(round / n / 32 + .03f, 1);
        for (int i = 0; i < n; i++)
        {
            float a = MathF.Tau * i / n; var p = at + Dir(a) * r;
            if (p.X < -20 || p.Y < -20 || p.X > 1300 || p.Y > 740) continue;
            var t = figures.Effects[key]; batch.Draw(Sheet("Effects/" + key)!, new Vector2(p.X, p.Y), new Rectangle(cell * 32, 0, 32, 32), Color.White * alpha, a + MathF.PI / 2,
                new Vector2(t.Anchor[0], t.Anchor[1]), new Vector2(scale.X, scale.Y), SpriteEffects.None, 0);
        }
    }
    // Lightning from one to another, also from joined pieces.
    void Bolt(Vec from, Vec to, int tick, float alpha)
    {
        var way = to - from; float length = way.Length(); if (length < 4) return;
        int n = Math.Max(1, (int)MathF.Round(length / 64));
        for (int i = 0; i < n; i++) Stamp("arc", Turn("arc", tick + i * 4), 0, from + way * ((i + .5f) / n), Angle(way), new(length / n / 64, 1), Color.White * alpha);
    }

    // Warnings near the hero whose aim is already fixed. The hero's own effects, the finds and covering soldiers give way to these.
    // Since counts the ticks in which the blow has been about to land. It is zero or less before that.
    readonly List<(Soldier e, int since)> threats = [];
    // The last ticks before a blow in which soldiers and flames in its way fade.
    const int Imminent = 36;
    void Threats(Run s, Soldier[] visible)
    {
        threats.Clear();
        foreach (var e in visible)
        {
            int left = e.Wind - s.Tick;
            if (left > 0 && SignalOf(e) is { } key && Span(e, key) is var span && left <= span && Beside(e, s.P) < 2) threats.Add((e, Math.Min(span, Imminent) - left + 1));
        }
    }
    // How far a place is from the ground this blow will strike, in tiles. Zero or less is inside.
    static float Beside(Soldier e, Vec p)
    {
        string k = e.Role;
        if (e.Charging) return Segment(p, e.P, e.Aim) - 1.1f;
        if (k == "sheet") { var edge = Skuodas.Run.Cross(e.Face) * 3.2f; return Segment(p, e.Aim - edge, e.Aim + edge) - .85f; }
        if (k == "grain") return Enumerable.Range(0, 3).Min(i => Dist(p, Skuodas.Run.Patch(e, i))) - 1.1f;
        if (Skuodas.Run.LineAttack(k)) return Segment(p, e.P, e.Aim) - (k == "bow" && e.D.Faction == "livonian" ? 1 : Skuodas.Run.Lane(k));
        if (Skuodas.Run.SpotAttack(k)) return Dist(p, e.Aim) - 1.32f;
        float past = Dist(p, e.P) - Skuodas.Run.Reach(k);
        return Vec.Dot(Unit(p - e.P), e.Face) >= MathF.Cos(Skuodas.Run.Arc(k)) ? past : Math.Max(past, 1);
    }
    float Quiet(Vec at, float radius = 0, float least = .45f)
    {
        float near = 9; foreach (var (e, _) in threats) near = Math.Min(near, Beside(e, at) - radius);
        return near <= .3f ? least : near >= 1.3f ? 1 : least + (1 - least) * (near - .3f);
    }
    // How much of a soldier's lower half and of the flames on him gives way, because another's blow is about to land there.
    // His legs cover the ground up to a tile behind his feet, so that counts too.
    float Yield(Run s, Soldier e)
    {
        if (e.D.Faction is not ("livonian" or "teutonic") || e.Boss || e.Bearer || e.Pray > 0 || e.Rush > s.Tick || e.Spent > s.Tick) return 0;
        float most = 0;
        foreach (var (t, since) in threats)
        {
            if (t == e || since <= 0) continue;
            float near = Math.Min(Beside(t, e.P), Math.Min(Beside(t, e.P - new Vec(0, .5f)), Beside(t, e.P - new Vec(0, 1))));
            if (near < .45f) most = Math.Max(most, Math.Min(1, since / 6f));
        }
        return most;
    }

    static readonly string[] Small = ["marked", "cursed", "poisoned", "burning", "shocked", "wet", "bleeding", "slowed", "confused", "bare", "iron"];
    // The conditions of one enemy as small signs beside the health bar. In a crowd only the most telling ones.
    void Badges(Run s, Soldier e, int x, int y)
    {
        if (!Drawn("status")) return;
        int room = e.Elite ? 5 : 3, frame = s.Tick / 24 % 2;
        void Sign(int row, bool on)
        {
            if (!on || room == 0) return;
            Stamp("status", frame, row, new(x, y), 0, Vec.One, Color.White); x += 17; room--;
        }
        int Row(string id) => Array.IndexOf(Small, id);
        Sign(10 + Math.Clamp(e.Charges, 1, 3), e.Charges > 0);
        Sign(Row("marked"), e.Mark > s.Tick); Sign(Row("cursed"), e.Curse > s.Tick); Sign(Row("iron"), e.Impale > 0);
        Sign(Row("burning"), e.Burn > s.Tick); Sign(Row("poisoned"), e.Poison.Count > 0); Sign(Row("bleeding"), e.Bleed > s.Tick);
        Sign(Row("shocked"), e.Shock > s.Tick); Sign(Row("confused"), e.Confuse > s.Tick); Sign(Row("slowed"), e.Slow > s.Tick || e.Hobbled > s.Tick);
        Sign(Row("bare"), (e.Armour == 0 || e.Bared > s.Tick) && e.D.Armour > 0); Sign(Row("wet"), e.Wet > s.Tick);
    }

    // How strongly each fire and puddle shows. It gives way to a warning gently, because a large fire must not flicker.
    readonly Dictionary<Skuodas.Area, float> calm = [];
    float Calm(Skuodas.Area pool, float to) => calm[pool] = calm.TryGetValue(pool, out float now) ? now + (to - now) * .25f : to;
    // The echoes of a night spirit. They are a danger, so no tree covers them.
    void Nightmares(Run s)
    {
        foreach (var a in s.Areas)
        {
            if (a.Start > s.Tick || a.Kind != "nightmare") continue;
            var at = Feet(a.P); int age = s.Tick - a.Start; float r = a.Radius * 32;
            if (Sheet("Signals/nightmare") != null) Signal("nightmare", age < 66 ? age * 8 / 66 : Math.Min(9, 8 + (age - 66) / 7), at);
            else { Ring(at, r, Ice, width: 2); Ring(at, r * (1 - Math.Min(1, age / 66f)), Paper, width: 2); }
        }
    }
    // What the hero leaves on the ground, under all figures.
    void Pools(Run s)
    {
        foreach (var gone in calm.Keys.Where(k => !s.Areas.Contains(k)).ToArray()) calm.Remove(gone);
        foreach (var a in s.Areas)
        {
            if (a.Start > s.Tick || a.Kind is "plague" or "nightmare") continue;
            var at = Feet(a.P); int age = s.Tick - a.Start; float r = a.Radius * 32;
            float fade = Math.Clamp(Math.Min(age / 8f, (a.Until - s.Tick) / 16f), 0, 1) * Calm(a, Quiet(a.P, a.Radius, a.C is { Slot.Joined: true } ? .5f : .3f));
            if (Soil(s, a, at, fade)) continue;
            // What a burning man leaves is a small patch of the same coals.
            string floor = a.Kind == "sparks" ? "coals" : a.Kind;
            if (Drawn(floor)) Cycle(floor, at, s.Tick + (int)(a.P.X * 7), z: r / (floor == "coals" ? 64 : 96), alpha: fade);
            else { ArtFx(floor, at, age / (float)(a.Until - a.Start), 0, 2 * a.Radius / 3, .86f); Ring(at, r, (a.Kind == "wet" ? Ice : Gold) * .44f, 1, 42, width: 2); }
        }
        Growth(s);
        foreach (var w in s.Waves)
        {
            var at = Feet(w.P); float r = w.R * 32;
            string key = w.Voice < 0 ? "ring-return" : w.C.Id == "drum" ? "ring-drum" : w.Voice == 1 ? "ring-answer" : "ring-song";
            // The echo of an earlier place sounds fainter than the hero's own voice.
            if (Drawn(key)) Hoop(key, at, r, s.Tick, w.Voice == 2 ? .5f : .9f);
            else Ring(at, r, (w.Voice switch { 0 => Paper, 1 => Green, -1 => Gold, _ => Ice }) * .79f, 1, 88, width: w.C.Id == "drum" ? 6 : 2);
        }
    }

    static string Hit(string id) => "hit-" + id[4..] switch { "bolt" => "lightning", "frost" => "cold", "eye" => "spirit", "bone" => "omen", "honey" => "sting", var same => same };
    // Which row of a weapon's sheet: plain iron, lightning or cold.
    static int Element(Func<string, bool> has) => has("bolt") ? 1 : has("frost") ? 2 : 0;
    // Dangers, and what announces something, lie over the trees. So does the hero's own ring.
    static bool Danger(Skuodas.Effect v) => v.Id is "roar" or "stare" || v.Id.StartsWith("spirit-");
    void Air(Run s)
    {
        batch.Draw(flying, Vector2.Zero, Color.White);
        foreach (var q in s.Shots) if (q.Owner != null) DrawShot(s, q);
        foreach (var v in s.Fx) if (v.Text == "" && Danger(v)) Show(s, v);
        var hero = Feet(s.P);
        Glow(hero - new Vec(0, 30), 72, Gold * .18f);
        Ring(hero, 22, s.Safe > s.Tick ? Ice : Paper, .42f, 28, width: 2);
    }
    // Everything of the hero's that flies or bursts, each at its own depth in the forest.
    IEnumerable<(float Y, Action Draw)> Flying(Run s)
    {
        foreach (var v in Soaring(s)) yield return v;
        foreach (var b in s.Bees) yield return (b.P.Y, () => DrawBee(s, b));
        foreach (var q in s.Shots) if (q.Owner == null) yield return (q.P.Y, () => DrawShot(s, q));
        if (s.RakeUntil > s.Tick && Drawn("velnias-rake"))
        {
            // Five turns around the hero. Each time the rake is drawn in from far away, and fades on the way back out.
            float turn = (1 - (s.RakeUntil - s.Tick) / (float)Frames(T.Rake.Seconds)) * 5, part = turn % 1, angle = turn * MathF.Tau;
            float reach = part < .85f ? 208 - 90 * part / .85f : 118 + 90 * (part - .85f) / .15f;
            float seen = part < .1f ? part / .1f : part < .85f ? 1 : 1 - (part - .85f) / .15f;
            var away = Dir(angle) * reach;
            yield return (s.P.Y + away.Y / 32, () => Cycle("velnias-rake", Feet(s.P) + away, 0, angle, alpha: seen));
        }
        foreach (var v in s.Fx) if (v.Text == "" && !Danger(v)) yield return (Math.Max(v.P.Y, v.End?.Y ?? v.P.Y), () => Show(s, v));
    }
    void DrawBee(Run s, Skuodas.Insect b)
    {
        var p = Feet(b.P) - new Vec(0, 24); Glow(p, 12, Gold * .33f);
        var way = (b.Target?.P ?? s.P) - b.P;
        if (Drawn("bee")) Cycle("bee", p, s.Tick + (int)(b.P.X * 5), way.LengthSquared() > .01f ? Angle(way) : 0, b.C.Has("wax") ? 1 : 0); else Dot(p, Gold, 6);
    }
    void DrawShot(Run s, Skuodas.Shot q)
    {
        var p = Feet(q.P) - new Vec(0, 14); float a = Angle(q.V); bool hostile = q.Owner != null;
        if (q.Lobbed)
        {
            // The barrel flies in a high curve, with its shadow on the ground below.
            float t = Math.Clamp(1 - q.Life / (float)Math.Max(1, q.Life + q.Age), 0, 1); batch.Draw(halo, new Rectangle((int)p.X - 16, (int)p.Y + 9, 32, 11), Color.Black * .7f);
            var up = p - new Vec(0, 20 + 110 * MathF.Sin(MathF.PI * t)); if (!Put("cask", s.Tick / 3 % 8, up, q.V.X < 0)) Dot(up - new Vec(9, 9), Bronze, 18); return;
        }
        string key = hostile ? "arrow-enemy" : q.C!.Id == "jar" ? "jar" : Forms[q.C.Id].Tags.Contains("minion") ? "bee" : q.Returning && Drawn("arrow-return") ? "arrow-return" : "arrow";
        if (!Drawn(key)) { Line(p - Unit(q.V) * 20, p, hostile ? Red : Gold, 4); Dot(p, Paper, 4); return; }
        int row = key switch { "arrow-enemy" => q.Owner!.D.Faction == "livonian" ? 1 : 0, "arrow" => Element(q.C!.Has), "bee" => q.C!.Has("wax") ? 1 : 0, _ => 0 };
        // The hero looses an arrow from the height of the bow. It sinks to the height of a chest within the first three tiles.
        if (q.C?.Id == "bow" && !q.Returning && Dist(q.Start, s.P) < 3) p.Y -= 40 * Math.Max(0, 1 - Dist(q.P, q.Start) / 3);
        Cycle(key, p, s.Tick, key == "jar" ? 0 : a, row);
    }
    void Show(Run s, Skuodas.Effect v)
    {
        var p = Feet(v.P); float t = (s.Tick - v.Start) / (float)v.Life;
        var end = v.End is { } far ? Feet(far) : p;
        if (Math.Min(p.X, end.X) > 1500 || Math.Max(p.X, end.X) < -220 || Math.Min(p.Y, end.Y) > 1000 || Math.Max(p.Y, end.Y) < -220) return;
        if (Novel(v, p, t)) return;
        Vec body = p - new Vec(0, 30);
        switch (v.Id)
        {
            case "roar":
                Ring(p, t * 822, Paper * (1 - t), 1, 96, width: 4); Ring(p, t * 715, Sand * ((1 - t) * .48f), 1, 96, width: 2); return;
            case "dust" when Drawn("dust"): Once("dust", p, t, 0, (int)(v.P.X * 13) + v.Start & 1, alpha: Quiet(v.P), tint: Dimmed(s, "dust")); return;
            case "splinters" when Drawn(Boxes[(int)v.Size] + "-break"): Once(Boxes[(int)v.Size] + "-break", p, t, tint: Dimmed(s, "box")); return;
            case "splinters":
                for (int j = 0; j < 14; j++)
                {
                    var d = Dir(j * 2.39f); var splinter = p + d * ((20 + 2 * j) * t) + new Vec(0, -Sin(t * MathF.PI) * 32);
                    Line(splinter, splinter + d * 8, (j % 2 == 0 ? Sand : Bronze) * (1 - t), 4);
                }
                return;
            // The pupil stops. The thorns on the ground stand still from here on.
            case "stare":
                Ring(p - new Vec(0, 76), 4 + 12 * (1 - t), Paper * (1 - t * .6f), .6f, 24, width: 2); Dot(p - new Vec(2, 78), Warn, 4); return;
            // The marked stick tumbles from the dead man to the next pair of boots.
            case "news":
                Twig(Vec.Lerp(p, end, t) - new Vec(0, 6 + Sin(t * MathF.PI) * 46), t * 11); return;
            // The rings, the pools, the ice around a body and the signs beside the bar already show these.
            case "call" or "answer" or "beat" or "return" when Drawn("ring-song"):
            case "coals" when Drawn("coals"):
            case "ice" when Drawn("frozen"):
            case "impale" or "extra-tines" or "charge-1" or "charge-2" or "charge-3" when Drawn("status"): return;
            case "arc" when Drawn("arc"): Bolt(body, end - new Vec(0, 30), s.Tick, (1 - t * .6f) * Quiet(v.P)); return;
            case "shard" or "copy" or "dart" when Drawn(v.Id == "dart" ? "dart" : "shard"):
                Cycle(v.Id == "dart" ? "dart" : "shard", Vec.Lerp(body, end - new Vec(0, 30), t), s.Tick, Angle(end - p), v.Id == "copy" ? 1 : 0); return;
        }
        if (v.Id.StartsWith("spirit-"))
        {
            // The blow of a spirit is a danger, so it is never made fainter.
            string blow = "strike-" + v.Id["spirit-".Length..];
            if (Drawn(blow)) Once(blow, p, t, v.Id is "spirit-vele" or "spirit-zaltys" ? v.Angle : 0);
            else if (v.End != null) Line(p, end, Ice * (1 - t), 48); else Ring(p, v.Id == "spirit-vele" ? 99 : 42, Ice * (1 - t), 1, 40, width: 6);
            return;
        }
        string own = v.Id.Replace("-after", ""); bool after = own != v.Id;
        if (Forms.ContainsKey(own) && Drawn(own) && own is "hammer" or "sweep" or "spear" or "fork")
        {
            // The second blow of Aftershock is the same swing, fainter.
            var slot = s.Slots.FirstOrDefault(z => z.Id == own);
            // The pole is drawn four tiles long. When its reach in balance.json changes, the picture follows.
            float size = own == "sweep" ? v.Size * Arts[own].Reach / 4 : v.Size;
            Once(own, p, t, v.Angle, slot == null ? 0 : Element(slot.Has), size, (after ? .5f : 1) * Quiet(v.P + Dir(v.Angle) * 2, 1)); return;
        }
        string key = own switch { "darnumas" or "discord" => "knot", "chip" => "hit-iron", _ when own.StartsWith("hit-") => Hit(own), _ => own };
        if (!Drawn(key))
        {
            if (v.End != null) { Line(p, end, Sand * .44f, 2); ArtFx(v.Id, Vec.Lerp(p, end, t), t, Angle(end - p), 2); }
            else ArtFx(v.Id, p, t, v.Angle, v.Size * 2);
            return;
        }
        var at = key.StartsWith("hit-") || key is "knot" or "critical" or "eye" or "banked-hit" or "store" or "speed" ? body : key == "price" ? p - new Vec(0, 84) : p;
        float wide = key is "bell" or "discharge" or "last-word" ? 3 : key is "rain" or "tithe" or "wax" or "lifting" ? 2 : 0;
        Once(key, at, t, key == "speed" ? Angle(s.CastDir) : 0, own switch { "darnumas" => 1, "discord" => 2, _ => 0 }, v.Size, (key == "shade" ? .5f : 1) * Quiet(v.P, wide));
    }
}
