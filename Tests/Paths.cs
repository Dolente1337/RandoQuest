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
            HashSet<(int,int)> seen=new();
            Queue<(int,int)> q=new();
            var center=(map.W/2,map.H/2);
            q.Enqueue(center); seen.Add(center);
            while(q.TryDequeue(out var pos))
            {
                var (x,y)=pos;
                foreach(var (a,b) in new[]{(x-1,y),(x+1,y),(x,y-1),(x,y+1)})
                    if(map.Walk(a,b) && seen.Add((a,b)))q.Enqueue((a,b));
            }
            void Check(int x,int y)
            {
                Expect(seen.Contains((x,y)) && map.Fits(Terrain.Point(x,y)),r.Id+" unreachable "+x+","+y);
                n++;
            }
            foreach(var s in Builder.Sites(r)) Check(s.X,s.Y);
            if(!r.Outside)
            {
                foreach(var point in new Trial(r).Points.Concat(land.Spawns)) Check((int)point.X>>4,(int)point.Y>>4);
            }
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
