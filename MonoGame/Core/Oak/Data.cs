using System.Text.Json;
using System.Numerics;

namespace Skuodas;
public record PathStep(string Skill, int Level, string Link, int LinkLevel, Dictionary<int, string> More);
public record Fighter(string Id, string Name, int Hp, int Armour, Dictionary<string, int> Resist, string Starter, PathStep[] Path,
    string Faction, string Role, int Mass, int Amber, Strike Attack);
public record Strike(string Name, string Type, int Raw, double Period, double Tell, int FrontReductionPct, int SecondRaw, double Delay,
    int Heal, float HealRadius, int SlowPct, double SlowSeconds, int EchoRaw, double[] EchoAt, double MarkSeconds, bool Sickness, int Life, int Patches);
// Distances are in tiles, times in seconds, angles in degrees, Flight in tiles per second. Zero means that the weapon has no such value.
// Reach is how far it finds a target, Radius the size of what it leaves or hits there. Width is the whole width of a thrust.
// Targets is the most enemies one blow hits, zero is everyone in the area. Lasts is the life of a fire, a puddle or a bee. Sends is how many go out at once, Most how many may exist.
public record Art(string Id, string Name, int Raw, double Period, string Type, int Stagger, string Effect,
    float Reach = 0, float Radius = 0, float Arc = 0, float Width = 0, float Flight = 0, int Targets = 0, float Push = 0, double Lasts = 0, int Sends = 0, int Most = 0, Peak? Peak = null);
