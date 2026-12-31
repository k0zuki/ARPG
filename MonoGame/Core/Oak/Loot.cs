using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

public readonly record struct Aptitude(int Walk, int Speed, int Area, float Reach)
{
    public static Aptitude Of(string hero) => hero switch
    {
        "singer" => new(100, 100, 104, 3.2f),
        "smith" => new(96, 103, 113, 2.7f),
        "boatman" => new(105, 97, 108, 3.2f),
        "priest" => new(95, 98, 112, 3.9f),
        "keeper" => new(103, 107, 96, 3.7f),
        "rider" => new(99, 108, 106, 2.9f),
        "seer" => new(100, 103, 102, 4.2f),
        "hunt" => new(110, 110, 92, 3.1f),
        "witch" => new(106, 105, 98, 3.6f),
        "farmer" => new(102, 101, 100, 4.5f),
        _ => throw new ArgumentOutOfRangeException(nameof(hero))
    };
}
public sealed class Drop(string kind, Vector2 at, int amount, int tick)
{
    public readonly string Kind = kind;
    public readonly int Amount = amount, Born = tick;
    public Vector2 P = at;
    public bool Flying;
    // Steps of the tree: where it flies by itself, and from how much farther away it comes to the hero.
    public Vector2? Goal; public float Farther;
    // Since when the rake calls it. Out of sight this moves along with the clock.
    public int Called;
    public bool Weapon => Kind == "weapon";
}
public record Cache(Vector2 P, int Kind, string Prize);

public sealed partial class Run
{
    public readonly Dictionary<string, int> TrainingRanks = [];
    public readonly List<Drop> Drops = [];
    public readonly List<Cache> Caches = [];
    public int Xp, RakeUntil, Collected, Broken, Leached, Bearers;
    // The bare worth of all acorns, for the lasting tree. Bonuses to experience do not count, or the rich would get richer (decision 105).
    public int Gathered;
    // Large enemies felled in this run whose fall opens a keystone.
    public readonly HashSet<string> Felled = [];
    public string Notice = "";
    public int NoticeUntil;
    public Aptitude Stats { get; private set; }
    // Lifesteal in tenths of a percent. A rank in a run gives five, a level of the skill smithy one.
    public int LifeSteps { get; private set; }
    public double Lifesteal => LifeSteps * .1;
    int Stock(string id) => TrainingRanks.GetValueOrDefault(id);
    // What the ranks of one upgrade give together.
    double Gained(string id) => Stock(id) is var n and > 0 ? n * T.Training.Single(t => t.Id == id).Step : 0;
    // In percent: more experience, more amber, the chance of a double hit. Mend is HP a minute.
    public int Wisdom { get; private set; }
    public int Fortune { get; private set; }
    public int Keen { get; private set; }
    public int Mend { get; private set; }
    int wiser, richer;
    // Adds so many percent. What is less than one whole waits for the next find.
    static int More(int amount, int percent, ref int rest)
    {
        rest += amount * percent; int extra = rest / 100; rest %= 100; return amount + extra;
    }
    // What the learned steps add. Armour and Ward protect the hero, Haste shortens the dash, in ticks.
    double Learned(string stat) => body.GetValueOrDefault(stat) + Nodes.Sum(k => Given(k, stat));
    double Given(string node, string stat)
    {
        if (!Grove.Steps.TryGetValue(node, out var n)) return 0;
        if (n.Kind == "Road") return roads.GetValueOrDefault(node, Grove.Choices[0]) == stat ? Grove.Web.Road : 0;
        return n.Stats?.GetValueOrDefault(stat) ?? 0;
    }
    public int Armour { get; private set; }
    public int Ward { get; private set; }
    int Haste;
    // How much farther the hero shoves, in tiles.
    float Thrust;
    public int DashWait => (Is("smith", 1) ? 540 : 420) - Haste;
    void Recalculate()
    {
        var a = Aptitude.Of(Hero.Id);
        Stats = new(a.Walk + Round(Gained("stride")) + Round(Learned("walk")),
            a.Speed + Round(Gained("speed")) + Round(Learned("speed")),
            a.Area + Round(Gained("area")) + Round(Learned("area")),
            a.Reach + (float)Gained("reach") + (float)Learned("reach"));
        LifeSteps = 5 * (Stock("life") + Round(Learned("leech"))) + Round(10 * Learned("sap"));
        Wisdom = Round(Gained("wisdom") + Learned("wisdom")); Fortune = Round(Gained("fortune")); Keen = Round(Gained("keen")); Mend = Round(Gained("mend"));
        Armour = Hero.Armour + Round(Learned("armour")); Ward = Round(Learned("ward") + Gained("ward")); Haste = Frames(Learned("dash") + Gained("dash")); Thrust = (float)Learned("push");
    }
    void Train(string id)
    {
        TrainingRanks[id] = Stock(id) + 1;
        int step = Round(T.Training.Single(t => t.Id == id).Step);
        if (id == "health") { MaxHp += Frail(step); Heal(step); }
        if (id == "power") BonusPower += step;
        Recalculate();
    }

