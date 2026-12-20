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
                for(int i=1;i<=(boss?Session.RevealFrame+Session.MainItemHold:19);i++)
                {
                    if(i==7)
                    {
                        game.LoseFocus();
                        for(int j=0;j<90;j++)game.Tick(new());
                        Expect(game.Mode==Screen.Pause && s.Age==6 && sounds.Count==1,"Paused opening advanced");
                        game.Tick(Key(Esc));
                        sounds.RemoveAll(a=>a==Sound.Select);
                    }
                    game.Tick(Key(i%2==0?Shift:Right));
                    if(i is 5 or 10 or 14 or 19 or 28 or 60 or 120)View(kind+i);
                    if(boss && i>=Session.RevealFrame && i<Session.RevealFrame+Session.MainItemHold)
                        Expect(s.Lifting && game.Mode==Screen.Play,"Hold pose ended early");
                    Expect(s.Hero.Pos==hold && s.Hero.Roll==0 && sounds.Count==(i<9?1:2),"Opening timing "+i);
                }
                Expect(sounds[1]==(boss?Sound.Treasure:Sound.Collect),"Reward cue "+kind);
                Expect(game.Mode==(boss?Screen.Talk:Screen.Play) && (!boss || !s.Lifting),"Item detail "+kind);
                if(boss)
                {
                    var mixer=new Mixer(new Game(store){Music=0},false);
                    var samples=new short[4410];
                    mixer.Fx(Sound.Treasure);
                    for(int i=0;i<24;i++)
                    {
                        mixer.Fill(samples,0);
                        Expect(samples.Any(v=>Math.Abs((int)v)>2),"Gap in the treasure fanfare at "+i);
                    }
                    mixer.Fill(samples,0);
                    mixer.Fill(samples,0);
                    Expect(samples.All(v=>v==0),"Treasure fanfare outlasts the reveal");
                }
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
        var icons=Catalog.Rows("relics").ToDictionary(r=>r[0],r=>r[1].Split('/'));
        Expect(Catalog.Items.Keys.ToHashSet().SetEquals(icons.Keys),"Missing item sprite");
        c.Clear(Canvas.Panel);
        var shapes=new HashSet<string>();
        int index=0;
        foreach(var item in Catalog.Items.Values)
        {
            var sprite=icons[item.Id];
            Expect(sprite.Length==15 && sprite.All(r=>r.Length==15 && r.All(p=>".kndclwgbrostp".Contains(p))),"Bad pixels "+item.Id);
            Expect(shapes.Add(string.Concat(sprite.SelectMany(row=>row.Select(pixel=>pixel=='.'?'.':'#')))),"Duplicate silhouette "+item.Id);
            int x=44+index%5*86,y=15+index/5*38;
            c.Icon(item.Id,x,y);
            c.Center(item.Name,y+11,Canvas.Paper,1,Math.Min(x,Canvas.Width-item.Name.Length*3-2));
            index++;
        }
        if(path!=null)c.Dump(Path.Combine(path,"relics.ppm"));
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
