using System.Text.Json;

namespace Crossing;

public enum PathId { Iron, Storm, Song, Wax }
public enum Unit { Levy, Spear, Crossbow, Banner }
public enum Fx { Slam, Thunder, Cut, Hurt, Blood, Burst, Bolt, Bee, Heal, Rush, Chord, Call, Answer, Crack, Fire, Sting, Offering, Ring, Spawn, Splinter, Collect }
public enum Boost { Might, Remedy, Footwork }
public record Link(string Id, string Name, string Effect, string Cost);
public record Skill(string Id, string Name, float Seconds, int Power, int Stagger, string[] Tags);
public record Chain(string Skill, string[] Links);
public record Preset(string Name, Chain[] Slots);
public record Catalogue(Skill[] Skills, Link[] Supports, Preset[] Builds);
public record SkillSlot(Skill Skill, Link[] Links)
{
    public bool Has(string id) => Array.Exists(Links,x=>x.Id==id);
    public float Interval => Skill.Seconds*(Has("after")?1.1f:1)*(Has("heavy")?1.25f:1)*(Has("release")?1.1f:1);
    public int Ticks => (int)MathF.Round(Interval * 60);
}

public record Kit(PathId Id, string Hero, string Name, string Line, string Hint, SkillSlot Main, SkillSlot? Secondary)
{
    public int Ticks=>Main.Ticks;
    // In the two mixed kits, the second slot supplies all impact effects.
    public SkillSlot ImpactSource=>Secondary??Main;
    public IEnumerable<SkillSlot> Slots
    {
        get { yield return Main; if(Secondary!=null)yield return Secondary; }
    }
}

public static class Rules
{
    // Use the tested planner's catalogue and identifiers. Only the four trial kits run here.
    public static readonly Catalogue Data = Read();
    public static readonly Kit[] Kits =
    [
        Build(PathId.Iron,0,"Kalvis","Iron hail","Stun · break · splinter","Get close. Shatter armour to spray shards into the ranks."),
        Build(PathId.Storm,1,"Kalvis","Storm forge","Drench · shock · arc","Lure a group into the ford. A third charge detonates."),
        Build(PathId.Song,2,"Vaidilutė","Heavy lullaby","Sing · cross · release","Move between voices. Cross two rings on a foe to drop a stored slam."),
        Build(PathId.Wax,4,"Krivis","Last rites","Kindle · swarm · sacrifice","Keep a pack in the fire. Lost bees slam the earth. Only foes pay offerings.")
    ];

    static Catalogue Read()
    {
        using var s=typeof(Rules).Assembly.GetManifestResourceStream("rules.json")!;
        return JsonSerializer.Deserialize<Catalogue>(s,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;
    }
    static Kit Build(PathId path,int preset,string hero,string title,string line,string hint)
    {
        var slots = Data.Builds[preset].Slots;
        SkillSlot Bind(Chain c)=>new(Of(c.Skill),c.Links.Select(k=>Data.Supports.Single(s=>s.Id==k)).ToArray());
        return new(path,hero,title,line,hint,Bind(slots[0]),
            path is PathId.Song or PathId.Wax ? Bind(slots[1]) : null);
    }
    public static Skill Of(string key) => Data.Skills.Single(s=>s.Id==key);
}

public static class Balance
{
    public const int Hz=60, Duration=90*Hz, MaxLife=100;
    public const float Speed=6f, Scale=16f, MapWidth=80f, MapHeight=52f;
    public const int CastLimit=48, MaxDepth=4;
}

public sealed class Cast(int id)
{
    public int Id {get;}=id;
    public int Children {get; private set;}
    public bool Reserve(int generation)
    {
        if(generation<1 || generation>Balance.MaxDepth || Children>=Balance.CastLimit)return false;
        Children++;
        return true;
    }
}

public sealed class Stats
{
    public int Kills, Broken, Shards, Echoes, WetHits, Arcs, Discharges, Crossings, Released, Offerings, Sacrificed, Slams, Bursts, Repeat, Dodges, Damage, Earned, TotalChildren, Peak, Blocked;
    public int Highlight(PathId id) => id switch {PathId.Iron=>Broken, PathId.Storm=>Arcs, PathId.Song=>Released,_=>Offerings};
    public static string Metric(PathId id) => id switch {PathId.Iron=>"Armour breaks",PathId.Storm=>"Lightning arcs",PathId.Song=>"Stored slams",_=>"Offerings"};
}

