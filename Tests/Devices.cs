using System.Diagnostics;
using static RandoQuest.Sdl;
namespace RandoQuest;

static partial class Checks
{
    public static void Controller()
    {
        string path=Directory.CreateTempSubdirectory("rq-controller-").FullName;
        Check(SDL_Init(0x20|0x2000)==0);
        int index=SDL_JoystickAttachVirtual(1,6,21,0);
        Check(index>=0);
        nint stick=SDL_JoystickOpen(index);
        Check(stick!=0);
        try
        {
            Game game=new(new Store(path));
            Input input=new();
            void Frame()
            {
                SDL_PumpEvents();input.ClearEdges();input.Read(index);game.Tick(input);
            }
            void Button(int id,byte value)
            {
                Check(SDL_JoystickSetVirtualButton(stick,id,value)==0);Frame();
            }
            void Tap(int id){Button(id,1);Button(id,0);}
            void Axis(int id,short value)
            {
                Check(SDL_JoystickSetVirtualAxis(stick,id,value)==0);Frame();
            }
            Axis(4,short.MinValue);Axis(5,short.MinValue);
            Tap(12);Tap(12);Tap(12);Tap(0);Tap(0);
            Expect(game.Mode==Screen.Controls,"Pad menu path");
            Tap(0);Tap(13);Tap(0);
            Expect(Bindings.Load(path).Find(Bindings.Pad+13).Row==0,"Pad conflict swap");
            Tap(1);Tap(1);
            Expect(game.Mode==Screen.Title,"Pad cancel");
            Tap(13);Tap(13);Tap(13);
            Expect(game.TitleOption==0,"Remapped pad navigation");
            Tap(0);Tap(0);Tap(0);
            Expect(game.Mode==Screen.Play,"Pad campaign");
            var p=game.Live!.Hero;
            var old=p.Pos;
            Axis(0,24576);Axis(3,-30000);
            Expect(p.Pos.X>old.X && p.Face.Y<-.9f,"Pad analog move and aim");
            Axis(0,0);Axis(3,0);
            Tap(7);Expect(game.Mode==Screen.Pack,"Pad inventory");
            Axis(4,short.MaxValue);Tap(0);Axis(4,short.MinValue);
            Expect(game.Live.Data.Quick[1]=="bow" && game.Mode==Screen.Pack,"Trigger chord");
            Tap(1);Tap(1);
            Expect(game.Mode==Screen.Play && p.Roll>0,"Pad roll");
            Console.WriteLine("SDL virtual controller OK. Remap, menu, campaign, sticks, LT chord and roll.");
        }
        finally
        {
            SDL_JoystickClose(stick);SDL_JoystickDetachVirtual(index);SDL_Quit();
            Directory.Delete(path,true);
        }
    }

    public static void Benchmark()
    {
        string path=Directory.CreateTempSubdirectory("rq-bench-").FullName;
        try
        {
            Game game=new(new Store(path));game.Start(new(),intro:false);
            var s=game.Live!;
            Canvas c=new();
            for(int j=0;j<90;j++){game.Tick(new());game.Draw(c);}
            List<double> samples=new();
            foreach(var r in s.World.Rooms.Values)
            {
                s.Enter(r.Id,"");game.Fade=0;
                game.Draw(c);
                for(int j=0;j<6;j++)
                {
                    long start=Stopwatch.GetTimestamp();
                    game.Tick(new());game.Draw(c);
                    samples.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
                }
                Expect(c.Pixels.Skip(Canvas.Hud*Canvas.Width).Distinct().Take(40).Count()==40,"Blank room "+r.Id);
            }
            samples.Sort();
            Console.WriteLine($"{s.World.Rooms.Count} maps, {samples.Count} software update and draw samples. Median {samples[samples.Count/2]:F3} ms, p95 {samples[samples.Count*95/100]:F3} ms.");
        }
        finally{Directory.Delete(path,true);}
    }
}
