using System.Numerics;
namespace RandoQuest;

enum Screen { Title, Setup, Confirm, Play, Talk, Pack, Map, Pause, Guide, End }

sealed partial class Game
{
    public bool Quit;
    public Screen Mode=Screen.Title;
    public Session? Live;
    public readonly Store Storage;
    public readonly Save?[] Slots=new Save?[3];
    public int Slot,Choice,Time,Fade,ToastTime;
    public string Toast="",Speaker="",Speech="",Topic="";
    public Action<Sound>? Emit;
    public Game(Store store)
    {
        Storage=store;
        string audio=Path.Combine(store.Root,"sound.txt");
        if(File.Exists(audio) && File.ReadAllText(audio).Split() is [var m,var e] && int.TryParse(m,out int music) && int.TryParse(e,out int effects))
        { Music=Math.Clamp(music,0,10); Effects=Math.Clamp(effects,0,10); }
        for(int i=0;i<3;i++) Slots[i]=Storage.Load(i);
    }
    public void Notify(string msg,int duration=150) {Toast=msg;ToastTime=duration;}
    public void Say(string who,string text,string topic="")
    {
        Mode=Screen.Talk; Speaker=who; Speech=text; Topic=topic;
    }
    public void Play(Sound sound)=>Emit?.Invoke(sound);
    public void Start(Settings s,Save? resume=null,bool intro=true)
    {
        var run=new Run(s);
        Live=new Session(this,run,resume);
        Mode=Screen.Play;
        Fade=16;
        if(resume==null)
        {
            Live.SaveNow();
            if(intro) Say("HAVET VÄNDER MOT HIMLEN","Du är Mira, fyrvaktarens dotter. Havet har hängt över Lyktäng i sjutton år. Rädda de tio fyrarna, finn tre stjärnnycklar och samla "+s.Shards+" skärvor. Börja hos Ylva väster om fyren.","E  FORTSÄTT     M  KARTA     ESC  HJÄLP");
        }
    }
    public void LoseFocus()
    {
        if(Mode==Screen.Play) {Mode=Screen.Pause;Choice=0;}
    }
    public void Close()=>Live?.SaveNow();
}

