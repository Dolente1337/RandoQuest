namespace RandoQuest;

static partial class Checks
{
    public static void Paths(Atlas world)
    {
        int n=0;
        foreach(Room r in world.Rooms.Values)
        {
            var land=Builder.Build(r);
            var map=land.Tiles;
            if(r.Task=="bridge")
            {
                var bridge=Causeway.Plans[r.Dungeon];
                Expect(!map.Clear(bridge.Release,bridge.Landing,5,Travel.Foot) && map.Clear(bridge.Release,bridge.Landing),r.Id+" drawbridge");
                bridge.Lower(map);
            }
            HashSet<(int,int)> seen=new();
            Queue<(int,int)> q=new();
            var center=(map.W/2,map.H/2);
            q.Enqueue(center); seen.Add(center);
            while(q.TryDequeue(out var pos))
            {
                var (x,y)=pos;
                foreach(var (a,b) in new[]{(x-1,y),(x+1,y),(x,y-1),(x,y+1)})
                    if(map.Walk(a,b) && map.Fits(Terrain.Point(a,b)) && seen.Add((a,b)))q.Enqueue((a,b));
            }
            void Check(int x,int y)
            {
                Expect(seen.Contains((x,y)) && map.Fits(Terrain.Point(x,y)),r.Id+" unreachable "+x+","+y);
                n++;
            }
            foreach(var path in land.Paths)
            {
                Expect(!seen.Contains((path.Site.X,path.Site.Y)),r.Id+" shortcut bypasses "+path.Site);
                Check((int)path.Approach.X>>4,(int)path.Approach.Y>>4);
                foreach(var span in path.Spans)
                {
                    Expect(!span.Open(map) && map.Fits(span.End) && map.Fits(span.Start),r.Id+" unsafe landing");
                    foreach(string tool in span.Shape.Choices)
                    {
                        if(tool=="hook" || tool=="wind")
                            Expect(map.Clear(span.Start,span.End,5,tool=="hook"?Travel.Chain:Travel.Glide),r.Id+" blocked "+tool);
                    }
                }
            }
            foreach(var s in Builder.Sites(r))
            {
                if(land.Route(s)!=null)continue;
                if(map.Props[s.X+s.Y*map.W]==0)Check(s.X,s.Y);
                else
                {
                    Expect(seen.Any(a=>System.Numerics.Vector2.Distance(Terrain.Point(a.Item1,a.Item2),s.Pos)<21),r.Id+" prop out of reach");
                    n++;
                }
            }
            if(!r.Outside)
            {
                var trial=new Trial(r);
                if(r.Task=="fight")
                    foreach(var pos in land.Spawns)Check((int)pos.X>>4,(int)pos.Y>>4);
                else if(trial.Push)
                {
                    Check((int)trial.Block.X>>4,(int)trial.Block.Y>>4);
                    Check((int)trial.Goal.X>>4,(int)trial.Goal.Y>>4);
                }
                else if(r.Task=="boss")Check(map.W/2,map.H/2-1);
                else if(r.Task!="")
                    foreach(var point in trial.Points)
                    {
                        int x=(int)point.X>>4,y=(int)point.Y>>4;
                        if(r.Task=="gust")
                        {
                            Check(x,y+2);Check(x,y-2);
                            Expect(!map.Walk(x,y) && map.Clear(Terrain.Point(x,y+2),Terrain.Point(x,y-2),5,Travel.Glide),"Galleon crossing");
                        }
                        else Check(x,y);
                    }
            }
            if(r.Outside)
                foreach(var pos in land.Spawns)
                    Expect(map.Fits(pos,7,Travel.Enemy),r.Id+" unsafe patrol post");
            if(r.Outside && Atlas.Regions[r.Region].Biome=="town") Expect(land.Houses.Count>=3,"Town");
            var list=Builder.Sites(r).ToArray();
            foreach(var site in list)
            foreach(var other in list)
                if(!ReferenceEquals(site,other))
                    Expect(System.Numerics.Vector2.Distance(site.Pos,other.Pos)>20,r.Id+" overlapping sites");
        }
        Console.WriteLine($"\n{n} reachable markers on {world.Rooms.Count} maps.");
    }
}
