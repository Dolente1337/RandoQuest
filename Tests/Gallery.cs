namespace RandoQuest;

static partial class Checks
{
    public static void Gallery(string path)
    {
        Directory.CreateDirectory(path);
        Portraits(path);
        Canvas.WriteIcon(Path.Combine(path,"RandoQuest.ico"));
        string temporary=Directory.CreateTempSubdirectory("rq-gallery-").FullName;
        try
        {
            TreasureCheck(new Store(Path.Combine(temporary,"loot")),path);
            Presentation(new Store(Path.Combine(temporary,"presentation")),path);
            TestPan(new Store(Path.Combine(temporary,"crossings")),path);
            Game game=new(new Store(temporary));
            Canvas c=new();
            void Shot(string label)
            {
                game.Fade=0;game.Draw(c);
                c.Dump(Path.Combine(path,label+".ppm"));
            }
            game.Time=190;Shot("title");
            game.Mode=Screen.Options; Shot("settings");
            game.Mode=Screen.Controls; Shot("controls");
            game.Mode=Screen.Setup; Shot("setup");
            game.Start(new());
            game.OpeningFrame=193;Shot("tide");
            game.OpeningFrame=515;Shot("story");
            game.OpeningFrame=875;Shot("oath");
            var live=game.Live!;
            game.Mode=Screen.Play; Shot("village");
            live.Hero.Arrive(live.Room.Checks[0].Pos+new System.Numerics.Vector2(0,16));
            game.Tick(Key(Input.E));
            for(int i=0;i<60;i++)game.Tick(new());
            Shot("reward");
            game.Mode=Screen.Play;
            foreach(string id in new[]{"s1","s2","s3","s6","s7","s10","e5","e10","c3.0","d0.C","d1.F","d5.F","d6.F","d9.F","d9.I","d10.I","d10.G","d2.G","d6.G","d6.A","d0.A","d7.F"})
            {
                live.Enter(id,"",live.World.Rooms[id].Outside?Terrain.Point(27,21):Terrain.Point(13,11));Shot(id);
            }
            live.Enter(Atlas.Home,"",Terrain.Point(44,10));Shot("gate");
            foreach(var d in live.Room.Doors.Where(a=>a.Kind=="road"))
            {
                live.Enter(Atlas.Home,"",d.Pos);live.Entry=0;
                Shot("trail-"+d.To);
            }
            foreach(string id in new[]{"d0.A","d1.D","d2.D","d4.H","d6.B","d7.E","d10.H","c3.0"})
            {
                live.Enter(id,"",Terrain.Point(13,10));live.Entry=0;
                Shot("hall-"+id);
            }
            foreach(string tool in Atlas.Tools)live.Hero.Pickup(tool);
            foreach(string id in new[]{"d0.J","d1.K","d5.J","d6.J","d7.K","d9.J","d10.J"})
            {
                live.Enter(id,"",Terrain.Point(13,9));Shot("cache-"+id);
            }
            for(int n=0;n<11;n++)
            {
                live.Enter("d"+n+".D","",Terrain.Point(13,7));
                Shot("bridge-"+n);
            }
            foreach(string item in new[]{"hook","wind","fire","fist","lens","prism","bomb","frost","bell","lantern"})
            {
                foreach(var room in live.World.Rooms.Values.Where(r=>r.Outside))
                {
                    if(!Builder.Build(room).Paths.Any(p=>p.Spans[0].Shape.Tools==item))continue;
                    live.Enter(room.Id,"");
                    var span=live.Battle.Spans.First(s=>s.Shape.Tools==item);
                    live.Focus=span.Start;live.Hero.Arrive(span.Start);live.Hero.Active=item;live.Hero.Face=span.Direction;
                    live.Hero.Cooldown=0;live.Entry=0;
                    Shot(item);
                    game.Tick(Key(Input.X));
                    for(int i=1;i<=27;i++)
                    {
                        game.Tick(new());
                        if(i==9 || i==19)Shot(item+i);
                    }
                    break;
                }
            }
            live.Enter(Atlas.Home,"",Terrain.Point(27,22));
            live.Hero.Active="bow";live.Hero.Face=System.Numerics.Vector2.UnitX;
            game.Tick(Key(Input.Shift));
            for(int i=0;i<22;i++)
            {
                Shot("roll"+i);game.Tick(new());
            }
            live.Enter("d1.I","",Terrain.Point(13,11));
            for(int i=0;i<80;i++)game.Tick(new());
            Shot("ram");
            var ram=live.Battle.Mobs.Single();
            live.Hero.Heal();
            live.Hero.Invuln=750;
            ram.Hp=ram.MaxHp*2/3+1;
            for(int i=0;i<750 && live.Room.Id=="d1.I";i++)
            {
                var input=new Input();
                if(ram.Ward==0)
                {
                    var aim=ram.Pos-live.Hero.Pos;
                    if(Math.Abs(aim.Y)>Math.Abs(aim.X)*.42f)input.Held.Add(aim.Y<0?Input.Up:Input.Down);
                    if(Math.Abs(aim.X)>Math.Abs(aim.Y)*.42f)input.Held.Add(aim.X<0?Input.Left:Input.Right);
                    input.Held.Add(Input.Space);
                }
                game.Tick(input);
                if(ram.Exposed){Shot("counter");break;}
            }
            Expect(ram.Exposed,"Brass Ram ward capture");
            live.Enter(Atlas.Home,"",Terrain.Point(27,21));
            foreach(var item in Catalog.Items.Values.Where(i=>i.Kind=="stat"))live.Hero.Pickup(item.Id);
            foreach(var mode in new[]{Screen.Map,Screen.Pack,Screen.Pause,Screen.Guide,Screen.End})
            {game.Mode=mode;Shot(mode.ToString());}
        }
        finally {Directory.Delete(temporary,true);}
    }
}
