using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

// A number that a step of the lasting tree gives under a condition. Gives names the number, When the condition. The meaning of Limit, Range and Count belongs to the condition:
// seconds, tiles, percent of health, or how many. Every is the rest between two uses, in seconds. All numbers stand in tree.json, written by Tools/tree.py.
public record Boon(string Gives, double Amount, string When = "", double Limit = 0, float Range = 0, int Count = 0, double Every = 0);

// The steps that only change numbers, and the dash that grows. What several steps add to one blow is added up first and multiplies the blow once.
public sealed partial class Run
{
    readonly ILookup<string, Boon> boons;
    // How far the hero has walked in all, without dashes, and how far since he last stopped.
    float afoot, stretch;
    // Until when he walks faster after a clean escape.
    public int Brisk { get; private set; }
    bool endangered;
    readonly HashSet<int> passed = [];

    // The sum of a kind of number, whatever its condition. For kinds that ask nothing, or whose condition the caller has checked.
    double Best(string gives) => boons[gives].Sum(b => b.Amount);
    double Best(string gives, string when) => boons[gives].Where(b => b.When == when).Sum(b => b.Amount);
    Boon? Known(string gives) => boons[gives].FirstOrDefault();
    int Frail(int health) => Round(health * (1 - Learned("frail") / 100));

    // Conditions that ask only about the hero. They are judged once in each tick.
    bool Holds(Boon b) => b.When switch
    {
        "" => true,
        "still" => still >= Frames(b.Limit),
        "walking" => Moving,
        "dashed" => DashEnd > 0 && Tick >= DashEnd && Tick < DashEnd + Frames(b.Limit),
        "crowded" => Near(P, b.Range).Take(b.Count).Count() == b.Count,
        "unwatched" => Closest(P, b.Range) == null,
        "hurt" => Hp * 100 < MaxHp * b.Limit,
        "healthy" => Hp * 100 > MaxHp * b.Limit,
        "zone" => Areas.Any(a => a.Kind is "altar" or "coals" or "wet" && a.Includes(P)),
        "water" => Bathing,
        _ => false
    };
    // Judged at most once a tick for each kind of number, because every weapon and every hit asks.
    readonly Dictionary<string, (int tick, double sum)> judged = [];
    double Now(string gives)
    {
        if (!boons.Contains(gives)) return 0;
        if (judged.TryGetValue(gives, out var j) && j.tick == Tick) return j.sum;
        double sum = boons[gives].Where(Holds).Sum(b => b.Amount); judged[gives] = (Tick, sum); return sum;
    }
    double Wider => Now("area");
    double Starved(Slot s) => s.Hungry == 0 ? 0 : boons["area"].Where(b => b.When == "starved" && Tick - s.Hungry >= Frames(b.Limit)).Sum(b => b.Amount);
    float Far(Slot s, float range, bool wave) =>
        range * (1 + (float)(Now("reach") + (wave ? Best("reach", "wave") : 0) + (Tag(s.Id, "melee") ? Best("reach", "melee") : 0)) / 100) + (float)Now("tiles");
    // Attack speed that comes and goes counts from the moment it begins, also between two blows.
    void Hasten()
    {
        double more = Now("speed"); if (more == 0) return;
        if (Beating) { early += more / Stats.Speed; return; }
        foreach (var s in Slots) for (s.Lead += more / Stats.Speed; s.Lead >= 1; s.Lead--) s.Due--;
    }
    // What the use of a weapon brings along for all its hits.
    void Ready(Cast c)
    {
        var s = c.Slot;
        foreach (var b in boons["power"])
        {
            if (b.When == "nth" && s.Count % b.Count == 0) c.Boost += b.Amount;
            if (b.When == "strode" && stretch >= b.Limit) { c.Boost += b.Amount; stretch = 0; Show("speed", P, 16); }
        }
        c.Rested = boons["stagger"].Any(b => b.When == "rested" && afoot - s.Paced >= b.Limit); s.Paced = afoot;
    }
    // How much harder one hit strikes, in percent, because of the hero's state, the weapon and the enemy.
    double Against(Soldier e, Cast c)
    {
        if (!boons.Contains("power")) return 0;
        double sum = Now("power"), period = Arts[c.Id].Period;
        foreach (var b in boons["power"]) if (b.When switch
        {
            "wet" => e.Wet > Tick,
            "unhurt" => e.Hp >= e.Max,
            "dying" => e.Hp * 100 < e.Max * b.Limit,
            "alone" => Closest(e.P, b.Range, z => z != e) == null,
            "poised" => e.Wind > Tick,
            "wounded" => e.Bleed > Tick || e.Burn > Tick || e.Poison.Count > 0,
            "close" => Tag(c.Id, "projectile") && Dist(e.P, P) <= b.Range,
            "slow" => period >= b.Limit,
            "fast" => period <= b.Limit,
            _ => false
        }) sum += b.Amount;
        return sum;
    }
    // Whom a strike meets. Enough enemies bring the next one closer, once, and the fourth of them burns.
    void Count(Soldier e, Cast c)
    {
        if (!(boons.Contains("sooner") || boons.Contains("broad") || boons.Contains("twice")) || !(c.Met ??= []).Add(e.Id)) return;
        if (Known("sooner") is { } b && c.Met.Count == b.Count) Hurry(c.Slot, Frames(b.Amount));
        if (Known("broad") is { } broad && c.Met.Count == broad.Count) Singe(e, c, broad.Amount);
    }
    // A wave cannot know whom it will meet, so those within its reach are counted when it starts.
    double Audience(Vector2 p, float size) => Known("audience") is { } b && Near(p, size).Take(b.Count + 1).Count() <= b.Count ? 1 + b.Amount / 100 : 1;
    bool Lasting(Soldier e) => Known("grudge") is { } b && Closest(e.P, b.Range, z => z != e) == null;
    // The first man a shot meets after a long flight is shaken.
    void Fledge(Shot q, Soldier e)
    {
        if (q.Fledged || q.Returning) return;
        q.Fledged = true; foreach (var b in boons["stagger"]) if (b.When == "flown" && Dist(q.Start, q.P) >= b.Limit) Force(e, (int)b.Amount);
    }

