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
    public bool Weapon => Arts.ContainsKey(Kind);
}
public record Cache(Vector2 P, int Kind, string Prize);

public sealed partial class Run
{
    static readonly Option[] Training = [
        new("trait","stride",0,"Sure footing","+5% walking speed. Dashes travel the usual distance.","Movement"),
        new("trait","speed",0,"Quick hands","+8% attack speed for every weapon.","Attack speed"),
        new("trait","area",0,"Long reach","+8% area radius and thrust width.","Area of effect"),
        new("trait","reach",0,"Gleaner","+1.2 tiles of pickup reach. Draw in acorns, food and amber.","Pickup range"),
        new("trait","life",0,"Blood tithe","+0.5% lifesteal on direct hits of any type. Overkill and lingering effects give nothing.","Up to 2 HP per second."),
        new("trait","health",0,"Oak marrow","Gain 10 maximum health and restore 10 HP.","Vitality"),
        new("trait","power",0,"Hone the edge","+6% base power for all weapons.","Damage")];
    public readonly Dictionary<string, int> TrainingRanks = [];
    public readonly List<Drop> Drops = [];
    public readonly List<Cache> Caches = [];
    public int Xp, RakeUntil, Collected, Broken, Leached, Bearers;
    public string Notice = "";
    public int NoticeUntil;
    public Aptitude Stats { get; private set; }
    public int LifeSteps { get; private set; }
    public double Lifesteal => LifeSteps * .5;
    int Stock(string id) => TrainingRanks.GetValueOrDefault(id);
    int HasNode(string id) => N(id) ? 1 : 0;
    void Recalculate()
    {
        var a = Aptitude.Of(Hero.Id);
        Stats = new(a.Walk + 5 * (Stock("stride") + HasNode("64") + HasNode("65")),
            a.Speed + 8 * Stock("speed") + 6 * (HasNode("62") + HasNode("63")),
            a.Area + 8 * (Stock("area") + HasNode("60") + HasNode("61")),
            a.Reach + .8f * HasNode("68") + 1.2f * (Stock("reach") + HasNode("69")));
        LifeSteps = Stock("life") + HasNode("70") + HasNode("71");
    }
    void Train(string id)
    {
        TrainingRanks[id] = Stock(id) + 1;
        if (id == "health") { MaxHp += 10; Heal(10); }
        if (id == "power") BonusPower += 6;
        Recalculate();
    }

    // One unit of credit is 1/2000 HP. Two timestamps enforce a rolling window even at a second boundary.
    int credit, oldest = -60, newest = -60;
    void Siphon(int inflicted)
    {
        if (LifeSteps == 0 || Hp <= 0 || Hp >= MaxHp || Tick - oldest < 60) return;
        credit += inflicted * LifeSteps * (Tick < Sick ? 7 : 10);
        while (credit >= 2000 && Hp < MaxHp && Tick - oldest >= 60)
        {
            oldest = newest; newest = Tick; credit -= 2000;
            Hp++; Leached++; HealTotal++; Show("heal", P, 35, text: "+1");
        }
        if (Hp >= MaxHp || Tick - oldest < 60) credit = 0;
    }
    Random loot = null!;
    void Scatter()
    {
        Drops.Clear(); Caches.Clear(); NoticeUntil = RakeUntil = credit = 0;
        oldest = newest = -60;
        loot = new Random(Seed ^ (Room * 7039 + 48213));
        string[] prizes = ["amber", "bread", "rake", "empty", "amber", "bread", "acorn", "empty", "rake", "amber"];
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
    public void Notify(string msg) { Notice = msg; NoticeUntil = Tick + 130; }
    void Spoils(Soldier e)
    {
        Drops.Add(new("acorn", e.P, e.D.Amber, Tick));
        int value = (e.Elite ? 2 : loot.Next(5) == 0 ? 1 : 0) + (N("57") && e.Elite && e.Mark > Tick ? 10 : 0);
        if (value > 0) Drops.Add(new("amber", Terrain.Slide(e.P, Dir(e.Id) * .7f, .12f), value, Tick));
        if (!e.Bearer || Showcase) return;
        var options = B.Skills.Where(s => Slots.All(t => t.Id != s.Id) && Drops.All(d => d.Kind != s.Id)).ToArray();
        if (Slots.Count < 4 && options.Length > 0)
            Drops.Add(new(options[loot.Next(options.Length)].Id, e.P, 1, Tick));
        else Drops.Add(new("amber", e.P, 5, Tick));
    }
    void Break(Cache c)
    {
        Broken++; Show("splinters", c.P, 25); Cue("impact");
        switch (c.Prize)
        {
            case "empty":
                Notify("Empty.   /   A curse loud enough to wake the dead.");
                Cue("roar");
                Show("roar", P, 36);
                foreach (var e in Mobs.Where(e => e.Alive && InView(e.P)))
                {
                    e.Wind = 0; e.Stunned = Math.Max(e.Stunned, Tick + (e.Boss ? 36 : 132));
                }
                break;
            case "rake":
                RakeUntil = Tick + 168; Cue("start"); Notify("Velnias’ rake   /   Every acorn in the forest.");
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
        for (int i = Caches.Count - 1; i >= 0; i--)
        {
            var c = Caches[i]; if (Dist(P, c.P) > (Tick < DashEnd ? 2 : 1.24f) || !Terrain.Sight(P, c.P)) continue;
            Caches.RemoveAt(i); Break(c);
        }
        for (int i = Drops.Count - 1; i >= 0; i--)
        {
            Drop d = Drops[i];
            if (Tick - d.Born < 10 || d.Kind == "bread" && Hp == MaxHp) continue;
            var diff = P - d.P; float len = diff.Length();
            bool raking = d.Kind == "acorn" && Tick < RakeUntil;
            if (!d.Flying && !raking && len > (d.Weapon ? 1.6f : Stats.Reach)) continue;
            d.Flying = true;
            float pull = raking ? Math.Max(.42f, len * .087f) : .29f;
            if (len > pull + .35f) { d.P += diff * (pull / len); continue; }
            Drops.RemoveAt(i);
            switch (d.Kind)
            {
                case "acorn": Xp += d.Amount; Collected += d.Amount; break;
                case "bread": Heal(d.Amount); Notify("Rye bread"); break;
                case "amber": Amber += d.Amount; break;
                default:
                    if (Slots.Count < 4 && Slots.All(s => s.Id != d.Kind))
                    {
                        Slots.Add(new(d.Kind) { Due = Tick + 4 });
                        History.Add("Found  " + Arts[d.Kind].Name); Notify("Recovered   /   " + Arts[d.Kind].Name); Cue("start");
                    }
                    else { Amber += 5; Notify("Full pack   /   5 amber"); }
                    break;
            }
        }
    }
}

