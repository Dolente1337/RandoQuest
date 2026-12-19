using System.Numerics;
using static RandoQuest.Input;
namespace RandoQuest;

// Drives the running game through its controls. The pilot has knowledge of the map and puzzle solutions.
sealed class Pilot(Game game)
{
    Session S=>game.Live!;
    Room Room=>S.Room;
    Hero P=>S.Hero;
    Input input=new();
    int ticks,stuck,entries;
    string last="";
    readonly Dictionary<string,int> revisitAfter=new();
    readonly Dictionary<string,int> defeats=new();
    Vector2 lastPos;
    static readonly (int,int)[] directions={(1,0),(0,1),(-1,0),(0,-1)};
    readonly Queue<Vector2> route=new();
    Vector2 goal;
    string source="";
    void Head(Vector2 d)
    {
        float threshold=MathF.Max(.85f,Math.Max(Math.Abs(d.X),Math.Abs(d.Y))*.4f);
        if(d.X>threshold)input.Held.Add(Right);
        if(d.X< -threshold)input.Held.Add(Left);
        if(d.Y>threshold)input.Held.Add(Down);
        if(d.Y< -threshold)input.Held.Add(Up);
    }
    void Walk(Vector2 target,bool avoid=false)
    {
        var t=S.Land.Tiles;
        if(target!=goal || source!=Room.Id || route.Count==0 || stuck%45==43)
        {
            route.Clear();goal=target;source=Room.Id;
            int index=Index(P.Pos),dest=Index(target);
            int Index(Vector2 v)=>((int)v.Y>>4)*t.W+((int)v.X>>4);
            var prev=new int[t.W*t.H];
            Queue<int> q=new();
            q.Enqueue(index);
            prev[index]=-1;
            while(q.TryDequeue(out int a) && prev[dest]==0)
            {
                foreach(var (dx,dy) in directions)
                {
                    int x=a%t.W+dx,y=a/t.W+dy,k=y*t.W+x;
                    if(!t.Walk(x,y)||prev[k]!=0)continue;
                    if(avoid && k!=dest && S.Puzzle!.Points.Any(p=>p!=target && Vector2.Distance(Terrain.Point(x,y),p)<16))continue;
                    prev[k]=a;q.Enqueue(k);
                }
            }
            if(prev[dest]==0)throw new Exception($"Route {Room.Id} {P.Pos} -> {target}");
            var stack=new Stack<Vector2>();
            for(int k=dest;k!=index;k=prev[k])stack.Push(Terrain.Point(k%t.W,k/t.W));
            if(stack.Count>0)route.Enqueue(Terrain.Point(index%t.W,index/t.W));
            while(stack.Count>0)route.Enqueue(stack.Pop());
        }
        while(route.TryPeek(out var point) && Vector2.Distance(P.Pos,point)<2.7f)route.Dequeue();
        Head((route.Count==0?target:route.Peek())-P.Pos);
    }
    void Equip(string item)
    {
        if(item==""||P.Active==item)return;
        if(!S.Bag.Has(item))throw new Exception($"{Room.Id} needs {item}");
        input.Pressed.Add(C);
    }
    void Fight(Mob mob)
    {
        string weapon=S.Bag.Has("fire")?"fire":"bow";
        if(mob.Boss && S.Bag.Has(mob.Type.Weak) && mob.Type.Weak is "fire" or "prism" or "frost" or "vine" or "fist" or "bell" or "lens")
            weapon=mob.Type.Weak;
        int attempt=defeats.GetValueOrDefault(Room.Id);
        if(mob.Boss && attempt>0 && mob.Type.Weak!="fist")
        {
            string[] alternatives={"frost","prism","fire","bow","bomb","fist"};
            var options=alternatives.Where(P.Bag.Has).ToArray();
            weapon=options[(attempt-1)%options.Length];
        }
        Equip(weapon);
        var delta=mob.Pos-P.Pos;
        bool circle=mob.Boss && mob.Ward>0 && attempt>0;
        var side=new Vector2(-delta.Y,delta.X)*(attempt%2==0?1:-1);
        if(mob.Boss && attempt>0 && weapon=="fist")
        {
            float radius=mob.Ward>0?78:35;
            if(delta.Length()>radius+4)Head(delta);
            else if(delta.Length()<radius-4)Head(-delta);
            else Head(side);
            if(delta.Length()<43)input.Held.Add(X);
            if(delta.Length()<31)input.Held.Add(Space);
            if(P.Hp<=P.Bag.MaxHp-4 && P.Salves>0)input.Pressed.Add(R);
            if(P.Invuln<5 && P.Rest==0 && (delta.Length()<24 || S.Battle.Shots.Any(b=>b.Hostile && Vector2.Distance(b.Pos+b.Velocity*6,P.Pos)<16)))input.Pressed.Add(Shift);
            return;
        }
        if(circle)Head(side+new Vector2(216,120)-P.Pos);
        else if(delta.Length()>9)Head(delta);
        input.Held.Add(Space);input.Held.Add(X);
        if(stuck>30)Walk(mob.Pos);
        if(P.Hp<=P.Bag.MaxHp-4 && P.Salves>0)input.Pressed.Add(R);
        bool incoming=S.Battle.Shots.Any(b=>b.Hostile && Vector2.Distance(b.Pos+b.Velocity*6,P.Pos)<16);
        if(P.Invuln<5 && P.Rest==0 && (delta.Length() is >36 and <62 || mob.Boss && delta.Length()<24 || incoming))
            input.Pressed.Add(Shift);
    }
    static int Switch(Trial trial)
    {
        for(int mask=0;mask<16;mask++)
        {
            var a=trial.Lamps.ToArray();
            for(int i=0;i<4;i++)if((mask&(1<<i))!=0)
                for(int j=Math.Max(0,i-1);j<=Math.Min(3,i+1);j++)a[j]^=1;
            if(a.All(k=>k==1))return Enumerable.Range(0,4).First(i=>(mask&(1<<i))!=0);
        }
        throw new Exception("Unsolvable lamps");
    }
    void Puzzle(Trial trial)
    {
        Equip(trial.Tool);
        if(trial.Tool!="" && P.Active!=trial.Tool || P.Dash>0)return;
        if(trial.Push)
        {
            Vector2 diff=trial.Goal-trial.Block;
            Vector2 pos=trial.Block-(diff.X!=0?new Vector2(Math.Sign(diff.X),0):new Vector2(0,Math.Sign(diff.Y)))*16;
            if(Vector2.Distance(P.Pos,pos)<4)input.Pressed.Add(E);else Walk(pos);
            return;
        }
        if(trial.Task=="relay")
        {
            if(Vector2.Distance(P.Pos,trial.Points[0])>5)Walk(trial.Points[0]);
            else if(P.Cooldown==0)
            {
                Head(trial.Points[trial.Progress]-P.Pos);
                input.Held.Add(X);
            }
            return;
        }
        int i=trial.Task switch
        {
            "step" or "chime" or "grow" or "veil"=>trial.Order[trial.Progress],
            "pairs"=>trial.Pair<0?Array.IndexOf(trial.Lamps,0):Enumerable.Range(0,4).First(z=>z!=trial.Pair && trial.Rune(z)==trial.Rune(trial.Pair)),
            "flip"=>Switch(trial),"beam"=>Array.FindIndex(trial.Lamps,k=>k!=0),
            _=>Array.IndexOf(trial.Lamps,0)
        };
        Vector2 target=trial.Points[i];
        switch(trial.Task)
        {
            case "race":case "step":case "veil":Walk(target,true);break;
            case "pairs":case "flip":case "chime":case "grow":case "beam":
                if(Vector2.Distance(P.Pos,target)<15)input.Pressed.Add(E);else Walk(target);
                break;
            case "gust":
                if(Vector2.Distance(P.Pos,target)>10)Walk(target);
                else if(P.Cooldown==0)input.Held.Add(X);
                break;
            default:
                Vector2 line=target+new Vector2(0,25);
                if(Vector2.Distance(P.Pos,line)>4)Walk(line);
                else if(P.Cooldown==0 && !S.Battle.Shots.Any(b=>b.Kind=="bomb"))
                {input.Held.Add(Up);input.Held.Add(X);}
                break;
        }
    }
    bool Needs(Room room)
    {
        if(room.Id==Atlas.Final && S.Data.Taken.Count<S.World.Checks.Count)return false;
        return room.Task!="" && !P.Bag.Has(room.Flag) || Find(room)!=null;
    }
    Check? Find(Room r)=>r.Checks.FirstOrDefault(c=>!S.Data.Taken.Contains(c.Id) && c.Gate.Allows(P.Bag) && (c.Kind!="Shop" || P.Bag["copper"]>=5));
    Door Next()
    {
        Door? fallback=null;
        var q=new Queue<(Room,Door?)>();
        var seen=new HashSet<string>{Room.Id};
        q.Enqueue((Room,null));
        while(q.TryDequeue(out var a))
        {
            foreach(var d in a.Item1.Doors)
            {
                if(!d.Gate.Allows(P.Bag)||!seen.Add(d.To))continue;
                Room r=S.World.Rooms[d.To];
                if(Needs(r))
                {
                    if(revisitAfter.GetValueOrDefault(d.To)<=S.Data.Taken.Count)return a.Item2??d;
                    fallback??=a.Item2??d;
                    continue;
                }
                q.Enqueue((r,a.Item2??d));
            }
        }
        if(fallback!=null)return fallback;
        throw new Exception($"Dead end after {S.Data.Taken.Count} at {Room.Id}. Copper {P.Bag["copper"]}");
    }
    Site? destination;
    void Plan()
    {
        if(game.Mode==Screen.Talk){input.Pressed.Add(Enter);return;}
        if(S.Puzzle!=null){Puzzle(S.Puzzle);return;}
        var nearest=S.Battle.Mobs.MinBy(m=>Vector2.DistanceSquared(m.Pos,P.Pos));
        if(nearest!=null && (!Room.Outside||Vector2.Distance(P.Pos,nearest.Pos)<35 && stuck<90))
        {
            Fight(nearest);source="";return;
        }
        destination??=(Site?)Find(Room)??Next();
        if(S.Nearby()==destination)
        {
            input.Pressed.Add(E);destination=null;source="";return;
        }
        Walk(destination.Pos);
        if(Room.Outside)input.Held.Add(Space);
    }
    public void Play()
    {
        int since=0;
        while(!S.Data.Finished)
        {
            if(Room.Id!=last)
            {
                last=Room.Id;entries++;since=0;destination=null;source="";
            }
            if(Vector2.Distance(lastPos,P.Pos)<2)stuck++;else{stuck=0;lastPos=P.Pos;}
            if(++ticks>600000 || ++since>4600)
                throw new Exception($"Pilot blocked {Room.Id} tick {ticks} at {P.Pos} target {destination?.Pos}, {S.Puzzle?.Task} progress {S.Puzzle?.Progress}, {S.Data.Taken.Count} checks, {P.Hp} hp, {S.Data.Deaths} deaths, {S.Battle.Mobs.Count} mobs, {P.Active}");
            input.Held.Clear();input.Pressed.Clear();
            int losses=S.Data.Deaths;
            Plan();game.Tick(input);
            if(S.Data.Deaths>losses)
            {
                revisitAfter[last]=S.Data.Taken.Count+15;
                defeats[last]=defeats.GetValueOrDefault(last)+1;
            }
        }
        Console.WriteLine($"Input replay {S.Data.Config.Seed} cleared. {ticks} ticks, {entries} room visits, {S.Data.Taken.Count} checks, {S.Data.Kills} kills, {S.Data.Deaths} falls.");
    }
}
