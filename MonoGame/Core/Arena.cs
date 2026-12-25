using System.Numerics;
using static Crossing.Balance;

namespace Crossing;

public sealed class Enemy
{
    public Vector2 P, Aim, Push;
    public int Id, Health, Max, Armour, Stagger, Stun, Wet, Shock, Charges, ChargeLife, LastCharge=-1, LastRing=-1, RingTime, Hint, Cooldown, Hit, Born, Burn;
    public Unit Kind;
    public float Walk;
    public bool Dead => Health<=0;
    public float Radius => Kind==Unit.Banner?.85f:.47f;
}

public sealed class Bee(Vector2 p,int age,Cast origin)
{
    public Vector2 P=p;
    public int Life=age, Cool=10;
    public Cast Origin=origin;
}
public sealed class Front(Vector2 center, int pair, int direction, int birth, Cast cast)
{
    public readonly Vector2 P=center;
    public readonly int Pair=pair, Voice=direction, Start=birth;
    public readonly Cast Cast=cast;
    public readonly HashSet<int> Seen=new();
    public float R;
}
public sealed class Missile(Vector2 p,Vector2 v,bool friendly,int damage,int age)
{
    public Vector2 P=p, V=v;
    public readonly bool Friendly=friendly;
    public readonly int Damage=damage;
    public int Life=age;
}
public sealed class Site(Vector2 p,int ticks,bool fire)
{
    public Vector2 P=p;
    public int Life=ticks;
    public readonly bool Fire=fire;
}
public sealed class Drop(Vector2 p) { public Vector2 P=p; public int Age; }
public readonly record struct Cue(Fx Kind,Vector2 P,Vector2 End,int Born,int Time,float Size=1,int Number=0);
public readonly record struct Input(Vector2 Move,bool Dodge=false);
public enum Phase { Fighting, Reward, Lost, Won }

