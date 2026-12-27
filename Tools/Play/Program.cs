using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using UnityEngine.SceneManagement;
using Keyboard=UnityEngine.InputSystem.Keyboard;
using Mouse=UnityEngine.InputSystem.Mouse;
using Key=System.Windows.Input.Key;
using Time=UnityEngine.Time;

namespace Steppe.Desktop;

static class Program
{
    static Display view;
    static double accumulator;
    static void Advance(float elapsed)
    {
        Time.timeAsDouble+=elapsed;
        Time.time=(float)Time.timeAsDouble;
        Time.unscaledDeltaTime=elapsed;
        var game=view.Game;
        game.Frame();
        Keyboard.current.Clear();
        if(SceneManager.Next!=null)
        {
            string next=SceneManager.Next;
            SceneManager.Next=null;
            view.Game=GameManager.Open(next);
            accumulator=0;
        }
        else
        {
            accumulator+=elapsed;
            while(accumulator>=Time.fixedDeltaTime)
            {
                game.Tick();
                accumulator-=Time.fixedDeltaTime;
            }
            Time.fixedTimeAsDouble=Time.timeAsDouble-accumulator;
            game.RenderFrame();
        }
        view.InvalidateVisual();
    }

    [STAThread]
    static int Main(string[] args)
    {
        bool verify=Array.IndexOf(args,"--check")>=0;
        var app=new Application();
        try
        {
            if(verify)
            {
                UnityEngine.AudioSource.Muted=true;
                UnityEngine.Application.persistentDataPath=Path.Combine(Environment.CurrentDirectory,".cli","PlayTest");
            }
            view=new Display{Game=GameManager.Open("Bootstrap")};
            if(verify){Check();return 0;}
            var win=new Window{
                Title="ТАЛЫН СҮҮДЭР  •  Shadow of the Steppe",Background=Brushes.Black,
                Width=Math.Min(1296,SystemParameters.WorkArea.Width*.94),
                Height=Math.Min(760,SystemParameters.WorkArea.Height*.92),
                MinWidth=640,MinHeight=380,Content=view,WindowStartupLocation=WindowStartupLocation.CenterScreen
            };
            bool full=false;
            void Fit()
            {
                if(full==UnityEngine.Screen.fullScreen) return;
                full=UnityEngine.Screen.fullScreen;
                win.WindowState=WindowState.Normal;
                win.WindowStyle=full?WindowStyle.None:WindowStyle.SingleBorderWindow;
                if(full) win.WindowState=WindowState.Maximized;
            }
            win.KeyDown+=(_,e)=>{
                if(e.IsRepeat) return;
                if(e.Key==Key.F11) UnityEngine.Screen.fullScreen=!full;
                else Keyboard.current.Change(e.Key,true);
            };
            win.KeyUp+=(_,e)=>Keyboard.current.Change(e.Key,false);
            win.Deactivated+=(_,_)=>{Keyboard.current.Clear(true);view.Game.Blur();};
            win.MouseMove+=(_,e)=>Mouse.current.position.point=view.Position(e.GetPosition(view));
            win.MouseLeftButtonDown+=(_,e)=>{
                Mouse.current.position.point=view.Position(e.GetPosition(view));
                Mouse.current.leftButton.wasPressedThisFrame=true;
            };
            win.MouseRightButtonDown+=(_,e)=>{
                Mouse.current.rightButton.wasPressedThisFrame=true;
                e.Handled=true;
            };
            var clock=Stopwatch.StartNew();
            double last=0;
            TimeSpan lastRender=TimeSpan.MinValue;
            CompositionTarget.Rendering+=(_,e)=>{
                var stamp=((RenderingEventArgs)e).RenderingTime;
                if(stamp==lastRender) return;
                lastRender=stamp;
                double now=clock.Elapsed.TotalSeconds;
                float dt=(float)Math.Min(.1,now-last);
                last=now;
                Fit();
                Advance(dt);
            };
            win.Loaded+=(_,_)=>{win.Activate();win.Focus();};
            return app.Run(win);
        }
        catch(Exception ex)
        {
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"PlayError.txt"),ex.ToString());
            if(!verify) MessageBox.Show(ex.Message,"Талын сүүдэр");
            return 1;
        }
    }

    static void Check()
    {
        void Frames(int frames){for(int i=0;i<frames;i++)Advance(1f/60);}
        void Tap(Key k)
        {
            Keyboard.current.Change(k,true);
            Frames(1);
            Keyboard.current.Change(k,false);
            Frames(31);
        }
        void Capture(string name)
        {
            view.Measure(new Size(1280,720));
            view.Arrange(new Rect(0,0,1280,720));
            view.UpdateLayout();
            var bitmap=new RenderTargetBitmap(1280,720,96,96,PixelFormats.Pbgra32);
            bitmap.Render(view);
            var png=new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(bitmap));
            using var output=File.Create(Path.Combine(".cli",name+".png"));
            png.Save(output);
        }
        Frames(20);
        Capture("PlayMenu");
        for(int i=0;i<6;i++) Tap(Key.Enter);
        Frames(160);
        var battle=view.Game.Battle;
        if(battle==null || battle.Round.State!=Phase.Fighting) throw new Exception("No battle in "+view.Game.gameObject.scene.name);
        Keyboard.current.Change(Key.D,true);
        Frames(28);
        Keyboard.current.Change(Key.D,false);
        Keyboard.current.Change(Key.J,true);
        Frames(7);
        Keyboard.current.Change(Key.J,false);
        Capture("PlayDuel");
        Tap(Key.Escape);
        int frozen=battle.Round.Remaining;
        Frames(60);
        if(battle.Round.Remaining!=frozen) throw new Exception("Pause failed");
        Tap(Key.Escape);
        if(battle.Round.Remaining>=frozen) throw new Exception("Resume failed");
        CheckMouse();
        // Check the same training scene used by players, with the opponent in range.
        view.Game=GameManager.Open("Training");
        Frames(165);
        battle=view.Game.Battle;
        CheckMotion(battle);
        battle.A.X=520;
        battle.B.X=650;
        Mouse.current.leftButton.wasPressedThisFrame=true;
        Frames(7);
        if(battle.A.Action!=Move.Light || battle.TotalDamage!=8) throw new Exception("Mouse 1 damage failed");
        Frames(30);
        Mouse.current.rightButton.wasPressedThisFrame=true;
        Frames(15);
        if(battle.A.Action!=Move.Special || battle.TotalDamage!=33) throw new Exception("Mouse 2 damage failed");
        Capture("PlaySpecial");
        Frames(90);
        Keyboard.current.Change(Key.W,true);
        Frames(5);
        Keyboard.current.Change(Key.W,false);
        if(battle.A.Y<=0) throw new Exception("Jump failed");
        Frames(58);
        if(battle.A.Y!=0) throw new Exception("Landing failed");
        Keyboard.current.Change(Key.A,true);
        Keyboard.current.Change(Key.Space,true);
        Frames(4);
        if(battle.A.Dash==0 || battle.A.DashDirection!=-1 || battle.A.X>=520)
            throw new Exception("Back dash failed");
        Keyboard.current.Change(Key.A,false);
        Keyboard.current.Change(Key.Space,false);
        Frames(30);
        battle.A.X=410; battle.B.X=525;
        Mouse.current.leftButton.wasPressedThisFrame=true;
        Frames(2);
        Keyboard.current.Change(Key.K,true);
        Frames(1);
        Keyboard.current.Change(Key.K,false);
        Mouse.current.rightButton.wasPressedThisFrame=true;
        Frames(1);
        for(int n=0;n<85 && battle.A.Combo.Hits<3;n++) Frames(1);
        if(battle.A.Combo.Name!=Technique.SteppeStorm || battle.A.UltimateHits!=5)
            throw new Exception("Mixed input combo failed");
        Frames(3);
        Capture("PlayCombo");
        // Exercise each fighter through selection, using real input edges in the desktop host.
        var roster=FighterStats.Defaults();
        for(int i=0;i<6;i++)
        {
            view.Game=GameManager.Open("MainMenu");
            Frames(16);
            for(int j=0;j<3;j++) Tap(Key.Down);
            Tap(Key.Enter);
            for(int j=0;j<i;j++) Tap(Key.Down);
            Tap(Key.Enter);
            Tap(Key.Enter);
            int arena=i%5;
            for(int j=0;j<arena;j++) Tap(Key.Down);
            CheckArena(arena);
            Tap(Key.Enter);
            Frames(161);
            battle=view.Game.Battle;
            if (battle==null || !battle.Training || battle.A.Stats.id!=roster[i].id)
                throw new Exception("Training selection failed at "+i);
            CheckArena(arena);
            if(i<5) Capture("Arena"+arena);
            battle.A.X=426;
            battle.B.X=678;
            Mouse.current.rightButton.wasPressedThisFrame=true;
            Frames(1);
            Frames(battle.A.Strike.start+5);
            if (!battle.A.Casting || battle.TotalDamage<=0 || battle.A.Combo.Hits!=1)
                throw new Exception("Cast failed: "+roster[i].id);
            Capture("Cast"+roster[i].id);
            Frames(60);
            if(battle.A.SwingId!=1 || battle.A.Casting) throw new Exception("Unexpected repeat");
            if (battle.A.UltimateHits!=1) throw new Exception("Special charge mismatch");
            // Nine clicks after the opening special. The normal training energy is already full.
            for(int hit=2;hit<=10;hit++)
            {
                battle.A.X=490; battle.B.X=610;
                battle.B.Push=0;
                Mouse.current.leftButton.wasPressedThisFrame=true;
                Frames(33);
                if (battle.A.UltimateHits!=hit || battle.A.UltimateReady!=(hit==10))
                    throw new Exception(roster[i].id+" charge "+hit);
            }
            if(i==0) Capture("PlayReady");
            battle.A.X=386; battle.B.X=646;
            battle.B.Push=0;
            int before=battle.TotalDamage;
            Keyboard.current.Change(Key.I,true);
            Frames(1);
            Keyboard.current.Change(Key.I,false);
            if (battle.A.Action!=Move.Ultimate || battle.A.UltimateHits!=0)
                throw new Exception("Ultimate input failed "+roster[i].id);
            Frames(battle.A.Strike.start+15);
            if(battle.TotalDamage<=before) throw new Exception("Ultimate missed "+roster[i].id);
            Capture("Ultimate"+roster[i].id);
            Frames(90);
            if(battle.A.UltimateHits!=0 || battle.A.Casting || battle.A.SwingId!=11)
                throw new Exception("Ultimate repeated "+roster[i].id);
        }
    }

    static void CheckArena(int id)
    {
        var layer=view.Game.Viewport.Children.Find(c=>c.gameObject.name=="Arena");
        if(layer==null || layer.gameObject.GetComponent<UnityEngine.UI.RawImage>().texture!=
            UnityEngine.Resources.Load<UnityEngine.Texture2D>("Art/Arena"+id))
            throw new Exception("Wrong background in "+view.Game.gameObject.scene.name+" for "+id);
    }

    static void CheckMotion(BattleManager battle)
    {
        // Two display frames per simulation tick. Movement should advance on both.
        var shadow=view.Game.Viewport.Children.Find(c=>c.gameObject.name=="Shadow");
        var actor=view.Game.Viewport.Children.Find(c=>c.gameObject.name==battle.A.Stats.id);
        float start=battle.A.X;
        Keyboard.current.Change(Key.D,true);
        Advance(1f/60);
        float step=battle.A.X-start;
        if(step<=0) throw new Exception("Walk did not advance");
        for(int frame=1;frame<=24;frame++)
        {
            Advance(1f/120);
            float expected=start+step*frame*.5f;
            if(Math.Abs(shadow.anchoredPosition.x-expected)>.02f || Math.Abs(actor.anchoredPosition.x-expected)>1)
                throw new Exception("Uneven movement at display frame "+frame);
        }
        Keyboard.current.Change(Key.D,false);
        Advance(1f/60);
        // Verify the actual sprite position, including the return to the floor.
        Keyboard.current.Change(Key.W,true);
        for(int frame=0;frame<120;frame++)
        {
            Advance(1f/120);
            Keyboard.current.Change(Key.W,false);
            var f=battle.A;
            float expected=frame%2==0 ? (f.PreviousY+f.Y)*.5f : f.PreviousY;
            if(Math.Abs(565+actor.anchoredPosition.y-expected)>.02f)
                throw new Exception("Uneven jump at display frame "+frame);
        }
    }

    static void CheckMouse()
    {
        var p1=new PlayerInputHandler();
        var p2=new PlayerInputHandler();
        var keys=PlayerInputHandler.DefaultKeys();
        foreach(var move in new[]{Move.Light,Move.Special})
        {
            var button=move==Move.Light ? Mouse.current.leftButton : Mouse.current.rightButton;
            button.wasPressedThisFrame=true;
            p1.Poll(keys,0);
            p2.Poll(keys,10);
            Keyboard.current.Clear();
            if(p1.Take().Attack!=move || p2.Take().Attack!=Move.None || p1.Take().Attack!=Move.None)
                throw new Exception("Mouse input leaked or repeated");
        }
    }
}