    // On foot. A quarter of a second without a step counts as a stop.
    void Stride(float way)
    {
        if (still >= 15) stretch = 0;
        if (Tick >= DashEnd) { afoot += way; stretch += way; Sow(way); }
        else foreach (var b in boons["heels"]) foreach (var e in Near(P, b.Range).ToArray()) if (passed.Add(e.Id)) { Force(e, (int)b.Amount); Show("dust", e.P); }
        if (DashEnd > 0 && Tick == DashEnd) Land();
    }
    // Whether a warning on the ground covers this place.
    bool Warned(Vector2 p) => Mobs.Any(e => Threatens(e, p));
    bool Threatens(Soldier e, Vector2 p) => e.Alive && e.Wind > Tick && (e.Charging ? Segment(p, e.P, e.Aim) <= 1.15f : e.Role switch
    {
        "grain" => Enumerable.Range(0, e.D.Attack.Patches).Any(i => Dist(p, Patch(e, i)) <= 1.1f),
        "sheet" => Segment(p, e.Aim - Cross(e.Face) * 3.2f, e.Aim + Cross(e.Face) * 3.2f) <= .85f,
        _ => Covers(e, p)
    });
    void TakeOff()
    {
        passed.Clear(); dashedFrom = P; endangered = boons.Contains("brisk") && Warned(P);
        // Ordinary soldiers run to where he was, and crossbowmen lose sight of him in the smoke.
        foreach (var b in boons["lure"]) foreach (var e in Near(P, b.Range)) if (!e.Elite) { e.Lured = Tick + Frames(b.Amount); e.Lure = P; }
        foreach (var b in boons["smoke"])
        {
            Show("steam", P, 40);
            foreach (var e in Near(P, b.Range)) if (e.Role == "bow") e.Ready = Math.Max(e.Ready, Tick) + Frames(b.Amount);
        }
    }
    void Land()
    {
        if (endangered && Known("brisk") is { } b && !Warned(P)) { Brisk = Tick + Frames(b.Limit); Show("speed", P, 16); }
        endangered = false;
        if (Known("spark") is not { } spark) return;
        if (Beating) early += Frames(spark.Amount); else foreach (var s in Slots) if (s.Due > Tick) s.Due = Math.Max(Tick, s.Due - Frames(spark.Amount));
        Show("speed", P, 16);
    }
}
