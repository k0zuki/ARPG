using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Crossing;
using Vec=System.Numerics.Vector2;

namespace Velnio;

public sealed partial class CrossingGame
{
    static Vector2 P(Vec p)=>new(MathF.Round(p.X),MathF.Round(p.Y));
    void Box(int x,int y,int w,int h,Color c){if(w>0&&h>0)batch.Draw(pixel,new Rectangle(x,y,w,h),c);}
    void Dot(Vec p,Color c,int w=1)=>Box((int)p.X,(int)p.Y,w,w,c);
    void Glow(Vec p,float r,Color color)=>batch.Draw(halo,new Rectangle((int)(p.X-r),(int)(p.Y-r),(int)(2*r),(int)(2*r)),color);
    void Line(Vec a,Vec b,Color c,float width=1)
    {
        Vec v=b-a;
        batch.Draw(pixel,P(a),null,c,MathF.Atan2(v.Y,v.X),new Vector2(0,.5f),new Vector2(v.Length()+.5f,width),SpriteEffects.None,0);
    }
    void Diamond(Vec p,float r,Color color,float width=1)
    {
        Vec u=new(r,0),v=new(0,r);
        Line(p-u,p-v,color,width);Line(p-v,p+u,color,width);Line(p+u,p+v,color,width);Line(p+v,p-u,color,width);
    }
    void Ring(Vec p,float r,Color color,float sy=1,int n=64,bool woven=false,float start=0,float span=MathF.Tau,float width=1)
    {
        Vec A(int i){Vec u=Arena.Dir(start+span*i/n);u.Y*=sy;return p+u*r;}
        for(int i=0;i<n;i++)
        {
            if(woven&&i%4==0)continue;
            Line(A(i),A(i+1),color,width);
            if(woven&&i%(n/8)==1&&r>28)Diamond(A(i),3,color);
        }
    }
    void Figure(Vec foot,int role,int frameNo,float scale,bool left,Color tint)
    {
        batch.Draw(cast,P(foot),new Rectangle(frameNo*56,role*48,56,48),tint,0,new Vector2(28,42),scale,left?SpriteEffects.FlipHorizontally:SpriteEffects.None,0);
    }
    int HeroSprite => selected switch{0 or 1=>4,2=>5,_=>6};
    void World(Arena s)
    {
        var offset=new Vec(MathF.Round(camera.X),MathF.Round(camera.Y));
        Vec At(Vec v)=>v*16-offset;
        var hero=At(s.Hero);
        batch.Draw(wood,P(-offset),Color.White);
        foreach(var site in s.Sites)
        {
            var p=At(site.P);var col=site.Fire?new Color(255,111,39):Teal;
            float age=Math.Min(1,site.Life/24f);
            Glow(p,51,col*(age*.51f));Ring(p,32,col*(.7f*age),.92f,48,true);
            for(int j=0;j<20;j++)
            {
                var off=p+Arena.Dir(j*2.4f)*(9+j);
                int rise=(s.Tick+j*14)%17;
                Line(off,off+(site.Fire?new Vec(2,-rise):new Vec(5,0)),col*(age*(1-rise/23f)),site.Fire?3:1);
                if(site.Fire)Line(off,off+new Vec(-1,-rise*.72f),Gold*(age*.87f),1);
            }
        }
        foreach(var drop in s.Drops)
        {
            var p=At(drop.P);p.Y+=MathF.Sin(s.Tick*.08f+drop.P.X);
            Glow(p,10,Gold*.33f);Diamond(p,2,Gold);Dot(p,Paper);
        }
        foreach(var w in s.Waves)
        {
            var p=At(w.P);
            var col=w.Voice==0?Gold:w.Voice==1?Teal:Sand;
            float rr=w.R*16;
            Ring(p,rr,col*(w.Voice==2?.48f:.91f),1,w.Voice==1?112:152,true);
            if(w.Voice!=2)Ring(p,rr+2,col*.21f);
            Diamond(p,3,col*.72f);
        }
        foreach(var e in s.Foes)
        {
            var p=At(e.P);
            if(e.Hint<=0)continue;
            var col=new Color(255,95,67)*(.62f+.34f*MathF.Abs(MathF.Sin(e.Hint*.2f)));
            if(e.Kind==Unit.Crossbow)
            {
                Line(p,p+e.Aim*285,col*.25f,3);
                for(int k=0;k<30;k++)Line(p+e.Aim*(k*10+(s.Tick%10)),p+e.Aim*(k*10+(s.Tick%10)+6),col,1);
                Diamond(p+e.Aim*16,4,col);
            }
            else
            {
                bool big=e.Kind==Unit.Banner;
                float r=big?51:e.Kind==Unit.Spear?39:25,a=MathF.Atan2(e.Aim.Y,e.Aim.X);
                Ring(p,r,col,1,44,false,big?0:a-1.21f,big?MathF.Tau:2.42f,2);
                if(!big){Line(p,p+Arena.Dir(a-1.21f)*r,col*.65f);Line(p,p+Arena.Dir(a+1.21f)*r,col*.65f);}
            }
        }
        foreach(var e in s.Foes.OrderBy(e=>e.P.Y))
        {
            var p=At(e.P);if(p.X< -40||p.Y< -30||p.X>680||p.Y>415)continue;
            bool big=e.Kind==Unit.Banner;
            float scale=big?1.38f:1;
            Glow(p,14*scale,Color.Black*.55f);Line(p-new Vec(8,0),p+new Vec(8,0),Ink*.59f,3);
            if(e.Shock>0)Glow(p-new Vec(0,8),22,Teal*.48f);
            if(e.Burn>0)Glow(p-new Vec(0,8),20,Red*.59f);
            Figure(p,(int)e.Kind,e.Stun>0?0:(int)(e.Walk*3)%4,scale,s.Hero.X<e.P.X,e.Hit>1?new Color(255,151,121):Color.White);
            float top=big?52:28;
            if(e.Health<e.Max||big)
            {
                int w=big?36:14;
                Box((int)p.X-w/2-1,(int)(p.Y-top)-1,w+2,4,Ink*.85f);
                Box((int)p.X-w/2,(int)(p.Y-top),Math.Max(1,w*e.Health/e.Max),2,big?Gold:new Color(189,76,51));
            }
            if(e.Stun>0)Diamond(p-new Vec(0,top+5),3,Gold);
            if(e.Hint>0)Line(p-new Vec(0,top+9),p-new Vec(0,top+4),Paper,2);
            for(int i=0;i<e.Charges;i++)Diamond(p+new Vec(i*5-4,-top-4),1.6f,Teal);
        }
        foreach(var m in s.Shots)
        {
            var p=At(m.P);var v=Arena.UnitVec(m.V);var col=m.Friendly?Gold:new Color(255,94,58);
            Glow(p,10,col*.6f);Line(p,p-v*10,col,2);Line(p,p-v*5,Paper);
        }
        foreach(var b in s.Bees)
        {
            var p=At(b.P);Glow(p,11,Gold*.68f);
            Line(p-new Vec(3,0),p+new Vec(3,0),Ink,4);
            Line(p-new Vec(2,0),p+new Vec(2,0),Gold,2);Dot(p,Ink,2);
            if(s.Tick%6<3)Line(p-new Vec(2,2),p+new Vec(1,-2),Paper,2);
        }
        foreach(var fx in s.Effects)
        {
            var p=At(fx.P);float t=(s.Tick-fx.Born)/(float)fx.Time;
            float size=fx.Size*16;
            switch(fx.Kind)
            {
                case Fx.Thunder when fx.Size==0:
                    var target=At(fx.End);var prev=p;
                    for(int i=1;i<=8;i++)
                    {
                        var next=Vec.Lerp(p,target,i/8f)+(i==8?default:Arena.Dir(i*31+s.Tick/3)*4);
                        Line(prev,next,Teal*((1-t)*.58f),4);Line(prev,next,Paper*(1-t));prev=next;
                    }
                    break;
                case Fx.Cut:case Fx.Slam:case Fx.Thunder:
                    var col=fx.Kind==Fx.Cut?Red:fx.Kind==Fx.Thunder?Teal:Gold;
                    float a=fx.End==default?0:MathF.Atan2(fx.End.Y,fx.End.X);
                    float radius=size*(.35f+.72f*MathF.Sqrt(t));
                    for(int i=0;i<3;i++)Ring(p,radius-i*3,i==0?Paper*(1-t):col*((1-t)*.75f),1,38,false,fx.End==default?0:a-.94f,fx.End==default?MathF.Tau:1.88f,i==0?2:1);
                    for(int j=0;j<12;j++)
                    {
                        float ang=fx.End==default?j*2.4f:a-.94f+.16f*j;
                        Vec v=Arena.Dir(ang);Line(p+v*(radius+j%3*3),p+v*(radius+4+j%3*4),col*(1-t));
                    }
                    break;
                case Fx.Burst:case Fx.Chord:case Fx.Fire:case Fx.Heal:
                    var tint=fx.Kind==Fx.Burst?Teal:fx.Kind==Fx.Fire?Gold:fx.Kind==Fx.Heal?Green:Paper;
                    Glow(p,size*1.35f,tint*(.61f*(1-t)));Ring(p,size*MathF.Sqrt(t),tint*(1-t),1,48,true);
                    break;
                case Fx.Blood:case Fx.Crack:
                    for(int j=0;j<12;j++)Dot(p+Arena.Dir(fx.Born+j*2.4f)*((6+j)*MathF.Sqrt(t))+new Vec(0,7*t),fx.Kind==Fx.Blood?new Color(100,23,21)*(1-t*.7f):Paper*(1-t),2);
                    break;
                case Fx.Rush:Line(p,At(fx.End),Paper*(.43f*(1-t)),6);break;
                case Fx.Offering:Diamond(Vec.Lerp(p,hero,t),3,Gold*(1-t));break;
                case Fx.Spawn:Ring(p,12*(1-t),Red*(1-t));break;
            }
        }
        Glow(hero,24,Ink*.8f);Glow(hero-new Vec(0,14),43,Accents[selected]*.22f);
        Ring(hero,13,Paper,.36f,40,false,0,MathF.Tau,1.3f);
        if(s.Stored)Diamond(hero-new Vec(0,36),4,Gold,2);
        Figure(hero,HeroSprite,(int)(s.Walking*3)%4,1,s.Face.X<0,s.IFrames>0&&s.Tick%6<3?Color.White*.54f:Color.White);
        if(rain)for(int j=0;j<200;j++)
        {
            int x=(j*2371+640-(s.Tick*(1+j%2))%640)%640;
            int y=(j*37+s.Tick*(3+j%3))%360;
            Line(new(x,y),new(x-2,y+5+j%4),new Color(173,205,213)*(.12f+j%4*.035f));
        }
        batch.Draw(vignette,Vector2.Zero,Color.White);
    }
}