// What the last level adds to the weapon's own numbers. Later a weapon may turn into another one here, so only the weapon itself says what it is.
public record Peak(string Text, int Raw = 0, int Stagger = 0, float Reach = 0, float Radius = 0, int Targets = 0, float Push = 0, double Lasts = 0);
// One level of a weapon in a run: percent more damage or speed, counted from its first numbers, or its peak.
public record Rung(int Power = 0, int Speed = 0, bool Peak = false);
// The same rungs for every weapon, so a weapon added later needs only a peak of its own. With MixFrom weapons in hand a level is offered beside new ones.
public record Ladder(int MixFrom, Rung[] Rungs)
{
    public int Top => Rungs.Length + 1;
    public Art At(Art first, int level)
    {
        var climbed = Rungs.Take(level - 1).ToArray();
        var a = first with { Raw = Data.Round(first.Raw * (1 + climbed.Sum(r => r.Power) / 100d)), Period = first.Period / (1 + climbed.Sum(r => r.Speed) / 100d) };
        return first.Peak is { } p && climbed.Any(r => r.Peak)
            ? a with { Raw = a.Raw + p.Raw, Stagger = a.Stagger + p.Stagger, Reach = a.Reach + p.Reach, Radius = a.Radius + p.Radius, Targets = a.Targets + p.Targets, Push = a.Push + p.Push, Lasts = a.Lasts + p.Lasts }
            : a;
    }
}
// The one number of a support that grows with its levels, the first is that of level 1. Text names the old one {0} and the new one {1}. Its price never grows.
// With Damage the number is percent more damage for the weapon, for supports whose effect is there or not.
public record Climb(double[] At, string Text, bool Damage = false);
// Chance: how often, in percent, a level for a support takes the second place in a choice of gifts. Favour: how much sooner one that has begun to grow comes again.
public record SupportGrowth(int Chance, int Favour);
// Power multiplies the damage of the weapon that carries the support.
public record Link(string Id, string Name, string Effect, string Cost, string Family, string Group, string[] Fit, string[] Needs, string[] Gives, double Power = 1, Climb? Climb = null)
{
    public int Top => Climb?.At.Length ?? 1;
    public double At(int level) => Climb!.At[Math.Clamp(level, 1, Top) - 1];
    // What one level brings, compared with another.
    public string Grows(int from, int to) => string.Format(System.Globalization.CultureInfo.InvariantCulture, Climb!.Text, At(from), At(to));
    // One entry of Fit is enough. "projectile+sharp" asks for both kinds at once. No support fits every weapon (decision 55).
    public bool Suits(ICollection<string> tags) => Fit.Any(entry => entry.Split('+').All(tags.Contains));
}
public record Trait(string Id, string Name, string Effect);
public record Form(string Id, string[] Tags, string[] Facts);
// What a hero can do that no other can. Steps are the stages of it, if it grows: at which level or amount, and what happens then. Mark says how such an amount is written.
public record Stair(int At, string Says);
public record Persona(string Id, string Gift, string Passive, Trait[] Masteries, string? Mark = null, Stair[]? Steps = null);
// The gods. Effect is the short text for small places, Gives and Asks stand on the page where one of them is chosen.
public record Patron(string Id, string Name, string Effect, string Domain, string Gives, string Asks);
public record KitSlot(string Skill, string[] Links);
// A prepared build. Rules and Stats are what the steps of the first tree gave it. It stays as it was, whatever the lasting tree becomes.
public record Example(string Name, string Demo, string Risk, string Hero, int Choice, string God, string[] Rules, Dictionary<string, double> Stats, KitSlot[] Slots);
public record Planner(Form[] Skills, Persona[] Heroes, Patron[] Blessings, Example[] Builds);
// From, Trained and Sides belong to the long fight: the second at which the stage begins, how many squads of trained soldiers each wave brings, and from how many sides it comes.
public record Stage(string Name, double Hp, double Hit, double Teutonic, string Boss, int From = 0, int Trained = 0, int Sides = 1);
public record Gates(int NightStart, int NightEnd, double PlagueChance, int PlagueEarliestSeconds);
// Pauses are in ticks. The limit stops reinforcements and the growing part of patrols, never commanders.
public record Crowd(int Group, int GroupPerMinute, int PatrolPerMinute, int PauseMin, int PauseMax, int Limit, int LimitPerMinute);
// The long fight: one place, no rests. A wave comes Every so many seconds and pours in for Pour seconds. The first counts First soldiers, and Growth multiplies that every minute.
// Between is the share that trickles in from all sides, also while a wave ebbs. The wave that opens a new stage is larger by Opening. Spread is how wide one side is, in radians.
public record Surge(int Every, int Pour, double First, double Growth, double Between, double Opening, float Spread)
{
    public double Size(double minutes) => First * Math.Pow(Growth, minutes);
}
// Spirits are the seconds at which one spirit of the night comes. Commands bring a named enemy at a fixed second.
public record Command(int Second, string Enemy);
// One patrol of the long fight is a row of shields across the hero's path, with others behind it. Gap and Depth are in tiles.
public record ShieldWall(int Second, string[] Front, string[] Behind, float Gap, float Depth);
public record LongFight(int Duration, Surge Surge, Stage[] Phases, int[] Spirits, Command[] Commands, ShieldWall Wall);
// The ferryman calls once in the long fight, between two seconds, when the hero is within so many tiles and could pay him. He waits, in seconds. X and Y are his landing.
public record Ferry(int From, int Until, int Wait, int Price, float Within, float Reach, float X, float Y);
// Bad News Travels: what is left of the omen's damage, and how far it moves.
public record Tidings(double Share, float Reach);
// Supports for a standing fire. The number that grows with a level is in each support. Guest: how much sooner the fire ends. Ember: the share of its life the fire keeps, and the small fires.
// Fed: seconds for each death.
public record Hearth(double GuestCost, double EmberLife, double EmberSeconds, float EmberRadius, double FedSeconds);
// Footmen are afraid of a spirit. Within: how near the spirit must be to the hero, Sees: and to them. Most: how many each spirit frightens. Seconds: how long he looks. Pace: what is left of his walking speed meanwhile.
public record Fright(float Within, float Sees, double Seconds, float Pace, int Most);
// A spirit is a small boss of the night and comes alone. In the short fights it takes the place of every so many patrols in the dark. Soldiers' reinforcements hold back at first.
// HushWithin and HushSeconds: how near the first of them makes the acorns fall silent, and for how long at most.
// Hp and Hit are shares of their own values in the list of enemies and grow with each minute. Stagger is the share of it that they feel.
// Whoever fells one chooses a gift and finds so much Amber.
public record Dark(int Every, double QuietSeconds, double Hp, double HpPerMinute, double Hit, double HitPerMinute, double Stagger, int Amber, float HushWithin, double HushSeconds);
// An upgrade for the hero, offered beside the supports. Step is what one rank gives, {0} in the text. Most is the number of ranks, 0 for no limit.
public record Upgrade(string Id, string Name, string Detail, string Gives, int Most, double Step)
{
    public Option Card => new("trait", Id, 0, Name, string.Format(System.Globalization.CultureInfo.InvariantCulture, Detail, Step), Gives);
}
// From which amount on the next larger acorn or piece of amber lies on the ground.
public record Heaps(int[] Acorn, int[] Amber)
{
    // 0 is the smallest picture, 3 the largest.
    public int Size(string kind, int amount) => Math.Max(0, (kind == "acorn" ? Acorn : Amber).Count(least => amount >= least) - 1);
}
// Song and drum. The first targets of a front take it in full, each one after them less, down to the least share.
// Steady: for so many seconds after they have stopped a soldier, they cannot stop him again.
public record Fronts(double Answer, double Support, int FullTargets, double Loss, double Least, double Steady)
{
    public double Share(int target) => Math.Max(Least, 1 - Loss * Math.Max(0, target - FullTargets));
}
// Blood Price, in percent of the full health. Price is one payment. It takes nothing that would leave the hero with less than Floor.
public record Debt(double Price, double Floor);
// How the ranks behave. LungePace: how fast a marshal, a knight or a snake throws himself forward with a blow. BoundSeconds: how long a kaukas is in the air. PrayerLeader: the share of a prayer that reaches a marshal or a master. ShieldTurn is degrees per second, paces are tiles per second, except BannerPace, which multiplies.
public record Habits(int Strikers, int MinutesPerStriker, double ShieldTurn, float BannerRadius, float BannerPace, double BannerStagger, float ChargeFrom, float ChargeTo,
    double ChargeTell, float ChargePace, double SpentSeconds, int SpentPct, double WallStun, double PrayerStart, double PrayerBroken, double PrayerLeader,
    float BowNear, float BowStand, double BowScout, double BowPatience, float LungePace, double BoundSeconds);
