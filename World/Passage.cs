using System.Numerics;
namespace RandoQuest;

record Obstacle(char Tile,string Tools,string Hint)
{
    public readonly string[] Choices=Tools.Split('/');
    public bool Accepts(string tool)=>Array.IndexOf(Choices,tool)>=0;
    public bool Possible(Bag bag)
    {
        foreach(string tool in Choices)if(bag.Has(tool))return true;
        return false;
    }
    public bool Span=>Accepts("hook") || Accepts("wind") || Accepts("tide") || Tile=='l';
    static readonly Obstacle[] shapes={
        new('a',"hook","AIM THE CHAIN AT THE BRASS RING"),
        new('j',"wind","GLIDE WITH THE UPDRAFT"),
        new('g',"hook/wind","GRAPPLE THE RING OR GLIDE"),
        new('s',"tide","WADE THROUGH THE CURRENT WITH TIDE BOOTS"),
        new('u',"hook/tide","GRAPPLE THE RING OR WADE ACROSS"),
        new('v',"vine/tide","WAKE THE ROOTS OR WADE ACROSS"),
        new('f',"frost/wind","FREEZE THE VENT OR GLIDE OVER IT"),
        new('L',"frost","COOL THE LAVA WITH A FROST VOLLEY"),
        new('l',"lens","RAISE THE LENS TO REVEAL THE PATH"),
        new('D',"lens/bomb","REVEAL THE HIDDEN PATH OR BLAST THE CRACK"),
        new('C',"bomb","SET A BOMB BY THE FRACTURE"),
        new('F',"bomb/fire","BLAST OR BURN THE DRY BRAMBLES"),
        new('B',"fire","BURN THE BRAMBLES WITH AN EMBER"),
        new('I',"fire","MELT THE ICE WITH AN EMBER"),
        new('V',"vine","PLAY THE FLUTE BESIDE THE ROOTS"),
        new('R',"vine/fist","WAKE THE ROOTS OR LIFT THE STONE"),
        new('M',"fist","LIFT THE BOULDER WITH THE GAUNTLETS"),
        new('Z',"fist/bomb","LIFT OR BLAST THE CRACKED BOULDER"),
        new('P',"prism","SHINE A PRISM RAY INTO THE CRYSTAL"),
        new('Q',"prism/fist","REFRACT LIGHT OR LIFT THE CRYSTAL"),
        new('b',"bell","SOUND THE BELL AT THE RESONATOR"),
        new('n',"lantern","RAISE THE LANTERN TO PART THE GLOOM"),
        new('N',"bomb/lantern","LIGHT THE TUNNEL OR BLAST A WAY THROUGH")
    };
    public static readonly Obstacle Ice=shapes.Single(s=>s.Tile=='I');
    public static Obstacle For(Term[] group)
    {
        foreach(var shape in shapes)
            if(shape.Choices.Length==group.Length && group.All(t=>t.Count==1 && shape.Accepts(t.Id)))return shape;
        throw new InvalidDataException("No physical route for "+string.Join("/",group.Select(t=>t.Id)));
    }
}

sealed class Crossing(Obstacle shape,Vector2 start,Vector2 end,Vector2[] tiles)
{
    public readonly Obstacle Shape=shape;
    public readonly Vector2 Start=start,End=end;
    public readonly Vector2[] Tiles=tiles;
    public Vector2 Direction=>Battle.Dir(End-Start);
    public bool Open(Terrain t)=>Terrain.Ground(t.At(Tiles[0]));
    public bool Contains(Vector2 pos)=>Tiles.Any(p=>MathF.Abs(p.X-pos.X)<8 && MathF.Abs(p.Y-pos.Y)<8);
    public string Key(string room)=>room+"/span/"+(int)End.X+"/"+(int)End.Y;
    public char Result=>Shape.Tile switch
    {
        'l' or 'D'=>'^','L' or 'f'=>'o','v' or 'V' or 'a' or 'u' or 'g' or 'j'=>'=',_=>'+'
    };
}

