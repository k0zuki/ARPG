using Crossing;
using System.Numerics;
using System.Diagnostics;
using static Crossing.Balance;
using static Crossing.Arena;
if (args.Length==2 && args[0] is "--travel" or "--travel-long") { Traveller.Trials(int.Parse(args[1]),args[0]=="--travel-long"); return; }
if (args.Length==3 && args[0]=="--compare") { Traveller.Compare(int.Parse(args[1]),int.Parse(args[2])); return; }
if (args.Length==5 && args[0]=="--measure") { Traveller.Measure(args[1],args[2],int.Parse(args[3]),int.Parse(args[4])); return; }
if (args.Length==1 && args[0]=="--evolutions") { EvolutionChecks.Verify(); return; }
int passed=0;
void Check(bool ok,string name)
{
    if(!ok)throw new Exception(name);
    Console.WriteLine($"PASS  {name}");passed++;
}
var iron=new Arena(PathId.Iron,trial:false);
var soldier=iron.Add(Unit.Levy,Start+new Vector2(2,0),400);
iron.Hammer(Start,Vector2.UnitX);
Check(soldier.Health==329&&soldier.Armour==0&&soldier.Stun==72,"First blow uses old armour, then stuns and breaks");
Check(iron.Stats.Broken==1&&iron.Stats.Shards==3,"One positive to zero transition launches three shards");
iron.AttackCD=1000;
for(int i=0;i<36;i++)iron.Advance(default);
Check(iron.Stats.Shards==3&&iron.Stats.Echoes==3&&iron.Stats.Repeat==1,"Echoes cannot repeat and aftershock never rebreaks mail");
var press=new Arena(PathId.Iron,trial:false);
for(int i=0;i<30;i++)press.Add(Unit.Spear,Start+new Vector2(2,i*.015f),500);
press.Hammer(Start,Vector2.UnitX); press.AttackCD=1000;
for(int i=0;i<36;i++)press.Advance(default);
Check(press.Stats.Peak==48 && press.Stats.Blocked>0 && press.Stats.Repeat==1,"Crowd cap preserves the hammer aftershock before trimming debris");
var storm=new Arena(PathId.Storm,trial:false);
var flock=Enumerable.Range(0,4).Select(i=>storm.Add(Unit.Levy,Start+new Vector2(2,i*.47f),1500)).ToList();
storm.Hammer(Start,Vector2.UnitX);
Check(storm.Stats.Arcs==3&&flock.All(x=>x.Wet>0&&x.Charges==1),"Rain precedes arcs, one charge per target per cast");
storm.Hammer(Start,Vector2.UnitX);storm.Hammer(Start,Vector2.UnitX);
Check(storm.Stats.Discharges==4&&flock.All(x=>x.Charges==0),"Third cast discharges exactly once per surviving target");
var dry=storm.Add(Unit.Levy,Start+new Vector2(5,0),500);
storm.Hammer(Start,Vector2.UnitX);
Check(dry.Health==500,"A dry bystander is not struck by Conduction");
var choir=new Arena(PathId.Song,trial:false);
Check(choir.Kit.Main.Ticks==180 && choir.Kit.ImpactSource.Ticks==165 && !choir.Kit.Main.Has("heavy"),"Hammer supports cannot slow the song");
var victim=choir.Add(Unit.Spear,Start+new Vector2(7,MathF.Sqrt(15)),500);
victim.Stun=1000;
for(int i=0;i<130;i++)choir.Advance(new(i<60?Vector2.UnitX:default));
Check(choir.Stats.Crossings==1&&choir.Stats.Released==1&&!choir.Stored,"Six tiles of movement releases one banked slam");
var hold=new Arena(PathId.Song,trial:false);
hold.Add(Unit.Levy,Start+new Vector2(6,0),400).Stun=300;
for(int i=0;i<160;i++)hold.Advance(default);
Check(hold.Stats.Crossings==0&&hold.Stats.Released==0,"Concentric fronts cannot release the deposit");
var cadence=new Arena(PathId.Song,trial:false);
for(int i=1;i<=180;i++)cadence.Advance(default);
Check(cadence.Phrase==1,"No early second call");
cadence.Advance(default);
Check(cadence.Phrase==2 && cadence.Waves.Any(w=>w.Start==181 && w.Voice==0),"Second call begins exactly three seconds later");
var wax=new Arena(PathId.Wax,trial:false);
Check(wax.Kit.Main.Ticks==240 && wax.Kit.ImpactSource.Ticks==248 && !wax.Kit.Main.Has("after"),"Swarm supports cannot slow the altar");
wax.Sites.Add(new(Start,200,true));wax.Sites.Add(new(Start,200,true));
var insect=new Bee(Start,3,wax.NewCast());wax.Bees.Add(insect);
var foe=wax.Add(Unit.Levy,Start,10);
wax.Loss(insect,true);wax.Loss(insect,false);wax.Hit(foe,30,true);
Check(wax.Stats.Sacrificed==1&&wax.Stats.Bursts==1&&wax.Stats.Slams==1,"Bee cannot be sold and also expire");
Check(wax.Stats.Kills==1&&wax.Drops.Count==1&&wax.Stats.Offerings==1,"Two fires and several hits pay only one real kill");
var guard=new Cast(100);
Check(!guard.Reserve(5)&&Enumerable.Range(0,55).Count(i=>guard.Reserve(1))==CastLimit,"Generation and child limits");
var control=new Arena(PathId.Iron,trial:false);
control.XP=4;control.Advance(default);
for(int i=0;i<300;i++)control.Advance(new(Vector2.One,true));
Check(control.Tick==1&&control.Hero==Start&&control.State==Phase.Reward,"Rewards stop the combat clock and input");
control.Choose(Boost.Might);control.Advance(new(Vector2.One));
Check(control.Level==2&&MathF.Abs(Vector2.Distance(control.Hero,Start)-.1f)<.0001f,"Level gain and diagonal normalization");
control.Hurt(120,Start);control.Advance(default);
Check(control.State==Phase.Lost,"Death ends the run");
var restart=new Arena(PathId.Iron);
Check(restart.HP==100&&restart.Tick==0&&restart.Foes.Count==11&&restart.Stats.Kills==0,"Restart begins with clean state");
foreach(PathId choice in Enum.GetValues<PathId>())
{
    var status=new List<string>();
    for(int trial=0;trial<2;trial++)
    {
        var g=new Arena(choice);var timer=Stopwatch.StartNew();
        var times=new List<long>();
        while(g.State is Phase.Fighting or Phase.Reward)
        {
            if(g.State==Phase.Reward)g.Choose(g.HP<65?Boost.Remedy:Boost.Might);
            var t=g.Tick*.009f;
            Vector2 wish=Start+new Vector2(10*MathF.Cos(t),7*MathF.Sin(t));
            var pre=Stopwatch.GetTimestamp();
            g.Advance(new(UnitVec(wish-g.Hero)));
            times.Add(Stopwatch.GetTimestamp()-pre);
        }
        times.Sort();
        status.Add($"{g.Tick} {g.State} HP {g.HP} L{g.Level} kills {g.Stats.Kills} metric {g.Stats.Highlight(choice)} peak {g.Stats.Peak} dropped {g.Stats.Blocked}");
        if(trial==0)Console.WriteLine($"{choice}: {status[0]} | p95 {times[times.Count*95/100]*1e6/Stopwatch.Frequency:F2} us");
        if(trial==0)Check(g.Stats.Highlight(choice)>0 && g.Level>1,"Signature mechanic and amber gained in "+choice);
        if(choice==PathId.Iron && trial==0)Check(g.State==Phase.Won && g.Tick==Duration,"Full trial can be won with live enemies");
        Check(g.Stats.Kills>0&&g.Stats.Peak<=CastLimit,"Bounded combat in "+choice);
    }
    Check(status[0]==status[1],"Seeded repeat for "+choice);
}
var win=new Arena(PathId.Song,trial:false);
for(int i=0;i<Duration;i++)win.Advance(default);
Check(win.State==Phase.Won&&win.TimeLeft==0,"90 s win clock");
Console.WriteLine($"{passed} checks passed.");
OakChecks.Verify();

