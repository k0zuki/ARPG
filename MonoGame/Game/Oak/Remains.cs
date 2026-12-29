using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// Being hit, dying, and what stays on the ground. Who fell and of what is kept in Core/Oak/Remains.cs. The sheets are from art order A-005.
public sealed partial class CrossingGame
{
    // How long each pose of a fall is held, in ticks: a soldier, and the hero. After that a soldier's body fades.
    static readonly int[] DeathBeats = [6, 7, 6, 8], HeroFall = [12, 13, 22, 10, 10, 14];
    const int BodyFades = 24, FallTicks = 100;
    // When the hero fell, counted by the picture's own clock because the fight itself has stopped.
    int fell = -1000;
    bool Falling(Run s) => s.Mode == State.Lost && clock - fell < FallTicks;
    static int Held(int[] beats, int age)
    {
        int i = 0; while (i < beats.Length - 1 && age >= beats[i]) age -= beats[i++];
        return i;
    }
    // Something that sits on a body: mirrored with it, never turned.
    void Attached(string key, int cell, Vec at, bool left, float alpha)
    {
        var a = figures.Effects[key]; int w = a.Tile[0], h = a.Tile[1];
        batch.Draw(Sheet("Effects/" + key)!, P(at), new Rectangle(cell * w, 0, w, h), Color.White * alpha, 0,
            new Vector2(left ? w - a.Anchor[0] : a.Anchor[0], a.Anchor[1]), 1, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
    }
    // Where to put the foot of an effect, so that the given point of it lies on the given point of the figure.
    static Vec Onto(Vec feet, bool left, int[] figure, int[] effect, int[] anchor)
        => feet + new Vec((left ? -1 : 1) * (figure[0] - FootX - effect[0] + anchor[0]), figure[1] - FootY - effect[1] + anchor[1]);

    // Blood and soot, under everything else. The newest are kept, and all of them fade.
    void Stains(Run s)
    {
        if (!Drawn("stain")) return;
        int room = 45;
        for (int i = s.Dead.Count - 1; i >= 0 && room > 0; i--)
        {
            var d = s.Dead[i]; int age = s.Tick - d.Tick, row = !d.Human ? -1 : d.Cause is "fire" or "lightning" ? 2 : d.Bled ? 1 : d.Bloody ? 0 : -1;
            if (row < 0 || age < DeathBeats.Sum()) continue;
            var at = Feet(d.P) + new Vec(d.Left ? 20 : -20, 0); if (at.X < -40 || at.Y < -20 || at.X > 1320 || at.Y > 740) continue;
            Stamp("stain", d.Id % 3, row, at, 0, Vec.One, Color.White * Math.Clamp((Skuodas.Run.Remembered - age) / 180f, 0, 1)); room--;
        }
    }
    static readonly int[][] Foam = [[64, 43], [45, 46], [26, 76], [25, 77]];
    // A falling body with what killed it.
    void Body(Run s, Fallen d)
    {
        int age = s.Tick - d.Tick, down = DeathBeats.Sum(); var q = Feet(d.P); float quiet = Quiet(d.P);
        string sheet = d.D.Id + ".hurt";
        if (age < down + BodyFades && Sheet("Figures/" + sheet) != null)
        {
            float burnt = Math.Clamp(age / 18f, 0, 1);
            var tint = age < 3 ? new Color(255, 152, 113) : !d.Human ? Color.White : d.Cause switch
            {
                "fire" => Color.Lerp(Color.White, new Color(82, 70, 66), burnt), "cold" => Color.Lerp(Color.White, Ice, burnt), _ => Color.White
            };
            tint = age < 3 ? tint : new Color(tint.ToVector4() * Dimmed(s, d.D.Faction == "night" ? "spirit" : "enemy").ToVector4());
            Cell(sheet, 2 + Held(DeathBeats, age), q, d.Left, tint * (quiet * Math.Clamp((down + BodyFades - age) / (float)BodyFades, 0, 1)));
        }
        string over = d.D.Faction switch { "night" => "death-mist", "plague" => "death-husk", _ => d.Cause is "physical" or "blunt" ? "" : "death-" + d.Cause };
        if (over != "" && Drawn(over) && age < figures.Effects[over].Ticks)
        {
            int cell = age * figures.Effects[over].Frames / figures.Effects[over].Ticks; var at = q;
            if (over == "death-poison" && figures.Foes.GetValueOrDefault(d.D.Id)?.Fallen is { } mouths)
            {
                // The foam follows the mouth of this body.
                int pose = Held(DeathBeats, age); cell = age < down ? pose : Math.Min(7, 4 + (age - down) / 5);
                at = Onto(q, d.Left, mouths[2 + pose], Foam[pose], figures.Effects[over].Anchor);
            }
            Attached(over, cell, at, d.Left, quiet);
        }
        if (d.Bloody && age < 15 && Drawn("spray-blood")) Once("spray-blood", q - new Vec(0, 36), age / 15f, d.Away, 1, alpha: quiet);
    }
    // What a living enemy suffers from, on his body. One in a crowd, two on an elite: the signs beside the bar tell the rest.
    void Suffering(Run s, Soldier e, Vec q, bool left, float yield)
    {
        if (e.D.Faction is not ("livonian" or "teutonic")) return;
        int room = e.Elite || e.Boss ? 2 : 1; float quiet = Math.Min(Quiet(e.P), 1 - .8f * yield); var spot = figures.Foes.GetValueOrDefault(e.D.Id);
        void On(string key, bool when, int[]? figure = null, int[]? effect = null)
        {
            if (!when || room == 0 || !Drawn(key)) return;
            var at = figure == null || effect == null ? q : Onto(q, left, figure, effect, figures.Effects[key].Anchor);
            Attached(key, Turn(key, s.Tick + e.Id * 11), at, left, quiet); room--;
        }
        On("body-fire", e.Burn > s.Tick); On("body-cold", e.Rime > s.Tick || e.Ice > s.Tick, spot?.Crown, [33, 30]); On("body-lightning", e.Shock > s.Tick);
        On("body-bleeding", e.Bleed > s.Tick); On("body-poison", e.Poison.Count > 0, spot?.Mouth, [44, 47]);
        int age = s.Tick - e.Reeled;
        if (e.Cut && age is >= 0 and < 15 && Drawn("spray-blood")) Once("spray-blood", q - new Vec(0, 44), age / 15f, e.Recoil, 0, alpha: quiet);
    }
    // The pose of somebody who was just hit, is stunned, or looks back at a night spirit. Null when none of these shows.
    (string sheet, int cell)? Shaken(Run s, Soldier e)
    {
        string hurt = e.D.Id + ".hurt", dread = e.D.Id + ".dread"; int age = s.Tick - e.Reeled;
        if (e.Rush <= s.Tick && e.Pray <= 0 && Sheet("Figures/" + hurt) != null)
        {
            // Held by a stun he stays doubled over. Only the blow that stopped him throws him back first, later ones do not.
            if (e.Stunned > s.Tick) return (hurt, age is >= 0 and < 4 && e.Reeled <= e.Halted ? 0 : 1);
            if (age is >= 0 and < 9) return (hurt, age < 4 ? 0 : 1);
        }
        int look = s.Tick - e.Glance, left = Skuodas.Run.LookTicks - look;
        if (e.Role != "levy" || !s.Looking(e) || e.Ice > s.Tick || Sheet("Figures/" + dread) == null) return null;
        return (dread, look < 9 ? look / 5 : left < 9 ? left / 5 : e.Treads ? Step(e.Walk) : 2 + look / 24 % 2);
    }
    // The hero reels from a blow only while the hands are free, so that no swing is cut off.
    int? HeroShaken(Run s, int pose)
    {
        if (Sheet("Figures/" + s.Hero.Id + ".hurt") == null) return null;
        if (s.Mode == State.Lost) return 2 + Held(HeroFall, clock - fell);
        return s.Hurt > s.Tick && pose < Attack ? s.Hurt - s.Tick > 6 ? 0 : 1 : null;
    }
}
