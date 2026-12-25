using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    void TileIcon(string id, int x, int y, int size)
    {
        var icon = atlas.Weapons.GetValueOrDefault(id) ?? atlas.Supports[id];
        batch.Draw(Picture(icon.Grip == null ? "seals" : "weapons"), new Rectangle(x, y, size, size), Rect(icon.Rect), Color.White);
    }
    void Character(Fighter h, Vec p, int pose, bool left, float z, Color color, string key, int tick, bool moving)
    {
        var flip = left ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        if (h.Id == "singer" && key == "song")
        {
            int row = pose > 0 ? 2 : moving ? 1 : 0;
            batch.Draw(Picture("vaidilute"), P(p), new Rectangle(tick / 7 % 8 * 56, row * 48, 56, 48), color, 0, new Vector2(28, 42), z, left ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
            return;
        }
        var a = atlas.Actors[h.Id]; var grip = a.Hand[pose]; int side = left ? -1 : 1;
        if (moving) { p.Y -= (tick / 7 % 2) * z; float step = Sin(tick * .43f) * 2; for (int f = -1; f <= 1; f += 2) Line(p + new Vec(3 * f, -5) * z, p + new Vec(f * (3 + step), -1) * z, new Color(43, 27, 19), 3 * z); }
        batch.Draw(Picture("actors"), P(p), new Rectangle(pose * 40, a.Row * 40, 40, 40), color, 0, new Vector2(20, 36), z, flip, 0);
        if (key == "song") return;
        var weapon = atlas.Weapons[key];
        var hand = p + new Vec(side * (grip[0] - 20), grip[1] - 36) * z;
        float scale = key switch { "sweep" or "fork" or "spear" => 1.08f, "hammer" => .89f, "bow" => .76f, _ => .55f };
        float angle = pose == 2 && key is "hammer" or "fork" or "spear" or "sweep" ? .85f : pose == 1 ? -.55f : 0;
        batch.Draw(Picture("weapons"), P(hand), Rect(weapon.Rect), color, angle * side, new Vector2(left ? 32 - weapon.Grip[0] : weapon.Grip[0], weapon.Grip[1]), scale * z, flip, 0);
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
        var k = e.Role; var target = Screen(e.Aim);
        var tint = (e.D.Faction switch { "night" => Ice, "plague" => new Color(188, 209, 95), _ => Warn }) * (left <= Skuodas.Run.Lock(e) ? 1 : .64f);
        float t = Math.Clamp(1 - left / (float)Frames(e.Second ? e.D.Attack.Delay : e.D.Attack.Tell), 0, 1);
        var d = Skuodas.Run.Cross(e.Face);
        void Lane(Vec a, Vec b, float width, Vec side)
        {
            Line(a, b, tint * .13f, width * 2);
            foreach (var sign in new[] { -1, 1 }) Line(a + side * width * sign, b + side * width * sign, tint);
            Line(Vec.Lerp(a, b, t) - side * width, Vec.Lerp(a, b, t) + side * width, tint);
        }
        if (k == "sheet") Lane(target - d * 52, target + d * 52, 14, e.Face);
        else if (Skuodas.Run.LineAttack(k)) Lane(p, target, Skuodas.Run.Lane(k) * 16, d);
        else if (Skuodas.Run.SpotAttack(k))
        {
            for (int j = 0; j < (k == "grain" ? 3 : 1); j++)
            {
                var a = k == "grain" ? Screen(Skuodas.Run.Patch(e, j)) : target;
                Ring(a, k == "grain" ? 18 : 21, tint); Ring(a, 21 * (1 - t), tint * .8f);
            }
        }
        else
        {
            float r = Skuodas.Run.Reach(k) * 16, theta = Angle(e.Face), arc = Skuodas.Run.Arc(k);
            for (int j = -1; j <= 1; j += 2) Line(p, p + Dir(theta + j * arc) * r, tint);
            Ring(p, r, tint, 1, 26, false, theta - arc, 2 * arc);
            Ring(p, r * t, tint * .8f, 1, 26, false, theta - arc, 2 * arc, 2);
        }
    }
    void Enemy(Run s, Soldier e, Vec p)
    {
        var k = e.D.Id;
        float size = e.Boss ? 1.38f : e.Elite ? 1.1f : 1;
        int bob = e.Moving ? (int)Math.Abs(2 * Sin(e.Walk * 3.5f)) : 0;
        float sway = e.Moving ? .08f * Sin(e.Walk * 2.7f) : 0;
        if (e.Wind > s.Tick) sway = -.12f * Math.Sign(e.Face.X);
        var tint = e.Flash > s.Tick ? new Color(255, 152, 113) : e.Ice > s.Tick ? Ice : e.Stunned > s.Tick ? Sand : Color.White;
        batch.Draw(Picture("units"), P(p - new Vec(0, bob)), enemyArt[k], tint, sway, new Vector2(20, 36), size, e.Face.X < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        int x = (int)p.X, y = (int)(p.Y - 35 * size);
        if (e.Hp < e.Max || e.Elite)
        {
            int w = e.Boss ? 40 : e.Elite ? 26 : 18;
            Box(x - w / 2 - 1, y - 1, w + 2, 4, Ink); Box(x - w / 2, y, Math.Max(1, w * e.Hp / e.Max), 2, e.Elite ? Gold : Red);
            if (e.Stagger > 0) Box(x - w / 2, y + 2, w * e.Stagger / 100, 1, Sand);
        }
        if (e.Mark > s.Tick || s.Quarry == e) Diamond(new Vec(x, y - 6), 4, s.Quarry == e ? Green : Gold);
        if (e.Stunned > s.Tick) Ring(new(x, y - 4), 7, Paper, .32f, 12);
        if (e.Wind > s.Tick) Diamond(new(x, y - 6), 3, e.Wind - s.Tick < Skuodas.Run.Lock(e) ? Paper : Warn, 2);
        if (e.Wet > s.Tick) Ring(p, 10, Ice * .68f, .4f, 14);
        if (e.Curse > s.Tick) for (int j = 0; j < e.Stacks; j++) Dot(new(x + 9, y + 6 + j * 4), new Color(233, 145, 204), 3);
        if (e.Poison.Count > 0) Dot(p - new Vec(8, 3), Green, 3);
        if (e.Pin > s.Tick) ArtFx("pin", p, .3f);
        if (e.Burn > s.Tick) Glow(p, 16, Warn * .65f);
        if (e.Shock > s.Tick) Glow(p - new Vec(0, 12), 16, Teal * .38f);
    }
    void GroundBattle(Run s)
    {
        Woodlands(s);
        foreach (var a in s.Areas)
        {
            if (a.Start > s.Tick) continue;
            var at = Screen(a.P); float life = (s.Tick - a.Start) / (float)(a.Until - a.Start);
            if (a.Kind == "plague")
            {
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
            var tint = w.Voice switch { 0 => Paper, 1 => Green, -1 => Gold, _ => Ice };
            Ring(Screen(w.P), w.R * 16, tint * .79f, 1, 88, true);
            Ring(Screen(w.P), w.R * 16 + 2, tint * .27f, 1, 88);
        }
        var hero = Screen(s.P);
        var visible = s.Mobs.Where(e => Math.Abs(Screen(e.P).X - 320) < 350 && Math.Abs(Screen(e.P).Y - 180) < 240).OrderBy(e => e.P.Y).ToArray();
        foreach (var e in visible)
        {
            var p = Screen(e.P); batch.Draw(halo, new Rectangle((int)p.X - 17, (int)p.Y - 6, 34, 11), Color.Black * .85f);
            Warning(s, e, p);
        }
        foreach (var e in visible) Enemy(s, e, Screen(e.P));
        foreach (var b in s.Bees)
        {
            var pos = Screen(b.P) - new Vec(0, 12);
            Glow(pos, 6, Gold * .33f); Dot(pos, Gold, 3); Dot(pos - new Vec(1, Sin(s.Tick * .72f) * 2), Paper, 2);
        }
        foreach (var q in s.Shots)
        {
            var p = Screen(q.P) - new Vec(0, 7); bool hostile = q.Owner != null;
            Line(p - Unit(q.V) * 10, p, hostile ? Red : Gold, 2); Dot(p, Paper, 2);
            if (q.C != null) ArtFx(q.C.Id == "jar" ? "jar" : "arrow", p, 0, Angle(q.V));
        }
        foreach (var v in s.Fx)
        {
            var p = Screen(v.P); float t = (s.Tick - v.Start) / (float)v.Life;
            if (v.End is { } endpoint)
            {
                var end = Screen(endpoint); var dir = end - p;
                if (v.Id == "arc")
                {
                    for (int i = 0; i < 6; i++) Line(p + dir * i / 6 + new Vec(0, Sin(i * 13.7f) * 3), p + dir * (i + 1) / 6 + new Vec(0, Sin((i + 1) * 13.7f) * 3), Ice * (1 - t), 2);
                    ArtFx("arc", p, t, Angle(dir), dir.Length() / 52);
                }
                else { Line(p, end, (v.Id == "prayer" ? Green : Sand) * .44f); ArtFx(v.Id, Vec.Lerp(p, end, t), t, Angle(dir)); }
            }
            else if (v.Text == "") ArtFx(v.Id, p, t, v.Angle, v.Size, v.Id is "call" or "answer" or "beat" or "return" ? .38f : 1);
        }
        Glow(hero - new Vec(0, 15), 36, Gold * .18f);
        Ring(hero, 11, s.Safe > s.Tick ? Ice : Paper, .42f, 28);
        if (s.Shield > 0) Ring(hero - new Vec(0, 15), 20, Ice * .8f);
        int age = s.Tick - s.CastTick;
        Character(s.Hero, hero, age switch { < 4 => 1, < 10 => 2, < 17 => 3, < 24 => 4, _ => 0 }, s.Left, 1.08f, s.Safe > s.Tick && s.Tick % 8 < 3 ? Ice : Color.White, age < 28 ? s.Weapon : s.Hero.Starter, s.Tick, s.Moving);
        Weather(s);
    }
    void PaintOak()
    {
        if (oak != null)
        {
            GraphicsDevice.SetRenderTarget(ground); GraphicsDevice.Clear(Ink); Begin(); GroundBattle(oak); batch.End();
        }
        GraphicsDevice.SetRenderTarget(frame); GraphicsDevice.Clear(Ink); Begin();
        if (oak == null) { if (grove) GroveScreen(); else HeroMenu(); }
        else
        {
            batch.Draw(ground, new Rectangle(0, 0, 1280, 720), Color.White);
            DisplayRun(oak);
        }
        batch.End();
    }
}
