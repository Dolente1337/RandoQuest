using System.Numerics;
using static RandoQuest.Input;
namespace RandoQuest;

static partial class Checks
{
    static void ChamberChecks()
    {
        string path=Directory.CreateTempSubdirectory("rq-lifts-").FullName;
        try
        {
            Game game=new(new Store(path));game.Start(new(),intro:false);
            var s=game.Live!;
            foreach(var r in s.World.Rooms.Values.Where(r=>r.Dungeon>=0 && r.Id[^1] is 'J' or 'K'))
            {
                string tool=Atlas.SecretTool(r.Dungeon,r.Id[^1]);
                Bag minimal=s.Run.Start.Copy();
                minimal.Add(tool);
                Expect(Trial.Possible(r,minimal),"Extra requirement in "+r.Id);
                foreach(var link in s.World.Rooms.Values.SelectMany(a=>a.Doors).Where(d=>d.To==r.Id))
                    Expect(link.Gate.Terrain.Any(t=>t.Accepts(tool)),"Missing side vault approach "+r.Id);
                if(r.Task!="current")continue;
                s.Bag.Add(r.Flag);
                s.Enter(r.Id,"");
                Expect(s.Land.Tiles.Clear(Terrain.Point(9,7),Terrain.Point(17,7),5,Travel.Foot),"Lost crossing "+r.Id);
            }
            foreach(int first in new[]{-1,1})
            {
                s.Hero.Bag=s.Data.Pack=s.Run.Start.Copy();
                s.Hero.Pickup("tide");
                s.Enter("d9.J","",Terrain.Point(13+4*first,7));
                foreach(int dir in new[]{first,-first})
                {
                    s.Hero.Arrive(Terrain.Point(13+4*dir,7));
                    game.Tick(new());
                    for(int i=0;i<70 && s.Puzzle!=null && Math.Abs(s.Hero.Pos.X-216)>4;i++)game.Tick(Key(dir>0?Left:Right));
                }
                Expect(s.Puzzle==null && s.Bag.Has(s.Room.Flag),"Channel order "+first);
            }
            Console.WriteLine("All 22 side vault loads match their entrance tools.");
            for(int n=0;n<Atlas.Vaults.Length;n++)
            {
                string prefix="d"+n+".";
                var a=s.World.Rooms[prefix+"A"];
                var g=s.World.Rooms[prefix+"G"];
                var lift=a.Doors.Single(d=>d.Kind=="lift");
                var target=s.World.Rooms[lift.To];
                var back=target.Doors.Single(d=>d.Kind=="lift");
                Expect(Chambers.Style(n).Name==Atlas.Vaults[n].Name && back.To==a.Id,"Lift link");
                Expect(!lift.Gate.Allows(s.Bag) && !back.Gate.Allows(s.Bag),"Early shortcut");
                s.Bag.Add(g.Flag);
                s.Enter(a.Id,"",lift.Pos);game.Tick(Key(E));
                Expect(s.Room==target && s.Land.Tiles.Fits(s.Hero.Pos),"Lift arrival "+n);
                FinishTravel(game);
                s.Hero.Arrive(back.Pos);game.Tick(Key(E));
                Expect(s.Room==a,"Lift return "+n);
                var arena=Builder.Build(s.World.Rooms[prefix+"I"]).Tiles;
                Expect(arena.W>=33 && arena.H>=19 && arena.Fits(Terrain.Point(arena.W/2,arena.H/2),11,Travel.Enemy),"Arena");
                var shapes=s.World.Rooms.Values.Where(r=>r.Dungeon==n).Select(r=>new string(Builder.Build(r).Tiles.Cells)).ToHashSet();
                Expect(shapes.Count==11,"Repeated chamber "+n);
            }
            for(int n=0;n<11;n++)
            {
                var bridge=Causeway.Plans[n];
                s.Hero.Bag=s.Data.Pack=s.Run.Start.Copy();
                s.Hero.Pickup(bridge.Alternate);
                s.Hero.Active=bridge.Alternate;
                s.Hero.Cooldown=0;
                var r=s.World.Rooms["d"+n+".D"];
                var shaft=r.Doors.Single(d=>d.Kind=="sluice");
                s.Enter(r.Id,"",bridge.Landing);
                Expect(s.Hero.Pos==bridge.Release,"Old save stranded on an unpowered island");
                Expect(!s.Accessible(shaft) && !s.Accessible(r.Checks[0]),"Unpowered shaft "+n);
                s.Hero.Face=-Vector2.UnitX*bridge.Inward;
                if(bridge.Alternate=="bomb")s.Hero.Face=Vector2.UnitY*Math.Sign(7-bridge.Y);
                game.Tick(Key(X));
                for(int i=0;i<80;i++)game.Tick(new());
                Expect(s.Puzzle==null && s.Land.Tiles.Clear(bridge.Release,bridge.Landing,5,Travel.Foot),"Alternate bridge "+n+" "+bridge.Alternate);
                s.Hero.Arrive(shaft.Pos);game.Tick(Key(E));
                Expect(s.Room.Id==shaft.To,"Shaft destination "+n);
                var back=s.Room.Doors.Single(d=>d.Kind=="sluice");
                FinishTravel(game);
                s.Hero.Arrive(back.Pos);game.Tick(Key(E));
                Expect(s.Room==r && s.Hero.Pos.X>0,"Shaft return "+n);
                var restored=new Game(game.Storage);
                restored.Tick(Key(Enter));
                var resumed=restored.Live!;
                Expect(resumed.Room.Id==r.Id && resumed.Puzzle==null && resumed.Land.Tiles.Clear(bridge.Release,bridge.Landing,5,Travel.Foot),"Bridge save "+n);
            }
            Console.WriteLine("11 alternate bridge solutions, shaft return trips and saved crossings OK.");
            foreach(string item in new[]{"tide","hook","wind"})
            {
                string room=item=="wind"?"d6.G":"d2.G";
                s.Hero.Bag=s.Data.Pack=s.Run.Start.Copy();
                s.Hero.Pickup(item);s.Hero.Heal();
                s.Enter(room,"",Terrain.Point(13,7));s.Hero.Face=Vector2.UnitX;
                s.Hero.Active=item=="tide"?"bow":item;s.Hero.Cooldown=0;
                Expect(s.Puzzle!.Priming && Trial.Possible(s.Room,s.Bag),"Circuit on entry");
                for(int i=0;i<60;i++)game.Tick(item=="tide"?Key(Right):i==0?Key(X):new());
                Expect(!s.Puzzle!.Priming && s.Land.Tiles[15,7]=='=',"Circuit crossing "+item);
            }
            Console.WriteLine("121 distinct chamber layouts, 11 two-way lifts, boss clearances and sluice alternatives OK.");
        }
        finally{Directory.Delete(path,true);}
    }
}
