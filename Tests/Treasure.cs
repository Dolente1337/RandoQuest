using System.Numerics;
using static RandoQuest.Input;
namespace RandoQuest;

static partial class Checks
{
    static void TreasureCheck(Store store,string? path=null)
    {
        Game game=new(store);
        game.Start(new("REEF-16"),intro:false);
        var s=game.Live!;
        var c=new Canvas();
        var sounds=new List<Sound>();
        game.Emit=sounds.Add;
        void View(string name)
        {
            game.Draw(c);
            if(path!=null)c.Dump(Path.Combine(path,name+".ppm"));
        }
        foreach(string kind in new[]{"Lookout","Chest","Beacon"})
        {
            var room=s.World.Rooms[kind=="Beacon"?"d0.I":Atlas.Home];
            var gift=room.Checks.Single(a=>a.Kind==kind);
            bool boss=kind=="Beacon";
            if(boss)
            {
                Expect(gift.Item=="tide" && gift.Royal,"First beacon reward");
                s.Enter(room.Id,"",gift.Pos);
                Expect(!s.Accessible(gift) && s.Nearby()!=gift,"Reward before victory");
                Solver.Clear(room,s.Bag);
            }
            s.Enter(room.Id,"",gift.Pos+new Vector2(18,13));
            game.Fade=s.Entry=0;
            s.Battle.Mobs.Clear();
            s.Hero.Face=-Vector2.UnitX;
            sounds.Clear();
            View(kind);
            int before=s.Bag[gift.Item];
            game.Tick(Key(E));
            Expect(s.Prize==gift && s.Data.Taken.Contains(gift.Id),"Missing pickup "+kind);
            var saved=store.Load(0)!;
            Expect(saved.Taken.Contains(gift.Id) && saved.Pack[gift.Item]==before+1,"Save during opening "+kind);
            if(gift.Chest)
            {
                Expect(boss==gift.Royal && sounds.SequenceEqual(new[]{Sound.Chest}),"Latch "+kind);
                var hold=s.Hero.Pos;
                for(int i=1;i<=(boss?28:19);i++)
                {
                    game.Tick(Key(i%2==0?Shift:Right));
                    if(i is 5 or 10 or 14 or 19 or 28)View(kind+i);
                    Expect(s.Hero.Pos==hold && s.Hero.Roll==0 && sounds.Count==(i<9?1:2),"Opening timing "+i);
                }
                Expect(sounds[1]==(boss?Sound.Treasure:Sound.Collect),"Reward cue "+kind);
                Expect(game.Mode==(boss?Screen.Talk:Screen.Play),"Item detail "+kind);
            }
            if(game.Mode==Screen.Talk)game.Tick(Key(Enter));
            var again=new Game(store);
            again.Tick(Key(Enter));
            var live=again.Live!;
            Expect(live.Prize==null && live.Nearby()==null && live.Data.Taken.Contains(gift.Id),"Closed again "+kind);
            live.Interact(live.Room.Checks.Single(a=>a.Kind==kind));
            Expect(live.Bag[gift.Item]==before+1 && live.Prize==null,"Duplicate "+kind);
            again.Fade=live.Entry=0;
            again.Draw(c);
            if(path!=null)c.Dump(Path.Combine(path,kind+"Saved.ppm"));
        }
        int[] ages={0,5,8,11,15,34,60};
        c.Clear(Canvas.Panel);
        foreach(bool royal in new[]{false,true})
        {
            int row=royal?164:96;
            var frames=new HashSet<int>();
            for(int j=0;j<ages.Length;j++)
            {
                int x=36+j*60;
                c.Chest(x,row,royal,j!=0,true,ages[j],64);
                HashCode sample=new();
                for(int v=row-26;v<=row+7;v++)
                for(int u=x-20;u<=x+20;u++)sample.Add(c.Pixels[u+v*Canvas.Width]);
                Expect(frames.Add(sample.ToHashCode())==(j<6),"Chest frames "+j);
            }
        }
        if(path!=null)c.Dump(Path.Combine(path,"chests.ppm"));
        Console.WriteLine("REEF-16 shell, ordinary chest and Tide Boots, timed cues and mid-opening saves OK.");
    }
}
