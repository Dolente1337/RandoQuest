namespace RandoQuest;

static class Program
{
    static int Main(string[] args)
    {
        try
        {
            if(args.Contains("--playthrough"))
            {
                Checks.Replay(new Settings(args.Length>1?args[1]:"LYKTA",Entrances:args.Length>2));
                return 0;
            }
            if(args.Contains("--gallery")){Checks.Gallery(args[1]);return 0;}
            if(args.Contains("--test"))
            {
                Checks.Integration();
                Checks.Paths(new Atlas(new()));
                Checks.Replay(new());
                Checks.Replay(new("SKYMNING",Entrances:true,Start:true,Shards:24));
                Checks.Replay(new("DAG",0,false,false,false,true,false,0));
                Checks.Seeds(args.Length>1?int.Parse(args[1]):1000);
                return 0;
            }
            if(args.Contains("--spoiler"))
            {
                var run=new Run(new(args.Length>1?Game.SeedText(args[1]):"LYKTA"));
                File.WriteAllText("spoiler.txt",run.Spoiler());Console.Write(run.Spoiler());return 0;
            }
            bool smoke=args.Contains("--smoke");
            string? path=smoke?Directory.CreateTempSubdirectory("rq-").FullName:null;
            Game game=new(new Store(path));
            if(smoke)game.Start(new(),null,false);
            Host.Run(game,smoke?120:0);
            if(smoke)Directory.Delete(path!,true);
            return 0;
        }
        catch(Exception ex)
        {
            Console.Error.WriteLine(ex);
            File.WriteAllText(Path.Combine(Path.GetTempPath(),"RandoQuest-error.txt"),ex.ToString());
            return 1;
        }
    }
}
