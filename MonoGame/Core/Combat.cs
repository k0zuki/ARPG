using System.Numerics;
using static Crossing.Balance;

namespace Crossing;

public sealed partial class Arena
{
    enum Event { Repeat, Echo, Answer, Return }
    readonly record struct Pending(int Due, Event Type, Cast Cast, Vector2 P, Vector2 Direction, float Power, int Generation);
    readonly List<Pending> queue=new();
    Pending? deposit;
    int hammerClock, beeClock, choir, sacrifice=120;
    public void Hit(Enemy e,float raw,bool physical)
    {
        if(e.Dead)return;
        float amount=raw*Power*(physical?100f/(100+e.Armour):1)*(e.Shock>0?1.1f:1);
        int n=Math.Max(1,(int)MathF.Round(amount));
        Stats.Damage+=Math.Min(e.Health,n);e.Health-=n;e.Hit=7;
        Cue(Fx.Hurt,e.P,31,.45f,default,n);
        if(!e.Dead)return;
        Stats.Kills++;Drops.Add(new(e.P));
        Cue(Fx.Blood,e.P,45,e.Kind==Unit.Banner?2:1);
        if(e.Kind==Unit.Banner){for(int i=0;i<8;i++)Drops.Add(new(e.P+Dir(i*.7854f)));Heal(20);}
        if(Kit.Id==PathId.Wax && Sites.Any(s=>s.Fire && s.Life>0 && D(s.P,e.P)<=16))
        {
            Stats.Offerings++;
            Cue(Fx.Offering,e.P,28,1,Hero);
            if(Stats.Offerings is 10 or 25 or 50 or 100 or 200){Heal(12);wardTick=Tick+1;}
        }
    }
    void Weapons()
    {
        if(AttackCD>0)AttackCD--;
        switch(Kit.Id)
        {
            case PathId.Iron:
            case PathId.Storm:
                if(AttackCD<=0 && Target(Hero,3.8f) is Enemy near)
                {
                    Aim=UnitVec(near.P-Hero);Swing=20;
                    Hammer(Hero,Aim);AttackCD=Kit.Ticks;
                }
                break;
            case PathId.Song:
                if(AttackCD<=0)
                {
                    Cast cast=NewCast();Phrase++;AttackCD=Kit.Ticks;
                    AddFront(Hero,cast,0);
                    queue.Add(new(Tick+60,Event.Answer,cast,Hero,default,0,1));
                    if(Kit.Main.Has("aidas"))queue.Add(new(Tick+135,Event.Return,cast,Hero,default,0,1));
                }
                if(--hammerClock<=0)
                {
                    var bank=NewCast();
                    if(Target(Hero,3.8f) is Enemy close)
                    {
                        Aim=UnitVec(close.P-Hero);
                        Cue(Fx.Slam,Hero,14,3.8f,Aim);
                        foreach(var victim in Foes)if(!victim.Dead&&InArc(victim.P-Hero,Aim))
                            Impact(victim,bank,Kit.ImpactSource.Skill.Power,Kit.ImpactSource.Skill.Stagger,0);
                    }
                    Store(bank);hammerClock=Kit.ImpactSource.Ticks;
                }
                break;
            case PathId.Wax:
                if(AttackCD<=0)
                {
                    var pack=Target(Hero,10);
                    Vector2 pos=pack!=null?pack.P:Hero;
                    Sites.Add(new(pos,301,true));Cue(Fx.Fire,pos,25,2);
                    AttackCD=Kit.Ticks;
                }
                if(--beeClock<=0)
                {
                    var cast=NewCast();
                    for(int i=0;i<3 && Bees.Count<6;i++)Bees.Add(new(Hero+Dir(i*2.0944f)*.7f,180+i*5,cast));
                    beeClock=Kit.ImpactSource.Ticks;
                }
                if(--sacrifice<=0)
                {
                    if(Bees.Count>0)Loss(Bees[0],true);
                    sacrifice=120;
                }
                break;
        }
    }
    public void Hammer(Vector2 origin,Vector2 aim)
    {
        Cast cast=NewCast();
        var storm=Kit.Main.Has("bolt");
        if(Kit.Main.Has("rain"))
        {
            var centre=origin+aim*2;
            Sites.Add(new(centre,180,false));
            foreach(var e in Foes)if(InArc(e.P-origin,aim)||D(e.P,centre)<=4.1f)e.Wet=180;
        }
        Cue(storm?Fx.Thunder:Fx.Slam,origin,20,3.8f,aim);
        // Reserve intrinsic effects before any optional debris.
        if(Kit.ImpactSource.Has("after") && Child(cast,1))
            queue.Add(new(Tick+36,Event.Repeat,cast,origin,aim,Kit.ImpactSource.Skill.Power*.6f,1));
        bool jump=false;
        foreach(var e in Foes)
        {
            if(e.Dead||!InArc(e.P-origin,aim))continue;

            if(storm)
            {
                Lightning(e,cast,Kit.ImpactSource.Skill.Power*.85f*.85f);
                if(!jump && Kit.Main.Has("conduct") && e.Wet>0){Chain(e,cast);jump=true;}
            }
            else Impact(e,cast,Kit.ImpactSource.Skill.Power,Kit.ImpactSource.Skill.Stagger,0);
            e.Push+=aim*.09f;
        }
    }
    static bool InArc(Vector2 v,Vector2 aim)=>v.LengthSquared()<=3.81f*3.81f&&Vector2.Dot(v,aim)>=.6427f*v.Length();
    void Impact(Enemy e,Cast cast,float power,int stagger,int generation)
    {
        if(e.Dead)return;
        bool first=generation==0 || (Kit.Id==PathId.Wax&&generation==1);
        int old=e.Armour;
        if(Kit.ImpactSource.Has("fracture"))power*=.9f;
        if(Kit.ImpactSource.Has("shards"))power*=.85f;
        Hit(e,power,true);
        e.Stagger+=stagger+(Kit.ImpactSource.Has("heavy")&&first?60:0);
        if(e.Stagger>=100)
        {
            e.Stagger=0;e.Stun=e.Kind==Unit.Banner?32:72;e.Hint=0;
        }
        if(e.Stun==0 || old<=0 || !Kit.ImpactSource.Has("fracture"))return;
        e.Armour=0;Stats.Broken++;Cue(Fx.Crack,e.P,20);
        if(!Kit.ImpactSource.Has("shards"))return;
        var targets=Foes.Where(t=>t!=e&&!t.Dead).OrderBy(t=>D(t.P,e.P)).Take(3).ToArray();
        for(int i=0;i<3;i++)
        {
            if(!Child(cast,generation+1))break;
            Vector2 dir=i<targets.Length?UnitVec(targets[i].P-e.P):Dir(i*2.0944f);
            Fragment(e.P,dir,36,false);
            if(Kit.ImpactSource.Has("echo") && Child(cast,generation+2))
                queue.Add(new(Tick+15,Event.Echo,cast,e.P,dir,21,generation+2));
        }
    }
    void Fragment(Vector2 p,Vector2 v,int power,bool copy)
    {
        if(copy)Stats.Echoes++;else Stats.Shards++;
        Shots.Add(new(p+v*.72f,v*.265f,true,power,40));
    }
    public void Lightning(Enemy e,Cast cast,float power)
    {
        if(e.Dead)return;
        if(e.Wet>0)Stats.WetHits++;
        Hit(e,power,false);e.Shock=120;
        if(e.Dead||!Kit.Main.Has("charge")||e.LastCharge==cast.Id)return;
        e.LastCharge=cast.Id;e.Charges++;e.ChargeLife=480;
        if(e.Charges>=3 && Kit.Main.Has("release") && Child(cast,2))
        {
            e.Charges=0;Stats.Discharges++;
            Cue(Fx.Burst,e.P,26,3);
            foreach(var t in Foes)if(!t.Dead && D(e.P,t.P)<=9)Hit(t,180,false);
        }
    }
    void Chain(Enemy initial,Cast cast)
    {
        var seen=new HashSet<int>{initial.Id};Vector2 pos=initial.P;
        for(int jump=0;jump<3;jump++)
        {
            Enemy? next=null;float d=25.001f;
            foreach(var t in Foes)
            {
                if(t.Dead||t.Wet<=0||seen.Contains(t.Id))continue;
                float r=D(t.P,pos);
                if(r<d){next=t;d=r;}
            }
            if(next==null||!Child(cast,1))break;
            seen.Add(next.Id);Stats.Arcs++;
            Cue(Fx.Thunder,pos,19,0,next.P);
            pos=next.P;Lightning(next,cast,54);
        }
    }
    public void Store(Cast cast)
    {
        if(Kit.ImpactSource.Has("after") && Kit.ImpactSource.Has("toll"))deposit=new(Tick+240,Event.Repeat,cast,Hero,Face,Kit.ImpactSource.Skill.Power*.6f*1.4f,1);
    }
    public void AddFront(Vector2 pos,Cast cast,int voice)
    {
        Waves.Add(new(pos,cast.Id,voice,Tick,cast));
        if(voice!=2)Cue(voice==0?Fx.Call:Fx.Answer,pos,24,1,default,++choir);
    }
    void StepFronts()
    {
        if(deposit is Pending d && Tick>=d.Due)deposit=null;
        for(int i=Waves.Count-1;i>=0;i--)
        {
            var w=Waves[i];
            int age=Tick-w.Start;
            w.R=w.Voice==2?9-age/15f:age/15f;
            if(age>135){Waves.RemoveAt(i);continue;}
            foreach(var e in Foes)
            {
                if(e.Dead||w.Seen.Contains(e.Id))continue;
                float dist=Vector2.Distance(w.P,e.P);
                if(MathF.Abs(dist-w.R)>e.Radius+.04f)continue;
                w.Seen.Add(e.Id);
                bool cross=w.Voice!=2 && e.LastRing==w.Pair && Tick-e.RingTime<=18;
                float n=w.Voice==2?30:w.Voice==0?38.4f:48;
                if(w.Voice!=2){e.LastRing=w.Pair;e.RingTime=Tick;}
                if(cross)
                {
                    Stats.Crossings++;e.Stun=30;e.Hint=0;
                    Cue(Fx.Chord,e.P,27,1.3f);
                    if(Kit.Main.Has("darna"))n+=81.6f;
                    if(deposit is Pending bank && Child(bank.Cast,1))
                    {
                        Stats.Released++;deposit=null;
                        Cue(Fx.Slam,e.P,22,2.85f);
                        foreach(var victim in Foes)if(!victim.Dead&&D(victim.P,e.P)<8.13f)
                            Impact(victim,bank.Cast,bank.Power,68,1);
                    }
                }
                Hit(e,n,false);
            }
        }
    }
    public void Loss(Bee bee,bool take)
    {
        // Remove first. A bee cannot both expire and be sold on the same tick.
        if(!Bees.Remove(bee))return;
        if(take)Stats.Sacrificed++;
        var cast=bee.Origin;
        if(!Child(cast,1))return;
        Stats.Slams++;
        Cue(Fx.Slam,bee.P,18,2);
        foreach(var t in Foes)if(!t.Dead && D(t.P,bee.P)<4.0f)Impact(t,cast,60,45,1);
        if(Kit.ImpactSource.Has("after") && Child(cast,2))queue.Add(new(Tick+36,Event.Repeat,cast,bee.P,default,36,2));
        if(Kit.ImpactSource.Has("wax") && Child(cast,1))
        {
            Stats.Bursts++;Cue(Fx.Fire,bee.P,25,2);
            foreach(var t in Foes)if(!t.Dead&&D(t.P,bee.P)<4.0f)
            {
                Hit(t,60+(take&&Kit.ImpactSource.Has("tithe")?80:0),false);t.Burn=180;
            }
        }
    }
    void StepBees()
    {
        for(int i=Bees.Count-1;i>=0;i--)
        {
            var a=Bees[i];if(--a.Life<=0){Loss(a,false);continue;}
            var e=Target(a.P,14);
            var expected=(e?.P??Hero)+Dir(Tick*.122f+i*2.17f)*(e==null?1.9f:.35f);
            a.P+=UnitVec(expected-a.P)*MathF.Min(.205f,Vector2.Distance(expected,a.P));
            if(--a.Cool<=0 && e!=null && D(e.P,a.P)<.6f)
            {
                a.Cool=60;Hit(e,9,true);e.Burn=180;Cue(Fx.Sting,e.P,12);
            }
        }
    }
    void StepFields()
    {
        if(wardTick==Tick)
        {
            Cue(Fx.Chord,Hero,45,6);
            foreach(var e in Foes)if(D(e.P,Hero)<=36)Hit(e,120,false);
        }
        for(int i=Sites.Count-1;i>=0;i--)
        {
            Site s=Sites[i];
            if(--s.Life<=0){Sites.RemoveAt(i);continue;}
            foreach(var e in Foes)
            {
                if(e.Dead||D(e.P,s.P)>4.1f)continue;
                if(!s.Fire)e.Wet=180;
                else if(s.Life%60==0){Hit(e,Kit.Main.Skill.Power*(Kit.Main.Has("focus")?1.5f:1),false);e.Burn=180;}
            }
        }
    }
    void Delayed()
    {
        // Same-tick effects retain insertion order. Children scheduled here cannot execute inline.
        for(int i=0;i<queue.Count;)
        {
            var q=queue[i];if(q.Due>Tick){i++;continue;}queue.RemoveAt(i);
            switch(q.Type)
            {
                case Event.Answer:AddFront(Hero,q.Cast,1);break;
                case Event.Return:AddFront(q.P,q.Cast,2);break;
                case Event.Echo:Fragment(q.P,q.Direction,(int)q.Power,true);break;
                case Event.Repeat:
                    Stats.Repeat++;
                    Cue(Fx.Slam,q.P,16,q.Direction==default?2:3.8f,q.Direction);
                    foreach(var e in Foes)
                        if(!e.Dead&&(q.Direction==default?D(e.P,q.P)<=4:InArc(e.P-q.P,q.Direction)))
                            Impact(e,q.Cast,q.Power,27,q.Generation);
                    break;
            }
        }
    }
}