sealed class Passage(Site site,Vector2 approach,List<Crossing> spans)
{
    public readonly Site Site=site;
    public readonly Vector2 Approach=approach;
    public readonly List<Crossing> Spans=spans;
    public Crossing? Next(Terrain t)=>Spans.FirstOrDefault(b=>!b.Open(t));
    public static List<Passage> Build(Room r,Terrain t)
    {
        var result=new List<Passage>();
        var reserved=new HashSet<Vector2>();
        var sites=Builder.Sites(r).ToArray();
        foreach(var s in sites)reserved.Add(s.Pos);
        foreach(var s in sites.OrderByDescending(s=>s is Door {Kind:"road"}))
        {
            if(s is Door {Kind:"mirror"})continue;
            Rule rule=s is Door d?d.Gate:((Check)s).Gate;
            if(rule.Terrain.Length==0)continue;
            bool outside=r.Outside;
            Vector2 toward=Terrain.Point(t.W/2,t.H/2)-s.Pos;
            var axes=new[]{Vector2.UnitY,Vector2.UnitX,-Vector2.UnitX,-Vector2.UnitY};
            bool placed=false;
            foreach(var axis in axes.OrderByDescending(a=>Vector2.Dot(a,toward)+(s is Door {Kind:"cave" or "vault"}?a.Y*180:0)))
            {
                bool edge=s.X==1 || s.Y==1 || s.X==t.W-2 || s.Y==t.H-2;
                if(edge && Vector2.Dot(toward,axis)<=0)continue;
                Vector2 side=new(-axis.Y,axis.X);
                Vector2 At(int step,int offset=0)=>s.Pos+16*(axis*step+side*offset);
                var spans=new List<Crossing>();
                Dictionary<Vector2,char> plan=new();
                int at=0;
                foreach(var obstacle in rule.Terrain.Reverse())
                {
                    var shape=obstacle.Tile=='B' && Atlas.Regions[r.Region].Biome=="snow"?Obstacle.Ice:obstacle;
                    int length=outside && shape.Span?shape.Tile=='a'?4:2:1;
                    int width=outside && shape.Span?1:0;
                    List<Vector2> cells=new();
                    for(int i=at+1;i<=at+length;i++)
                    {
                        for(int k=-width;k<=width;k++)
                        {
                            cells.Add(At(i,k));
                            plan[At(i,k)]=shape.Tile;
                        }
                        plan[At(i,-width-1)]=plan[At(i,width+1)]='#';
                    }
                    int next=at+length+1;
                    spans.Insert(0,new(shape,At(next),At(at),cells.ToArray()));
                    plan[At(at,-1)]=plan[At(at,1)]='#';
                    if(at>0)plan[At(at)]='+';
                    at=next;
                }
                for(int k=-1;k<=1;k++)plan[At(-1,k)]='#';
                plan[At(at)]=',';
                if(plan.Keys.Any(v=>reserved.Contains(v) || t.At(v)=='H' || v.X<0 || v.Y<0 || v.X>=t.W*16 || v.Y>=t.H*16))continue;
                foreach(var (v,c) in plan)
                {
                    t[(int)v.X>>4,(int)v.Y>>4]=c;
                    reserved.Add(v);
                }
                t[s.X,s.Y]='+';
                result.Add(new(s,At(at),spans));placed=true;break;
            }
            if(!placed)throw new InvalidDataException("No approach in "+r.Id+" at "+s.Pos);
        }
        Connect(t,sites,result,reserved);
        return result;
    }

    // Only carve around a new outcrop when it cuts an existing footpath.
    static void Connect(Terrain t,Site[] sites,List<Passage> passages,HashSet<Vector2> reserved)
    {
        if(passages.Count==0)return;
        var goals=sites.Select(s=>passages.Find(p=>p.Site==s)?.Approach??s.Pos);
        var protectedCells=passages.Select(p=>p.Site.Pos).ToHashSet();
        int center=t.H/2*t.W+t.W/2;
        int[] cost=new int[t.Cells.Length],previous=new int[cost.Length];
        Array.Fill(cost,int.MaxValue);
        PriorityQueue<int,int> queue=new();
        queue.Enqueue(center,0);cost[center]=0;
        int[] steps={-1,1,-t.W,t.W};
        while(queue.TryDequeue(out int k,out int price))
        {
            if(price!=cost[k])continue;
            foreach(int step in steps)
            {
                int next=k+step,x=next%t.W,y=next/t.W;
                if(x<=0 || x>=t.W-1 || y<=0 || y>=t.H-1 || t[x,y]=='H')continue;
                var pos=Terrain.Point(x,y);
                if(protectedCells.Contains(pos) || !t.Walk(x,y) && reserved.Contains(pos))continue;
                int value=price+(t.Walk(x,y)?1:1000);
                if(cost[next]<=value)continue;
                cost[next]=value;previous[next]=k;queue.Enqueue(next,value);
            }
        }
        foreach(var goal in goals)
        {
            int k=((int)goal.Y>>4)*t.W+((int)goal.X>>4);
            if(cost[k]==int.MaxValue)throw new InvalidDataException("Isolated path "+goal);
            for(;k!=center;k=previous[k])
                if(!t.Walk(k%t.W,k/t.W))t.Cells[k]=t.Cells[k]=='~'?'=':',';
        }
    }
}
