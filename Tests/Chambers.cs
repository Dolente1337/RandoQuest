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
                s.Hero.Arrive(back.Pos);game.Tick(Key(E));
                Expect(s.Room==a,"Lift return "+n);
                var arena=Builder.Build(s.World.Rooms[prefix+"I"]).Tiles;
                Expect(arena.W>=33 && arena.H>=19 && arena.Fits(Terrain.Point(arena.W/2,arena.H/2),11,Travel.Enemy),"Arena");
                var shapes=s.World.Rooms.Values.Where(r=>r.Dungeon==n).Select(r=>new string(Builder.Build(r).Tiles.Cells)).ToHashSet();
                Expect(shapes.Count==11,"Repeated chamber "+n);
            }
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