public sealed partial class Arena
{
    public const float HeroRadius=.45f;
    public static readonly Vector2 Start=new(40,26);
    public readonly Kit Kit;
    public readonly Stats Stats=new();
    public readonly List<Enemy> Foes=new();
    public readonly List<Missile> Shots=new();
    public readonly List<Front> Waves=new();
    public readonly List<Site> Sites=new();
    public readonly List<Drop> Drops=new();
    public readonly List<Bee> Bees=new();
    public readonly List<Cue> Effects=new();
    public readonly bool Trial;
    public Vector2 Hero=Start, Face=Vector2.UnitX, Aim=Vector2.UnitX;
    public int HP=MaxLife, Tick, Level=1, XP, IFrames, Dash, DashCD, AttackCD, Swing, Phrase, WeaponClock, Step, Focus, Agility, Sustain;
    public int Need => 4+(Level-1)*3;
    public int TimeLeft => Math.Max(0,(Duration-Tick+59)/60);
    public Phase State { get; private set; }
    public bool Stored => deposit!=null;
    public int StoreTime => deposit==null?0:Math.Max(0,deposit.Value.Due-Tick);
    public int NextOffering=>Stats.Offerings<10?10:Stats.Offerings<25?25:Stats.Offerings<50?50:Stats.Offerings<100?100:200;
    public float Power => 1+.17f*Focus;
    public float Walking;
    public int SwingKind;
    public int RemainingCast => Math.Max(0,AttackCD);
    public int CoolMax => 360-Agility*24;
    readonly Random rng;
    int serial, nextCast, spawnTime=110, wardTick, banner;
    Vector2 dashDir;
    public Arena(PathId path,int seed=1259,bool trial=true)
    {
        Kit=Rules.Kits[(int)path];rng=new(seed);Trial=trial;
        if(!trial)return;
        for(int i=0;i<11;i++)
        {
            float a=i*2.400f;
            Add(i==2?Unit.Crossbow:i%3==0?Unit.Spear:Unit.Levy,Hero+Dir(a)*(6.1f+i*.73f));
        }
    }
    public static Vector2 Dir(float angle) => new(MathF.Cos(angle),MathF.Sin(angle));
    public static Vector2 UnitVec(Vector2 v) => v.LengthSquared()>.00001f?Vector2.Normalize(v):Vector2.UnitX;
    public static float D(Vector2 a,Vector2 b) => Vector2.DistanceSquared(a,b);
    public static float River(float y)=>20+1.6f*MathF.Sin(y*.32f);
    public static bool InWater(Vector2 p)=> Math.Abs(River(p.Y)-p.X)<2.6f && Math.Abs(p.Y-26)>1.65f;
    public static Vector2 Bound(Vector2 p)=>Vector2.Clamp(p,new(4.0f,4.0f),new(MapWidth-4,MapHeight-4));
    public Enemy Add(Unit kind,Vector2 p,int? hp=null,int armour=30)
    {
        int baseLife=kind switch{Unit.Levy=>75,Unit.Spear=>118, Unit.Crossbow=>67,_=>970};
        int life=hp??(baseLife+(int)(Tick/(float)Duration*baseLife*.54f));
        var e=new Enemy{Id=++serial,P=Bound(p),Kind=kind,Max=life,Health=life,Armour=armour,Born=Tick,Cooldown=20+rng.Next(65)};
        Foes.Add(e);return e;
    }
    public void Cue(Fx kind,Vector2 at, int length=20,float size=1,Vector2 end=default,int number=0)
        => Effects.Add(new(kind,at,end,Tick,length,size,number));
    public Cast NewCast()=>new(++nextCast);
    bool Child(Cast cast,int depth)
    {
        if(!cast.Reserve(depth)){Stats.Blocked++;return false;}
        Stats.TotalChildren++;Stats.Peak=Math.Max(Stats.Peak,cast.Children);return true;
    }
    Enemy? Target(Vector2 p,float reach=float.MaxValue)
    {
        Enemy? best=null;
        float dist=reach*reach;
        foreach(var e in Foes)if(!e.Dead && D(p,e.P)<dist){best=e;dist=D(p,e.P);}
        return best;
    }
    void Reinforce()
    {
        if(Tick>=spawnTime && Foes.Count<115)
        {
            spawnTime=Tick+Math.Max(42,104-Tick/77);
            int count=2+Tick/1750;
            float a=(float)rng.NextDouble()*MathF.Tau;
            for(int i=0;i<count;i++)
            {
                var spawn=Bound(Hero+Dir(a+.35f*i)*16);
                if(D(spawn,Hero)<85)spawn=Bound(Hero+UnitVec(Start-Hero)*15+Dir(a+i)*3);
                if(D(spawn,Hero)<64)continue;
                int role=rng.Next(10);
                var e=Add(role<2 && Foes.Count(x=>x.Kind==Unit.Crossbow)<4?Unit.Crossbow:role<5?Unit.Spear:Unit.Levy,spawn);
                e.Cooldown=60;
                Cue(Fx.Spawn,e.P,30);
            }
        }
        if(banner==0 && Tick>=60*60)
        {
            banner=1;
            var e=Add(Unit.Banner,Bound(Hero+UnitVec(Start-Hero)*11));
            Cue(Fx.Spawn,e.P,50,2);
        }
    }
    public void Advance(Input input)
    {
        if(State!=Phase.Fighting)return;
        Tick++;
        Effects.RemoveAll(x=>Tick>=x.Born+x.Time);
        IFrames=Math.Max(0,IFrames-1);
        DashCD=Math.Max(0,DashCD-1);
        Swing=Math.Max(0,Swing-1);
        if(input.Move.LengthSquared()>.01f)Face=UnitVec(input.Move);
        if(input.Dodge && DashCD==0)
        {
            Dash=12;dashDir=Face;IFrames=22;DashCD=CoolMax;Stats.Dodges++;
            Cue(Fx.Rush,Hero,14,1,Hero+Face*5);
        }
        var dir=input.Move;
        if(dir.LengthSquared()>1)dir=Vector2.Normalize(dir);
        var was=Hero;
        Hero=Bound(Hero+(Dash>0?dashDir*(5f/12):dir*((Speed+.35f*Agility)/Hz)));
        Walking+=Vector2.Distance(was,Hero);
        if(Dash>0)Dash--;
        if(Trial)Reinforce();
        Delayed();
        Weapons();
        StepFields();
        StepFronts();
        StepBees();
        StepShots();
        StepEnemies();
        Collect();
        Foes.RemoveAll(e=>e.Dead);
        if(HP<=0)State=Phase.Lost;
        else if(Tick>=Duration)State=Phase.Won;
        else if(XP>=Need && Level<10)State=Phase.Reward;
    }
    public void Choose(Boost kind)
    {
        if(State!=Phase.Reward)return;
        XP-=Need;Level++;
        if(kind==Boost.Might)Focus++;
        if(kind==Boost.Remedy){Sustain++;Heal(30);}
        if(kind==Boost.Footwork)Agility++;
        Heal(4);
        State=Phase.Fighting;
    }
    void Heal(int amount){HP=Math.Min(MaxLife,HP+amount);Cue(Fx.Heal,Hero,27);}
    void Collect()
    {
        for(int i=Drops.Count-1;i>=0;i--)
        {
            var a=Drops[i];
            a.Age++;
            if(a.Age>720){Drops.RemoveAt(i);continue;}
            if(D(a.P,Hero)<36+Sustain*20)a.P+=UnitVec(Hero-a.P)*.25f;
            if(D(a.P,Hero)<1.05f)
            {
                XP++;Stats.Earned++;Drops.RemoveAt(i);Cue(Fx.Collect,Hero,12);
            }
        }
    }
    public void Hurt(int n,Vector2 from)
    {
        if(IFrames>0||HP<=0)return;
        HP=Math.Max(0,HP-n);IFrames=42;Cue(Fx.Hurt,Hero,16,1,from,n);
    }
    void StepEnemies()
    {
        for(int i=0;i<Foes.Count;i++)
        {
            var e=Foes[i];
            if(e.Dead)continue;
            if(e.Wet>0)e.Wet--;
            if(InWater(e.P))e.Wet=180;
            if(e.Shock>0)e.Shock--;
            if(e.ChargeLife>0 && --e.ChargeLife==0)e.Charges=0;
            if(e.Burn>0&&--e.Burn%60==0)Hit(e,10,false);
            if(e.Dead)continue;
            if(e.Hit>0)e.Hit--;
            if(e.Stun>0)e.Stun--;
            if(e.Cooldown>0)e.Cooldown--;
            if(e.Stagger>0 && Tick%12==0)e.Stagger--;
            var to=Hero-e.P;
            float d=to.Length();
            bool arrow=e.Kind==Unit.Crossbow,big=e.Kind==Unit.Banner;
            float reach=arrow?12:big?3.2f:e.Kind==Unit.Spear?2.45f:1.55f;
            Vector2 push=default;
            for(int j=0;j<Foes.Count;j++)
            {
                if(i==j)continue;
                var other=Foes[j];if(other.Dead)continue;
                var sep=e.P-other.P;
                float r=e.Radius+other.Radius+.18f;
                float sq=sep.LengthSquared();
                if(sq>=r*r)continue;
                float len=MathF.Sqrt(sq);
                push+=(len<.001f?Dir(e.Id):sep/len)*((r-len)*.12f);
            }
            e.P=Bound(e.P+push+e.Push);e.Push*=.80f;
            if(e.Stun>0){e.Hint=0;continue;}
            if(e.Hint>0)
            {
                if(--e.Hint==0)
                {
                    if(arrow)
                    {
                        Shots.Add(new(e.P,e.Aim*.205f,false,12,105));
                        Cue(Fx.Bolt,e.P,8,1,e.P+e.Aim);
                    }
                    else
                    {
                        Cue(Fx.Cut,e.P,10,reach,e.Aim);
                        if(d<reach+.45f&&(big||Vector2.Dot(UnitVec(to),e.Aim)>.35f))Hurt(big?22:e.Kind==Unit.Spear?14:10,e.P);
                    }
                    e.Cooldown=arrow?142:big?93:70;
                }
                continue;
            }
            if(d<=reach && e.Cooldown==0)
            {
                e.Aim=UnitVec(to);e.Hint=arrow?58:big?48:e.Kind==Unit.Spear?37:30;
                continue;
            }
            float speed=(big?3.3f:arrow?2.4f:e.Kind==Unit.Spear?2.65f:3.05f)+Tick/(float)Duration*.8f;
            if(e.Wet>0)speed*=.88f;
            float close=arrow?8.3f:reach*.65f;
            var vel=UnitVec(to)*(d>close?1:d<close*.68f?-.56f:0);
            e.P=Bound(e.P+vel*(speed/Hz));
            e.Walk+=speed/Hz*vel.Length();
        }
    }
    void StepShots()
    {
        for(int i=Shots.Count-1;i>=0;i--)
        {
            var s=Shots[i];
            s.P+=s.V;
            if(--s.Life<=0||s.P.X<0||s.P.Y<0||s.P.X>MapWidth||s.P.Y>MapHeight){Shots.RemoveAt(i);continue;}
            if(s.Friendly)
            {
                Enemy? target=Target(s.P,.68f);
                if(target!=null){Hit(target,s.Damage,true);Shots.RemoveAt(i);}
            }
            else if(D(Hero,s.P)<.45f){Hurt(s.Damage,s.P);Shots.RemoveAt(i);}
        }
    }
}

