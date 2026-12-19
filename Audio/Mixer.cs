using static RandoQuest.Sdl;
using static System.Math;
namespace RandoQuest;

record Tune(string Name,int Bpm,int Root,string Bass,string Lead);
sealed unsafe class Mixer : IDisposable
{
    const int Rate=44100;
    readonly uint device;
    readonly short[] buffer=new short[512];
    readonly double[] echo=new double[12071];
    readonly List<Voice> voices=new();
    readonly Game game;
    readonly Tune[] music=Catalog.Rows("music").Select(a=>new Tune(a[0],int.Parse(a[1]),int.Parse(a[2]),a[3],a[4])).ToArray();
    readonly double[] pitch=Enumerable.Range(0,128).Select(k=>440*Pow(2,(k-69)/12d)).ToArray();
    static readonly int[] major={0,2,4,5,7,9,11}, minor={0,2,3,5,7,8,10};
    int sample,delay,track=-1,beat;
    uint noise=352165;
    public uint Device=>device;
    sealed class Voice(double from,double to,int length,double volume,int wave,int offset)
    {
        public int Life=length,Duration=length,Wait=offset,Wave=wave;
        public double A=from,B=to,Amp=volume,Phase;
    }
    public Mixer(Game owner,bool open=true)
    {
        game=owner;
        if(!open || SDL_InitSubSystem(0x10)!=0)return;
        AudioSpec format=new(){Frequency=Rate,Channels=1,Format=0x8010,Samples=512};
        device=SDL_OpenAudioDevice(0,0,ref format,out _,0);
        if(device!=0)SDL_PauseAudioDevice(device,0);
    }
    public void Dispose(){if(device!=0)SDL_CloseAudioDevice(device);}
    void Note(double a,double b,int ms,double amp,int wave=0,int offset=0)
    {
        if(voices.Count<24) voices.Add(new(a,b,ms*Rate/1000,amp,wave,offset*Rate/1000));
    }
    public void Fx(Sound s)
    {
        switch(s)
        {
            case Sound.Warn:Note(342,522,99,.065,1);Note(604,675,89,.05,0,45);break;
            case Sound.Slash:Note(900,90,105,.21,2);Note(380,90,88,.13);break;
            case Sound.Hit:Note(135,45,95,.32,1);Note(200,40,52,.21,2);break;
            case Sound.Hurt:Note(330,45,260,.28,1);break;
            case Sound.Bow:Note(860,310,93,.13);Note(540,260,65,.1,2);break;
            case Sound.Step:Note(160,70,70,.055,2);Note(124,67,65,.045);break;
            case Sound.Bell:Note(880,880,458,.19);Note(1319,1319,295,.08);break;
            case Sound.Collect:case Sound.Win:
                int i=0;
                foreach(int n in s==Sound.Win?new[]{523,659,784,1047,1319,1568}:new[]{784,988,1175})
                    Note(n,n,270,.19,0,i++*(s==Sound.Win?102:65));
                break;
            case Sound.Open:Note(147,296,181,.18); Note(523,523,190,.11,0,67);break;
            case Sound.Die:Note(415,98,614,.25);break;
            case Sound.Boom:Note(150,30,360,.32,2);Note(98,24,310,.35);break;
            case Sound.Cast:Note(260,1047,194,.21);break;
            case Sound.Roll:Note(570,110,174,.13,2);Note(190,72,97,.11,0,56);break;
            case Sound.Land:Note(108,43,82,.16);Note(290,43,94,.08,2);break;
            case Sound.Splash:Note(280,720,95,.12,2);Note(560,160,87,.09,0,23);break;
            case Sound.Clang:Note(938,812,147,.14);Note(1730,1540,98,.1);break;
            case Sound.Chain:Note(733,671,94,.13);Note(1420,1140,80,.11,0,36);Note(821,725,60,.13,0,70);break;
            case Sound.Stone:Note(117,52,198,.17,2);Note(79,35,147,.21,0,32);break;
            case Sound.Leaves:Note(670,230,126,.08,2);break;
            case Sound.Chest:Note(309,149,94,.16,1);Note(670,974,93,.09,0,75);break;
            case Sound.Fuse:Note(530,250,302,.055,2);break;
            case Sound.Fall:Note(189,46,184,.16,1);Note(237,49,121,.15,2);break;
            case Sound.Select:Note(664,882,78,.11);break;
            case Sound.Boss:Note(110,55,838,.25,1);break;
            case Sound.Denied:Note(180,120,125,.18,1);break;
        }
    }
    public int Theme()
    {
        if(game.Mode==Screen.End)return 6;
        if(game.Mode==Screen.Opening)return 0;
        if(game.Live is not Session g)return 0;
        if(g.Battle.Mobs.Any(m=>m.Boss))return 5;
        if(g.Room.Cave)return 3;
        if(!g.Room.Outside)return 4;
        if(g.Room.Layer==1)return 2;
        return g.Room.Region switch{2 or 3 or 7 or 10 or 11=>7,0 or 6 or 8 or 9=>8,_=>1};
    }
    public void Pump()
    {
        if(device==0)return;
        int choice=Theme();
        while(SDL_GetQueuedAudioSize(device)<4096)
        {
            Fill(buffer,choice);
            fixed(short* output=buffer)
                if(SDL_QueueAudio(device,output,(uint)buffer.Length*2)<0)break;
        }
    }
    double Pitch(Tune song,int key,int octave)
    {
        int[] mode=track is 2 or 3 or 4 or 5 or 7?minor:major;
        return pitch[song.Root+mode[key%7]+12*(key/7+octave)];
    }
    public void Fill(Span<short> data,int choice)
    {
        if(choice!=track){sample=beat=0;track=choice;}
        Tune song=music[track];
        int length=Rate*60/song.Bpm;
        for(int i=0;i<data.Length;i++)
        {
            noise=unchecked(noise*1664525+1013904223);
            double hiss=noise/2147483648d-1;
            double u=(double)sample/length,t=sample/(double)Rate;
            int root=song.Bass[beat/8%song.Bass.Length]-'0';
            int melody=song.Lead[beat%song.Lead.Length]-'0';
            double env=Min(1,u*22)*Pow(1-u,2);
            double songOut=0;
            if(melody>=0)
            {
                double phase=Tau*Pitch(song,melody,1)*t;
                songOut+=env*(.21*Sin(phase)+.055*Sin(phase*2)+.028*Sin(phase*3));
            }
            int arpeggio=root+((beat%4) switch {0=>0,1=>2,2=>4,_=>2});
            songOut+=env*.091*Sin(Tau*Pitch(song,arpeggio,0)*t);
            int bassLength=track==5?2:4;
            double bassTime=beat%bassLength*length/(double)Rate+t;
            double v=(beat%bassLength+u)/bassLength;
            songOut+=.17*Sin(Tau*Pitch(song,root,-1)*bassTime)*Min(1,v*40)*(1-v);
            if(track is not (2 or 3))
            {
                if(beat%4==0)songOut+=.12*Sin(Tau*(82-34*u)*t)*Exp(-u*10);
                else if(beat%2==1)songOut+=.042*hiss*Exp(-u*18);
            }
            songOut+=echo[delay]*.29;echo[delay]=songOut;delay=(delay+1)%echo.Length;
            double fx=0;
            for(int j=voices.Count-1;j>=0;j--)
            {
                var a=voices[j];
                if(a.Wait>0){a.Wait--;continue;}
                double life=(double)a.Life/a.Duration;
                a.Phase+=Tau*(a.A*life+a.B*(1-life))/Rate;
                double wave=a.Wave switch{1=>.57*Sign(Sin(a.Phase)),2=>hiss,_=>Sin(a.Phase)};
                fx+=a.Amp*wave*life*Min(1,(a.Duration-a.Life)/95d);
                if(--a.Life<=0)voices.RemoveAt(j);
            }
            data[i]=(short)Clamp((songOut*game.Music+fx*game.Effects)*2600,-32100,32100);
            if(++sample>=length){sample=0;beat=(beat+1)%64;}
        }
    }
}
