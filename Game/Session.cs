using System.Numerics;
namespace RandoQuest;

enum Screen { Title, Setup, Confirm, Opening, Play, Talk, Pack, Map, Pause, Guide, End, Options, Controls }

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
        Keys=Bindings.Load(store.Root);
        string audio=Path.Combine(store.Root,"sound.txt");
        if(!File.Exists(Path.Combine(store.Root,"controls.json")) && File.Exists(audio) && File.ReadAllText(audio).Split() is [var m,var e] && int.TryParse(m,out int music) && int.TryParse(e,out int effects))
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
            if(intro){Mode=Screen.Opening;OpeningFrame=0;}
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
    public int Entry,Age,TravelTicks;
    public bool RollConsumed;
    public const int CrossingLength=13;
    public Check? Prize;
    public Vector2 Focus;
    public const int RevealFrame=9;
    public const int MainItemHold=150;
    int LidDuration=>Prize?.Royal==true?RevealFrame+MainItemHold:19;
    public bool OpeningChest=>Prize?.Chest==true && Age<LidDuration;
    public bool Lifting=>Prize!=null && (Prize.Chest?Age>=RevealFrame && (OpeningChest || !Prize.Royal && game.Mode==Screen.Talk):Age<32);
    public Action<Sound> Sfx=>game.Play;
    public Session(Game parent,Run run,Save? resume)
    {
        game=parent; Run=run;
        Data=resume??new(){Config=World.Config,Pack=run.Start.Copy()};
        Hero.Bag=Data.Pack;
        if(Data.Quick is not {Length:3} || Data.Quick.Any(a=>a==null || a!="" && (!Catalog.Items.TryGetValue(a,out var item) || item.Kind!="active")))
            Data.Quick=new[]{"bow","",""};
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
        Data.Kills=Hero.Kills; Data.Active=Hero.Active;
        Vector2 position=Hero.Airborne?Hero.Origin:Hero.Pos;
        Data.X=position.X; Data.Y=position.Y;
        try {game.Storage.Write(game.Slot,Data); game.Slots[game.Slot]=Data;}
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
        { game.Notify("SAVE FAILED. CHECK DISK SPACE AND PERMISSIONS.",300); }
    }
    public void Enter(string id,string from,Vector2? location=null)
    {
        TravelTicks=0;
        Data.Room=id;
        bool first=Data.Seen.Add(id);
        Room r=Room;
        Land=Builder.Build(r);
        ApplyTerrain();
        if(r.Task=="current" && Bag.Has(r.Flag))
            for(int x=10;x<=16;x++)if(x!=13)Land.Tiles[x,7]='=';
        if(r.Task=="bridge")
        {
            if(Data.Taken.Contains(r.Checks[0].Id))Solver.Clear(r,Bag);
            if(Bag.Has(r.Flag))Causeway.Plans[r.Dungeon].Lower(Land.Tiles);
        }
        Vector2 center=Terrain.Point(Land.Tiles.W/2,Land.Tiles.H/2);
        var back=r.Doors.Find(x=>x.To==from);
        Vector2 pos=location??back?.Pos??center;
        if(location==null && back!=null)
        {
            Vector2 inward=Battle.Dir(center-pos);
            pos=Land.Route(back)?.Approach??Land.Tiles.Move(pos,inward*17);
            Hero.Face=inward==Vector2.Zero?Vector2.UnitY:inward;
        }
        foreach(var path in Land.Paths)
            if(path.Next(Land.Tiles) is Crossing span && Vector2.Distance(pos,path.Site.Pos)<15)pos=span.Start;
        var safe=Land.Tiles.Safe(pos);
        if(r.Task=="bridge" && !Bag.Has(r.Flag))
        {
            var bridge=Causeway.Plans[r.Dungeon];
            Vector2 island=Terrain.Point(bridge.X,bridge.Y);
            if(Math.Abs(safe.X-island.X)<25 && Math.Abs(safe.Y-island.Y)<25)safe=bridge.Release;
        }
        Hero.Arrive(safe);
        Focus=Hero.Pos;
        Battle=new(Hero,Land.Tiles,Data.Config.Difficulty){Play=Sfx,Field=UseField,Spans=Land.Paths.SelectMany(p=>p.Spans).ToArray()};
        Puzzle=null;
        if(r.Outside)
        {
            if(id==Atlas.Home || (!first && Data.Beacons.Contains(id))) Data.Anchor=id;
            if(id==Atlas.Home) Data.Beacons.Add(id);
            var foes=Atlas.Regions[r.Region].Enemies;
            Battle.Trail=true;
            int cleared=Data.Patrols.GetValueOrDefault(id);
            for(int i=0;i<Land.Spawns.Count;i++)
                if((cleared&(1<<i))==0)
                    Battle.Spawn(r.Layer==1 && i%3==0?(r.Region+i+5)%16:foes[i%foes.Length],Land.Spawns[i]).Post=i;
        }
        else if(!Bag.Has(r.Flag))
        {
            if(r.Task=="boss")
            {
                Battle.Spawn(17+r.Dungeon,center-new Vector2(0,16)); Sfx(Sound.Boss);
            }
            else if(r.Task=="fight")
            {
                var enemies=r.Cave?Atlas.Regions[r.Region].Enemies:Atlas.Vaults[r.Dungeon].Enemies;
                int count=r.Id.EndsWith(".H")?5:r.Cave?2+r.Layer:3+(r.Dungeon>5?1:0);
                for(int i=0;i<count;i++) Battle.Spawn(enemies[(i+r.Region)%enemies.Length],Land.Spawns[i]);
            }
            else if(r.Task!="") ResetTrial();
        }
        Entry=110; Age=0; Prize=null;game.Fade=13;
    }
    void ResetTrial()
    {
        Puzzle=new(Room);
        Battle.Spans=Land.Paths.SelectMany(p=>p.Spans).ToArray();
        Puzzle.Prepare(Battle);
        Land.Tiles.Block=Puzzle.Push?Puzzle.Block:null;
        Hero.Pos=Land.Tiles.Safe(Hero.Pos);
        Hero.Carry=false;
        Battle.Shots.Clear();
    }
    public Site? Nearby()
    {
        Site? found=null;
        float range=26;
        foreach(var s in Builder.Sites(Room))
        {
            if(s is Check c && (Data.Taken.Contains(c.Id) && c.Kind!="Villager" || c.Kind=="Beacon" && !Bag.Has(Room.Flag)))continue;
            float d=Vector2.Distance(Hero.Pos,s.Pos);
            if(d>=range || Land.Route(s)!=null && d>14 || !Land.Tiles.Clear(Hero.Pos,s.Pos,1,Travel.Reach))continue;
            found=s;range=d;
        }
        return found;
    }
    public string Prompt(Site site)
    {
        if(Land.Route(site)?.Next(Land.Tiles) is Crossing span)return span.Shape.Hint;
        if(site is Door d)
        {
            if(d.Kind=="mirror")return !Bag.Has("bell")?"REST AT BEACON":
                Hero.Active=="bell"?"REST    {Use}  RING DUSK BELL TO CROSS":"REST    {Bag}  EQUIP DUSK BELL TO CROSS";
            if(d.Kind=="sluice")return Accessible(d)?"TAKE RETURN SHAFT TO "+World.Rooms[d.To].Label:"LOWER THE BRIDGE IN D";
            if(d.Kind=="lift")return Accessible(d)?"RIDE LIFT TO "+World.Rooms[d.To].Label:"LIFT  /  RESTORE POWER IN G";
            if(!Accessible(d)) return "REQUIRES "+d.Gate.Missing(Bag);
            return World.Rooms[d.To].Label;
        }
        var c=(Check)site;
        if(c.Kind=="Villager") return "TALK TO "+Atlas.Regions[Room.Region].Speaker;
        if(!Accessible(c)) return c.Gate.Text.StartsWith('@')?"CLEAR THE ROOM":"REQUIRES "+c.Gate.Missing(Bag);
        return c.Kind switch{"Villager"=>"TALK TO "+Atlas.Regions[Room.Region].Speaker,"Shop"=>"BUY  /  5 COPPER","Lookout"=>"TAKE "+Catalog.Name(c.Item),_=>c.Royal?"OPEN ROYAL CHEST":"OPEN CHEST"};
    }
    public void Interact(Site site)
    {
        if(OpeningChest || TravelTicks>0)return;
        if(Land.Route(site) is Passage path && (path.Next(Land.Tiles)!=null || Vector2.Distance(Hero.Pos,site.Pos)>14))
        {
            game.Notify(path.Next(Land.Tiles)?.Shape.Hint??"GET CLOSER",90);Sfx(Sound.Denied);
            return;
        }
        if(site is Door d)
        {
            if(d.Kind=="mirror")
            {
                Hero.Heal(); Data.Beacons.Add(Room.Id); Data.Anchor=Room.Id;
                Data.Patrols.Clear();
                Battle.DefeatedPosts=0;
                Sfx(Sound.Bell);
                game.Notify(Bag.Has("bell")?"SAVED  /  EQUIP THE DUSK BELL AND PRESS {Use} HERE":"SAVED  /  FIND THE BELL TO SWITCH WORLDS");
                SaveNow();return;
            }
            if(!Accessible(d))
            {
                Sfx(Sound.Denied);
                game.Say(World.Rooms[d.To].Label,"You need "+d.Gate.Missing(Bag)+".","{Hint}  BEACON HINT");
                return;
            }
            Through(d.To,d);
            return;
        }
        var check=(Check)site;
        if(!Accessible(check))
        {
            if(check.Kind=="Villager")
            {
                string hint="ECHO QUEST";
                string gate=check.Gate.Text;
                if(gate.StartsWith('@'))
                {
                    Room target=World.Rooms[gate[1..]];
                    hint="ENTRANCE IN "+World.Rooms[Atlas.Field(target.Region,target.Layer)].Label;
                }
                game.Say(Atlas.Regions[Room.Region].Speaker,Atlas.Promises[Room.Region][1],hint);
            }
            else {game.Notify(Prompt(check)); Sfx(Sound.Denied);}
            return;
        }
        if(check.Kind=="Shop" && Bag["copper"]<5)
        {
            game.Notify("YOU NEED 5 COPPER. HUNT MORE CREATURES."); Sfx(Sound.Denied); return;
        }
        bool fresh=Data.Taken.Add(check.Id);
        Item item=Catalog.Get(check.Item);
        string label=Catalog.Name(check.Item);
        if(fresh)
        {
            if(check.Kind=="Shop") Bag.Add("copper",-5);
            Hero.Pickup(check.Item);
            ApplyTerrain();
            Prize=check;Age=0;
            SaveNow();
            if(check.Chest)
            {
                Hero.Velocity=Vector2.Zero;
                Hero.Stride=Hero.Swing=Hero.Buffer=Hero.RollBuffer=Hero.Cast=0;
                game.ToastTime=0;
                Sfx(Sound.Chest);
                return;
            }
            Sfx(Sound.Collect); Battle.Burst(check.Pos,item.Color,18);
        }
        if(check.Kind=="Villager")
        {
            Region a=Atlas.Regions[Room.Region];
            game.Say(a.Speaker,Room.Layer==0?a.Story:a.Echo,fresh?"RECEIVED   "+label:"{Hint}  SHOW A REACHABLE GOAL");
        }
        else if(fresh && item.Kind!="loot")
            game.Say(label,item.Info,item.Kind=="active"?"{Previous} / {Next}  SWITCH     {Use}  USE":"SAVED");
    }
    public void OpenLid()
    {
        var check=Prize!;
        bool royal=check.Royal;
        if(++Age==RevealFrame)Sfx(royal?Sound.Treasure:Sound.Collect);
        if(Age!=LidDuration)return;
        var item=Catalog.Get(check.Item);
        Battle.Burst(check.Pos,item.Color,royal?18:9,.6f);
        if(item.Kind=="loot")return;
        string label=check.Item.StartsWith("key")?"Key / "+Atlas.Vaults[Room.Dungeon].Name:item.Name;
        game.Say(label,item.Info,item.Kind=="active"?"{Previous} / {Next}  SWITCH     {Use}  USE":"SAVED");
    }
    void Through(string id,Door? door,Vector2? location=null)
    {
        game.Depart(this,door);
        string from=Room.Id;
        Enter(id,door==null?"":from,location);
        TravelTicks=CrossingLength;
        game.Fade=game.ToastTime=0;
        Battle.WaitForRelease=door?.Kind=="mirror";
        SaveNow();
    }
    public void Warp(string id)
    {
        if(!Data.Beacons.Contains(id)) return;
        Data.Anchor=id; Hero.Heal();
        game.Mode=Screen.Play;
        Through(id,null,Terrain.Point(27,20));
    }
    public string Hint()
    {
        if(Puzzle!=null)return Puzzle.Hint;
        if(Data.Finished)return "The sea has fallen. Find the last caches and keep your promises.";
        if(Room.Task=="boss" && !Bag.Has(Room.Flag))
        {
            var b=Catalog.Foes[17+Room.Dungeon];
            var guardian=Battle.Mobs.Find(m=>m.Boss);
            string move=guardian==null?"":Battle.Counter(guardian);
            if(move!="" && move!="tide")return b.Info+" Use "+Catalog.Name(move)+" against this ward.";
            return b.Info+" Evade the charge or volley, then strike the gold side. Weak to "+Catalog.Name(b.Weak)+".";
        }
        if(Room.Task=="fight" && !Bag.Has(Room.Flag))return "Defeat every enemy in the room to unlock the chest.";
        var proof=Solver.Verify(World,Bag,Data.Taken);
        foreach(var sphere in proof.Spheres)
        {
            foreach(var id in sphere.Finds)
            {
                var c=World.Checks[id];
                if(Data.Taken.Contains(id) || !(Atlas.Tools.Contains(c.Item) || c.Item is "star" || c.Item=="shard" && Bag["shard"]<Data.Config.Shards || c.Item.StartsWith("key")))continue;
                var r=World.Rooms[c.Room];
                return "Look for the "+c.Kind.ToLowerInvariant()+" in "+r.Label+". "+(!r.Outside?"Entrance in "+World.Rooms[Atlas.Field(r.Region,r.Layer)].Label+". ":"")+"Something important awaits.";
            }
            foreach(string id in sphere.Tasks)
                if(World.Rooms[id].Task=="boss") return "Reach the guardian in "+World.Rooms[id].Label+".";
        }
        return "Reach the Last Beacon in Skyspire. The Ferryman awaits.";
    }
    public void Update(Input input)
    {
        if(!Data.Finished)Data.Frames++;
        if(Entry>0) Entry--;
        if(Prize!=null && ++Age>=70)Prize=null;
        if(Hero.Hp<=0)
        {
            if(Hero.Fall++==0)Sfx(Sound.Die);
            if(Hero.Fall<48)return;
            Data.Deaths++;Warp(Data.Anchor);
            game.Say("THE SEA LETS GO","You wake at your beacon. You keep all your finds and cleared rooms.");return;
        }
        bool action=input.Hit(Act.Roll) && !Hero.Airborne && Hero.Hurt==0;
        bool operate=action && Puzzle?.AtControl(Hero.Pos)==true;
        var site=action && !operate?Nearby():null;
        if(operate || site!=null)
        {
            Hero.Roll=0;
            RollConsumed=true;
        }
        Battle.Tick(input,RollConsumed);
        if(Battle.Frozen)return;
        if(Battle.DefeatedPosts!=0)
        {
            Data.Patrols[Room.Id]=Battle.DefeatedPosts|Data.Patrols.GetValueOrDefault(Room.Id);
            Battle.DefeatedPosts=0;
        }
        Vector2 look=Hero.Airborne?Hero.Pos:Hero.Pos+Hero.Velocity*4;
        Focus=Vector2.Lerp(Focus,look,Hero.Airborne || Hero.Roll>0?.39f:.24f);
        if(Vector2.DistanceSquared(Focus,look)<.09f)Focus=look;
        Fieldcraft();
        if(Hero.Hp<=0)return;
        if(Battle.Used=="bell" && Nearby() is Door {Kind:"mirror"} mirror)
        {
            Hero.Heal();
            Data.Beacons.Add(Room.Id);Data.Beacons.Add(mirror.To);Data.Anchor=mirror.To;
            Through(mirror.To,mirror,Terrain.Point(27,20));return;
        }
        bool used=false;
        if(Puzzle!=null)
        {
            if(input.Hit(Act.Hint)){ResetTrial();game.Notify("PUZZLE RESET",55);}
            used=Puzzle.Update(Battle,operate);
        }
        if(!Room.Outside && Room.Task!="" && !Bag.Has(Room.Flag) && (Puzzle?.Done??(Battle.Mobs.Count==0)))
        {
            Solver.Clear(Room,Bag); Puzzle=null; Land.Tiles.Block=null; Sfx(Sound.Win);
            game.Notify(Room.Task=="bridge"?"BRIDGE DOWN  /  RETURN SHAFT OPEN":Room.Id.EndsWith(".G")?"LIFT RESTORED  /  RETURN ROUTE TO A":"ROOM CLEAR  /  CLAIM YOUR REWARD",100);
            if(Room.Task=="boss")
            {
                Hero.Heal(); Battle.Shots.Clear();
                if(Room.Checks.Count!=0)Battle.Burst(Room.Checks[0].Pos,Canvas.Gold,30);
                if(Room.Id==Atlas.Final){ Data.Finished=true; game.Mode=Screen.End; }
                else game.Say("MEMORY "+Bag["boss"]+" / 10",Atlas.Vaults[Room.Dungeon].Story,"OPEN THE CHEST");
            }
            SaveNow(); return;
        }
        if(!Hero.Airborne && Hero.Roll==0 && !used && site!=null && Hero.Hurt==0) Interact(site);
    }
}