    void Sip() { Hp++; HealTotal++; Show("heal", P, 35, text: "+1"); }
    // One point at a time, evenly over the minute.
    void Regrow()
    {
        if (Mend == 0 || Tick % (3600 / Mend) != 0 || Tick < Sick || Hp <= 0 || Hp >= MaxHp) return;
        Sip(); if (Hp == MaxHp) credit = 0;
    }
    // One unit of credit is 1/10000 HP. Two timestamps enforce a rolling window even at a second boundary.
    // Up to one rank waits 40 ticks between two points, so at most 1.5 HP a second. In a crowd it would otherwise nearly fill the limit alone.
    int credit, oldest = -60, newest = -60;
    bool Sated => LifeSteps > 5 ? Tick - oldest < 60 : Tick - newest < 40;
    void Siphon(int inflicted)
    {
        if (LifeSteps == 0 || Hp <= 0 || Hp >= MaxHp || Sated) return;
        credit += inflicted * LifeSteps * (Tick < Sick ? 7 : 10);
        while (credit >= 10000 && Hp < MaxHp && !Sated)
        {
            oldest = newest; newest = Tick; credit -= 10000;
            Leached++; Sip();
        }
        if (Hp >= MaxHp || Sated) credit = 0;
    }
    Random loot = null!, stock = null!, luck = null!;
    static string[] Prizes => T.Boxes.Bag;
    // A trial: broken boxes are replaced by new ones out of sight, so the forest never runs empty.
    void Restock()
    {
        var b = T.Boxes;
        if (b.Seconds <= 0 || Tick % Frames(b.Seconds) != 0 || Caches.Count(c => Dist(c.P, P) < b.Within) >= b.Near) return;
        Nav.Fill(P);
        var at = Nav.Spawn(P, stock.NextSingle() * MathF.Tau, 21 + stock.NextSingle() * 10);
        if (!InView(at) && !Caches.Any(c => Dist(c.P, at) < 5)) Caches.Add(new(at, stock.Next(3), Prizes[stock.Next(Prizes.Length)]));
    }
    void Scatter()
    {
        Drops.Clear(); Caches.Clear(); NoticeUntil = RakeUntil = credit = 0;
        oldest = newest = -60;
        loot = new Random(Seed ^ (Room * 7039 + 48213)); stock = new Random(Seed ^ (Room * 9173 + 20611)); luck = new Random(Seed ^ (Room * 6151 + 33391));
        string[] prizes = [.. Prizes];
        for (int j = 0; j < Map.Sites.Length; j++)
        {
            loot.Shuffle(prizes);
            for (int n = 0; n < 10; n++)
            {
                var wanted = Pos(j) + Dir(n * 2.39996f + .35f + j) * (7 + n * 2.3f);
                var p = Nav.Reachable(wanted);
                if (Dist(p, Pos(j)) < 5 || Caches.Any(x => Dist(p, x.P) < 5)) continue;
                Caches.Add(new(p, loot.Next(3), prizes[n]));
            }
        }
    }
    // How far a called acorn flies in one tick. Out of sight it hurries. Inside the screen it starts slowly, so one can watch it come.
    float Raked(Drop d, float len)
    {
        var r = T.Rake;
        if (len > r.Edge + 1) { d.Called = Tick; return Math.Min(len - r.Edge, Math.Max(.42f, len * .087f)); }
        return Math.Min(r.Top, r.From + r.Gain * (Tick - d.Called) / 60) / 60;
    }
    public void Notify(string msg, int ticks = 130) { Notice = msg; NoticeUntil = Tick + ticks; }
    static int Told => Frames(T.Boxes.Told);
    // The acorn is what comes back.
    Drop Spoils(Soldier e)
    {
        var acorn = new Drop("acorn", e.P, e.D.Amber, Tick); Drops.Add(acorn);
        bool spirit = e.D.Faction == "night";
        int value = (spirit ? T.Night.Amber : e.Elite ? 2 : loot.Next(T.AmberOneIn) == 0 ? 1 : 0) + (N("57") && e.Elite && e.Mark > Tick ? 4 : 0);
        if (value > 0) Drops.Add(new("amber", Terrain.Slide(e.P, Dir(e.Id) * .7f, .12f), value, Tick));
        if (spirit && !Showcase) { rollExtra++; Notify(e.D.Name + " is at rest   /   Choose a gift"); }
        if (!e.Bearer || Showcase) return acorn;
        // With four weapons he still leaves his amber, and a choice of levels as long as one is missing.
        if (Wanting > 0) Drops.Add(new("weapon", e.P, 1, Tick));
        if (Slots.Count >= 4) Drops.Add(new("amber", Terrain.Slide(e.P, Dir(e.Id + 3) * .7f, .12f), T.Marshal.Amber + T.Marshal.AmberPerVisit * Bearers, Tick));
        return acorn;
    }
    void Break(Cache c)
    {
        Broken++; Show("splinters", c.P, 25, size: c.Kind); Cue("box-break");
        if (Known("wood") is { } wood && Closest(c.P, wood.Range) is { } near) Singe(near, null, wood.Amount);
        switch (c.Prize)
        {
            case "empty":
                Notify("Empty.   /   A curse loud enough to wake the dead.", Told);
                Cue("roar");
                Show("roar", P, 36);
                foreach (var e in Mobs.Where(e => e.Alive && InView(e.P)))
                {
                    e.Wind = 0; e.Stunned = Math.Max(e.Stunned, Tick + (e.Boss ? 36 : 132));
                }
                break;
            case "rake":
                RakeUntil = Tick + Frames(T.Rake.Seconds); Cue("rake"); Notify("Velnias’ rake   /   Every acorn in the forest.", Told);
                break;
            default:
                Drops.Add(new(c.Prize, c.P, c.Prize switch { "bread" => 18, "amber" => 5, _ => 4 }, Tick));
                break;
        }
    }
    public bool InView(Vector2 point)
    {
        var v = Vector2.Abs(point - Terrain.Camera(P)); return v.X <= 20 && v.Y <= 11.25f;
    }
    void Gather()
    {
        Restock();
        for (int i = Caches.Count - 1; i >= 0; i--)
        {
            var c = Caches[i]; if (Dist(P, c.P) > (Tick < DashEnd ? 2 : 1.24f) || !Terrain.Sight(P, c.P)) continue;
            Caches.RemoveAt(i); Break(c);
        }
        for (int i = Drops.Count - 1; i >= 0; i--)
        {
            Drop d = Drops[i];
            if (Tick - d.Born < 10 || d.Kind == "bread" && Hp == MaxHp) continue;
            if (d.Goal is { } goal && !d.Flying) { var way = goal - d.P; if (way.Length() > .29f) d.P += Unit(way) * .29f; else { d.P = goal; d.Goal = null; } }
            var diff = P - d.P; float len = diff.Length();
            bool raking = d.Kind == "acorn" && Tick < RakeUntil;
            if (raking && d.Called == 0) d.Called = Tick;
            if (!d.Flying && !raking && len > (d.Weapon ? 1.6f : Stats.Reach + d.Farther)) continue;
            d.Flying = true;
            float pull = d.Called > 0 ? Raked(d, len) : .29f;
            if (len > pull + .35f) { d.P += diff * (pull / len); continue; }
            Drops.RemoveAt(i);
            switch (d.Kind)
            {
                case "acorn": Gathered += d.Amount; int learned = More(d.Amount, Wisdom, ref wiser); Xp += learned; Collected += learned; Nibble(d); if (!Hushed) Cue("acorn"); break;
                case "bread": Cue("bread"); Heal(d.Amount); Notify("Rye bread", Told); break;
                case "amber": Amber += More(d.Amount, Fortune + T.Harder.Amber * Harder, ref richer); Cue("amber"); break;
                default:
                    if (Wanting > finds) { finds++; Cue("weapon-found"); }
                    else { Amber += 5; Cue("amber"); Notify("Nothing left to improve   /   5 amber"); }
                    break;
            }
        }
    }
}

