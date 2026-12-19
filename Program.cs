namespace RandoQuest;

static class Program
{
    public static readonly string Build="v"+typeof(Program).Assembly.GetName().Version!.ToString(3)+" / English";

    static int Main(string[] args)
    {
        try
        {
            if(args.Contains("--playthrough"))
            {
                Checks.Replay(new Settings(args.Length>1?args[1]:"BEACON",Entrances:args.Length>2));
                return 0;
            }
            if(args.Contains("--pad-test")){Checks.Controller();return 0;}
            if(args.Contains("--benchmark")){Checks.Benchmark();return 0;}
            if(args.Contains("--mechanics")){Checks.Physics();return 0;}
            if(args.Contains("--gallery")){Checks.Gallery(args[1]);return 0;}
            if(args.Contains("--test"))
            {
                Checks.Integration();
                Checks.Physics();
                Checks.Replay(new());
                Checks.Replay(new("DUSK",Entrances:true,Start:true,Shards:24));
                Checks.Replay(new("DAY",0,false,false,false,true,false,0));
                Checks.Seeds(args.Length>1?int.Parse(args[1]):1000);
                return 0;
            }
            if(args.Contains("--spoiler"))
            {
                var run=new Run(new(args.Length>1?Game.SeedText(args[1]):"BEACON"));
                File.WriteAllText("spoiler.txt",run.Spoiler());Console.Write(run.Spoiler());return 0;
            }
            bool smoke=args.Contains("--smoke");
            string? path=smoke?Directory.CreateTempSubdirectory("rq-").FullName:null;
            Game game=new(new Store(path));
            if(smoke)Checks.EnglishStart(game);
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
