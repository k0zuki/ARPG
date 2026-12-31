using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;
public enum State { Fight, Draft, Rest, Won, Lost }
// One blow the hero took: when, from whom, with what, how much health it cost and how much was left.
public record Blow(int Tick, string Who, string What, int Damage, int Left, bool Saved = false);
public sealed class Soldier(Fighter kind, int id, Vector2 p, int hp, int born)
{
    public readonly Fighter D = kind;
    public string Role => D.Role;
    public bool Boss => Role == "master" || D.Faction == "night";
    // The marshal who carries a weapon.
    public bool Bearer;
    // The share of his own blow that he strikes with. Not 1 for that marshal and for spirits.
    public double Might = 1;
    public bool Elite => Bearer || Role is "master" or "knight" or "marshal" or "banner" || D.Faction is "plague" or "night";
    public bool Alive => Hp > 0;
    public readonly int Id = id, Max = hp, Born = born;
    public Vector2 P = p, Home = p, Aim, Face = -Vector2.UnitX, Seek, OrderPoint;
    public int Hp = hp, Armour = kind.Armour, Stagger, Stunned, Immune, LastForce, Flash, Wind, Ready = born + 40;
    public int Pin, Ice, CoolIce, Slow, Confuse, Order, Wet, Shock, Burn, Bleed, Mark, Curse, Stacks, Doom, Impale, Stored, Charges, ChargeEnd, LastCharge;
    // Bad News Travels: 0 an ordinary omen, 1 one that will move on when he dies, 2 one that has moved already.
    public int News;
    // Until when song and drum cannot stop him again.
    public int Steady;
    // Staring Match: 0 not stared at, 1 his next attack that follows the hero will be fixed, 2 that has happened during this curse.
    public int Stare;
    // His aim does not follow the hero during this blow.
    public bool Fixed;
    public List<int> Poison = [];
    // Standard: until when a banner drives him. Rush and Spent: a knight's charge and the opening after it. Pray: since when a priest prays.
    // Broken: until when he cannot begin again. Blessed: until when no other prayer heals this soldier.
    public int Standard, Rush, Spent, Pray, Broken, Blessed;
    // Until when he throws himself forward with a blow, and which way.
    public int Leap; public Vector2 Thrown;
    // Where a crossbowman wants to stand, and when he looks for a better place.
    public Vector2? Post;
    public int Scout;
    public bool Charging, Struck;
    public bool Moving, Second, EverCursed, Settled;
    // Only for the pictures: when his last blow landed.
    public int Released = -100;
    // Also only for the pictures. Reeled: when a heavy blow last shook him, Recoil: which way, Cut: whether it drew blood.
    // Rime: until when frost is seen on him.
    public int Reeled = -100, Rime;
    public float Recoil;
    public bool Cut;
    // So that nobody twitches in the pictures. Drift: how he really gets along, without the pushing of a crowd. Was: where he stood a moment ago.
    // Treads: whether he is seen walking. Halted: since when he is stunned or frozen, 0 when he is not. Kept: the side he looked to last.
    public Vector2 Drift, Was = p;
    public bool Treads, Kept = true;
    public int Halted;
    // Who looks almost straight up or down keeps his side.
    public bool Left => Math.Abs(Face.X) > .12f ? Face.X < 0 : Kept;
    // Since when he looks back at a spirit, and at which. Meanwhile he hardly walks.
    public int Glance = -1000;
    public Soldier? Ghost;
    // The spirit he was afraid of last.
    public int Haunt;
    // Until when he runs to the place the hero has just left, and where that is.
    public int Lured; public Vector2 Lure;
    public float Walk;
    public Cast? Wound;
    // What the joined weapons do to him. Drunk: until when, from which barrel, and when he can strike again. Baited: until when he goes for the straw woman, and where she stands.
    // Caught: until when stakes or a net hold him. Mired: until when he walks at half his pace. Notches of the cuckoo. Singed: when a track of fire can burn him again.
    public int Drunk, Swing, Baited, Caught, Mired, Notches, Singed;
    // The element of a joined weapon that struck him, and until when it shows on him. Only for the picture.
    public string Element = ""; public int Lit;
    public Cast? Barrel; public Vector2 Bait;
    // For the steps of the tree, see Feats.cs. Fresh: he has become wet and nobody has struck him since. Began: when his charge began. Dazer and Dazed: which weapon brought the stun that ends at this tick. Cracked: the stun that has been used.
    // Rattled: hits by helpers and fires. Bared: until when his plates hang loose. Hobbled: until when he walks slower. Last: the strike that hit him last, and when.
    public bool Fresh; public int Began, Dazed, Cracked, Rattled, Bared, Hobbled, LastAt; public string Dazer = ""; public Cast? Last;
}
public record Effect(string Id, Vector2 P, int Start, int Life, float Angle, float Size, Vector2? End, string Text);
public sealed class Area(string kind, Vector2 p, float radius, int start, int life, Cast? cast = null, Soldier? owner = null)
{
    public readonly string Kind = kind;
    public Vector2 P = p, End = p;
    public float Radius = radius;
    public int Start = start, Until = start + life, Next = start, Extra;
    // Only for a fire. Fed: the ticks it has gained from the dead. Inside: who stood in it a tick ago. Welcomed: it has had its guest.
    public int Fed;
    public HashSet<int>? Inside;
    public bool Welcomed;
    public Cast? C = cast; public Soldier? Owner = owner;
    public bool Includes(Vector2 pos) => Segment(pos, P, End) <= Radius;
}
public sealed class Shot(Vector2 p, Vector2 v, int life, Cast? cast, Soldier? enemy, float power)
{
    public Vector2 P = p, V = v, Start = p;
    public int Life = life, Age, Hits;
    public float Power = power;
    public Cast? C = cast;
    public Soldier? Owner = enemy;
    public HashSet<int> Seen = [];
    // Lobbed: it flies over everyone and bursts where it comes down.
    public bool Returning, Skipped, Fledged, Lobbed;
    // The helper whose sting flies, with the Wrong Rod.
    public Insect? Bee;
}
public sealed class Insect(Vector2 p, int life, Cast c)
{
    public Vector2 P = p; public int End = life, Next; public Cast C = c; public bool Heir; public Soldier? Target;
    // It has had its extra sting, and it is flying to it.
    public bool Sweet, Darting;
}
public sealed class Wave(Vector2 at, Cast cast, int voice, float size, float speed, double power)
{
    public Vector2 P = at; public Cast C = cast;
    public int Voice = voice; public float R = voice == -1 ? size : 0, Size = size, Speed = speed;
    public double Power = power;
    public HashSet<int> Seen = [];
    // The first one it has met.
    public Soldier? Man;
}
public sealed class Cast(Slot slot, int id, Vector2 origin, double power)
{
    public readonly Slot Slot = slot;
    public string Id => Slot.Id;
    public int Serial = id;
    public double Power = power;
    public Vector2 Origin = origin;
    public bool Has(string key) => Slot.Has(key);
    public double Of(string key) => Slot.Of(key);
    public bool First = true, Crit, Arc, Charge, DotTransfer, DeathPulse, MarkSpread, Broken, Primed, Short, Thunder, Stolen;
    public int Marked, Crosses, Embers;
    // For the steps of the tree: more damage for this use, in percent. Whether the hero had walked before it. Whom it has met.
    public double Boost;
    public bool Rested;
    public HashSet<int>? Met;
    // What has happened once in this use already, in all (0) or to one enemy.
    HashSet<(string, int)>? done;
    public bool Once(string what, int enemy = 0) => (done ??= []).Add((what, enemy));
    // Whom the voices of Vaidilutė have cursed in this use.
    public HashSet<int>? Cursed;
    public Dictionary<int, (int voice, int tick)> Pairs = [];
    public HashSet<int> Victims = [];
}
public sealed partial class Run
{
    public readonly Terrain Nav = new();
    public readonly List<Soldier> Mobs = [];
    public readonly List<Area> Areas = [];
    public readonly List<Insect> Bees = [];
    public readonly List<Shot> Shots = [];
    public readonly List<Wave> Waves = [];
    public readonly List<Effect> Fx = [];
    public readonly List<string> Sounds = [];
    readonly Queue<Action> deaths = new();
    readonly PriorityQueue<Action, (int, int)> events = new();
    int serial;
    public State Mode;
    public Vector2 P, Face = Vector2.UnitX, DashDir, Contact, CastDir = Vector2.UnitX;
    public bool Moving, Left;
    public int Room, Tick, Hp, Level = 1, Amber, Kills, Hits, Peak, Spawned, WaveIndex, Dash, Safe, Wall = -60, Hurt, ArmourBreaks, Shield, ShieldUntil, Slow, SlowPct, Sick, Nightmare, Auka, FirstChoice, CastTick = -100, Primary, Chains, BestChain;
    public int Hp90, Hp180, Attacks, RescueUntil, HealTotal, LapKills, Spirits, Visitors;
    public string Weapon = "", LastSource = "";
    // The last blows the hero took, the newest at the end. For the defeat screen.
    public readonly List<Blow> Blows = [];
    public Soldier? Quarry;
    public const int RescueFrames = 1800;
    public float Walk, Momentum;
    int still, castId, poisoned, sacrificed, offerCount, lastHeal, firstCurse, firstArc, firstWave, bread, rollExtra, finds;
    Vector2? priorAnswer;
    int nextBee, globalHits, DashEnd;
    public int Limit => Frames(Long ? T.Long.Duration : T.Duration);
    public int[] Arrivals => Long ? LongArrivals : T.Arrivals;
    public Stage Stage => Long ? T.Long.Phases.Last(p => p.From * 60 <= Tick) : T.Phases[Room];
    // The wave that is coming or ebbing now, counted from 1, and how many there are.
    public int Wave => Math.Min(Tick / 60 / T.Long.Surge.Every + 1, AllWaves);
    public static int AllWaves => T.Long.Duration / T.Long.Surge.Every;
    public double Hour => (T.StartHour + (Room * T.Duration + Tick / 60d) * 24 / R.DaySeconds) % 24;
    public bool Night => Hour >= T.Encounters.NightStart || Hour < T.Encounters.NightEnd;
    public double Sun => Night ? 0 : Math.Clamp(Math.Min((Hour - 5) / 3, (20 - Hour) / 3), 0, 1);
    public bool Rain => Tick / 60 % 112 is >= 35 and < 65;
    public double Sky(string kind) => kind == "fire" ? R.DayFirePct * Sun : kind == "spirit" ? R.NightSpiritPct * (1 - Sun) : Rain && kind is "cold" or "lightning" ? R.RainColdLightningPct : 0;
    public int SiteIndex { get; private set; }
    public int NextSite => new[] { 0, 2, 1, 4 }[Math.Min(Room + 1, 3)];
    public int Idling => still;
    public int TimeLeft => Limit - Tick;
    public void Cue(string id) { if (!Sounds.Contains(id)) Sounds.Add(id); }
    public void Show(string id, Vector2 at, int life = 25, float angle = 0, float size = 1, Vector2? end = null, string text = "")
    {
        if (Fx.Count < 320 || text.Length > 0) Fx.Add(new(id, at, Tick, life, angle, size, end, text));
    }
    void Later(int frames, Action what) => events.Enqueue(what, (Tick + frames, ++serial));
    public void StartRoom()
    {
        Mode = State.Fight;
        Mobs.Clear(); Areas.Clear(); Bees.Clear(); Shots.Clear(); Waves.Clear(); Works.Clear(); Fx.Clear(); events.Clear(); deaths.Clear(); Sounds.Clear(); Dead.Clear(); feared.Clear(); Unwind();
        Tick = WaveIndex = Dash = Safe = Slow = Sick = Nightmare = Hurt = Shield = ShieldUntil = LapKills = DashEnd = Brisk = 0; stretch = 0;
        firstWave = firstArc = firstCurse = bread = 0; lastHeal = -60; nextBee = 120; Wall = -60; CastTick = -100; Hp90 = Hp180 = 0;
        Shuffled = Dressing = Moving = false; priorAnswer = dashedFrom = null; sown = 0; bank = null; Momentum = 0;
        SiteIndex = new[] { 0, 2, 1, 4 }[Room]; P = Pos(SiteIndex); Nav.Fill(P); Scatter(); nextPush = 90; ghosts = coming = trained = 0; drip = 0; nextBearer = T.Marshal.First * 60;
        Bell = -1; FerryUntil = 0; hush = null; hushed = false;
        foreach (var s in Slots) { s.Due = 20; s.Previous = null; s.Count = s.Hungry = 0; s.Lead = s.Swell = 0; s.Cast = -100; }
        deck = new(Seed + Room * 5189); visit = deck.NextDouble() < T.Encounters.PlagueChance && !Long; deck.Shuffle(kinds);
        if (God == "devil" && Room == 0 && !Showcase) rollExtra = 2;
    }
    public void Cross()
    {
        if (Mode != State.Rest) return;
        Sick = 0; Heal(Round(MaxHp * R.RestHealPct / 100d)); Room++;
        // The one who was marked stays behind, and so does the bargain. Nobody could be found and killed in the next fight.
        Quarry = null; StartRoom();
    }
    // Giltinė's rescue heals in full, also during Sickness.
    void Rescue() => Heal(Round(.4 * MaxHp), true);
    public void Heal(int v, bool full = false)
    {
        if (Hp <= 0) return;
        int n = Math.Min(MaxHp - Hp, Round(v * (Tick < Sick && !full ? .7 : 1)));
        Hp += n; if (Hp == MaxHp) credit = 0; HealTotal += n;
        if (n > 0) Show("heal", P, 45, text: "+" + n);
        // Lifesteal heals by one or two points, far too often to be heard. Bread has its own sound.
        if (n >= 5 && !Sounds.Contains("bread")) Cue("heal");
    }
    public bool CanEat => God == "earth" && !OfferedBread && bread == 0;
    public void Eat()
    {
        if (!CanEat) return;
        OfferedBread = true; Heal(Round(.3 * MaxHp));
    }
    public void Impact(Soldier source, int raw, string? type = null, bool status = true)
    {
        if (Tick < Safe || Mode != State.Fight) return;
        var a = source.D.Attack;
        int n = Packet(raw, type ?? a.Type, Hero, Armour, Stage.Hit * (1 - Ward / 100d) * source.Might * (source.Role == "levy" ? .76 : 1) * (N("17") && Mobs.Any(e => e.Alive && e.Stunned > Tick && Dist(e.P, P) <= 2) ? .90 : 1) * (1 - Shelter / 100));
        n = Soften(n);
        if (Shield > 0) { int spent = Math.Min(n, Shield); Shield -= spent; n -= spent; }
        int had = Hp; Hp = Math.Max(0, Hp - n); Safe = Tick + Frames(R.HitGrace); Hits++; Hurt = Tick + 13;
        LastSource = source.D.Id;
        // A blow takes no more than was there. What is left is counted after a rescue by Giltinė.
        void Note(bool saved = false) { Blows.Add(new(Tick, source.D.Name, a.Name, Math.Min(n, had), Hp, saved)); if (Blows.Count > 4) Blows.RemoveAt(0); }
        Show("hurt", P, 30, text: "-" + n); Cue("hurt");
        if (Hp <= 0)
        {
            if (God == "death" && !RescueUsed)
            {
                RescueUsed = true; Hp = 1; Quarry = Mobs.Where(e => e.Elite && e.D.Faction != "night" && e.Alive && Dist(e.P, P) < 16).MinBy(e => Dist(e.P, P));
                if (Quarry == null) Rescue(); else RescueUntil = Tick + RescueFrames;
                Note(true);
            }
            else { Note(); Lose(source); return; }
        }
        else Note();
        if (!status) return;
        if (a.SlowPct > 0 && (Slow == 0 || Tick >= Slow + 120 || Tick < Slow && a.SlowPct > SlowPct))
        {
            Slow = Tick + Frames(a.SlowSeconds); SlowPct = Math.Min(25, a.SlowPct);
        }
        if (a.EchoRaw > 0 && Tick >= Nightmare)
        {
            Nightmare = Tick + Frames(a.MarkSeconds);
            void Echo() { Areas.Add(new("nightmare", P, 1.45f, Tick, 80, owner: source) { Next = Tick + 66 }); }
            Echo(); Later(120, Echo);
        }
        if (a.Sickness && Tick >= Sick)
        {
            Sick = Tick + 360; int end = Sick;
            foreach (int delay in new[] { 120, 240, 360 }) Later(delay, () => { if (Sick == end) Hp = Math.Max(1, Hp - Math.Max(1, Round(MaxHp * .01))); });
        }
    }
    void Lose(Soldier e) => Lose(e.D.Name + "  /  " + e.D.Attack.Name, Roles[e.Role].Answer);
    void Lose(string result, string source) { Hp = 0; Mode = State.Lost; Cue("defeat"); Result = result; Source = source; }
    void WalkStep(Vector2 move, bool dodge)
    {
        Moving = move.LengthSquared() > .025;
        if (Moving) { Face = Unit(move); if (Math.Abs(Face.X) > .01f) Left = Face.X < 0; still = 0; } else if (++still >= 60) Momentum = 0;
        if (dodge && Tick >= Dash)
        {
            DashDir = Face; Dash = Tick + DashWait; DashEnd = Tick + 12; Safe = Math.Max(Safe, Tick + 17); TakeOff();
            if (N("27")) Pool(P, 1.8f, 120); Show("dust", P, 27); Cue("dash");
        }
        bool wet = Terrain.Water(P) || Areas.Any(z => z.Kind == "wet" && z.Includes(P));
        float rate = Stats.Walk * .001f * (Terrain.Water(P) && !N("20") ? .84f : 1) * (!wet && Is("boatman") && !Is("boatman", 2) ? .9f : 1) * (!wet && N("28") ? .88f : 1) * (Tick < Slow ? 1 - SlowPct * .01f : 1) * (Tick < Brisk ? 1 + (float)Best("brisk") / 100 : 1);
        Vector2 delta = Tick < DashEnd ? DashDir * ((Is("boatman", 2) ? 3 : 5) / 12f) : Moving ? Face * rate : Vector2.Zero;
        var prev = P; P = Terrain.Slide(P, delta);
        if (Dist(P, prev + delta) > .028f) { Contact = P + Unit(delta) * .5f; Wall = Tick; }
        Walk += Dist(prev, P); Momentum += Dist(prev, P); Stride(Dist(prev, P));
        if (Tick < DashEnd && Tick % 3 == 0) Show("dust", prev, 27);
        if (Tick % 30 == 1) SiteIndex = Enumerable.Range(0, Map.Sites.Length).MinBy(i => Dist(Pos(i), P));
    }
    public void Advance(Vector2 move, bool dash = false)
    {
        if (Mode != State.Fight) return;
        Tick++; Sounds.Clear(); Fx.RemoveAll(f => f.Start + f.Life <= Tick);
        if (ShieldUntil <= Tick) Shield = 0;
        WalkStep(move, dash); Roam(); Regrow(); Gather(); Pressure();
        if (WaveIndex < Arrivals.Length && Tick >= Arrivals[WaveIndex] * 60) { Nav.Fill(P); Patrol(Arrivals[WaveIndex++]); }
        if (Rain && Tick / 60 % 112 == 48 && Tick % 60 == 12) Cue("thunder");
        while (events.TryPeek(out _, out var at) && at.Item1 <= Tick && Mode == State.Fight) events.Dequeue()();
        if (Mode != State.Fight) return;
        if (Is("hunt") && Tick % 180 == 1 && Closest(P, 16, e => e.Mark <= Tick) is { } marked) Mark(marked);
        if (God == "death" && Quarry != null && Tick >= RescueUntil)
        {
            // Nobody struck this blow, so nobody is blamed for it.
            LastSource = "bargain"; Lose("Giltinė  /  The bargain ran out", $"You had thirty seconds. {Quarry.D.Name} is still walking."); return;
        }
        if (Tick % 3 == 1) Status();
        Forget(); Fear();
        Hasten();
        if (Beating) OnBeat(); else foreach (var s in Slots) if (s.Due <= Tick) Use(s);
        ActiveEffects();
        while (deaths.Count > 0) deaths.Dequeue()();
        if (Mode != State.Fight) return;
        Orders(); Gait();
        while (deaths.Count > 0) deaths.Dequeue()();
        Mobs.RemoveAll(e => !e.Alive);
        Peak = Math.Max(Peak, Mobs.Count);
        if (Tick == 5400) Hp90 = Hp; if (Tick == 10800) Hp180 = Hp;
        if (Mode != State.Fight) return;
        if (Tick >= Limit) { Mode = Route && Room < 3 ? State.Rest : State.Won; if (Mode == State.Won) Cue("victory"); return; }
        // A level that counted for two may have made the last find useless.
        if (finds > 0) { finds--; if (Wanting == 0) Amber += 5; else { if (!Hail()) Arm(); return; } }
        if (gift) { gift = false; Present(); return; }
        if (Exchange()) return;
        if (rollExtra > 0) { rollExtra--; Deal(); return; }
        if (Board()) return;
        LevelUp();
    }
}

