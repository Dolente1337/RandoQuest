using static RandoQuest.Canvas;
using static System.Math;
namespace RandoQuest;

sealed partial class Game
{
    static string Short(string s,int length)=>s.Length<=length?s:s[..(length-2)]+"..";
    public void Draw(Canvas c)
    {
        c.Clear(Deep);
        if(Live!=null && Mode!=Screen.End) Playfield(c,Live);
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
                c.Card(15,167,402,93,Gold);
                c.Text(Speaker,30,179,Gold);
                c.Wrap(Labels(Speech),30,195,62,Paper,11);
                c.Text(Labels(Topic),30,243,Sea);c.Right(Key(Act.Interact)+" >",402,243,Paper);break;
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
    void Playfield(Canvas c,Session g)
    {
        var p=g.Hero;
        var fight=g.Battle;
        var t=g.Land.Tiles;
        t.Camera(c,g.Focus);
        if(Keys.Shake && fight.Shake>0){c.X+=fight.Shake%4-2;c.Y+=fight.Shake%3-1;}
        c.Ground(g,Time);
        if(!g.Room.Outside)c.Temple(g,Time);
        if(g.Puzzle is {Push:false})c.Mechanism(g.Puzzle,Time);
        c.Actors(g,fight.Clock);
        if(g.Notice>0)
        {
            int age=Max(0,Time-g.Opened);
            int x=(int)p.Pos.X,y=(int)p.Pos.Y-35-Min(10,age/2)-Max(0,25-g.Notice);
            y=Max(c.Y+Hud+23,y);
            c.Icon(g.Discovery,x,y);
            string label=Catalog.Name(g.Discovery);
            c.Box(x-label.Length*3-3,y-20,label.Length*6+6,11,Ink);
            c.Center(label,y-18,Gold,1,x);
        }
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
        c.X=c.Y=0;
        for(int i=0;i<27;i++)
        {
            int x=(i*167+Time/(2+i%4))%Width,y=Hud+((i*57+Time/(3+i%3))%241);
            if((Time/12+i)%5<=1)c.Dot(x,y,dark?Sea:Paper);
        }
        if(fight.Flash>0)c.Shade(0,0,Width,Height,Rose,fight.Flash*9);
        HudBar(c,g);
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
        else if(g.Entry>0 && g.Puzzle==null)
        {
            string label=g.Room.Dungeon>=0 && g.Room.Id.EndsWith(".A") && g.Entry<70?
                Chambers.Style(g.Room.Dungeon).Note:g.Room.Label;
            c.Card(204-label.Length*3,34,24+label.Length*6,18,Gold);
            c.Center(label,40,Gold);
        }
        if(g.Puzzle is Trial trial)
        {
            string s=trial.Hint;
            
            if(trial.Tool!="" && trial.Tool!=p.Active)
            {
                string equip="EQUIP "+Catalog.Name(trial.Tool)+"  [{Bag}]";
                s=Labels(equip+"   /   "+trial.Hint).Length<=68?equip+"   /   "+trial.Hint:equip+"   /   {Use}  USE TOOL";
            }
            c.Box(0,30,Width,14,Ink);c.Center(Short(Labels(s),71),34,Gold);
        }
        var near=g.Nearby();
        var span=g.Obstruction();
        if(!p.Airborne && (near!=null || span!=null && g.Puzzle==null))
        {
            string s=near!=null?"[{Interact}] "+g.Prompt(near):span!.Shape.Hint;
            s=Short(Labels(s),66);
            int y=(p.Pos.Y-Max(0,Min(p.Pos.Y-120,t.H*16-240)))>199?211:242;
            c.Card(206-s.Length*3,y,s.Length*6+20,19,Gold);
            c.Center(s,y+6,Paper);
        }
    }
    void HudBar(Canvas c,Session g)
    {
        Hero p=g.Hero;
        c.Box(0,0,432,30,Deep);c.Box(0,28,432,1,0x444859);
        c.Text("HP",9,6,Rose);
        c.Text($"{p.Hp}/{p.Bag.MaxHp}",33,6);
        for(int k=0;k<p.Bag.MaxHp;k++)
        {
            int w=p.Bag.MaxHp>15?4:6;
            c.Box(9+k*w,17,w-1,6,k<p.Hp?0xe74c61:Cloth);
            if(k<p.Hp)c.Box(9+k*w,17,w-1,2,0xff9a7f);
        }
        c.Box(9,25,78,2,Cloth);
        int rest=p.Bag.Has("wing")?35:48;
        c.Box(9,25,Max(0,78-p.Rest*78/rest),2,p.Rest>0?Muted:Sea);
        c.Box(105,4,22,21,Cloth);
        c.Icon(p.Active,116,14);
        c.Text(Short(Catalog.Name(p.Active),15),132,6,Paper);
        c.Text(Key(Act.Use),133,22,Gold);
        c.Box(134,18,76,3,Cloth);
        c.Box(134,18,Max(0,76-p.Cooldown*76/62),3,p.Cooldown>0?Muted:Sea);
        c.Diamond(230,10,4,Sea);c.Text(g.Bag["shard"]+"/"+g.Data.Config.Shards,239,7);
        c.Diamond(230,20,3,Gold);c.Text(g.Bag["boss"]+"/10",239,17);
        c.Text(Key(Act.Heal)+" "+p.Salves,282,7,Sea);
        c.Text(g.Room.Dungeon>=0?"K "+g.Bag["key"+g.Room.Dungeon]+"/2":"C "+g.Bag["copper"],282,17,Gold);
        if(g.Data.Config.Timer)c.Right(g.Data.Time(),421,6,Paper);
        else c.Right(g.Room.Layer==0?"DAY":"ECHO",421,6,Paper);
        c.Right(Labels("{Map} MAP  {Bag} BAG"),421,17,Muted);
    }
}
sealed partial class Canvas
{
    public void Icon(string id,int x,int y)
    {
        Item a=Catalog.Get(id);int c=a.Color;
        switch(a.Id)
        {
            case "blade":case "fire":case "frost":case "vine":
                Line(x-6,y+6,x+6,y-6,Paper);Line(x-5,y+6,x+7,y-6,c);
                if(a.Id=="blade"){Line(x-6,y+1,x-1,y+6,Gold);Line(x-6,y,x,y+6,Gold);}
                else {Diamond(x+4,y-4,4,c);Star(x+4,y-4,2,Paper);}
                break;
            case "bow":
                Line(x-4,y-7,x+2,y-5,c);Line(x+2,y-5,x+4,y,c);
                Line(x+4,y,x+2,y+5,c);Line(x+2,y+5,x-4,y+7,c);
                Line(x-4,y-7,x-4,y+7,Muted);Line(x-7,y,x+7,y,Paper);Diamond(x+6,y,2,Paper);break;
            case "wind":
                for(int i=0;i<3;i++){Box(x-6+i*2,y-4+i*4,11-i,2,c);Box(x+5+i,y-5+i*4,2,2,c);}break;
            case "lens":Oval(x-1,y-2,6,6,c);Oval(x-1,y-2,4,4,Cloth);Star(x-1,y-2,2,White);Line(x+3,y+3,x+7,y+7,c);break;
            case "bomb":Oval(x,y+1,6,6,c);Oval(x,y+1,5,5,0x495688);Star(x+4,y-6,3,Gold);Dot(x-2,y-2,Paper);break;
            case "fist":Box(x-5,y-3,10,9,c);for(int i=0;i<4;i++)Box(x-5+i*3,y-6,2,5,c); Box(x-7,y-1,3,5,c);Box(x-3,y+4,7,1,Ink);break;
            case "bell":Oval(x,y-1,5,6,c);Box(x-7,y+3,15,2,c);Box(x-1,y+6,3,2,Gold);Box(x-3,y-3,2,4,Paper);break;
            case "hook":Line(x-6,y+6,x+4,y-4,c);Line(x+4,y-5,x-1,y-5,c);Line(x+4,y-5,x+4,y+1,c);for(int i=0;i<3;i++)Frame(x-7+i*3,y+3-i*3,4,4,Paper);break;
            case "star":case "key":Diamond(x+3,y-3,5,c);Diamond(x+3,y-3,2,Ink);Line(x-6,y+6,x+3,y-3,c);Line(x-6,y+6,x-3,y+6,c);break;
            case "heart":Oval(x-3,y-2,4,4,c);Oval(x+3,y-2,4,4,c);Diamond(x,y,7,c);Box(x-4,y-4,2,1,White);break;
            case "tide":case "spur":
                Box(x-5,y-6,7,10,c);Box(x-5,y+2,12,5,c);Box(x-6,y-6,9,2,Paper);
                Box(x-5,y+6,12,1,Dark(c,99));Box(x-3,y-2,4,1,Ink);break;
            case "lantern":
                Frame(x-3,y-8,7,5,c);Frame(x-5,y-4,11,11,c);Diamond(x,y+1,4,Gold);Star(x,y,2,Paper);break;
            case "salve":case "sap":
                Box(x-2,y-6,5,7,c);Box(x-3,y-7,7,2,Gold);Oval(x,y+2,6,5,c);
                Box(x-3,y+1,7,2,Paper);Box(x-1,y-1,2,6,Paper);break;
            case "edge":
                Rock(x,y+1,0x617599);Diamond(x,y-2,4,Paper);Star(x-3,y-4,3,c);break;
            case "quiver":
                for(int j=-4;j<=4;j+=4){Line(x+j,y+5,x+j,y-4,c);Diamond(x+j,y-5,2,Paper);}
                Box(x-6,y,13,7,0x985e43);Box(x-6,y,13,2,c);break;
            case "mail":case "mirror":
                for(int j=0;j<7;j++)Box(x-6+j,y+j,13-j*2,2,c);
                Box(x-6,y-6,13,7,c);Frame(x-5,y-5,11,7,Dark(c,88));Star(x,y-1,3,Paper);break;
            case "ring":case "charm":
                Oval(x,y+1,6,6,c);Oval(x,y+1,4,4,Cloth);Diamond(x,y-5,3,Rose);Star(x,y-5,1,White);break;
            case "magnet":
                for(int s=-1;s<=1;s+=2){Box(x+s*4-2,y-6,4,11,c);Box(x+s*4-2,y-6,4,4,Paper);}
                Box(x-4,y+3,8,4,c);break;
            case "map":
                Box(x-7,y-5,15,11,c);Box(x-2,y-5,2,11,Dark(c,36));Line(x-4,y+3,x+4,y-3,Ink);Diamond(x+4,y-3,2,Rose);break;
            case "coil":case "hilt":
                for(int j=0;j<4;j++)Frame(x-5,y-7+j*4,11,3,c);
                Box(x-2,y-6,5,13,Dark(c,92));break;
            case "wing":
                for(int j=0;j<4;j++){Line(x-5,y+6-j*2,x+7-j*2,y-3-j,c);Line(x-5,y+5-j*2,x+7-j*2,y-4-j,Paper);}break;
            case "prism":for(int i=0;i<8;i++)Box(x-i,y-5+i,1+i*2,2,Mix(c,Sea,i*28));Star(x,y-2,2,Paper);break;
            default: Diamond(x,y,7,Dark(c,90));Diamond(x,y-1,6,c);Diamond(x,y-1,4,Dark(c,63));Star(x,y-1,3,White);break;
        }
    }
}
