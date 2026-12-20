using static RandoQuest.Canvas;
using static System.Math;
namespace RandoQuest;

sealed partial class Game
{
    static string Short(string s,int length)=>s.Length<=length?s:s[..(length-2)]+"..";
    public void Draw(Canvas c)
    {
        rendered=true;
        c.Clear(Deep);
        if(Mode==Screen.Play && Live is {TravelTicks:>0}){CrossingFrame(c,Live);return;}
        if(Mode==Screen.Opening)Opening(c);
        else if(Live!=null && Mode!=Screen.End) Playfield(c,Live);
        else c.Panorama(Time,Mode==Screen.End);
        if(Mode is Screen.Setup or Screen.Pause or Screen.Confirm or Screen.Pack or Screen.Guide or Screen.Map or Screen.Controls or Screen.Options)
            c.Shade(0,0,Width,Height,Deep,164);
        switch(Mode)
        {
            case Screen.Title:Title(c);break;
            case Screen.Options:OptionPage(c);break;
            case Screen.Controls:BindingPage(c);break;
            case Screen.Setup:SettingsPage(c);break;
            case Screen.Confirm:
                c.Card(57,92,318,86,Gold);
                c.Center("OVERWRITE SLOT "+(Slot+1)+"?",110);
                c.Center("THIS REPLACES YOUR PREVIOUS RUN.",127,Muted);
                c.Center(Choice==0?"> NO      YES":"  NO    > YES",150,Gold);break;
            case Screen.Talk:
                bool prize=Live?.Prize?.Chest==true && Catalog.Get(Live.Prize.Item).Kind!="loot";
                int left=prize?85:30;
                c.Card(15,167,402,93,prize?Gold:Sea);
                if(prize)
                {
                    c.Oval(52,208,23,23,Ink);c.Oval(52,207,22,22,0x263e58);
                    c.Light(52,208,30,Sea,55);
                    c.Icon(Live!.Prize!.Item,52,207+(int)Round(Sin(Time*.09)),2);
                    for(int j=0;j<4;j++)c.Star(52+(j%2==0?18:-18),208+(j<2?15:-15),1+((Time/9+j)%4==0?1:0),Gold);
                }
                c.Text(Speaker,left,179,Gold);
                c.Wrap(Labels(Speech),left,195,prize?52:62,Paper,11);
                c.Text(Short(Labels(Topic),49),30,243,Sea);c.Right(Key(Act.Roll)+" >",402,243,Paper);break;
            case Screen.Guide:Guide(c);break;
            case Screen.Pack:Pack(c,Live!);break;
            case Screen.Pause:PausePage(c,Live!);break;
            case Screen.Map:MapPage(c,Live!);break;
            case Screen.End:End(c,Live!);break;
        }
        if(menuAge<6 && Mode is Screen.Pause or Screen.Controls or Screen.Pack or Screen.Options or Screen.Map)
            c.Shade(0,0,Width,Height,Deep,(6-menuAge)*15);
        if(ToastTime>0 && Mode is Screen.Play or Screen.Pause or Screen.Map or Screen.Controls or Screen.Options or Screen.Pack)
        {
            int y=Mode==Screen.Play?56:245;
            string toast=Labels(Toast);
            int w=Min(421,toast.Length*6+18);
            c.Card(216-w/2,y,w,19,Sea); c.Center(Short(toast,66),y+6,Paper);
        }
        if(Fade>0 && Mode==Screen.Play && Live!=null)
        {
            int height=(int)Round((Height-Hud)*.5*Pow(Min(1,Fade/13d),2));
            c.Box(0,Hud,Width,height,Deep);
            c.Box(0,Height-height,Width,height,Deep);
            c.Shade(0,Hud,Width,Height-Hud,Deep,Min(170,Fade*11));
        }
        else if(Fade>0)c.Shade(0,0,Width,Height,Deep,Min(255,Fade*16));
    }
    void WorldLayer(Canvas c,Session g,bool hideHero)
    {
        var p=g.Hero;
        var fight=g.Battle;
        var t=g.Land.Tiles;
        t.Camera(c,g.Focus);
        if(Keys.Shake && fight.Shake>0){c.X+=fight.Shake%4-2;c.Y+=fight.Shake%3-1;}
        c.Ground(g,Time);
        if(!g.Room.Outside)c.Temple(g,Time);
        if(g.Puzzle is {Push:false})c.Mechanism(g.Puzzle,Time);
        c.Actors(g,fight.Clock,hideHero);
        bool dark=!g.Room.Outside || g.Room.Layer==1;
        if(dark)
        {
            int radius=g.Bag.Has("lantern")?165:121;
            int mx=(int)p.Pos.X-c.X,my=(int)p.Pos.Y-c.Y;
            for(int y=Hud;y<Height;y++)
            for(int x=0;x<Width;x++)
            {
                int dx=x-mx,dy=y-my;
                int a=Clamp((dx*dx+dy*dy-radius*radius/4)/265,0,86);
                if(a>0)c.Pixels[y*Width+x]=Mix(c.Pixels[y*Width+x],0x0d0a23,a);
            }
            c.Light((int)p.Pos.X,(int)p.Pos.Y-8,68,0xffac55,g.Bag.Has("lantern")?32:16);
        }
        c.Air(g,Time);
        c.X=c.Y=0;
        if(fight.Flash>0)c.Shade(0,0,Width,Height,Rose,fight.Flash*9);
    }
    void Playfield(Canvas c,Session g)
    {
        WorldLayer(c,g,false);
        var p=g.Hero;
        var fight=g.Battle;
        var t=g.Land.Tiles;
        HudBar(c,g);
        if(g.Prize!=null && Mode is Screen.Play or Screen.Talk)ShowPrize(c,g);
        if(g.OpeningChest)return;
        if(Mode!=Screen.Play)return;
        var boss=fight.Mobs.FirstOrDefault(m=>m.Boss);
        if(boss!=null)
        {
            c.Card(80,34,272,25,Rose);
            c.Center(boss.Type.Name,39,Paper);
            c.Box(91,50,250,3,Ink);c.Box(91,50,boss.Hp*250/boss.MaxHp,3,boss.Ward>0?Sea:Rose);
            c.Box(174,49,1,5,Ink);c.Box(257,49,1,5,Ink);
            if(boss.Ward>0)
            {
                string answer=fight.Counter(boss);
                string cue=answer switch
                {
                    ""=>boss.Exposed?"ATTACK FROM THE GOLD SIDE":boss.Id==27?"DODGE THEN COUNTER":"DODGE OR USE "+Catalog.Name(boss.Type.Weak),
                    "tide"=>"BRACE AGAINST THE RIP. COUNTER ON GOLD.",
                    "bomb"=>"LAY A BOMB IN THE RAM'S PATH",
                    "wind"=>"GLIDE THROUGH THE WING SHIELD",
                    "lantern"=>"RAISE YOUR LANTERN BESIDE THE FERRYMAN",
                    "bow"=>"PIERCE THE SEED WITH AN ARROW",
                    _=>"BREAK THE WARD WITH "+Catalog.Name(answer)
                };
                c.Center(cue,63,boss.Exposed?Gold:Sea,1,216,true);
            }
        }
        else if(g.Entry>0 && g.Puzzle==null && g.Prize==null)
        {
            string label=g.Room.Dungeon>=0 && g.Room.Id.EndsWith(".A") && g.Entry<70?
                Chambers.Style(g.Room.Dungeon).Note:g.Room.Dungeon<0?g.Room.Label:g.Room.Label+"   "+Chambers.Name(g.Room);
            label=Short(label,67);
            c.Card(204-label.Length*3,34,24+label.Length*6,18,Gold);
            c.Center(label,40,Gold);
        }
        if(g.Puzzle is Trial trial)
        {
            string s=trial.Hint;
            
            if(trial.Bridge is Causeway crossing && p.Active==crossing.Alternate)
            {
                s=crossing.Alternate switch
                {
                    "wind"=>"GLIDE FROM THE WINCH TO THE FAR BANK",
                    "hook"=>"REEL TO THE RING ACROSS THE SLUICE",
                    "fire" or "prism" or "frost"=>"AIM ACROSS THE GAP AT THE WINCH",
                    _=>"USE "+Catalog.Name(p.Active)+" AT THE WINCH"
                };
            }
            else if(trial.Tool!="" && trial.Tool!=p.Active)
            {
                string equip="EQUIP "+Catalog.Name(trial.Tool)+"  [{Bag}]";
                s=Labels(equip+"   /   "+trial.Hint).Length<=68?equip+"   /   "+trial.Hint:equip+"   /   {Use}  USE TOOL";
            }
            c.Box(0,30,Width,14,Ink);c.Center(Short(Labels(s),71),34,Gold);
        }
        var near=g.Nearby();
        var span=g.Obstruction();
        if(!p.Airborne && p.Roll==0 && (near!=null || (p.Carry || span!=null) && g.Puzzle==null))
        {
            string s=near!=null?"[{Roll}] "+(p.Stride>0?"STOP TO ACT   ":"")+g.Prompt(near):p.Carry?"[{Use}] THROW BOULDER":span!.Shape.Hint;
            s=Short(Labels(s),66);
            int y=(p.Pos.Y-Max(0,Min(p.Pos.Y-120,t.H*16-240)))>199?211:242;
            c.Card(206-s.Length*3,y,s.Length*6+20,19,Gold);
            c.Center(s,y+6,Paper);
        }
    }
}
