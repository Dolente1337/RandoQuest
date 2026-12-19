using System.Runtime.InteropServices;
using static RandoQuest.Input;
namespace RandoQuest;

sealed partial class Game
{
    public Settings Options=new();
    public bool Editing,AtlasView;
    public string Draft="";
    public int Music=5,Effects=7,MapRegion,MapLayer;
    public int TitleOption;
    public Screen GuideBack=Screen.Title;
    public static readonly string[] DifficultyNames={"EASY","NORMAL","HARD"};
    public static readonly string[] SetupNames={"SEED","RANDOM SEED","DIFFICULTY","SHUFFLE ITEMS","SHUFFLE KEYS","SHUFFLE BOSS REWARDS","SHUFFLE ENTRANCES","RANDOM STARTING GEAR","SHARDS REQUIRED","RUN TIMER","BEGIN JOURNEY"};
    public static readonly string[] PauseNames={"CONTINUE","SAVE GAME","MAP","RETURN TO BEACON","MUSIC","SOUND EFFECTS","COPY SEED","WRITE SPOILER LOG","HOW TO PLAY","TITLE SCREEN"};
    public static string SeedText(string s)=>new(s.ToUpperInvariant().Where(c=>char.IsAsciiLetterOrDigit(c)||c=='-').Take(24).ToArray());
    public static string NewSeed()=>Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
    public string[] SetupValues()
    {
        static string Toggle(bool b)=>b?"ON":"OFF";
        var s=Options;
        return new[]{Editing?Draft+"_":s.Seed,"<>",DifficultyNames[s.Difficulty],Toggle(s.Items),Toggle(s.Keys),Toggle(s.Bosses),
            Toggle(s.Entrances),Toggle(s.Start),s.Shards+" / 24",Toggle(s.Timer),">"};
    }
    void Setup(Input i)
    {
        if(Editing)
        {
            if(i.Hit(Esc)||i.ControllerCancel){Editing=false;return;}
            if(i.Hit(Enter)||i.ControllerAccept){Options=Options with{Seed=Draft.Length>0?Draft:NewSeed()};Editing=false;return;}
            if(i.Hit(Back) && Draft.Length!=0)Draft=Draft[..^1];
            if(i.Hit(V) && (i.Is(224)||i.Is(228)))
            {
                var clip=Sdl.SDL_GetClipboardText();
                Draft=SeedText(Marshal.PtrToStringUTF8(clip)??"");Sdl.SDL_free(clip);
                return;
            }
            foreach(int k in i.Pressed)
                if(k>=4 && k<=39 && Draft.Length<24) Draft+="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"[k-4];
                else if(k==45 && Draft.Length<24) Draft+="-";
            return;
        }
        if(i.Hit(Esc)||i.Hit(Shift)){Mode=Screen.Title;return;}
        Choice=Wrap(Choice+i.Vertical,11);
        int d=i.Horizontal;
        if(!i.Accept && d==0) return;
        if(d==0)d=1;
        switch(Choice)
        {
            case 0: Editing=true;Draft="";break;
            case 1:Options=Options with{Seed=NewSeed()};break;
            case 2:Options=Options with{Difficulty=Wrap(Options.Difficulty+d,3)};break;
            case 3:Options=Options with{Items=!Options.Items};break;
            case 4:Options=Options with{Keys=!Options.Keys};break;
            case 5:Options=Options with{Bosses=!Options.Bosses};break;
            case 6:Options=Options with{Entrances=!Options.Entrances};break;
            case 7:Options=Options with{Start=!Options.Start};break;
            case 8:Options=Options with{Shards=Wrap(Options.Shards+d,25)};break;
            case 9:Options=Options with{Timer=!Options.Timer};break;
            case 10:
                if(i.Accept)
                {
                    if(Slots[Slot]!=null) {Mode=Screen.Confirm;Choice=0;}
                    else Start(Options);
                }
                break;
        }
    }
    public static int Wrap(int a,int n)=>(a%n+n)%n;
    void OpenMap()
    {
        Mode=Screen.Map; MapRegion=Live!.Room.Region; MapLayer=Live.Room.Layer; AtlasView=false;
    }
    void CopySeed(string seed)
    {
        Notify(Sdl.SDL_SetClipboardText(seed)==0?"SEED COPIED":"COPY FAILED");
    }
    void BackToTitle()
    {
        Live?.SaveNow(); Live=null; Mode=Screen.Title;TitleOption=0;Fade=14;ToastTime=0;
    }
    void Pause(Input i)
    {
        if(i.Hit(Esc)||i.Hit(Shift)){Mode=Screen.Play;return;}
        Choice=Wrap(Choice+i.Vertical,PauseNames.Length);
        int d=i.Horizontal;
        if(Choice is 4 or 5 && (d!=0||i.Accept))
        {
            if(d==0)d=1;
            if(Choice==4)Music=Wrap(Music+d,11);
            else Effects=Wrap(Effects+d,11);
            try {File.WriteAllText(Path.Combine(Storage.Root,"sound.txt"),Music+" "+Effects);}
            catch(Exception e) when(e is IOException or UnauthorizedAccessException){Notify("COULD NOT SAVE VOLUME SETTINGS");}
        }
        if(!i.Accept)return;
        switch(Choice)
        {
            case 0:Mode=Screen.Play;break;
            case 1:Notify("SAVED"); Live!.SaveNow();break;
            case 2:OpenMap();break;
            case 3:Live!.Warp(Live.Data.Anchor);break;
            case 6:CopySeed(Live!.Data.Config.Seed);break;
            case 7:
                try{StoreLog();}catch(Exception e) when(e is IOException or UnauthorizedAccessException){Notify("COULD NOT SAVE LOG");}
                break;
            case 8:Mode=Screen.Guide;GuideBack=Screen.Pause;break;
            case 9:BackToTitle();break;
        }
    }
    void StoreLog()
    {
        string path=Storage.Log(Live!.Run,Slot);
        Sdl.SDL_SetClipboardText(path);
        Notify("LOG SAVED  /  PATH COPIED TO CLIPBOARD");
    }
    public Item[] Owned()=>Catalog.Items.Values.Where(a=>Live!.Bag.Has(a.Id) && a.Kind!="loot").OrderBy(a=>a.Kind!="active").ToArray();
    public void Tick(Input i)
    {
        Time++;
        if(ToastTime>0)ToastTime--;
        if(Fade>0) Fade--;
        bool cancel=i.Hit(Esc)||i.Hit(Shift);
        if(Mode!=Screen.Play && !Editing && (i.Vertical!=0 || i.Horizontal!=0 || i.Accept)) Play(Sound.Select);
        switch(Mode)
        {
            case Screen.Title:
                Slot=Wrap(Slot+i.Horizontal,3);
                TitleOption=Wrap(TitleOption+i.Vertical,4);
                if(!i.Accept)break;
                if(TitleOption==0 && Slots[Slot] is Save data) Start(data.Config,data);
                else if(TitleOption<=1)
                {
                    Options=new(TitleOption==0?"BEACON":NewSeed());
                    Mode=Screen.Setup; Choice=10;
                }
                else if(TitleOption==2){GuideBack=Screen.Title;Mode=Screen.Guide;}
                else Quit=true;
                break;
            case Screen.Guide: if(cancel||i.Accept)Mode=GuideBack;break;
            case Screen.Setup: Setup(i); break;
            case Screen.Confirm:
                Choice=Wrap(Choice+i.Horizontal+i.Vertical,2);
                if(cancel || i.Accept&&Choice==0){Mode=Screen.Setup;Choice=10;}
                else if(i.Accept)Start(Options);
                break;
            case Screen.Talk:
                if(i.Accept||cancel||i.Hit(X))Mode=Screen.Play;
                break;
            case Screen.Play:
                if(i.Hit(Esc)){Mode=Screen.Pause;Choice=0;break;}
                if(i.Hit(Tab)||i.Hit(I)){Mode=Screen.Pack;Choice=Math.Max(0,Array.FindIndex(Owned(),a=>a.Id==Live!.Hero.Active));break;}
                if(i.Hit(M)){OpenMap();break;}
                if(i.Hit(H) && Live!.Puzzle==null){Say("BEACON HINT",Live.Hint());break;}
                if(i.Hit(F5)){Notify("SAVED"); Live!.SaveNow();}
                Live!.Update(i); break;
            case Screen.Pack:
                var items=Owned();
                Choice=Wrap(Choice+i.Horizontal+i.Vertical*8,items.Length);
                if(i.Accept && items[Choice].Kind=="active"){Live!.Hero.Active=items[Choice].Id;Mode=Screen.Play;}
                if(cancel||i.Hit(Tab)||i.Hit(I)) Mode=Screen.Play;
                break;
            case Screen.Map:
                if(cancel||i.Hit(M)){Mode=Screen.Play;break;}
                if(i.Hit(Tab)||i.Hit(X))AtlasView=!AtlasView;
                if(i.Hit(Q)||i.Hit(C)){MapLayer=1-MapLayer;AtlasView=true;}
                if(i.Horizontal!=0 || i.Vertical!=0)
                { AtlasView=true; MapRegion=Wrap(MapRegion+i.Horizontal+i.Vertical*4,12); }
                if(i.Accept)
                {
                    if(!AtlasView){AtlasView=true;break;}
                    string id=Atlas.Field(MapRegion,MapLayer);
                    if(Live!.Data.Beacons.Contains(id)) Live.Warp(id);
                    else Notify("REST AT THIS BEACON TO UNLOCK FAST TRAVEL");
                }
                break;
            case Screen.Pause: Pause(i);break;
            case Screen.End: if(i.Accept||cancel)BackToTitle();break;
        }
    }
}
