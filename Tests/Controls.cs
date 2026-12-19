using static RandoQuest.Input;
namespace RandoQuest;

static partial class Checks
{
    static void BindingChecks(Store store)
    {
        Game game=new(store);
        Input Click(int x,int y)=>new(){Click=1,MouseX=x,MouseY=y};
        void ClickKey(int j,int x=160)=>game.Tick(Click(x,55+j*14));
        void Press(int k)=>game.Tick(Key(k));
        Expect(game.Keys.Valid(),"Duplicate defaults");
        game.Tick(Click(150,207));Press(Enter);
        Expect(game.Mode==Screen.Controls,"Controls entry");
        ClickKey(4);Press(X);Press(Enter);
        Expect(game.Key(Act.Attack)=="X" && game.Key(Act.Use)=="SPACE","Swap");
        ClickKey(5);Press(5);
        var saved=new Game(store);
        Expect(saved.Key(Act.Roll)=="B" && saved.Key(Act.Use)=="SPACE","Binding persistence");
        saved.Tick(Key(E));Expect(saved.Mode==Screen.Title,"Old action still active");
        saved.Tick(Key(5));Expect(saved.Mode==Screen.Setup,"Remapped confirm");
        game.Tick(Click(195,40));ClickKey(1);Press(Bindings.Pad+14);Press(5);
        Expect(game.Keys.Valid() && Bindings.Load(store.Root).Find(Bindings.Pad+14).Row==1,"Pad swap");
        Input pad=new(){Layout=game.Keys};
        pad.ReadPad(1<<14,0,0,0,0,false,false);
        Expect(pad.Vertical==1 && pad.Move.Y==1,"Remapped d-pad");
        pad.ClearEdges();pad.Held.Clear();
        pad.ReadPad(1<<2,24500,0,0,-28000,true,false);
        Expect(pad.Move.X is >.4f and <1 && pad.Aim.Y<-.5f && pad.Hit(Act.Slot1) && !pad.Hit(Act.Attack),"Analog and chord");
        game.Tick(Click(55,231));Press(Esc);Press(Esc);
        Expect(game.Mode==Screen.Title && game.Key(Act.Roll)=="E" && Bindings.Load(store.Root).Valid(),"Restore");
        game.Start(new(),null,false);
        game.Live!.Hero.Pickup("hook");Press(Tab);
        game.Choice=Array.FindIndex(game.Owned(),a=>a.Id=="hook");
        Press(31);Press(Tab);Press(31);
        Expect(game.Live.Hero.Active=="hook" && store.Load(0)!.Quick[1]=="hook","Quick slots");
        Press(Esc);game.Tick(Click(90,139));Press(S);Press(D);Press(Esc);
        Expect(game.Mode==Screen.Pause && new Game(store).Music==6,"Pause settings");
        game.Tick(Click(105,154));Expect(game.Mode==Screen.Controls,"Paused controls");
        ClickKey(9);Press(M);Press(Enter);
        Press(M);Expect(game.Mode==Screen.Pause,"Changed back binding");
        Press(M);Press(Esc);Expect(game.Mode==Screen.Map,"Swapped map and pause");
        Press(Esc);Press(M);Expect(game.Mode==Screen.Pause,"Remapped map exit");
        game.Tick(Click(97,139));game.Tick(Click(101,154));game.Tick(Click(311,174));
        var config=Bindings.Load(store.Root);
        Expect(config.IntegerScale && !config.Shake && config.Valid(),"Graphics persistence");
        var legacy=config.Keys.ToList();
        legacy[(int)Act.Roll]=new[]{Shift,L,229,Bindings.Pad+1,0};
        legacy[(int)Act.Pause][4]=0;
        legacy.Insert(6,new[]{5,Enter,0,Bindings.Pad,0});
        config.Keys=legacy.ToArray();config.Write(store.Root);
        var upgraded=Bindings.Load(store.Root);
        Expect(upgraded.Valid() && upgraded.IntegerScale && upgraded.Find(5).Row==(int)Act.Roll && upgraded.Find(Shift).Row==(int)Act.Roll &&
            upgraded.Find(M).Row==(int)Act.Pause && upgraded.Find(Bindings.Pad+1).Row==(int)Act.Pause,"Shared action upgrade");
        File.WriteAllText(Path.Combine(store.Root,"controls.json"),"{");
        Expect(Bindings.Load(store.Root).Valid(),"Damaged preferences");
        Console.WriteLine("Mouse selection, key and pad swaps, analog aim, navigation, quick slots and settings OK.");
    }
}