// Acorns the rake calls start slowly and gain speed, in tiles per second. Those farther away than Edge first hurry there, out of sight.
public record Rake(double Seconds, float Edge, float From, float Gain, float Top);
// Every so many seconds a new box appears out of sight, if fewer than Near stand within that distance of the hero. Zero seconds switches it off.
// Told: how many seconds the text about a broken box stays. Prizes: how often each content lies in the bag from which every box is filled.
public record Boxes(double Seconds, int Near, float Within, double Told, Dictionary<string, int> Prizes)
{
    public string[] Bag { get; } = [.. Prizes.SelectMany(p => Enumerable.Repeat(p.Key, p.Value))];
}
// The marshal who carries the weapons. He returns after Every seconds, never twice at once. Hp and Hit are shares of a marshal's own values on his first visit. Each further visit multiplies them by their growth.
public record Champion(int First, int Every, double Hp, double HpGrowth, double Hit, double HitGrowth, float Pace, int Amber, int AmberPerVisit);
// The harder nights a player may choose before a run (113). Each step gives every enemy so many percent more health, and so much more of the amber that is found.
public record Steeper(int Steps, int Hp, int Amber);
public record Schedule(int Duration, int StartHour, int[] Arrivals, Stage[] Phases, Gates Encounters, int WeaponUpgradePct, Crowd Crowd, int WeaponChoices, int RedrawPrice, int AmberOneIn, Upgrade[] Training, Heaps Heaps, Rake Rake, Boxes Boxes, Champion Marshal, LongFight Long, Habits Habits, Dark Night, Fright Fear, Fronts Waves, Debt Blood, Ferry Ferry, Tidings News, Hearth Hearth, Steeper Harder);
public record Constants(int ArmourK, int MinResistPct, int MaxResistPct, double HitGrace, int LevelHeal, int RestHealPct, int RemedyHP,
    int RemedyAtPct, int[] RemedyLevels, int FirstCost, double CostGrowth, int DayFirePct, int NightSpiritPct, int RainColdLightningPct, int DaySeconds);
