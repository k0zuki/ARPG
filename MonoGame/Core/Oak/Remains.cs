using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

// Who fell, where and of what. Only for the pictures. Of all this only the look at a spirit changes the fight: it holds a man up. Nothing is drawn by lot.
// Cause: physical, fire, cold, lightning, poison or spirit, and blunt for iron damage that draws no blood.
public record Fallen(Fighter D, int Id, Vector2 P, int Tick, string Cause, bool Left, float Away, bool Bled)
{
    public bool Human => D.Faction is "livonian" or "teutonic";
    public bool Bloody => Human && Cause == "physical";
}
public sealed partial class Run
{
    public readonly List<Fallen> Dead = [];
    // How long somebody is remembered, and how many at once.
    public const int Remembered = 420;
    const int MostDead = 90;
    // From this much stagger on, a blow makes a soldier reel.
    const int Heavy = 30;
    static bool Bloodless(Cast? c) => c?.Id is "jar" or "swarm";
    static bool Human(Soldier e) => e.D.Faction is "livonian" or "teutonic";
    float Away(Soldier e, Cast? c)
    {
        var from = e.P - (c?.Origin ?? P);
        return from.LengthSquared() > .01f ? Angle(from) : Angle(-e.Face);
    }
    void Bury(Soldier e, string type, Cast? c)
    {
        bool bled = e.Bleed > Tick;
        Dead.Add(new(e.D, e.Id, e.P, Tick, type == "physical" && !bled && Bloodless(c) ? "blunt" : type, e.Left, Away(e, c), bled));
        if (Dead.Count > MostDead) Dead.RemoveAt(0);
    }
    void Reel(Soldier e, Cast c, bool iron)
    {
        // Not again before he has caught himself, or a quick weapon would hold him in one pose.
        if (!e.Alive || Tick < e.Reeled + 24) return;
        e.Reeled = Tick; e.Cut = iron && Human(e) && !Bloodless(c); e.Recoil = Away(e, c);
    }
    // Whether each soldier is seen walking, standing or held. The rules never read this, so it cannot change a fight.
    void Gait()
    {
        foreach (var e in Mobs)
        {
            var step = e.P - e.Was; e.Was = e.P; e.Kept = e.Left;
            bool stunned = e.Stunned > Tick, frozen = e.Ice > Tick;
            e.Halted = !stunned && !frozen ? 0 : e.Halted == 0 ? Tick : e.Halted;
            // Ice keeps him as he was, also in the middle of a stride.
            if (frozen && !stunned) continue;
            // A shove or a new place far away is no walk.
            if (stunned || e.Pin > Tick || e.Spent > Tick || step.LengthSquared() > .25f) { e.Drift = Vector2.Zero; e.Treads = false; continue; }
            e.Drift = Vector2.Lerp(e.Drift, step, .15f);
            // In tiles a tick. He sets off at one speed and stops at half of it, so that he does not change his mind at every step.
            float go = Looking(e) ? .004f : .016f;
            e.Treads = e.Drift.Length() > (e.Treads ? go / 2 : go);
        }
    }
    // A spirit has come close to the hero. The footmen around it look back at it one after the other, almost stop and do not strike meanwhile.
    // All kinds of spirits frighten alike. Each man fears the same spirit once. The number counts how many a spirit has frightened.
    readonly Dictionary<int, int> feared = [];
    public static int LookTicks => Frames(T.Fear.Seconds);
    public bool Looking(Soldier e) => e.Ghost != null && Tick < e.Glance + LookTicks;
    void Fear()
    {
        if (!Night || Tick % 10 != 0) return;
        foreach (var ghost in Mobs)
        {
            if (ghost.D.Faction != "night" || !ghost.Alive || feared.GetValueOrDefault(ghost.Id) >= T.Fear.Most || Dist(ghost.P, P) > T.Fear.Within) continue;
            var man = Mobs.Where(e => e.Role == "levy" && e.Alive && !Looking(e) && e.Wind <= Tick && e.Stunned <= Tick && e.Ice <= Tick && e.Haunt != ghost.Id && Dist(e.P, ghost.P) < T.Fear.Sees)
                .MinBy(e => Dist(e.P, ghost.P));
            if (man == null) continue;
            feared[ghost.Id] = feared.GetValueOrDefault(ghost.Id) + 1; man.Haunt = ghost.Id; man.Glance = Tick; man.Ghost = ghost;
        }
    }
    // He turns the spirit his back and his eyes on it, also when it walks past him. Where it fell he goes on staring.
    static Vector2 Past(Soldier e) => MathF.Abs(e.Ghost!.P.X - e.P.X) > .8f ? new(e.Ghost.P.X > e.P.X ? -1 : 1, 0) : e.Face;
    void Forget()
    {
        Dead.RemoveAll(d => d.Tick + Remembered <= Tick);
        // Whoever raises his weapon has stopped looking.
        foreach (var e in Mobs) if (e.Ghost != null && (e.Wind > Tick || !Looking(e))) e.Ghost = null;
    }
}
