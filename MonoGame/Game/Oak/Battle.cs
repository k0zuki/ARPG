using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    // Weapons have a drawing for each of two sizes. It is never stretched, only centred in the space given.
    void TileIcon(string id, int x, int y, int size)
    {
        if (atlas.Supports.TryGetValue(id, out var seal)) { batch.Draw(Picture("seals"), new Rectangle(x, y, size, size), Rect(seal.Rect), Color.White); return; }
        int own = size > 48 ? 64 : 32; x += (size - own) / 2; y += (size - own) / 2;
        if (Sheet($"Icons/{id}-{own}") is { } icon) batch.Draw(icon, new Rectangle(x, y, own, own), Color.White);
        else Diamond(new(x + own / 2, y + own / 2), own / 3, Gold, 2);
    }
    void ArtFx(string key, Vec at, float time, float angle = 0, float z = 1, float alpha = 1)
    {
        if (!vfx.Clips.TryGetValue(key, out var clip)) return;
        var f = clip.Frames[Math.Clamp((int)(time * clip.Frames.Length), 0, clip.Frames.Length - 1)];
        batch.Draw(Picture("effects-0"), P(at), Rect(f.Rect), Color.White * alpha, angle, new Vector2(f.Origin[0], f.Origin[1]), z, SpriteEffects.None, 0);
    }
    void Warning(Run s, Soldier e, Vec p)
    {
        int left = e.Wind - s.Tick;
        if (left <= 0) return;
        // Drawn warnings take over: some from the beginning, the others once the aim is fixed. The faint fill stays on the ground.
        var drawn = SignalOf(e); bool taken = drawn != null && (Whole(e, drawn) || left <= Skuodas.Run.Lock(e));
        var k = e.Role; var target = Screen(e.Aim);
        var tint = (e.D.Faction switch { "night" => Ice, "plague" => new Color(188, 209, 95), _ => e.Role switch { "bow" => new Color(255, 195, 114), "priest" => new Color(241, 162, 200), "shield" => new Color(225, 169, 95), "spear" => new Color(233, 92, 65), "marshal" or "master" => new Color(255, 66, 47), _ => Warn } }) * (left <= Skuodas.Run.Lock(e) ? 1 : .64f);
        float t = Math.Clamp(1 - left / (float)Frames(e.Charging ? Ways.ChargeTell : e.Second ? e.D.Attack.Delay : e.D.Attack.Tell), 0, 1);
        var d = Skuodas.Run.Cross(e.Face);
        void Lane(Vec a, Vec b, float width, Vec side)
        {
            Line(a, b, tint * .13f, width * 2); if (taken) return;
            foreach (var sign in new[] { -1, 1 }) Line(a + side * width * sign, b + side * width * sign, tint);
            Line(Vec.Lerp(a, b, t) - side * width, Vec.Lerp(a, b, t) + side * width, tint);
        }
        if (e.Charging) Lane(p, target, 18, d);
        else if (drawn != null && k is "sheet" or "grain") return;
        else if (k == "sheet") Lane(target - d * 52, target + d * 52, 14, e.Face);
        else if (k == "bow" && e.D.Faction == "livonian")
        {
            for (int j = -1; j <= 1; j += 2)
            {
                var ray = Dir(Angle(e.Face) + j * .095f); Lane(p, p + ray * 240, 5, Skuodas.Run.Cross(ray));
            }
        }
        else if (Skuodas.Run.LineAttack(k)) Lane(p, target, Skuodas.Run.Lane(k) * 16, d);
        else if (taken) return;
        else if (Skuodas.Run.SpotAttack(k))
        {
            for (int j = 0; j < (k == "grain" ? 3 : 1); j++)
            {
                var a = k == "grain" ? Screen(Skuodas.Run.Patch(e, j)) : target;
                Ring(a, k == "grain" ? 18 : 21, tint, width: k == "wraith" ? 2 : 1); Ring(a, 21 * (1 - t), tint * .8f);
            }
        }
        else
        {
            float r = Skuodas.Run.Reach(k) * 16, theta = Angle(e.Face), arc = Skuodas.Run.Arc(k);
            for (int j = -1; j <= 1; j += 2) Line(p, p + Dir(theta + j * arc) * r, tint);
            Ring(p, r, tint, 1, 26, false, theta - arc, 2 * arc);
            Ring(p, r * t, tint * .8f, 1, 26, false, theta - arc, 2 * arc, 2);
            if (k == "vele") Ring(p, 12, tint, 1, 20);
        }
    }
    // What an enemy lays on the ground.
    void Footing(Run s, Soldier e, Vec p)
    {
        Shadow(p);
        if (e.Role == "banner") Ring(p, Ways.BannerRadius * 16, Cloth(e) * .3f, 1, 64);
        // The bright edge is the side nothing gets through.
        if (e.Role == "shield" && s.Guards(e, e.P + e.Face)) Ring(p, 19, e.Wind > s.Tick ? Gold : Cloth(e) * .8f, .6f, 14, false, Angle(e.Face) - 1.18f, 2.36f, 3);
        if (e.Pray > 0)
        {
            // The circle opens with the prayer. Then a thin ring runs outward with each healing.
            float reach = e.D.Attack.HealRadius * 16, open = Math.Clamp((s.Tick - e.Pray) / (float)Frames(Ways.PrayerStart), 0, 1);
            Glow(p, (int)(reach * open), Green * .1f); Ring(p, reach * open, Green * .8f, 1, 64, width: 2);
            if (open >= 1) Ring(p, reach * ((s.Tick - e.Pray) % 30 / 30f), Green * .35f, 1, 48);
        }
        if (e.Spent > s.Tick) Glow(p, 22, Gold * .3f);
        if (e.D.Faction == "night")
        {
            // Cold light under a spirit. It swells while the blow is being drawn.
            float drawn = e.Wind > s.Tick ? Math.Clamp(1 - (e.Wind - s.Tick) / (float)Telling(e), 0, 1) : 0;
            Glow(p, 20 + 18 * drawn, Ice * (.2f + .3f * drawn));
        }
        if (e.Wet > s.Tick) Ring(p, 13, Ice * .68f, .4f, 14);
        Warning(s, e, p);
    }
    Soldier[] Visible(Run s) => s.Mobs.Where(e => Math.Abs(Screen(e.P).X - 320) < 400 && Math.Abs(Screen(e.P).Y - 180) < 240).OrderBy(e => e.P.Y).ToArray();
    void GroundBattle(Run s)
    {
        Woodlands(s);
        foreach (var a in s.Areas)
        {
            if (a.Start > s.Tick) continue;
            var at = Screen(a.P); float life = (s.Tick - a.Start) / (float)(a.Until - a.Start);
            if (a.Kind == "plague")
            {
                if (Sheet("Signals/plague.sheet") != null && Sheet("Signals/plague.grain") != null) continue;
                var end = Screen(a.End); var acid = new Color(181, 202, 79);
                Line(at, end, acid * .23f, a.Radius * 32);
                for (int j = 0; j < 13; j++) Dot(Vec.Lerp(at, end, j / 13f) + Dir(j * 2.39f + .015f * s.Tick) * a.Radius * 13, acid * .8f, 2);
                if (a.End == a.P) Ring(at, a.Radius * 16, acid); else { var d = Unit(Skuodas.Run.Cross(end - at)) * a.Radius * 16; Line(at + d, end + d, acid); Line(at - d, end - d, acid); }
            }
            else if (a.Kind == "nightmare")
            {
                Ring(at, a.Radius * 16, Ice); Ring(at, a.Radius * 16 * (1 - life), Paper); Glow(at, 24, Ice * .33f);
            }
            else
            {
                var tone = a.Kind == "wet" ? Ice : Gold;
                ArtFx(a.Kind, at, life, 0, a.Radius / 3, .86f);
                Ring(at, a.Radius * 16, tone * .44f, 1, 42);
            }
        }
        foreach (var w in s.Waves)
        {
            // Woven rings are sung. The drum beats plain, heavy ones.
            bool drum = w.C.Id == "drum";
            var tint = drum ? w.Voice == 0 ? Bronze : Sand : w.Voice switch { 0 => Paper, 1 => Green, -1 => Gold, _ => Ice };
            if (drum) Ring(Screen(w.P), w.R * 16, tint * .79f, 1, 88, false, 0, MathF.Tau, 3);
            else Ring(Screen(w.P), w.R * 16, tint * .79f, 1, 88, true);
            Ring(Screen(w.P), w.R * 16 + 2, tint * .27f, 1, 88);
        }
        DrawFinds(s);
        foreach (var e in Visible(s)) Footing(s, e, Screen(e.P));
        Shadow(Screen(s.P));
    }
    // Stand-ins until the drawn blows arrive. Each fills exactly the ground that was struck, then fades.
    void SpiritBlow(Skuodas.Effect v, Vec p, float t)
    {
        string k = v.Id["spirit-".Length..]; float fade = 1 - t, open = Math.Min(1, t * 3);
        if (v.End is { } end)
        {
            var tip = Vec.Lerp(p, Screen(end), open); var side = Skuodas.Run.Cross(Dir(v.Angle)) * Skuodas.Run.Lane(k) * 16;
            Line(p, tip, Ice * (.4f * fade), Skuodas.Run.Lane(k) * 32); Line(p, tip, Paper * fade, 3);
            Line(p + side, tip + side, Ice * fade, 2); Line(p - side, tip - side, Ice * fade, 2);
        }
        else if (k == "vele")
        {
            float r = Skuodas.Run.Reach(k) * 16, arc = Skuodas.Run.Arc(k);
            for (int j = 0; j < 4; j++) Ring(p, 12 + (r - 12) * open * (j + 1) / 4, (j == 3 ? Paper : Ice) * (fade * (.4f + .2f * j)), 1, 40, false, v.Angle - arc, 2 * arc, j == 3 ? 3 : 2);
        }
        else
        {
            Glow(p, 27, Ice * (.6f * fade)); Ring(p, 21 * open, Paper * fade, 1, 36, width: 3);
            // The wraith's hand rises out of the ground. The kaukas throws the earth outward.
            for (int j = 0; j < 9; j++)
            {
                var d = Dir(j * MathF.Tau / 9);
                if (k == "wraith") Line(p + d * 13, p + d * 7 - new Vec(0, 26 * open), Ice * fade, 2);
                else Line(p + d * (8 + 8 * open), p + d * (14 + 12 * open), Ice * fade, 3);
            }
        }
    }
    // Everything that flies or bursts between the enemies and the hero.
    void Air(Run s)
    {
        var hero = Screen(s.P);
        foreach (var b in s.Bees)
        {
            var pos = Screen(b.P) - new Vec(0, 12);
            Glow(pos, 6, Gold * .33f); Dot(pos, Gold, 3); Dot(pos - new Vec(1, Sin(s.Tick * .72f) * 2), Paper, 2);
        }
        foreach (var q in s.Shots)
        {
            var p = Screen(q.P) - new Vec(0, 7); bool hostile = q.Owner != null;
            Line(p - Unit(q.V) * 10, p, hostile ? Red : Gold, 2); Dot(p, Paper, 2);
            if (q.C != null) ArtFx(q.C.Id switch { "jar" => "jar", _ when Forms[q.C.Id].Tags.Contains("minion") => "bee", _ => "arrow" }, p, 0, Angle(q.V));
        }
        foreach (var v in s.Fx)
        {
            var p = Screen(v.P); float t = (s.Tick - v.Start) / (float)v.Life;
            if (v.Id == "roar")
            {
                float radius = t * 411;
                Ring(p, radius, Paper * (1 - t), 1, 96, false, 0, MathF.Tau, 2);
                Ring(p, radius * .87f, Sand * ((1 - t) * .48f), 1, 96);
            }
            else if (v.Id == "splinters")
            {
                for (int j = 0; j < 14; j++)
                {
                    var d = Dir(j * 2.39f); var splinter = p + d * ((10 + j) * t) + new Vec(0, -Sin(t * MathF.PI) * 16);
                    Line(splinter, splinter + d * 4, (j % 2 == 0 ? Sand : Bronze) * (1 - t), 2);
                }
            }
            else if (v.Id.StartsWith("spirit-")) SpiritBlow(v, p, t);
            else if (v.End is { } endpoint)
            {
                var end = Screen(endpoint); var dir = end - p;
                if (v.Id == "arc")
                {
                    for (int i = 0; i < 6; i++) Line(p + dir * i / 6 + new Vec(0, Sin(i * 13.7f) * 3), p + dir * (i + 1) / 6 + new Vec(0, Sin((i + 1) * 13.7f) * 3), Ice * (1 - t), 2);
                    ArtFx("arc", p, t, Angle(dir), dir.Length() / 52);
                }
                else { Line(p, end, Sand * .44f); ArtFx(v.Id, Vec.Lerp(p, end, t), t, Angle(dir)); }
            }
            else if (v.Text == "") ArtFx(v.Id, p, t, v.Angle, v.Size, v.Id is "call" or "answer" or "beat" or "return" ? .38f : 1);
        }
        Glow(hero - new Vec(0, 15), 36, Gold * .18f);
        Ring(hero, 11, s.Safe > s.Tick ? Ice : Paper, .42f, 28);
    }
    void PaintOak()
    {
        if (oak != null)
        {
            GraphicsDevice.SetRenderTarget(ground); GraphicsDevice.Clear(Ink); Begin(); GroundBattle(oak); batch.End();
        }
        GraphicsDevice.SetRenderTarget(frame); GraphicsDevice.Clear(Ink); Begin();
        if (oak == null) { if (pact) PatronScreen(); else if (grove) GroveScreen(); else HeroMenu(); }
        else
        {
            batch.Draw(ground, new Rectangle(0, 0, 1280, 720), Color.White);
            Fight(oak); DisplayRun(oak);
        }
        batch.End();
    }
}

