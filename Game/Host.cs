using System.Diagnostics;
using static RandoQuest.Sdl;
namespace RandoQuest;

static unsafe class Host
{
    public static void Run(Game game,int frames=0)
    {
        const int W=Canvas.Width,H=Canvas.Height;
        Sdl.Check(SDL_Init(0x20|0x2000)==0);
        int* rect=stackalloc int[4];
        int scale=SDL_GetDisplayUsableBounds(0,rect)==0?Math.Clamp(Math.Min((rect[2]-36)/W,(rect[3]-56)/H),1,3):2;
        nint window=SDL_CreateWindow("RandoQuest "+Program.Build,0x2fff0000,0x2fff0000,W*scale,H*scale,0x24);
        Sdl.Check(window!=0);
        SDL_SetWindowMinimumSize(window,W,H);
        Canvas.SetIcon(window);
        nint renderer=SDL_CreateRenderer(window,-1,6);
        if(renderer==0) renderer=SDL_CreateRenderer(window,-1,1);
        Sdl.Check(renderer!=0);
        SDL_RenderSetLogicalSize(renderer,W,H);
        nint tex=SDL_CreateTexture(renderer,0x16362004,1,W,H);
        Sdl.Check(tex!=0);
        Canvas canvas=new();
        Input input=new();
        var mixer=new Mixer(game);
        game.Emit=mixer.Fx;
        if(frames>0)
        {
            Console.WriteLine("SDL audio device "+mixer.Device);
            if(Environment.GetEnvironmentVariable("SDL_AUDIODRIVER")=="dummy") Sdl.Check(mixer.Device!=0);
        }
        bool full=false,integer=false;
        var clock=Stopwatch.StartNew();
        double last=0, step=1d/60, debt=step;
        while(!game.Quit)
        {
            while(SDL_PollEvent(out var e)!=0)
            {
                if(e.Type==0x100) game.Quit=true;
                if(frames==0 && e.Type==0x200 && e.WindowEvent==13) game.LoseFocus();
                if(e.Type==0x300 && e.Repeat==0)
                {
                    input.Pressed.Add(e.Key);
                }
                if(e.Type==0x401)
                {
                    input.Click=e.Button;input.MouseX=e.X;input.MouseY=e.Y;
                }
            }
            double now=clock.Elapsed.TotalSeconds;
            debt+=frames>0?step:Math.Min(.2,now-last); last=now;
            if(debt<step){ Thread.Sleep(1); continue; }
            input.Read();
            if(frames>0)
            {
                if(frames is >90 and <=118)input.Held.Add(game.Keys.Keys[(int)Act.West][0]);
                if(frames==100)input.Pressed.Add(game.Keys.Keys[(int)Act.Roll][0]);
                if(frames==65)input.Pressed.Add(game.Keys.Keys[(int)Act.Attack][0]);
                if(frames==36)input.Pressed.Add(game.Keys.Keys[(int)Act.Use][0]);
            }
            while(debt>=step)
            {
                game.Tick(input);
                input.ClearEdges();
                debt-=step;
            }
            if(full!=game.Keys.Fullscreen)
            {
                if(SDL_SetWindowFullscreen(window,game.Keys.Fullscreen?0x1001u:0)==0)full=!full;
                else game.Keys.Fullscreen=full;
            }
            if(integer!=game.Keys.IntegerScale)SDL_RenderSetIntegerScale(renderer,(integer=!integer)?1:0);
            game.Draw(canvas);
            mixer.Pump();
            fixed(int* p=canvas.Pixels) Sdl.Check(SDL_UpdateTexture(tex,0,p,4*W)==0);
            SDL_RenderClear(renderer);
            Sdl.Check(SDL_RenderCopy(renderer,tex,0,0)==0);
            SDL_RenderPresent(renderer);
            if(frames>0 && --frames==0)
            {
                if(game.Time<120 || game.Live==null || game.Mode!=Screen.Play || canvas.Pixels.Distinct().Count()<40)
                    throw new Exception("Incomplete SDL run");
                canvas.Dump("smoke.ppm");
                Console.WriteLine("SDL smoke OK, 120 frames.");
                break;
            }
        }
        game.Close();
        mixer.Dispose();
        SDL_DestroyTexture(tex); SDL_DestroyRenderer(renderer); SDL_DestroyWindow(window); SDL_Quit();
    }
}
