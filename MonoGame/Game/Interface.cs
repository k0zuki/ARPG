using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Crossing;
using Vec=System.Numerics.Vector2;

namespace Velnio;

public sealed partial class CrossingGame
{
    static readonly int[] Fonts=[14,17,18,24,38,68];
    int Width(string s,int f,int tracking=0)
    {
        int n=0;foreach(char k in s)n+=chars[f].GetValueOrDefault(k.ToString(),chars[f]["?"])[4]+tracking;
        return n-tracking;
    }
    void Text(string s,int x,int y,int f,Color col,int align=0,int tracking=0)
    {
        if(align>0)x-=Width(s,f,tracking)*align/2;
        foreach(char k in s)
        {
            var a=chars[f].GetValueOrDefault(k.ToString(),chars[f]["?"]);
            batch.Draw(font,new Vector2(x-4,y-(int)(Fonts[f]*.85f)),new Rectangle(a[0],a[1],a[2],a[3]),col);
            x+=a[4]+tracking;
        }
    }
    // Returns the height of the line after the last one.
    int Wrap(string s,int x,int y,int max,int f,Color col,int step,int align=0)
    {
        s=s.Replace("°"," degree").Replace("±","+/-");
        string line="";
        foreach(var word in s.Split(' '))
        {
            var trial=line==""?word:line+" "+word;
            if(Width(trial,f)>max && line!=""){Text(line,x,y,f,col,align);line=word;y+=step;}
            else line=trial;
        }
        Text(line,x,y,f,col,align);
        return y+step;
    }
    void Border(Rectangle r,Color color,int w=1)
    {
        Box(r.X,r.Y,r.Width,w,color);Box(r.X,r.Bottom-w,r.Width,w,color);
        Box(r.X,r.Y,w,r.Height,color);Box(r.Right-w,r.Y,w,r.Height,color);
    }
    void Panel(Rectangle r,bool hot=false)
    {
        if(Framed(hot?"panel-chosen":"panel",r,24))return;
        Box(r.X,r.Y,r.Width,r.Height,hot?new Color(33,46,43)*.99f:Ink*.955f);
        Border(r,hot?Gold:Bronze,hot?2:1);
        if(hot)
        {
            foreach(var x in new[]{r.X,r.Right-1})foreach(var y in new[]{r.Y,r.Bottom-1})
                Diamond(new(x,y),5,Gold,2);
        }
    }
    static Rectangle Card(int i)=>new(58+i*294,411,282,215);
    static Rectangle Reward(int i)=>new(145+i*335,297,315,159);
    void Menu()
    {
        batch.Draw(ferry,new Rectangle(0,-29,1280,720),Color.White);
        for(int i=0;i<200;i+=2)Box(0,i,1280,2,Ink*(.93f*(1-i/203f)));
        for(int i=0;i<174;i+=2)Box(0,304+i,1280,2,Ink*(i/174f));
        Box(0,478,1280,242,Ink);
        if(rain)for(int j=0;j<175;j++)
        {
            Vec p=new((j*473+1280-clock%1280)%1280,(j*153+clock*(5+j%3))%410);Line(p,p+new Vec(-4,12),Sand*.18f);
        }
        Text("ŽEMAITIJA    /    1259",640,31,0,Gold,1,3);
        Text("VELNIO NEŠTI",640,86,5,Ink,1,5);
        Text("VELNIO NEŠTI",640,82,5,Paper,1,5);
        Text("M    SOUND     ·     F    RAIN     ·     F11    SCREEN",1250,25,0,Sand,2);
        Text("THE LAST CROSSING    /    SURVIVE 90 SECONDS",640,385,2,Paper,1,2);
        for(int i=0;i<4;i++)
        {
            var kit=Rules.Kits[i];var r=Card(i);int x=r.Center.X;bool on=i==selected;
            Panel(r,on);var tone=Accents[i];Glow(new(x,469),66,tone*(on?.28f:.11f));
            Text("0"+(i+1),r.X+15,433,0,tone);
            if(on)Diamond(new(r.Right-20,432),6,Gold,2);
            Figure(new(x,498),i<2?4:i+3,on?clock/10%4:0,2,false,Color.White);
            Text(kit.Hero.ToUpperInvariant(),x,517,0,tone,1,2);
            Text(kit.Name,x,548,3,Paper,1);
            Text(kit.Line,x,589,1,Sand,1);
        }
        Text("1–4   CHOOSE",60,666,0,Sand,0,1);
        Text("ESC   QUIT",1220,666,0,Sand,2,1);
        Box(476,645,328,44,Gold);
        Text("ENTER    /    BEGIN",640,666,2,Ink,1,2);
        Text("WASD    MOVE     ·     SPACE    BREAK AWAY     ·     AUTO ATTACK",640,707,0,Sand,1);
    }
    void Hud(Arena a)
    {
        int t=a.TimeLeft,level=a.Level;
        Panel(new(21,18,324,74));
        Text(a.Kit.Hero,36,39,2,Paper);
        Text($"LV {level}",329,39,0,Gold,2,1);
        Box(36,58,292,16,new Color(48,27,26));Box(36,58,(int)(292*a.HP/100f),16,new Color(165,49,35));
        Box(36,58,(int)(292*a.HP/100f),3,new Color(231,104,69));
        Text(a.HP+" / 100",182,65,0,Paper,1);
        Box(36,80,(int)(292*Math.Min(1,a.XP/(float)a.Need)),4,Gold);
        Panel(new(566,18,148,65));
        Text($"{t/60:00}:{t%60:00}",640,43,3,t<10?Gold:Paper,1);
        Text("HOLD THE FORD",640,69,0,Gold,1,1);
        Panel(new(1006,18,252,74));
        Text("FALLEN",1021,40,0,Sand,0,1);
        Text(a.Stats.Kills.ToString(),1240,40,2,Paper,2);
        Text(Stats.Metric(a.Kit.Id).ToUpperInvariant(),1021,69,0,Gold,0,1);
        Text(a.Stats.Highlight(a.Kit.Id).ToString(),1240,69,2,Paper,2);
        if(a.Tick<300 || a.Tick>=3600&&a.Tick<3790)
        {
            Box(151,562,978,40,Ink*.82f);
            Text(a.Tick<300?a.Kit.Hint:"A standard rises. Its bearer has been dead for three days.",640,582,2,Paper,1);
        }
        Panel(new(21,647,337,52));
        Text(a.Kit.Name,38,671,2,Accents[selected]);
        Text(a.AttackCD<=0?"READY":$"{a.AttackCD/60f:0.0}s",338,671,0,Sand,2);
        Box(38,688,(int)(300*Math.Clamp(1-a.AttackCD/(float)a.Kit.Ticks,0,1)),3,Accents[selected]);
        Panel(new(486,647,308,52));
        Text("SPACE   /   BREAK AWAY",502,671,0,Paper);
        Text(a.DashCD==0?"READY":$"{a.DashCD/60f:0.0}s",778,671,0,a.DashCD==0?Green:Sand,2);
        Box(501,688,(int)(278*(1-a.DashCD/(float)a.CoolMax)),3,Green);
        Panel(new(978,647,280,52));
        Text("ESC   PAUSE    ·    M   "+(muted?"UNMUTE":"MUTE"),1118,672,0,Sand,1);
        int n=0;
        for(int i=a.Effects.Count-1;i>=0&&n<16;i--)
        {
            var fx=a.Effects[i];if(fx.Kind!=Fx.Hurt)continue;
            Vec p=(fx.P*16-camera)*2;p.Y-=58+(a.Tick-fx.Born);
            if(p.X<5||p.X>1275||p.Y<93||p.Y>638)continue;
            int x=(int)p.X+fx.Born%11,y=(int)p.Y;
            Text(fx.Number.ToString(),x+1,y+1,0,Ink,1);
            Text(fx.Number.ToString(),x,y,0,fx.Size>.7f?Red:Paper,1);n++;
        }
    }
    void PausePanel(Arena a)
    {
        Box(0,0,1280,720,Ink*.78f);Panel(new(203,67,874,586),true);
        Text("PAUSED    /    "+a.Kit.Hero.ToUpperInvariant(),640,110,0,Gold,1,2);
        Text(a.Kit.Name,640,154,4,Paper,1);
        int i=0;
        foreach(var slot in a.Kit.Slots)
        foreach(var l in slot.Links)
        {
            int y=214+52*i++;
            Text(l.Name,244,y,2,Gold);
            Text(slot.Skill.Name,244,y+20,0,Sand);
            string effect=(a.Kit.Id,l.Id) switch
            {
                (PathId.Song,"darna")=>"Hit one foe with both voices within 0.30 s to stun it and add bonus damage.",
                (PathId.Song,"aidas")=>"The gold ring returns for 30 damage. Only outgoing voices can cross.",
                (PathId.Song,"after")=>"Bank a hammer aftershock every 2.75 s, even if the hammer missed.",
                (PathId.Song,"toll")=>"The next crossing spends the gold diamond to drop a slam on that foe.",
                (PathId.Wax,"focus")=>"A small altar burns the nearest pack. Foes dying within four tiles pay one offering each.",
                (PathId.Wax,"tithe")=>"Every 2 s sacrifice the oldest bee. It hits for 80 extra damage and drops a hammer blow.",
                (PathId.Wax,"wax")=>"Stings burn. Each bee leaves one fire burst and one slam when it dies.",
                (_, "fracture")=>"A hit on a stunned foe strips its armour after damage. Hits deal 10% less.",
                (_, "conduct")=>"Arc to up to three wet foes within five tiles of the last. Each arc deals 54 damage.",
                (_, "shards")=>"Breaking armour fires three shards at nearby foes. Direct hits deal 15% less.",
                (_, "echo")=>"Each shard launches again after 0.25 s at reduced power.",
                (_, "after")=>"Repeat the slam in the same place after 0.6 s for 60% damage.",
                _=>l.Effect
            };
            Wrap(effect,460,y,566,0,Paper,19);
        }
        Text(a.Kit.Hint,640,516,1,Paper,1);
        Text("WASD    MOVE     ·     SPACE    DASH     ·     M    SOUND     ·     F    RAIN",640,552,0,Sand,1);
        Text("ESC   RESUME      /      R   RETRY      /      TAB   LOADOUTS",640,602,2,Paper,1);
    }
    void Rewards(Arena s)
    {
        Box(0,0,1280,720,Ink*.82f);
        Text("AMBER    /    LEVEL "+(s.Level+1),640,184,0,Gold,1,2);
        Text("Take what the dead left",640,231,4,Paper,1);
        string[] titles=["Blood amber","Rye bread","Woven belt"];
        string[] copy=["Add 17% of base damage to all attacks.","Heal 30 HP and gather amber from farther away.","Walk faster and shorten the dash cooldown by 0.4 s."];
        for(int i=0;i<3;i++)
        {
            var r=Reward(i);Panel(r,prize==i);
            Text("0"+(i+1),r.Center.X,r.Y+23,0,Gold,1,2);
            Text(titles[i],r.Center.X,r.Y+61,3,Paper,1);
            Wrap(copy[i],r.Center.X,r.Y+103,277,1,Sand,23,1);
        }
        Text("1–3   TAKE REWARD     /     ENTER   CONFIRM",640,514,0,Gold,1,2);
    }
    void Results(Arena a)
    {
        Box(0,0,1280,720,Ink*.77f);Panel(new(279,133,722,452),true);
        bool win=a.State==Phase.Won;
        Text(win?"THE FORD IS CLEAR":"THE FERRY IS FULL",640,181,0,Gold,1,3);
        Text(win?"The boat comes back":"The queue makes room",640,242,4,Paper,1);
        Text(win?"“I said one crossing. You can walk back.”":"“I paid you yesterday.”     “Yesterday I took you across.”",640,305,1,Sand,1);
        string[] caption=["SECONDS","FALLEN",Stats.Metric(a.Kit.Id).ToUpperInvariant()];
        int[] values=[a.Tick/60,a.Stats.Kills,a.Stats.Highlight(a.Kit.Id)];
        for(int i=0;i<3;i++)
        {
            Text(values[i].ToString(),430+i*210,395,4,Paper,1);
            Text(caption[i],430+i*210,442,0,Gold,1,1);
        }
        Text("ENTER    RETRY       /       TAB    LOADOUTS",640,523,2,Paper,1);
    }
}

