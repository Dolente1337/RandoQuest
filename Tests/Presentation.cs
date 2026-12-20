using System.Numerics;
using static RandoQuest.Input;
namespace RandoQuest;

static partial class Checks
{
    static void Presentation(Store store,string? path=null,Settings? settings=null)
    {
        Game game=new(store);
        var canvas=new Canvas();
        void Capture(string name)
        {
            game.Fade=0;game.Draw(canvas);
            if(path!=null)canvas.Dump(Path.Combine(path,name+".ppm"));
        }
        Capture("title-coast");
        game.Start(settings??new(),intro:false);
        var live=game.Live!;
        int entered=0;
        foreach(var room in live.World.Rooms.Values.Where(room=>room.Outside))
        {
            live.Enter(room.Id,"");
            var doors=room.Doors.Where(d=>d.Kind=="house").ToArray();
            Expect(doors.Length==live.Land.Houses.Count,"House without a door in "+room.Id);
            foreach(var door in doors)
            {
                live.Hero.Arrive(door.Pos+Vector2.UnitY*5);
                Expect(live.Nearby()==door,"House door interaction "+door.To);
                game.Tick(Key(E));
                Expect(live.Room.Id==door.To && live.Room.Interior!=null && live.Battle.Mobs.Count==0,"House entry "+door.To);
                FinishTravel(game);
                var roomMap=live.Land.Tiles;
                Expect(live.Room.Interior!.Furnishings.All(f=>!roomMap.Fits(Terrain.Point(f.X,f.Y))),"Furniture collision");
                var exit=live.Room.Doors.Single();
                Expect(exit.To==room.Id && roomMap.Fits(live.Hero.Pos),"House spawn or exit");
                var save=store.Load(0)!;
                var restored=new Game(store);
                restored.Start(save.Config,save);
                Expect(restored.Live!.Room.Id==door.To && restored.Live.Land.Tiles.Fits(restored.Live.Hero.Pos),"Save inside house");
                Capture("house-"+live.Room.Id);
                live.Hero.Arrive(exit.Pos-Vector2.UnitY*6);
                game.Tick(Key(E));FinishTravel(game);
                Expect(live.Room==room && Vector2.Distance(live.Hero.Pos,door.Pos)<=18,"Return doorstep");
                entered++;
            }
        }
        Expect(entered>0 && live.World.Checks.Count==280,"Housing content");
        live.Enter(Atlas.Home,"");
        game.Tick(Key(M));
        Expect(game.Mode==Screen.Map && !game.AtlasView,"Open local chart");
        Capture("chart-local");
        game.Tick(Key(Tab));Expect(game.AtlasView,"Open world atlas");
        Capture("chart-day");
        game.Tick(Key(C));Expect(game.AtlasView && game.MapLayer==1,"Echo chart");
        Capture("chart-echo");
        game.Tick(Key(M));Expect(game.Mode==Screen.Play,"Close chart");
        live.Enter("d0.C","");
        game.Tick(Key(M));Capture("chart-dungeon");game.Tick(Key(M));

        string speech=string.Join(" ",Enumerable.Repeat("The tide leaves lanterns in the shallows.",12));
        game.Say("Ylva",speech,voiced:true);
        var pages=new List<string>();
        while(game.Mode==Screen.Talk && pages.Count<6)
        {
            game.Tick(Key(Enter));
            Expect(game.TalkShown==game.Speech.Length,"Reveal dialogue page");
            pages.Add(game.Speech);
            if(pages.Count==1)Capture("dialogue-compact");
            game.Tick(Key(Enter));
        }
        Expect(pages.Count>=3 && string.Join(" ",pages)==speech && game.Mode==Screen.Play,"Complete compact dialogue pages");
        live.Hero.Hp=0;
        for(int i=1;i<=Session.DeathLength;i++)
        {
            game.Tick(new(){Pressed={Enter,M,E,Esc}});
            if(i is 20 or 75 or 123)Capture("defeat-"+i);
        }
        Expect(live.Hero.Hp>0 && live.Data.Deaths==1 && live.Room.Id==Atlas.Home,"Defeat handoff");
        Console.WriteLine($"{entered} enterable houses round-tripped. Interior saves, map controls, compact dialogue pages and defeat frames OK.");
    }
}
