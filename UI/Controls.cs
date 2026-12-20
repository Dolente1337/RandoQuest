namespace RandoQuest;

sealed partial class Game
{
    public Settings Options=new();
    public bool Editing,AtlasView;
    public string Draft="";
    public int MapRegion,MapLayer;
    public int TitleOption;
    public Screen GuideBack=Screen.Title;
    public static readonly string[] DifficultyNames={"EASY","NORMAL","HARD"};
    public static readonly string[] SetupNames={"SEED","RANDOM SEED","DIFFICULTY","SHUFFLE ITEMS","SHUFFLE KEYS","SHUFFLE BOSS REWARDS","SHUFFLE ENTRANCES","RANDOM STARTING GEAR","SHARDS REQUIRED","RUN TIMER","BEGIN JOURNEY"};
    public static readonly string[] PauseNames={"CONTINUE","SAVE GAME","MAP","RETURN TO BEACON","SETTINGS","CONTROLS","COPY SEED","WRITE SPOILER LOG","HOW TO PLAY","TITLE SCREEN"};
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
            if(i.EditSeed(ref Draft,out bool apply))
            {
                if(apply)Options=Options with{Seed=Draft.Length>0?Draft:NewSeed()};
                Editing=false;
            }
            return;
        }
        if(i.Cancel){Mode=Screen.Title;return;}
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
        if(i.Cancel){Mode=Screen.Play;return;}
        Choice=Wrap(Choice+i.Vertical,PauseNames.Length);
        bool click=i.At(68,71,296,160);
        if(click)Choice=(i.MouseY-71)/16;
        if(!i.Accept && !click)return;
        switch(Choice)
        {
            case 0:Mode=Screen.Play;break;
            case 1:Notify("SAVED"); Live!.SaveNow();break;
            case 2:OpenMap();break;
            case 3:Live!.Warp(Live.Data.Anchor);break;
            case 4:Preferences(Screen.Options);break;
            case 5:Preferences(Screen.Controls);break;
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
        i.Layout=Keys;
        if(i.Pressed.Count!=0 || i.Click!=0)padLabels=i.Click==0 && i.Pressed.Last()>=Bindings.Pad;
        Screen previous=Mode;
        if(!capturing && !Editing && i.Hit(Act.Fullscreen)){Keys.Fullscreen=!Keys.Fullscreen;WriteOptions();return;}
        Time++;
        if(Mode==Screen.Controls && capturing){Capture(i);return;}
        if(ToastTime>0)ToastTime--;
        if(Fade>0) Fade--;
        bool cancel=i.Cancel;
        if(Live!=null && (!i.Is(Act.Roll) || i.Hit(Act.Roll)))Live.RollConsumed=false;
        if(Mode is not (Screen.Play or Screen.Opening) && !Editing && (i.Vertical!=0 || i.Horizontal!=0 || i.Accept)) Play(Sound.Select);
        switch(Mode)
        {
            case Screen.Title:
                Slot=Wrap(Slot+i.Horizontal,3);
                TitleOption=Wrap(TitleOption+i.Vertical,5);
                if(i.At(134,121,164,29))Slot=Wrap(Slot+(i.MouseX<216?-1:1),3);
                bool hit=i.At(134,153,164,80);
                if(hit)TitleOption=(i.MouseY-153)/16;
                if(!i.Accept && !hit)break;
                if(TitleOption==0 && Slots[Slot] is Save data) Start(data.Config,data);
                else if(TitleOption<=1)
                {
                    Options=new(TitleOption==0?"BEACON":NewSeed());
                    Mode=Screen.Setup; Choice=10;
                }
                else if(TitleOption==2){GuideBack=Screen.Title;Mode=Screen.Guide;}
                else if(TitleOption==3)Preferences(Screen.Options);
                else Quit=true;
                break;
            case Screen.Guide: if(cancel||i.Accept)Mode=GuideBack;break;
            case Screen.Setup: Setup(i); break;
            case Screen.Options:OptionInput(i);break;
            case Screen.Controls:BindingInput(i);break;
            case Screen.Confirm:
                Choice=Wrap(Choice+i.Horizontal+i.Vertical,2);
                if(cancel || i.Accept&&Choice==0){Mode=Screen.Setup;Choice=10;}
                else if(i.Accept)Start(Options);
                break;
            case Screen.Opening:AdvanceOpening(i);break;
            case Screen.Talk:
                if(Live?.Prize!=null)Live.Age++;
                if(i.Accept||cancel||i.Hit(Act.Use))
                {
                    if(Live!=null)Live.Prize=null;
                    Mode=Screen.Play;
                }
                break;
            case Screen.Play:
                if(Live!.TravelTicks>0)
                {
                    if(!i.Is(Act.Use))Live.Battle.WaitForRelease=false;
                    if(--Live.TravelTicks==3)
                        Play(Live.Land.Tiles.At(Live.Hero.Pos) is '*' or 'w' or 'y'?Sound.Splash:Sound.Step);
                    break;
                }
                if(Live.OpeningChest){Live.OpenLid();break;}
                if(Live.Hero.Hp<=0){Live.Update(i);break;}
                if(i.Hit(Act.Pause)){Mode=Screen.Pause;Choice=0;break;}
                if(i.Hit(Act.Bag)){Mode=Screen.Pack;Choice=Math.Max(0,Array.FindIndex(Owned(),a=>a.Id==Live!.Hero.Active));break;}
                if(i.Hit(Act.Map)){OpenMap();break;}
                if(i.Hit(Act.Hint) && Live!.Puzzle==null){Say("BEACON HINT",Live.Hint());break;}
                if(i.Hit(Act.Save)){Notify("SAVED"); Live!.SaveNow();}
                QuickSlot(i,null);
                Live!.Update(i); break;
            case Screen.Pack:
                var items=Owned();
                if(i.Vertical!=0)
                {
                    int rows=(items.Length+7)/8;
                    Choice=Math.Min(items.Length-1,Wrap(Choice/8+i.Vertical,rows)*8+Choice%8);
                }
                else Choice=Wrap(Choice+i.Horizontal,items.Length);
                if(i.At(126,46,280,120))
                {
                    int item=(i.MouseX-126)/35+8*((i.MouseY-46)/30);
                    if(item<items.Length)Choice=item;
                }
                QuickSlot(i,items[Choice]);
                if(i.Accept && items[Choice].Kind=="active")
                {
                    if(Live!.Hero.Carry && items[Choice].Id!="fist"){Notify("SET YOUR LOAD DOWN FIRST",65);break;}
                    Live.Hero.Active=items[Choice].Id;Mode=Screen.Play;
                }
                if(cancel||i.Hit(Act.Bag)) Mode=Screen.Play;
                break;
            case Screen.Map:
                if(cancel||i.Hit(Act.Map)){Mode=Screen.Play;break;}
                if(i.Hit(Act.Bag)||i.Hit(Act.Use))AtlasView=!AtlasView;
                if(i.Hit(Act.Previous)||i.Hit(Act.Next)){MapLayer=1-MapLayer;AtlasView=true;}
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
        menuAge=Mode==previous?Math.Min(6,menuAge+1):0;
    }
}
