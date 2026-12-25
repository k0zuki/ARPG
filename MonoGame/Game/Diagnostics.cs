using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Crossing;

namespace Velnio;

public sealed partial class CrossingGame
{
    void CheckInput()
    {
        void KeysDown(params Keys[] keys)=>ApplyInput(new KeyboardState(keys),default,default,true);
        void Test(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException(label);
            Console.WriteLine("PASS  "+label);
        }
        KeysDown(Keys.D1);KeysDown(Keys.Enter);
        Test(run?.Kit.Id==PathId.Iron && run.Tick==0,"Select and launch the first kit");
        KeysDown(Keys.D,Keys.Space);
        Test(run!.Hero.X>Arena.Start.X && run.Stats.Dodges==1 && run.IFrames>0,"Dash on the first frame of Space");
        KeysDown(Keys.D,Keys.Space);KeysDown(Keys.P);int t=run.Tick;
        KeysDown(Keys.P);KeysDown(Keys.W);
        Test(paused&&run.Tick==t&&run.Stats.Dodges==1,"Held pause key and movement leave the world frozen");
        KeysDown(Keys.Escape);KeysDown(Keys.W);
        Test(!paused&&run.Tick==t+1,"Resume advances by one step");
        ApplyInput(default,default,default,false);
        Test(paused&&run.Tick==t+1,"Focus loss pauses combat");
        KeysDown(Keys.R);
        Test(!paused&&run!.Tick==0&&run.Stats.Dodges==0,"Retry resets the hero");
        run.XP=run.Need;KeysDown();KeysDown(Keys.D3);
        Test(run.Level==2&&run.Agility==1&&run.State==Phase.Fighting,"Number keys choose a reward");
        KeysDown(Keys.Escape);KeysDown(Keys.Tab);
        Test(run==null,"Return to cards from pause");
        bool original=muted;KeysDown(Keys.M,Keys.F);KeysDown(Keys.M,Keys.F);
        Test(muted!=original&&!rain,"Holding sound and rain toggles only once");
        KeysDown();KeysDown(Keys.D4);KeysDown(Keys.Space);
        Test(run?.Kit.Id==PathId.Wax,"Switch to the fourth kit");
        run!.Hurt(125,run.Hero);KeysDown();KeysDown(Keys.R);
        Test(run!.HP==100 && run.Tick==0,"Retry after defeat");
        Console.WriteLine("Input checks passed.");
    }

    // Optional raw capture for the preview. Rendering and combat share the normal Draw path.
    const int TitleFrames=60, ClipFrames=180;
    FileStream? reelVideo;
    StreamWriter? reelAudio;
    Color[]? rgba;
    void ReelStep()
    {
        if(reelVideo==null)
        {
            reelVideo=new FileStream(Path.Combine(capture!,"trial.rgba"),FileMode.CreateNew);
            reelAudio=File.CreateText(Path.Combine(capture!,"events.tsv"));
            rgba=new Color[1280*720];
            audio.Record=(name,gain)=>reelAudio.WriteLine(FormattableString.Invariant($"{renderCount}\t{name}\t{gain}"));
        }
        clock=2*renderCount;
        int n=renderCount-TitleFrames;
        if(n<0){selected=0;return;}
        if(n%ClipFrames==0)
        {
            int kit=n/ClipFrames;
            StartTrial(kit);
            muted=true;
            int warmup=new[]{494,1240,216,880}[kit];
            for(int i=0;i<warmup;i++)TestStep();
            muted=false;
        }
        TestStep();TestStep();
    }
    void WriteFrame()
    {
        frame.GetData(rgba!);
        reelVideo!.Write(MemoryMarshal.AsBytes(rgba.AsSpan()));
        if(++renderCount==TitleFrames+4*ClipFrames)Exit();
    }
}
