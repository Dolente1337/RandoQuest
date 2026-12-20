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
        if(Vector2.DistanceSquared(target,goal)>4*4 || source!=Room.Id || route.Count==0 || stuck%45==43)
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
                    if(!t.Walk(x,y)||prev[k]!=0||k!=dest && !t.Fits(Terrain.Point(x,y)))continue;
                    if(avoid && k!=dest && S.Puzzle!.Points.Any(p=>p!=target && Vector2.Distance(Terrain.Point(x,y),p)<16))continue;
                    prev[k]=a;q.Enqueue(k);
                }
            }
            if(prev[dest]==0)throw new Exception($"Route {Room.Id} {P.Pos} -> {target}");
            var stack=new Stack<Vector2>();
            for(int k=dest;k!=index;k=prev[k])stack.Push(Terrain.Point(k%t.W,k/t.W));
            if(stack.Count>0 && !t.Clear(P.Pos,stack.Peek(),5,Travel.Foot))route.Enqueue(Terrain.Point(index%t.W,index/t.W));
            while(stack.Count>0)route.Enqueue(stack.Pop());
        }
        while(route.TryPeek(out var point) && Vector2.Distance(P.Pos,point)<2.7f)route.Dequeue();
        Head((route.Count==0?target:route.Peek())-P.Pos);
    }
    void Equip(string item)
    {
        if(item==""||P.Active==item)return;
        if(!S.Bag.Has(item))throw new Exception($"{Room.Id} needs {item}");
        if(P.Carry)
        {
            if(P.Cooldown==0)input.Pressed.Add(X);
            return;
        }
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
        string answer=S.Battle.Counter(mob);
        if(answer!="" && answer!="tide")weapon=answer;
        Equip(weapon);
        var delta=mob.Pos-P.Pos;
        if(answer!="" && answer!="tide")
        {
            if(delta.Length()>22)Head(delta);
            else if(P.Cooldown==0)Head(delta);
            if(P.Active==answer && delta.Length()<(answer switch{"fist"=>42,"bomb"=>53,"wind"=>59,"lantern"=>46,_=>105}))
                input.Held.Add(X);
            if(P.Hp<=P.Bag.MaxHp-4 && P.Salves>0)input.Pressed.Add(R);
            return;
        }
        if(mob.Exposed)
        {
            Vector2 point=mob.Pos+mob.Core*31;
            if(Vector2.Dot(Battle.Dir(-delta),mob.Core)<.45f)
            {
                Vector2 tangent=new(-mob.Core.Y,mob.Core.X);
                if(Vector2.Dot(tangent,-delta)<0)tangent=-tangent;
                Head(point+tangent*24-P.Pos);
                if(delta.Length()<30 && P.Rest==0)input.Pressed.Add(Shift);
            }
            else
            {
                Head(delta);input.Held.Add(Space);input.Held.Add(X);
            }
            return;
        }
        bool circle=mob.Boss && mob.Ward>0 && !mob.Exposed && attempt>0;
        var side=new Vector2(-delta.Y,delta.X)*(attempt%2==0?1:-1);
        if(mob.Boss && attempt>0 && weapon=="fist")
        {
            float radius=mob.Ward>0 && !mob.Exposed?58:32;
            if(delta.Length()>radius+4)Head(delta);
            else if(delta.Length()<radius-4)Head(-delta);
            else Head(side);
            if(delta.Length()<43)input.Held.Add(X);
            if(delta.Length()<31)input.Held.Add(Space);
            if(P.Hp<=P.Bag.MaxHp-4 && P.Salves>0)input.Pressed.Add(R);
            if(P.Invuln<5 && P.Rest==0 && (delta.Length()<24 || S.Battle.Shots.Any(b=>b.Hostile && Vector2.Distance(b.Pos+b.Velocity*6,P.Pos)<16)))input.Pressed.Add(Shift);
            return;
        }
        if(circle)Head(side+Terrain.Point(S.Land.Tiles.W/2,S.Land.Tiles.H/2)-P.Pos);
        else if(delta.Length()>9)Head(delta);
        input.Held.Add(Space);input.Held.Add(X);
        bool path=!Room.Outside && !S.Land.Tiles.Clear(P.Pos,mob.Pos,5,Travel.Foot);
        if(path)
        {
            input.Held.Clear();
            Walk(mob.Pos);
        }
        else if(!S.Land.Tiles.Clear(P.Pos,mob.Pos))Walk(mob.Pos);
        if(P.Hp<=P.Bag.MaxHp-4 && P.Salves>0)input.Pressed.Add(R);
        bool incoming=S.Battle.Shots.Any(b=>b.Hostile && Vector2.Distance(b.Pos+b.Velocity*6,P.Pos)<16);
        if(!path && P.Invuln<5 && P.Rest==0 && (delta.Length() is >36 and <62 || mob.Boss && delta.Length()<24 || incoming))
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
        if(trial.Tool!="" && P.Active!=trial.Tool || P.Roll>0 || P.Airborne)return;
        if(trial.Task=="current")
        {
            var river=trial.River[Array.IndexOf(trial.Lamps,0)];
            if(trial.RiverTool=="tide")
            {
                if(!trial.Armed)Walk(river.Start);
                else Head(river.End-P.Pos);
            }
            else Traverse(river);
            return;
        }
        if(trial.Task=="kindle")
        {
            Vector2 brazier=trial.Points[Array.IndexOf(trial.Lamps,0)];
            if(Vector2.Distance(P.Pos,brazier)>18)Walk(brazier);
            else if(P.Cooldown==0)input.Pressed.Add(X);
            return;
        }
        if(trial.Bridge is Causeway bridge)
        {
            var pedal=trial.Points[trial.Progress];
            if(Vector2.Distance(P.Pos,pedal)>4)Walk(pedal);
            else if(trial.Shooting && P.Cooldown==0)
            {
                Head(trial.Pin(trial.Progress)-P.Pos);input.Pressed.Add(X);
            }
            else if(bridge.Drive=="strike")input.Held.Add(Space);
            return;
        }
        if(trial.Channel is Crossing span)
        {
            if(trial.Tool=="")Walk(span.Tiles[^1]);
            else Traverse(span);
            return;
        }
        if(trial.Covers.Count>0)
        {
            Vector2 point=trial.Covers[0];
            FireAt(point);return;
        }
        if(trial.Task=="stone")
        {
            Vector2 pos=(trial.Carried?trial.Goal:trial.Block)+new Vector2(0,16);
            if(Vector2.Distance(P.Pos,pos)>3.5f)Walk(pos);
            else if(P.Cooldown==0){input.Held.Add(Up);input.Pressed.Add(X);source="";}
            return;
        }
        if(trial.Push)
        {
            if(trial.Sliding>0)return;
            if(trial.Task=="weights" && trial.Block==trial.Goal){Walk(trial.Points[0]);return;}
            Vector2 diff=trial.Goal-trial.Block;
            Vector2 pos=trial.Block-(diff.X!=0?new Vector2(Math.Sign(diff.X),0):new Vector2(0,Math.Sign(diff.Y)))*16;
            if(Vector2.Distance(P.Pos,pos)<4)input.Pressed.Add(E);else Walk(pos);
            return;
        }
        if(trial.Fixture){Fixtures(trial);return;}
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
            "step" or "chime" or "grow"=>trial.Order[trial.Progress],
            "pairs"=>trial.Pair<0?Array.IndexOf(trial.Lamps,0):Enumerable.Range(0,4).First(z=>z!=trial.Pair && trial.Rune(z)==trial.Rune(trial.Pair)),
            "flip"=>Switch(trial),"beam"=>Array.FindIndex(trial.Lamps,k=>k!=0),
            _=>Array.IndexOf(trial.Lamps,0)
        };
        if(trial.Task=="beam" && i<0)
        {
            Vector2 line=Terrain.Point(13,9);
            if(Vector2.Distance(P.Pos,line)>4)Walk(line);
            else if(P.Cooldown==0){input.Held.Add(Up);input.Pressed.Add(X);}
            return;
        }
        Vector2 target=trial.Points[i];
        if(trial.Circuit==0){FireAt(target);return;}
        if(trial.Circuit is 5 or 8)
        {
            if(Vector2.Distance(P.Pos,target)<11)input.Held.Add(X);else Walk(target);
            return;
        }
        switch(trial.Task)
        {
            case "race":case "step":
                Walk(target,true);
                break;
            case "chime":case "grow":
                if(Vector2.Distance(P.Pos,target)<15)input.Held.Add(X);else Walk(target);
                break;
            case "pairs":case "flip":case "beam":
                if(Vector2.Distance(P.Pos,target)<15)input.Pressed.Add(E);else Walk(target);
                break;
            case "gust":
                Vector2 launch=target+new Vector2(0,32);
                if(Vector2.Distance(P.Pos,launch)>3.5f)Walk(launch);
                else if(P.Cooldown==0){input.Held.Add(Up);input.Held.Add(X);}
                break;
            default:
                FireAt(target);break;
        }
        void FireAt(Vector2 point)
        {
                Vector2 line=point+new Vector2(0,32);
                if(Vector2.Distance(P.Pos,line)>4)Walk(line);
                else if(P.Cooldown==0 && !S.Battle.Shots.Any(b=>b.Kind=="bomb"))
                {input.Held.Add(Up);input.Held.Add(X);}
        }
    }
    void Fixtures(Trial trial)
    {
        int i=Enumerable.Range(0,trial.Points.Length).FirstOrDefault(j=>trial.Lamps[j]==0);
        Vector2 point=trial.Points[i];
        switch(trial.Task)
        {
            case "still":
                if(Vector2.Distance(P.Pos,point)>4)Walk(point);
                break;
            case "shutters":
                if(trial.Progress==i+1)Walk(point);
                else if(Vector2.Distance(P.Pos,trial.Center)<12)input.Pressed.Add(E);
                else Walk(trial.Center);
                break;
            case "dodge":
                var launch=point-new Vector2(18,0);
                if(Vector2.Distance(P.Pos,launch)>3)Walk(launch);
                else if(P.Rest==0){input.Held.Add(Right);input.Pressed.Add(E);}
                break;
            case "sweep":
                var stance=point-new Vector2(16,0);
                if(Vector2.Distance(P.Pos,stance)>4)Walk(stance);
                else {Head(point-P.Pos);input.Held.Add(Space);}
                break;
            case "tune":
                if(Vector2.Distance(P.Pos,trial.Points[0])<13)input.Pressed.Add(E);
                else Walk(trial.Points[0]);
                break;
            case "trace":
                if(P.Reveal==0)input.Held.Add(X);
                else Walk(point);
                break;
            case "align":
                i=Enumerable.Range(0,trial.Points.Length).FirstOrDefault(j=>trial.Lamps[j]!=trial.Mark(j));
                if(P.Reveal<75)input.Held.Add(X);
                else if(Vector2.Distance(P.Pos,trial.Points[i])<13)input.Pressed.Add(E);
                else Walk(trial.Points[i]);
                break;
            default:
                var target=trial.Task=="fuselink"?trial.Center-new Vector2(22,0):trial.Center;
                if(Vector2.Distance(P.Pos,target)>3.5f)Walk(target);
                else if(P.Cooldown==0 && !S.Battle.Shots.Any(b=>b.Kind=="bomb"))
                {
                    if(trial.Task=="focus")Head(point-P.Pos);
                    if(trial.Task=="fuselink")input.Held.Add(Right);
                    input.Pressed.Add(X);
                }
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
    void Traverse(Crossing span)
    {
        if(P.Airborne || S.Battle.Shots.Any(s=>!s.Hostile && s.Kind is "hook" or "bomb"))return;
        string tool=span.Shape.Choices.First(S.Bag.Has);
        Equip(tool);
        if(Vector2.Distance(P.Pos,span.Start)>2.6f){Walk(span.Start);return;}
        if(P.Active!=tool || P.Cooldown>0 || P.Hurt>0 || P.Recovery>1)return;
        Head(span.Direction*20);input.Pressed.Add(X);source="";
    }
    Site? destination;
    void Plan()
    {
        if(game.Mode is Screen.Talk or Screen.Opening){input.Pressed.Add(Enter);return;}
        if(P.Hp<=0 || P.Airborne || P.Roll>0)return;
        if(S.Puzzle!=null){Puzzle(S.Puzzle);return;}
        var nearest=S.Battle.Mobs.MinBy(m=>Vector2.DistanceSquared(m.Pos,P.Pos));
        if(nearest!=null && (!Room.Outside||Vector2.Distance(P.Pos,nearest.Pos)<43 && S.Land.Tiles.Clear(P.Pos,nearest.Pos,5,Travel.Foot)))
        {
            Fight(nearest);
            if(S.Nearby()!=null)input.Pressed.Remove(Shift);
            return;
        }
        if(destination is Check claimed && S.Data.Taken.Contains(claimed.Id))destination=null;
        destination??=(Site?)Find(Room)??Next();
        if(S.Land.Route(destination)?.Next(S.Land.Tiles) is Crossing span){Traverse(span);return;}
        if(S.Nearby()==destination)
        {
            if(destination is Door {Kind:"mirror"})
            {
                Equip("bell");
                if(P.Active!="bell" || P.Cooldown>0 || P.Recovery>1 || P.Hurt>0 || S.Battle.Frozen)return;
                input.Pressed.Add(X);
            }
            else input.Pressed.Add(E);
            destination=null;source="";return;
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
                throw new Exception($"Pilot blocked {Room.Id} tick {ticks} at {P.Pos} target {destination?.Pos}, {S.Puzzle?.Task} progress {S.Puzzle?.Progress}, {S.Data.Taken.Count} checks, {P.Hp} hp, {S.Data.Deaths} deaths, {S.Battle.Mobs.Count} mobs ({S.Battle.Mobs.FirstOrDefault()?.Hp} hp, ward {S.Battle.Mobs.FirstOrDefault()?.Ward}), {P.Active} blocked by {(destination==null?null:S.Land.Route(destination)?.Next(S.Land.Tiles)?.Shape.Tools)} near {S.Nearby()?.Pos}, destination {destination}, tiles {S.Land.Tiles.At(P.Pos)} / {(destination==null?' ':S.Land.Tiles.At(destination.Pos))}, taken {destination is Check check && S.Data.Taken.Contains(check.Id)}, freeze {S.Battle.Stop}, goal {goal}, next {route.FirstOrDefault()}");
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
