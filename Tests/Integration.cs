using System.Numerics;
using static RandoQuest.Input;
namespace RandoQuest;

static partial class Checks
{
    static Input Key(int key) => new(){Pressed={key}};
    public static void EnglishStart(Game game)
    {
        Expect(game.Mode==Screen.Title && game.TitleLabels().SequenceEqual(new[]{"STANDARD CAMPAIGN","NEW SEED","HOW TO PLAY","SETTINGS","QUIT"}),"English title");
        game.Tick(Key(Enter));
        Expect(game.Mode==Screen.Setup && Game.SetupNames[game.Choice]=="BEGIN JOURNEY","English setup");
        game.Tick(Key(Enter));
        Expect(game.Mode==Screen.Opening && game.OpeningFrame==0,"Start cinematic");
        for(int i=0;i<80;i++)game.Tick(new());
        Expect(game.Live!.Data.Frames==0 && game.Live.Battle.Clock==0,"Campaign advanced during intro");
        game.Tick(Key(Enter));
        Expect(game.Mode==Screen.Play && game.Live?.Room.Name=="Wickfield" && Atlas.Regions[5].Story.StartsWith("Nerelle,"),"English village");
        Expect(Catalog.Name("bow")=="Star Bow" && Catalog.Foes[0].Name=="Briar Beetle" && Atlas.Vaults[0].Name=="Bellroot" &&
            Atlas.Promises[0][1].StartsWith("My compass"),"English campaign data");
        Console.WriteLine(Program.Build+" title, setup, intro and campaign data OK.");
    }
    public static void Integration()
    {
        string path=Directory.CreateTempSubdirectory("rq-check-").FullName;
        try
        {
            Store store=new(path);
            Game game=new(store);
            TestPan(new Store(Path.Combine(path,"travel")));
            TreasureCheck(new Store(Path.Combine(path,"loot")));
            SharedAction(new Store(Path.Combine(path,"action")));
            BindingChecks(new Store(Path.Combine(path,"preferences")));
            var timed=new Game(store){Slot=1};
            timed.Start(new());
            var openingSounds=new List<Sound>();
            timed.Emit=openingSounds.Add;
            for(int i=1;i<Game.OpeningLength;i++)timed.Tick(new());
            Expect(timed.Mode==Screen.Opening && Game.OpeningLength==1080,"Opening should last 18 seconds");
            Expect(openingSounds.SequenceEqual(new[]{Sound.Bell,Sound.Chain,Sound.Splash,Sound.Collect}),"Opening cues must play once");
            timed.Tick(new());
            Expect(timed.Mode==Screen.Play && timed.Live!.Data.Frames==0,"Opening handoff");
            var loaded=new Game(store){Slot=1};
            loaded.Tick(Key(Enter));Expect(loaded.Mode==Screen.Play,"Opening repeated on resume");
            EnglishStart(game);
            var s=game.Live!;
            var p=s.Hero;
            float x=p.Pos.X;
            game.Tick(Key(Left));Expect(p.Pos.X<x,"Movement");
            var gate=s.Room.Doors.Single(d=>d.To=="s6");
            s.Interact(gate);
            Expect(!s.Accessible(gate) && s.Room.Id==Atlas.Home,"Gate accepted missing item");
            var check=s.Room.Checks.First(c=>c.Kind=="Villager");
            p.Arrive(check.Pos+new Vector2(0,16));
            game.Tick(new(){Held={D},Pressed={E}});
            Expect(p.Roll==0 && p.RollBuffer==0 && game.Mode==Screen.Talk,"Moving action must talk at a villager");
            Expect(s.Data.Taken.Contains(check.Id) && p.Bag.Has(check.Item),"Pickup");
            int count=p.Bag[check.Item];s.Interact(check);Expect(count==p.Bag[check.Item],"Double pickup");
            DialogueCheck(game);
            p.Pickup("hook");p.Active="hook";
            s.Battle.Mobs.Clear();
            var span=s.Land.Route(gate)!.Spans.Single();
            p.Arrive(span.Start);p.Face=-span.Direction;
            s.Interact(gate);
            Expect(s.Room.Id==Atlas.Home && !s.Accessible(gate),"Passive grapple");
            game.Tick(Key(X));
            for(int i=0;i<36;i++)game.Tick(new());
            Expect(!s.Accessible(gate) && p.Pos==span.Start,"Off-target grapple");
            p.Face=span.Direction;game.Tick(Key(X));
            Expect(s.Battle.Shots.Any(b=>b.Kind=="hook") && p.Pos==span.Start,"Chain launch");
            while(s.Battle.Shots.Count>0 && p.Pull==0)game.Tick(new());
            Expect(p.Pull>0 && p.Pos==span.Start,"Chain failed to latch");
            game.Tick(new());s.SaveNow();
            Expect(p.Pos!=span.End && p.Pos!=span.Start && store.Load(0)!.X==span.Start.X,"Mid-flight save");
            for(int i=0;i<32;i++)game.Tick(new());
            Expect(s.Accessible(gate) && Vector2.Distance(p.Pos,span.End)<1,"Chain landing");
            game.Tick(Key(E));
            Expect(s.Room.Id=="s6","Alternative route");
            FinishTravel(game);
            s.Interact(s.Room.Doors.First(d=>d.Kind=="mirror"));
            Expect(s.Data.Beacons.Contains("s6"),"Beacon");
            p.Pickup("bell");p.Active="bell";p.Cooldown=0;
            p.Arrive(Terrain.Point(27,20));
            game.Tick(Key(E));
            Expect(s.Room.Id=="s6" && p.Hp==p.Bag.MaxHp,"Rest without crossing");
            game.Tick(Key(X));
            Expect(s.Room.Id=="e6","Echo");
            for(int i=0;i<100;i++)game.Tick(new(){Held={X}});
            Expect(s.Room.Id=="e6" && s.Battle.Used=="" && s.Hero.Cooldown==0,"Held bell crossed twice");
            p.Active="hook"; p.Hp=3; s.SaveNow();
            var load=store.Load(0)!;
            var persisted=new Game(store);persisted.Start(load.Config,store.Load(0));
            persisted.Live!.Enter(Atlas.Home,"",span.Start);
            Expect(persisted.Live.Accessible(gate) && persisted.Live.Land.Tiles.Clear(span.Start,span.End,5,Travel.Foot),"Bridge lost on load");
            var resume=new Game(store);resume.Start(load.Config,load);
            var t=resume.Live!;
            Expect(t.Room.Id=="e6" && t.Hero.Hp==3 && t.Hero.Active=="hook" && t.Hero.Pos==p.Pos &&
                t.Data.Anchor==s.Data.Anchor && t.Data.Frames==s.Data.Frames && t.Data.Taken.SetEquals(s.Data.Taken)
                && t.Data.Beacons.SetEquals(s.Data.Beacons) && t.Run.Spoiler()==s.Run.Spoiler(),"Resume");
            t.Battle.Mobs.Clear();
            t.Hero.Pos=Terrain.Point(27,19);
            t.Hero.Face=Vector2.UnitX;
            t.Land.Tiles[28,19]='~';
            t.Land.Tiles[29,19]='.';
            resume.Tick(Key(X));for(int i=0;i<36;i++)resume.Tick(new());
            Expect(t.Hero.Pos==Terrain.Point(27,19),"Grapple without anchor");
            t.Hero.Pickup("fire");t.Hero.Active="fire";t.Hero.Cooldown=0;
            t.Hero.Pos=Terrain.Point(27,19);t.Land.Tiles[28,19]='T';
            resume.Tick(Key(X));for(int i=0;i<5;i++)resume.Tick(new());
            Expect(t.Land.Tiles[28,19]=='.',"Burn thicket");
            t.Hero.Pickup("bomb");t.Hero.Active="bomb";t.Hero.Cooldown=0;
            t.Land.Tiles[29,19]='%';t.Land.Tiles[28,18]='#';
            resume.Tick(Key(X));for(int i=0;i<36;i++)resume.Tick(new());
            Expect(t.Land.Tiles[29,19]=='.' && t.Land.Tiles[28,18]=='#',"Crack rock");
            t.Hero.Pickup("fist");t.Hero.Active="fist";t.Hero.Cooldown=0;
            t.Land.Tiles[28,19]='%';
            resume.Tick(Key(X));
            Expect(t.Hero.Carry && t.Land.Tiles[28,19]=='.',"Lift boulder");
            resume.Tick(Key(C));
            Expect(t.Hero.Carry && t.Hero.Active=="fist","Tool change while lifting a boulder");
            for(int i=0;i<32;i++)resume.Tick(new(){Held={X}});
            Expect(t.Hero.Carry,"Unintended throw");
            resume.Tick(Key(X));
            Expect(!t.Hero.Carry && t.Battle.Shots.Any(b=>b.Kind=="fist"),"Throw boulder");
            t.Hero.Hp=0;resume.Tick(new());
            Expect(t.Hero.Fall==1,"Defeat animation");
            for(int i=1;i<Session.DeathLength-1;i++)
            {
                resume.LoseFocus();
                resume.Tick(new(){Pressed={Enter,Esc,M,X,Tab},Held={D,E,Space}});
            }
            Expect(resume.Mode==Screen.Play && t.Hero.Hp==0 && t.Data.Deaths==0 && t.Hero.Fall==Session.DeathLength-1,"Death animation skipped");
            resume.Tick(Key(Enter));
            Expect(t.Hero.Hp==t.Bag.MaxHp && t.Data.Deaths==1 && t.Room.Id==t.Data.Anchor,"Checkpoint");
            File.WriteAllText(store.Slot(0),"partial");
            Expect(store.Load(0)?.Room=="e6","Backup");
            var legacy=new Save{Version=1,Config=new("LYKTA"),Pack=p.Bag.Copy(),Taken=new(){"s5/Samtal","s1/Gömma","c0.1/Djup","d3.I/Fyr"}};
            store.Write(2,legacy);
            var upgraded=store.Load(2)!;
            Expect(upgraded.Version==2 && upgraded.Taken.SetEquals(new[]{"s5/Villager","s1/Cache","c0.1/Depths","d3.I/Beacon"}),"Save migration");
            var migrant=new Game(store){Slot=2};
            Expect(migrant.TitleLabels()[0]=="CONTINUE","English continue");
            migrant.Tick(Key(Enter));
            Expect(migrant.Live?.Data.Config.Seed=="LYKTA" && migrant.Live.Room.Name=="Wickfield" &&
                migrant.Live.Run.Spoiler().Contains("Wickfield / DAY -> Bellroot"),"English world with original seed");
            PatrolCheck(new Store(Path.Combine(path,"patrol")));
            MusicCheck(new Store(Path.Combine(path,"music")));
            Presentation(new Store(Path.Combine(path,"presentation")));
            Presentation(new Store(Path.Combine(path,"shuffled-houses")),settings:new("SVALA",Entrances:true));
            var mixer=new Mixer(game,false);
            var pcm=new short[16000];
            for(int i=0;i<mixer.Scores;i++)
            {
                for(int burst=0;burst<3;burst++)mixer.Fill(pcm,i);
                Expect(pcm.Max()>200,"No music "+i);
            }
            var ambient=new Mixer(game,false);
            game.Music=0;
            var samples=new HashSet<int>();
            foreach(string id in new[]{"s6","s1","s10","d7.A","d9.A"})
            {
                s.Enter(id,"");
                ambient.Fill(pcm,ambient.Theme());
                int energy=pcm.Sum(x=>Math.Abs((int)x));
                Expect(energy>0 && samples.Add(energy),"Missing area bed "+id);
            }
            game.Mode=Screen.Play;
            var isolated=new Game(new Store(Path.Combine(path,"audio"))){Music=0};
            foreach(Sound sound in Enum.GetValues<Sound>())
            {
                var player=new Mixer(isolated,false);
                player.Fx(sound);player.Fill(pcm,1);Expect(pcm.Max()>0,"Silence "+sound);
            }
            game.Effects=0;mixer.Fill(pcm,2);
            Expect(pcm.All(k=>k==0),"Audio mute");
            Console.WriteLine("Menu, item, gates, mirror, checkpoint, backup, load and mixer OK.");
        }
        finally{Directory.Delete(path,true);}
        var terrain=new Terrain(27,15);
        Array.Fill(terrain.Cells,'.');
        for(int y=0;y<15;y++)terrain[21,y]='#';
        Expect(terrain.Move(new(260,120),new(150,0)).X<336,"Wall penetration");
        foreach(int key in new[]{Space,X})
        {
            var p=new Hero{Pos=new(216,120)};
            p.Bag.Add("bow");p.Heal();
            var battle=new Battle(p,terrain,1);
            battle.Spawn(0,p.Pos+new Vector2(0,key==Space?18:72));
            var hold=new Input{Held={key}};
            for(int i=0;i<260;i++)battle.Tick(hold);
            Expect(battle.Mobs.Count==0 && p.Kills==1,"Weapon "+key);
            battle.Damage(3,p.Pos);
            int after=p.Hp;battle.Damage(3,p.Pos);
            Expect(after<p.Bag.MaxHp && p.Hp==after,"Hit immunity");
        }
        var rule=new Rule("fist+hook/tide+key2:2+@d0.I+shard:8");
        var stock=new Bag();
        foreach(string key in new[]{"fist","hook","key2","@d0.I"})stock.Add(key);
        stock.Add("shard",8);Expect(!rule.Allows(stock),"Key counter");stock.Add("key2");
        Expect(rule.Allows(stock),"Combined requirements");
        var a=new Run(new("FIXED",Items:false,Keys:false,Bosses:false));
        var b=new Run(new("OTHER",Items:false,Keys:false,Bosses:false));
        Expect(a.World.Checks.Values.Select(c=>c.Item).SequenceEqual(b.World.Checks.Values.Select(c=>c.Item)),"Fixed item mode");
        var world=a.World;
        foreach(var c in world.Checks.Values)if(c.Item=="bell")c.Item="fruit";
        world.Rooms["e5"].Checks[0].Item="bell";
        Expect(!Solver.Verify(world,a.Start).Won,"Self-locked bell must fail");
        Console.WriteLine("Combat, combined requirements, fixed mode and deliberate circular dependency OK.");
    }
    static void SharedAction(Store store)
    {
        Game game=new(store);
        game.Start(new(),intro:false);
        var s=game.Live!;
        var hero=s.Hero;
        var villager=s.Room.Checks.First(c=>c.Kind=="Villager");
        Array.Fill(s.Land.Tiles.Cells,'.');
        s.Battle.Mobs.Clear();
        hero.Arrive(villager.Pos-new Vector2(32,0));
        game.Tick(new(){Held={D,E},Pressed={E}});
        for(int i=0;i<12;i++)game.Tick(new(){Held={D,E}});
        Expect(s.Nearby()==villager && !s.Data.Taken.Contains(villager.Id) && hero.Roll>0,"Held roll acted on a villager");
        game.Tick(new(){Held={D}});
        game.Tick(new(){Held={D,E},Pressed={E}});
        Expect(s.Data.Taken.Contains(villager.Id) && hero.Roll==0 && game.Mode==Screen.Talk,"Repress while rolling did not interact");
        game.Tick(Key(Esc));
        hero.Arrive(Terrain.Point(15,9));hero.Rest=0;
        game.Tick(new(){Held={D,E},Pressed={E}});
        int rolls=1;
        for(int i=0;i<120;i++)
        {
            game.Tick(new(){Held={D,E}});
            if(hero.Roll==Hero.RollLength)rolls++;
        }
        Expect(rolls==3 && !s.Data.Beacons.Contains("s6"),"Held roll did not repeat on cooldown");
    }
    static void DialogueCheck(Game game)
    {
        var sounds=new List<Sound>();
        game.Emit=sounds.Add;
        Expect(game.TalkShown==0,"Dialogue starts with hidden text");
        for(int i=0;i<60;i++)
        {
            int before=game.TalkShown;
            int heard=sounds.Count;
            game.Tick(new());
            Expect(game.TalkShown-before is 0 or 1,"Dialogue skipped a character");
            bool spoken=game.TalkShown>before && char.IsLetterOrDigit(game.Speech[before]);
            Expect(sounds.Count==heard+(spoken?1:0) && (!spoken || sounds[^1]==Sound.Speech),"Speech cue is out of sync");
        }
        Expect(game.TalkShown>1 && sounds.Count>1,"Villager should speak");
        game.Tick(Key(Enter));
        Expect(game.Mode==Screen.Talk && game.TalkShown==game.Speech.Length,"Confirm should reveal the remaining line");
        int voices=sounds.Count(s=>s==Sound.Speech);
        game.Tick(new(){Held={Enter}});
        Expect(game.Mode==Screen.Talk && sounds.Count(s=>s==Sound.Speech)==voices,"Revealed dialogue should remain silent");
        game.Tick(Key(Enter));
        Expect(game.Mode==Screen.Play,"Confirm should close complete dialogue");
        game.Emit=null;
    }
    static void FinishTravel(Game game)
    {
        Expect(game.Live!.TravelTicks==Session.CrossingLength,"Missing room transition");
        for(int i=0;i<Session.CrossingLength;i++)game.Tick(new());
        Expect(game.Live.TravelTicks==0,"Incomplete transition");
    }
    static void TestPan(Store store,string? path=null)
    {
        var game=new Game(store);
        var c=new Canvas();
        game.Start(new(),intro:false);
        var s=game.Live!;
        var p=s.Hero;
        var sounds=new List<Sound>();
        game.Emit=sounds.Add;
        p.Bag=s.Data.Pack=s.Run.Proof.Inventory.Copy();
        p.Heal();
        int entries=0;
        var rendered=new HashSet<string>();
        foreach(var room in s.World.Rooms.Values)
        {
            foreach(var d in room.Doors)
            {
                s.Enter(d.To,room.Id);
                var t=s.Land.Tiles;
                Vector2[] axes={Vector2.UnitX,-Vector2.UnitX,Vector2.UnitY,-Vector2.UnitY};
                Expect(t.Fits(p.Pos) && axes.Any(v=>t.Clear(p.Pos,p.Pos+v*8,5,Travel.Foot)),"No exit at "+room.Id+" to "+d.To);
                entries++;
            }
        }
        foreach(string area in new[]{Atlas.Home,"d0.A","d1.D","d0.C","d1.A","c5.0","d6.F"})
        foreach(var door in s.World.Rooms[area].Doors.Where(d=>d.Kind!="mirror"))
        {
            s.Enter(area,"",door.Pos);
            foreach(var span in s.Land.Route(door)?.Spans??new())
                foreach(var tile in span.Tiles)s.Land.Tiles[(int)tile.X>>4,(int)tile.Y>>4]=span.Result;
            p.Arrive(door.Pos);s.Focus=p.Pos;
            game.Fade=0;game.Draw(c);
            sounds.Clear();
            game.Tick(Key(E));
            Expect(s.Room.Id==door.To && s.TravelTicks==Session.CrossingLength,"Departure "+area+" "+door.To);
            bool capture=rendered.Add(door.Kind);
            var position=p.Pos;
            var frames=new HashSet<int>();
            string name=door.Kind;
            for(int k=0;k<Session.CrossingLength;k++)
            {
                game.Draw(c);
                if(capture && path!=null && k%3==0)c.Dump(Path.Combine(path,name+k+".ppm"));
                HashCode sample=new();
                for(int j=Canvas.Hud*Canvas.Width;j<c.Pixels.Length;j+=37)sample.Add(c.Pixels[j]);
                frames.Add(sample.ToHashCode());
                game.Tick(new(){Held={Right,Space},Pressed={E,X}});
                Expect(s.Room.Id==door.To && s.Battle.Clock==0 && p.Pos==position && p.Roll==0 && p.Swing==0,"Input leak "+name);
            }
            Expect(frames.Count>=10 && s.TravelTicks==0 && s.Land.Tiles.Fits(p.Pos),"Transition frames "+name);
            Expect(sounds.Count(a=>a is Sound.Door or Sound.Road or Sound.Hoist or Sound.Passage)==1,"Door sound "+name);
            game.Tick(new(){Held={E}});
            Expect(s.Room.Id==door.To && s.Battle.Clock==1,"Held action re-entered "+door.To);
        }
        Console.WriteLine(entries+" safe arrivals, animated doors, input isolation and travel cues OK.");
    }
    static void PatrolCheck(Store store)
    {
        Game game=new(store);
        game.Start(new(),intro:false);
        var s=game.Live!;
        var first=s.Battle.Mobs[0];
        int total=s.Battle.Mobs.Count;
        first.Stun=60;
        s.Battle.Shots.Add(new(first.Pos,Vector2.UnitX,2,100,"bow",false));
        game.Tick(new());
        s.SaveNow();
        Game again=new(store);
        again.Tick(Key(Enter));
        var world=again.Live!;
        Expect(world.Battle.Mobs.Count==total-1 && world.Battle.Mobs.All(m=>m.Post!=first.Post),"Road repopulated on load");
        world.Enter("s1","");
        world.Enter(Atlas.Home,"");
        Expect(world.Battle.Mobs.Count==total-1,"Re-entry revived a patrol");
        world.Interact(world.Room.Doors.First(d=>d.Kind=="mirror"));
        world.Enter(Atlas.Home,"");
        Expect(world.Battle.Mobs.Count==total,"Rest should renew hunting grounds");
        Console.WriteLine("Patrol clearance, return, resume and rest OK.");
    }
    public static void Replay(Settings options)
    {
        string temp=Directory.CreateTempSubdirectory("rq-pilot-").FullName;
        try
        {
            var game=new Game(new Store(temp));
            game.Start(options);
            new Pilot(game).Play();
            var data=game.Storage.Load(0)!;
            Expect(data.Finished && data.Taken.Count==game.Live!.World.Checks.Count && data.Pack["boss"]==10 && data.Pack.Has("@"+Atlas.Final),"Victory save");
        }
        finally{Directory.Delete(temp,true);}
    }
}
