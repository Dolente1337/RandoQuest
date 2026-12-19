namespace RandoQuest;

static partial class Checks
{
    public static void Gallery(string path)
    {
        Directory.CreateDirectory(path);
        Canvas.WriteIcon(Path.Combine(path,"RandoQuest.ico"));
        string temporary=Directory.CreateTempSubdirectory("rq-gallery-").FullName;
        try
        {
            Game game=new(new Store(temporary));
            Canvas c=new();
            void Shot(string label)
            {
                game.Time=190;game.Fade=0;game.Draw(c);
                c.Dump(Path.Combine(path,label+".ppm"));
            }
            Shot("title"); game.Mode=Screen.Setup; Shot("setup");
            game.Start(new());Shot("story");
            var live=game.Live!;
            game.Mode=Screen.Play; Shot("village");
            foreach(string id in new[]{"s1","s2","s3","s6","s7","s10","e5","e10","c3.0","d0.C","d1.F","d9.I","d10.I"})
            {
                live.Enter(id,"",live.World.Rooms[id].Outside?Terrain.Point(27,21):Terrain.Point(13,11));Shot(id);
            }
            live.Enter(Atlas.Home,"",Terrain.Point(44,10));Shot("gate");
            foreach(string tool in Atlas.Tools)live.Hero.Pickup(tool);
            foreach(var item in Catalog.Items.Values.Where(i=>i.Kind=="stat"))live.Hero.Pickup(item.Id);
            foreach(var mode in new[]{Screen.Map,Screen.Pack,Screen.Pause,Screen.Guide,Screen.End})
            {game.Mode=mode;Shot(mode.ToString());}
        }
        finally {Directory.Delete(temporary,true);}
    }
}