sealed partial class Session
{
    readonly Game game;
    public readonly Run Run;
    public readonly Save Data;
    public readonly Hero Hero=new();
    public Atlas World=>Run.World;
    public Bag Bag=>Hero.Bag;
    public Room Room=>World.Rooms[Data.Room];
    public Battle Battle=null!;
    public Landscape Land=null!;
    public Trial? Puzzle;
    public int Entry,Notice;
    public string Discovery="";
    public Action<Sound> Sfx=>game.Play;
    public Session(Game parent,Run run,Save? resume)
    {
        game=parent; Run=run;
        Data=resume??new(){Config=World.Config,Pack=run.Start.Copy()};
        Hero.Bag=Data.Pack;
        if(resume!=null)
        {
            Hero.Hp=Math.Clamp(Data.Health,1,Bag.MaxHp);
            Hero.Active=Data.Active; Hero.Revive=Data.Revive; Hero.Salves=Data.Salves; Hero.Kills=Data.Kills;
        }
        else Hero.Heal();
        Enter(Data.Room,"",resume==null?Terrain.Point(27,21):new(Data.X,Data.Y));
    }
    public void SaveNow()
    {
        if(Hero.Hp<=0) return;
        Data.Health=Hero.Hp; Data.Salves=Hero.Salves; Data.Revive=Hero.Revive;
        Data.Kills=Hero.Kills; Data.Active=Hero.Active; Data.X=Hero.Pos.X; Data.Y=Hero.Pos.Y;
        try {game.Storage.Write(game.Slot,Data); game.Slots[game.Slot]=Data;}
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
        { game.Notify("KUNDE INTE SPARA. KONTROLLERA DISKEN.",300); }
    }
    public void Enter(string id,string from,Vector2? location=null)
    {
        Data.Room=id;
        bool first=Data.Seen.Add(id);
        Room r=Room;
        Land=Builder.Build(r);
        ApplyTerrain();
        Vector2 center=Terrain.Point(Land.Tiles.W/2,Land.Tiles.H/2);
        var back=r.Doors.Find(x=>x.To==from);
        Vector2 pos=location??back?.Pos??center;
        if(location==null && back!=null)
        {
            Vector2 inward=Battle.Dir(center-pos);
            pos=Land.Tiles.Move(pos,inward*17);
            Hero.Face=inward==Vector2.Zero?Vector2.UnitY:inward;
        }
        Hero.Pos=Land.Tiles.Fits(pos)?pos:center; Hero.Invuln=75; Hero.Swing=Hero.Dash=Hero.Stride=0;
        Battle=new(Hero,Land.Tiles,Data.Config.Difficulty){Play=Sfx,Ignite=Ignite};
        Puzzle=null;
        if(r.Outside)
        {
            if(id==Atlas.Home || (!first && Data.Beacons.Contains(id))) Data.Anchor=id;
            if(id==Atlas.Home) Data.Beacons.Add(id);
            var foes=Atlas.Regions[r.Region].Enemies;
            for(int i=0;i<Land.Spawns.Count;i++)
                Battle.Spawn(r.Layer==1 && i%3==0?(r.Region+i+5)%16:foes[i%foes.Length],Land.Spawns[i]);
        }
        else if(!Bag.Has(r.Flag))
        {
            if(r.Task=="boss")
            {
                Battle.Spawn(17+r.Dungeon,Terrain.Point(13,6)); Sfx(Sound.Boss);
            }
            else if(r.Task=="fight")
            {
                var enemies=r.Cave?Atlas.Regions[r.Region].Enemies:Atlas.Vaults[r.Dungeon].Enemies;
                int count=r.Id.EndsWith(".H")?5:r.Cave?2+r.Layer:3+(r.Dungeon>5?1:0);
                for(int i=0;i<count;i++) Battle.Spawn(enemies[(i+r.Region)%enemies.Length],Land.Spawns[i]);
            }
            else if(r.Task!="") Puzzle=new(r);
        }
        Entry=110; Notice=0; game.Fade=13;
    }
    void ApplyTerrain()
    {
        if(!Room.Outside) return;
        var t=Land.Tiles;
        for(int i=0;i<t.Cells.Length;i++)
        {
            if(Room.Layer==1 && t.Cells[i]=='*' && (i%t.W%11==5 || i/t.W%9==4) && Bag.Has("lens")) t.Cells[i]='^';
            if(t.Cells[i]=='?' && Bag.Has("lens"))t.Cells[i]='^';
            if((t.Cells[i]=='~' || t.Cells[i]=='?') && Bag.Has(Atlas.Regions[Room.Region].Biome=="lava"?"frost":"tide")) t.Cells[i]='*';
            if(t.Cells[i]=='%' && Bag.Has("fist")) t.Cells[i]=':';
            if(Data.Paths.Count>0 && Data.Paths.Contains(FieldKey(i)))t.Cells[i]='.';
        }
    }
    public Site? Nearby()
    {
        Site? found=null;
        float range=26;
        foreach(var s in Builder.Sites(Room))
        {
            if(s is Check c && Data.Taken.Contains(c.Id) && c.Kind!="Samtal") continue;
            float d=Vector2.Distance(Hero.Pos,s.Pos);
            if(d<range){found=s; range=d;}
        }
        return found;
    }
    public string Prompt(Site site)
    {
        if(site is Door d)
        {
            if(d.Kind=="mirror") return Bag.Has("bell")?"VILA OCH BYT VÄRLD":"VILA VID FYREN";
            if(!d.Gate.Allows(Bag)) return "KRÄVER "+d.Gate.Missing(Bag);
            return World.Rooms[d.To].Label;
        }
        var c=(Check)site;
        if(c.Kind=="Samtal") return "TALA MED "+Atlas.Regions[Room.Region].Speaker;
        if(!c.Gate.Allows(Bag)) return c.Gate.Text.StartsWith('@')?"KLARA RUMMET":"KRÄVER "+c.Gate.Missing(Bag);
        return c.Kind switch{"Samtal"=>"TALA MED "+Atlas.Regions[Room.Region].Speaker,"Butik"=>"KÖP  /  5 KOPPAR","Fyr"=>"TA EMOT FYRENS GÅVA",_=>"UNDERSÖK"};
    }
    public void Interact(Site site)
    {
        if(site is Door d)
        {
            if(d.Kind=="mirror")
            {
                Hero.Heal(); Data.Beacons.Add(Room.Id); Data.Anchor=Room.Id;
                Sfx(Sound.Bell);
                if(!Bag.Has("bell"))
                {
                    game.Notify("SPARAT  /  HITTA KLOCKAN FÖR ATT BYTA VÄRLD");
                    SaveNow(); return;
                }
                Data.Beacons.Add(d.To); Data.Anchor=d.To;
            }
            if(!d.Gate.Allows(Bag))
            {
                Sfx(Sound.Denied);
                game.Say(World.Rooms[d.To].Label,"Du behöver "+d.Gate.Missing(Bag)+".","VERKTYG ANVÄNDS AUTOMATISKT VID PORTAR");
                return;
            }
            Sfx(Sound.Open);
            Enter(d.To,Data.Room);
            SaveNow();
            return;
        }
        var check=(Check)site;
        if(!check.Gate.Allows(Bag))
        {
            if(check.Kind=="Samtal")
            {
                string hint="UPPDRAG I EKOT";
                string gate=check.Gate.Text;
                if(gate.StartsWith('@'))
                {
                    Room target=World.Rooms[gate[1..]];
                    hint="INGÅNG I "+World.Rooms[Atlas.Field(target.Region,target.Layer)].Label;
                }
                game.Say(Atlas.Regions[Room.Region].Speaker,Atlas.Promises[Room.Region][1],hint);
            }
            else {game.Notify(Prompt(check)); Sfx(Sound.Denied);}
            return;
        }
        if(check.Kind=="Butik" && Bag["copper"]<5)
        {
            game.Notify("DU BEHÖVER 5 KOPPAR. JAGA FLER ODJUR."); Sfx(Sound.Denied); return;
        }
        bool fresh=Data.Taken.Add(check.Id);
        Item item=Catalog.Get(check.Item);
        string label=check.Item.StartsWith("key")?"Nyckel / "+Atlas.Vaults[Room.Dungeon].Name:Catalog.Name(check.Item);
        if(fresh)
        {
            if(check.Kind=="Butik") Bag.Add("copper",-5);
            Hero.Pickup(check.Item);
            ApplyTerrain();
            Sfx(Sound.Collect); Battle.Burst(check.Pos,item.Color,24);
            Discovery=check.Item; Notice=125;
            SaveNow();
        }
        if(check.Kind=="Samtal")
        {
            Region a=Atlas.Regions[Room.Region];
            game.Say(a.Speaker,Room.Layer==0?a.Story:a.Echo,fresh?"DU FICK  "+label:"H  VISAR ETT NÅBART MÅL");
        }
        else if(fresh && item.Kind!="loot")
            game.Say(label,item.Info,item.Kind=="active"?"Q / C  BYT     X  ANVÄND":"SPARAT");
    }
    public void Warp(string id)
    {
        if(!Data.Beacons.Contains(id)) return;
        Data.Anchor=id; Hero.Heal();
        Enter(id,"",Terrain.Point(27,20)); Sfx(Sound.Bell);
        game.Mode=Screen.Play; SaveNow();
    }
    public string Hint()
    {
        if(Puzzle!=null)return Puzzle.Hint;
        if(Data.Finished)return "Havet har fallit. Leta efter de sista gömmorna och fullborda dina löften.";
        if(Room.Task=="boss" && !Bag.Has(Room.Flag))
        {
            var b=Catalog.Foes[17+Room.Dungeon];
            return b.Info+" Svaghet är "+Catalog.Name(b.Weak)+".";
        }
        if(Room.Task=="fight" && !Bag.Has(Room.Flag))return "Besegra alla fiender för att öppna rummets kista.";
        var proof=Solver.Verify(World,Bag,Data.Taken);
        foreach(var sphere in proof.Spheres)
        {
            foreach(var id in sphere.Finds)
            {
                var c=World.Checks[id];
                if(Data.Taken.Contains(id) || !(Atlas.Tools.Contains(c.Item) || c.Item is "star" || c.Item=="shard" && Bag["shard"]<Data.Config.Shards || c.Item.StartsWith("key")))continue;
                var r=World.Rooms[c.Room];
                return "Sök efter "+c.Kind+" i "+r.Label+". "+(!r.Outside?"Ingång i "+World.Rooms[Atlas.Field(r.Region,r.Layer)].Label+".":"")+" Här finns något viktigt.";
            }
            foreach(string id in sphere.Tasks)
                if(World.Rooms[id].Task=="boss") return "Nå väktaren i "+World.Rooms[id].Label+".";
        }
        return "Ta dig till Sista fyren i Himmelspiren. Där väntar Lotsen.";
    }
    public void Update(Input input)
    {
        if(!Data.Finished)Data.Frames++;
        if(Entry>0) Entry--;
        if(Notice>0) Notice--;
        Battle.Tick(input);
        Fieldcraft(input);
        if(Hero.Hp<=0)
        {
            Sfx(Sound.Die); Data.Deaths++; Warp(Data.Anchor);
            game.Say("HAVET SLÄPPER TAGET","Du vaknar vid din fyr. Alla fynd och klarade rum är kvar.");return;
        }
        bool used=false;
        if(Puzzle!=null)
        {
            if(input.Hit(Input.H)){Puzzle=new Trial(Room); Battle.Shots.Clear();game.Notify("PUSSLET ÅTERSTÄLLT",55);}
            used=Puzzle.Update(Battle,input);
        }
        if(!Room.Outside && Room.Task!="" && !Bag.Has(Room.Flag) && (Puzzle?.Done??(Battle.Mobs.Count==0)))
        {
            Solver.Clear(Room,Bag); Puzzle=null; Sfx(Sound.Win);
            game.Notify("RUMMET ÄR KLART  /  HÄMTA BELÖNINGEN",100);
            if(Room.Task=="boss")
            {
                Hero.Heal(); Battle.Shots.Clear();
                if(Room.Id==Atlas.Final){ Data.Finished=true; game.Mode=Screen.End; }
                else game.Say("MINNE "+Bag["boss"]+" / 10",Atlas.Vaults[Room.Dungeon].Story,"TA GÅVAN VID ALTARET");
            }
            SaveNow(); return;
        }
        if(!used && (input.Hit(Input.E)||input.Hit(Input.Enter)) && Nearby() is Site site) Interact(site);
    }
}