public record Book(Fighter[] Heroes, Fighter[] Enemies, Art[] Skills, Link[] Supports, Schedule Trial, Constants Rules, Ladder Weapons, SupportGrowth SupportLevels);
public record Region(int Width, int Height, string[] Tiles, float[][] Sprites, float[][] Boxes, float[][] Fires, float[][] Rims, JsonElement[][] Sites);
public record Role(string Id, string Cue, string Answer);
public record Guide(Role[] Roles);
public static class Data
{
    public static T Read<T>(string name)
    {
        using var s = typeof(Data).Assembly.GetManifestResourceStream("Oak." + name + ".json")!;
        return JsonSerializer.Deserialize<T>(s, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
    public static readonly Book B = Read<Book>("balance");
    public static readonly Planner Plan = Read<Planner>("rules");
    public static readonly Region Map = Read<Region>("scene");
    public static readonly Dictionary<string, Role> Roles = Read<Guide>("roster").Roles.ToDictionary(x => x.Id);
    // The weapons that two others become. They are never offered or found, so they stand apart from B.Skills. Arts and Forms know both kinds.
    public static readonly Evolution[] Evolutions = Read<Evolution[]>("evolutions");
    public static readonly Dictionary<string, Evolution> Joins = Evolutions.ToDictionary(x => x.Id);
    public static readonly Dictionary<string, Art> Arts = B.Skills.Concat(Evolutions.Select(e => e.Art)).ToDictionary(x => x.Id);
    public static readonly Dictionary<string, Form> Forms = Plan.Skills.Concat(Evolutions.Select(e => new Form(e.Id, e.Tags, e.Facts))).ToDictionary(x => x.Id);
    public static readonly Dictionary<string, Link> Links = B.Supports.ToDictionary(x => x.Id);
    public static readonly Dictionary<string, Persona> People = Plan.Heroes.ToDictionary(x => x.Id);
    public static readonly Dictionary<string, Fighter> Ranks = B.Enemies.ToDictionary(x => x.Id);
    // Every wave, every spirit, every commander and the wall of shields.
    public static readonly int[] LongArrivals = [.. Enumerable.Range(0, B.Trial.Long.Duration / B.Trial.Long.Surge.Every).Select(i => i * B.Trial.Long.Surge.Every).Concat(B.Trial.Long.Spirits)
        .Concat(B.Trial.Long.Commands.Select(c => c.Second)).Append(B.Trial.Long.Wall.Second).Distinct().Order()];
    public static Habits Ways => B.Trial.Habits;
    public static Constants R => B.Rules;
    public static Schedule T => B.Trial;
    public static int Round(double n) => (int)Math.Floor(n + .500000001);
    public static int Frames(double s) => Round(s * 60);
    public static Vector2 Pos(int site) => new(Map.Sites[site][1].GetSingle(), Map.Sites[site][2].GetSingle());
    public static string Site(int site) => Map.Sites[site][0].GetString()!;
    public static string Clock(int t) => $"{t / 3600}:{t / 60 % 60:00}";
    public static int Packet(double raw, string type, Fighter target, int? armour = null, double power = 1, double bonus = 0, int guard = 0, bool shock = false, int curses = 0)
    {
        if (raw <= 0) return 0;
        double defence = type == "physical" ? R.ArmourK / (R.ArmourK + (double)Math.Max(0, armour ?? target.Armour)) :
            1 - Math.Clamp(target.Resist[type], R.MinResistPct, R.MaxResistPct) / 100d;
        return Math.Max(1, Round(raw * power * (1 + bonus / 100) * defence * (1 - guard / 100d) * (shock ? 1.1 : 1) * (1 + .1 * Math.Clamp(curses, 0, 3))));
    }
    public static Vector2 Unit(Vector2 v) => v.LengthSquared() < .00001f ? Vector2.UnitX : Vector2.Normalize(v);
    public static Vector2 Dir(float a) => new(MathF.Cos(a), MathF.Sin(a));
    public static float Angle(Vector2 v) => MathF.Atan2(v.Y, v.X);
    public static float Dist(Vector2 a, Vector2 b) => Vector2.Distance(a, b);
    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var v = b - a; return Dist(p, a + v * Math.Clamp(Vector2.Dot(p - a, v) / Math.Max(.0001f, v.LengthSquared()), 0, 1));
    }
}

// One navigation field per run. All ranks share it. Solid edges block the dash as well.
public sealed class Terrain
{
    public static int W => Data.Map.Width;
    public static int H => Data.Map.Height;
    public static int I(float p) => (int)MathF.Floor(p + .5f);
    public static char Tile(int x, int y) => x < 0 || y < 0 || x >= W || y >= H ? '1' : Data.Map.Tiles[y][x];
    public static bool Water(Vector2 p) => Tile(I(p.X), I(p.Y)) == '3';
    public static bool Block(int x, int y) => Tile(x, y) is '1' or '2' or '5';
    public static bool Free(Vector2 p, float r = .45f)
    {
        for (int y = I(p.Y - r); y <= I(p.Y + r); y++) for (int x = I(p.X - r); x <= I(p.X + r); x++)
            {
                if (!Block(x, y)) continue;
                var dx = Math.Max(0, Math.Abs(p.X - x) - .5f); var dy = Math.Max(0, Math.Abs(p.Y - y) - .5f);
                if (dx * dx + dy * dy <= r * r + .000001f) return false;
            }
        return true;
    }
    public static Vector2 Slide(Vector2 p, Vector2 d, float r = .45f)
    {
        var n = Math.Max(1, (int)Math.Ceiling(d.Length() / .18f)); d /= n;
        for (int i = 0; i < n; i++)
        {
            if (Free(p + d, r)) p += d;
            else
            {
                if (Free(p + new Vector2(d.X, 0), r)) p.X += d.X;
                if (Free(p + new Vector2(0, d.Y), r)) p.Y += d.Y;
            }
        }
        return p;
    }
    public static bool Sight(Vector2 a, Vector2 b, float radius = .025f)
    {
        int steps = (int)Math.Ceiling(Data.Dist(a, b) * 4);
        for (int i = 1; i < steps; i++) if (!Free(Vector2.Lerp(a, b, (float)i / steps), radius)) return false;
        return true;
    }
    readonly int[] cost = new int[W * H], queue = new int[W * H];
    static readonly int[] directions = [-1, 1, -W, W];
    int last = -1;
    public int Fill(Vector2 target)
    {
        var k = I(target.X) + I(target.Y) * W;
        if (last == k) return Count;
        last = k; Array.Fill(cost, int.MaxValue); cost[k] = 0; queue[0] = k; Count = 1;
        for (int i = 0; i < Count; i++)
        {
            int a = queue[i];
            foreach (int d in directions)
            {
                int j = a + d; if (cost[j] != int.MaxValue || Block(j % W, j / W)) continue;
                cost[j] = cost[a] + 1; queue[Count++] = j;
            }
        }
        return Count;
    }
    public int Count { get; private set; }
    // How many tiles it is on foot from the place of the last Fill. MaxValue where nobody can go.
    public int Steps(Vector2 p) => Block(I(p.X), I(p.Y)) ? int.MaxValue : cost[I(p.X) + I(p.Y) * W];
    public Vector2 Towards(Vector2 p, Vector2 goal)
    {
        if (Data.Dist(p, goal) < 14 && Sight(p, goal, .37f)) return goal;
        int x = I(p.X), y = I(p.Y), v = cost[x + y * W]; Vector2 best = new(x, y);
        for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
            {
                var n = cost[x + i + (y + j) * W];
                if (n < v && !Block(x + i, y) && !Block(x, y + j) && Sight(p, new(x + i, y + j), .36f))
                {
                    best = new(x + i, y + j); v = n;
                }
            }
        return best;
    }
    public static Vector2 Camera(Vector2 p) => Vector2.Clamp(p - new Vector2(0, 19 / 16f), new(20, 11.25f), new(W - 20, H - 11.25f));
    public Vector2 Reachable(Vector2 wanted)
    {
        float score = float.MaxValue; Vector2 best = default;
        for (int i = 0; i < Count; i++)
        {
            var k = queue[i]; Vector2 v = new(k % W, k / W);
            var d = Vector2.DistanceSquared(v, wanted);
            if (d < score) { score = d; best = v; }
        }
        return best;
    }
    public Vector2 Spawn(Vector2 center, float angle, float radius)
    {
        var view = Camera(center); var dir = Data.Dir(angle);
        float edge = Math.Min(23 / Math.Abs(dir.X), 16 / Math.Abs(dir.Y));
        Vector2 ideal = view + dir * (edge + Math.Max(0, radius - 20)), best = default;
        float score = float.MaxValue;
        for (int i = 0; i < Count; i++)
        {
            int k = queue[i]; if (cost[k] > 68 && score < float.MaxValue) break;
            Vector2 v = new(k % W, k / W);
            var delta = Vector2.Abs(view - v);
            if (delta.X < 22.8f && delta.Y < 16 || Vector2.DistanceSquared(v, center) < 225) continue;
            float s = Vector2.DistanceSquared(ideal, v) + cost[k] * 1.8f;
            if (s < score) { score = s; best = v; }
        }
        return best;
    }
}

