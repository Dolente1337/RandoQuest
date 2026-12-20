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
    struct Part
    {
        public int Sample,Beat,Track;
    }
    Part current=new(){Track=-1},previous;
    int delay,blend,foot;
    const int FadeLength=Rate*3/5;
    long clock;
    double wind,breeze,water,rumble,wood,crystal,cave,pulse,duck=1;
    public int Scores=>music.Length;
    uint noise=352165;
    public uint Device=>device;
    sealed class Voice(double from,double to,int length,double volume,int wave,int offset)
    {
        public int Life=length,Duration=length,Wait=offset,Wave=wave;
        public double A=from,B=to,Amp=volume,Phase;
        public bool Fanfare;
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
    void Note(double a,double b,int ms,double amp,int wave=0,int offset=0,bool fanfare=false)
    {
        if(voices.Count<24) voices.Add(new(a,b,ms*Rate/1000,amp,wave,offset*Rate/1000){Fanfare=fanfare});
    }
    public void Fx(Sound s)
    {
        switch(s)
        {
            case Sound.Speech:
                double syllable=game.SpeechPitch;
                Note(syllable,syllable*.88,39,.115,1);
                Note(syllable*1.98,syllable*1.65,28,.038);
                break;
            case Sound.Warn:Note(342,522,99,.065,1);Note(604,675,89,.05,0,45);break;
            case Sound.Slash:
                bool reverse=game.Live?.Hero.Backhand==true;
                Note(900,90,reverse?117:99,.14,2);Note(reverse?460:315,90,88,.122);
                if(game.Live?.Hero.Countercut==true)Note(1046,790,210,.17);
                break;
            case Sound.Hit:
                Note(142,41,108,.32);Note(200,40,52,.19,2);Note(823,370,54,.09,1,7);break;
            case Sound.Hurt:Note(330,45,260,.28,1);break;
            case Sound.Bow:Note(860,310,93,.13);Note(540,260,65,.1,2);break;
            case Sound.Step:
                double root=++foot%2==0?117:143;
                char surface=game.Live is Session live?live.Land.Tiles.At(live.Hero.Pos):'.';
                if(surface=='='){Note(212,97,96,.058,0);Note(400,242,44,.028,1);}
                else if(surface==':')Note(170,70,116,.052,2);
                else if(game.Live?.Room.Outside==false)Note(667,550,48,.027,0,17);
                Note(160,70,60,.033,2);Note(root,67,58,.045);break;
            case Sound.Bell:Note(880,880,458,.19);Note(1319,1319,295,.08);break;
            case Sound.Collect:case Sound.Win:
                int i=0;
                foreach(int n in s==Sound.Win?new[]{523,659,784,1047,1319,1568}:new[]{784,988,1175})
                    Note(n,n,270,.19,0,i++*(s==Sound.Win?102:65));
                break;
            case Sound.Open:Note(147,296,181,.18); Note(523,523,190,.11,0,67);break;
            case Sound.Die:Note(415,98,614,.25);break;
            case Sound.Boom:Note(150,30,360,.32,2);Note(98,24,310,.35);break;
            case Sound.Cast:
                switch(game.Live?.Hero.Active)
                {
                    case "vine":Note(440,494,189,.18);Note(659,660,256,.14,0,88);break;
                    case "fire":Note(160,105,217,.15,2);Note(320,82,136,.17);break;
                    case "prism":case "lens":Note(880,884,389,.11);Note(1319,1325,301,.13,0,71);break;
                    case "frost":Note(1047,987,176,.11);Note(1568,1440,224,.13,0,43);break;
                    case "fist":Note(156,37,187,.23);Note(97,33,124,.15,2);break;
                    case "wind":Note(259,312,408,.09);Note(560,391,321,.078,2);break;
                    default:Note(260,1047,194,.21);break;
                }
                break;
            case Sound.Roll:Note(570,110,174,.13,2);Note(190,72,97,.11,0,56);break;
            case Sound.Land:Note(108,43,82,.16);Note(290,43,94,.08,2);break;
            case Sound.Splash:Note(280,720,95,.12,2);Note(560,160,87,.09,0,23);break;
            case Sound.Clang:Note(938,812,147,.14);Note(1730,1540,98,.1);break;
            case Sound.Chain:Note(733,671,94,.13);Note(1420,1140,80,.11,0,36);Note(821,725,60,.13,0,70);break;
            case Sound.Stone:Note(117,52,198,.17,2);Note(79,35,147,.21,0,32);break;
            case Sound.Leaves:Note(670,230,126,.08,2);break;
            case Sound.Door:
                Note(188,58,98,.12,2);Note(121,64,115,.14,1);
                Note(489,237,86,.065,1,25);Note(87,48,67,.12,0,124);break;
            case Sound.Road:
                Note(211,552,136,.045,2);Note(579,837,86,.04,0,21);
                Note(847,1168,60,.028,0,85);break;
            case Sound.Hoist:
                for(int k=0;k<3;k++)
                {
                    Note(578+k*55,375,47,.076,1,k*48);
                    Note(961,574,21,.06,2,k*48);
                }
                Note(127,53,162,.15,0,35);break;
            case Sound.Passage:
                Note(147,92,181,.12);Note(237,473,150,.048,2);
                Note(587,583,221,.064,0,69);break;
            case Sound.Chest:
                Note(145,67,86,.18,1);Note(1580,700,34,.085,2);
                Note(868,1230,76,.09,0,28);Note(212,378,113,.07,1,39);
                Note(260,104,51,.1,2,133);break;
            case Sound.Treasure:
                (int key,int at,int length)[] melody={
                    (72,0,200),(76,150,240),(79,320,280),(81,540,310),
                    (79,850,270),(84,1060,380),(83,1370,235),(84,1570,855)
                };
                foreach(var (key,at,length) in melody)
                    Note(pitch[key],pitch[key],length,.14,0,at,true);
                Note(pitch[48],pitch[48],800,.085,1,0,true);
                Note(pitch[55],pitch[55],690,.07,1,780,true);
                Note(pitch[60],pitch[60],855,.08,1,1570,true);
                break;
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
        if(!g.Room.Outside)return g.Room.Dungeon switch
        {
            2 or 6=>9,1 or 4 or 5=>10,3 or 9 or 10=>11,_=>4
        };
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
    double Pitch(Tune song,int track,int key,int octave)
    {
        int[] mode=track is 2 or 3 or 4 or 5 or 7 or 9 or 10?minor:major;
        return pitch[song.Root+mode[key%7]+12*(key/7+octave)];
    }
    double Score(ref Part part,double hiss)
    {
        int sample=part.Sample,beat=part.Beat,track=part.Track;
        Tune song=music[track];
        int length=Rate*60/song.Bpm;
        double u=(double)sample/length,t=sample/(double)Rate;
        int root=song.Bass[beat/8%song.Bass.Length]-'0';
        int melody=song.Lead[beat%song.Lead.Length]-'0';
        double env=Min(1,u*22)*Pow(1-u,2);
        double songOut=0;
        if(melody>=0)
        {
            double phase=Tau*Pitch(song,track,melody,1)*t;
            songOut+=env*(.21*Sin(phase)+.055*Sin(phase*2)+.028*Sin(phase*3));
        }
        int arpeggio=root+((beat%4) switch {0=>0,1=>2,2=>4,_=>2});
        songOut+=env*.091*Sin(Tau*Pitch(song,track,arpeggio,0)*t);
        int bassLength=track==5?2:4;
        double bassTime=beat%bassLength*length/(double)Rate+t;
        double v=(beat%bassLength+u)/bassLength;
        songOut+=.17*Sin(Tau*Pitch(song,track,root,-1)*bassTime)*Min(1,v*40)*(1-v);
        if(track is not (2 or 3))
        {
            if(beat%4==0)songOut+=.12*Sin(Tau*(82-34*u)*t)*Exp(-u*10);
            else if(beat%2==1)songOut+=.042*hiss*Exp(-u*18);
        }
        if(track==11 && melody>=0)songOut+=env*.08*Sin(Tau*Pitch(song,track,melody,2)*t);
        if(beat%2==0)songOut+=pulse*.13*Sin(Tau*(85-u*24)*t)*Exp(-u*15);
        if(++part.Sample>=length){part.Sample=0;part.Beat=(beat+1)%64;}
        return songOut;
    }
    public void Fill(Span<short> data,int choice)
    {
        if(choice!=current.Track)
        {
            previous=current;current=new(){Track=choice};
            blend=previous.Track<0?0:FadeLength;
        }
        var g=game.Live;
        string place=game.Mode==Screen.Opening?"coast":g==null?"":g.Room.Outside?Atlas.Regions[g.Room.Region].Biome:
            g.Room.Dungeon switch{2=>"lake",0 or 8=>"wood",1 or 4=>"lava",6=>"peak",3 or 9 or 10=>"glass",_=>"cave"};
        double alert=g!=null && game.Mode==Screen.Play && g.Battle.Mobs.Any(m=>m.Boss || m.Alert>0 && (m.Pos-g.Hero.Pos).LengthSquared()<128*128)?1:0;
        double level=game.Mode is Screen.Play or Screen.Title or Screen.End or Screen.Opening?1:.53;
        bool treasure=g?.OpeningChest==true && g.Prize?.Royal==true;
        if(treasure)level=.23;
        for(int i=0;i<data.Length;i++)
        {
            noise=unchecked(noise*1664525+1013904223);
            double hiss=noise/2147483648d-1;
            pulse+=(alert-pulse)*.00008;
            duck+=(level-duck)*.00019;
            double songOut=Score(ref current,hiss);
            if(blend>0)
            {
                double old=Score(ref previous,hiss);
                songOut+=(old-songOut)*(blend--/(double)FadeLength);
            }
            songOut+=echo[delay]*.29;echo[delay]=songOut;delay=(delay+1)%echo.Length;
            double fx=0;
            for(int j=voices.Count-1;j>=0;j--)
            {
                var a=voices[j];
                if(a.Fanfare && treasure && game.Mode==Screen.Pause)continue;
                if(a.Wait>0){a.Wait--;continue;}
                double life=(double)a.Life/a.Duration;
                a.Phase+=Tau*(a.A*life+a.B*(1-life))/Rate;
                double wave=a.Wave switch{1=>.55*Sin(a.Phase)+.21*Sin(a.Phase*3)+.09*Sin(a.Phase*5),2=>hiss,_=>Sin(a.Phase)};
                fx+=a.Amp*wave*life*Min(1,(a.Duration-a.Life)/95d);
                if(--a.Life<=0)voices.RemoveAt(j);
            }
            double ambient=Ambience(place,hiss,g?.Room.Layer==1);
            data[i]=(short)Clamp((duck*songOut*game.Music+(fx+ambient*duck)*game.Effects)*2600,-32100,32100);
        }
    }
    double Ambience(string place,double hiss,bool echoWorld)
    {
        double seconds=clock++/(double)Rate;
        wind+=(hiss-wind)*.021;
        breeze+=(wind-breeze)*.007;
        water+=((place is "lake" or "coast" or "bog"?1:0)-water)*.00012;
        rumble+=((place=="lava"?1:0)-rumble)*.00012;
        wood+=((place is "wood" or "town"?1:0)-wood)*.00012;
        crystal+=((place is "glass" or "snow" || echoWorld?1:0)-crystal)*.00012;
        cave+=((place is "cave" or "ruin"?1:0)-cave)*.00012;
        double gust=Sin(seconds*1.53)+.6*Sin(seconds*.75);
        double value=(place==""?0:place is "peak" or "sand"?.24:.07)*wind*(1+gust*.29);
        value+=water*(.29*wind+.048*hiss)*(.75+.38*gust);
        value+=rumble*(.43*breeze+.023*Sin(54*Tau*seconds)*(.72+.18*gust));
        double call=seconds%6.73;
        if(call<.52)
        {
            double q=call%.26;
            value+=wood*.021*Sin(PI*q/.26)*Sin(Tau*q*(1500+220*Sin(9*q)));
        }
        double chime=seconds%7.91;
        value+=crystal*.026*Sin(Tau*chime*1320)*Sin(PI*chime/7.91)*Exp(-chime*.48);
        double drop=seconds%3.643;
        if(drop<.34)value+=cave*.055*Sin(Tau*drop*(642+310*drop))*Min(1,drop*300)*Exp(-drop*19);
        return value;
    }
}
