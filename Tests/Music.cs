namespace RandoQuest;

static partial class Checks
{
    static void MusicCheck(Store storage)
    {
        Game game=new(storage);
        using var mixer=new Mixer(game,false);
        void Cue(string id)=>Expect(mixer.Theme()==ScoreBook.ById[id],"Wrong music cue "+id);
        Cue("title");
        game.Start(new());
        Cue("opening");
        game.Mode=Screen.Play;
        var live=game.Live!;
        for(int i=0;i<Atlas.Regions.Length;i++)
        {
            live.Enter(Atlas.Field(i,0),"");Cue("day."+i);
            live.Enter(Atlas.Field(i,1),"");Cue("echo."+i);
        }
        live.Enter("c0.0","");Cue("cave");
        for(int i=0;i<Atlas.Vaults.Length;i++)
        {
            live.Enter($"d{i}.A","");Cue("dungeon."+i);
            live.Enter($"d{i}.B","");Cue("dungeon."+i);
            live.Enter($"d{i}.I","");Cue("boss."+i);
            live.Battle.Mobs.Clear();Cue("dungeon."+i);
        }
        game.Mode=Screen.End;Cue("ending");

        var scores=ScoreBook.All;
        Expect(scores.Length==50 && scores.All(s=>s.Length>=Score.Rate*45),"Missing cue or short loop");
        Expect(scores.All(s=>s.Notes.Select(n=>n.Instrument).Distinct().Count()>=3),"Missing orchestration");
        foreach(string id in new[]{"day.5","echo.8","boss.10"})
        {
            int index=ScoreBook.ById[id];
            Score score=scores[index];
            var player=new MusicPlayer();
            player.Select(index);
            int point=Score.Rate*2;
            double first=0,previous=0,peak=0;
            for(int i=0;i<=score.Length+point;i++)
            {
                double sample=player.Next(.45);
                if(i==point)first=sample;
                if(i==score.Length)Expect(Math.Abs(sample-previous)<.16,"Click at loop seam "+id);
                if(i==score.Length+point)Expect(Math.Abs(first-sample)<1e-9,"Loop slips or loses notes "+id);
                peak=Math.Max(peak,Math.Abs(sample));
                previous=sample;
            }
            Expect(peak is >.1 and <1.0,"Music headroom "+id+" "+peak);
        }
        var transition=new MusicPlayer();
        transition.Select(ScoreBook.ById["opening"]);
        double last=0;
        for(int i=0;i<Score.Rate*7;i++)
        {
            if(i==Score.Rate*2)transition.Select(ScoreBook.ById["day.5"]);
            if(i==Score.Rate*2+10000)transition.Select(ScoreBook.ById["dungeon.0"]);
            if(i==Score.Rate*4)transition.Select(ScoreBook.ById["boss.0"]);
            if(i==Score.Rate*5)transition.Select(ScoreBook.ById["dungeon.0"]);
            double sample=transition.Next(.45);
            Expect(Math.Abs(sample-last)<.26,"Music transition clicked");
            last=sample;
        }
        Console.WriteLine($"50 music cues routed. Loops {scores.Min(s=>s.Length/Score.Rate)}-{scores.Max(s=>s.Length/Score.Rate)} seconds. Loop seams, interrupted fades and headroom OK.");
    }
}
