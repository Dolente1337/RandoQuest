using System.Numerics;
namespace RandoQuest;

record District(string Name,string[] Plans,char Lift,char Material,int Floor,int Trim,string Note);
static class Chambers
{
    static readonly District[] districts=Catalog.Rows("chambers").Select(a=>new District(a[0],a[1].Split(' '),
        a[2][0],a[3][0],Catalog.Hex(a[4]),Catalog.Hex(a[5]),a[6])).ToArray();
    record Brush(char Tile,int X,int Y,int Right,int Bottom);
    static readonly Dictionary<string,Brush[]> plans=Catalog.Rows("blueprints").ToDictionary(a=>a[0],a=>
        a[1].Split(';').Select(b=>
        {
            var args=b.Split(' ');
            var v=args.Skip(1).Select(int.Parse).ToArray();
            return new Brush(args[0][0],v[0],v[1],v.Length>2?v[2]:v[0],v.Length>2?v[3]:v[1]);
        }).ToArray());
    public static District Style(int n)=>districts[n];
    public static int CenterX(int n)=>n switch{1 or 6 or 9=>18,2 or 4 or 10=>17,_=>16};
    public static int CenterY(int n)=>n switch{0 or 3 or 5 or 8 or 10=>10,_=>9};
    public static string Name(Room room)
    {
        if(room.Task=="bridge")return Causeway.Plans[room.Dungeon].Name;
        if(room.Task=="boss")return Catalog.Foes[17+room.Dungeon].Name;
        return Plan(room) switch
        {
            "arbor"=>"The Tangle","shaft"=>"Ore Chute","harbor"=>"Low Wharf","lantern"=>"Lantern Walk",
            "nave"=>"Crown Hall","cloister"=>"West Cloister","gantry"=>"Chain Bridge","weir"=>"Mill Weir",
            "organ"=>"Reed Gallery","grove"=>"Old Orchard","foundry"=>"Casting Floor","reef"=>"Salt Reaches",
            "bastion"=>"Inner Ward","court"=>"Cistern Court","arcade"=>"Twin Colonnade","gallery"=>"High Gallery",
            "deck"=>"Quarterdeck","gorge"=>"The Cleft","pools"=>"Spillway","basin"=>"Sluice Basin",
            "press"=>"Piston Hall","meadow"=>"Wind Court","quarry"=>"Blast Gallery","forge"=>"Copper Run",
            "eclipse"=>"Umbra","web"=>"The Shuttle","loom"=>"Weaver's Loft","furnace"=>"Glass Kiln",
            "scales"=>"The Counterweight","rigging"=>"Torn Rigging","choir"=>"Chancel","rosary"=>"Belfry",
            "garden"=>"Seed Beds","prism"=>"Hall of Mirrors","sanctuary"=>"Winter Chapel",
            string name=>char.ToUpperInvariant(name[0])+name[1..]
        };
    }
    public static string Plan(Room r)
    {
        if(r.Cave)return ((int.Parse(r.Id[1..r.Id.IndexOf('.')])+r.GY)%3) switch
        {0=>"cavern",1=>"hollow",_=>"karst"};
        return Style(r.Dungeon).Plans[r.Id[^1]-'A'];
    }
    static void Arena(Terrain t,int n)
    {
        int cx=t.W/2,cy=t.H/2;
        for(int y=1;y<t.H-1;y++)
        for(int x=1;x<t.W-1;x++)
        {
            int dx=Math.Abs(x-cx),dy=Math.Abs(y-cy);
            int edge=cx-dx+cy-dy;
            if(edge<6+n%3 || dy>cy-3 && dx>cx-7)continue;
            char tile=dx==0 || dy==0?',':'.';
            if(n is 0 or 8 && dx>6 && (dy==5 || dy==6))tile=':';
            if(n==3 && dx==9 && dy<4)tile='?';
            if(n==2 && dx>6 && dy is 4 or 5)tile='~';
            if(n is 1 or 4 && dx==9 && dy==4)tile='!';
            if(n is 5 or 7 && dx==10 && dy==5)tile='p';
            if(n==6 && dx==10 && dy>3)tile='a';
            if(n is 9 or 10 && dx+dy==10)tile='+';
            t[x,y]=tile;
        }
    }
    public static Terrain Create(Room r,List<Vector2> spawns)
    {
        bool boss=r.Task=="boss";
        int n=r.Dungeon;
        Terrain t=boss?new(CenterX(n)*2+1,CenterY(n)*2+1):new(27,15);
        Array.Fill(t.Cells,'_');
        if(boss)Arena(t,n);
        else
            foreach(var b in plans[Plan(r)])
                for(int y=b.Y;y<=b.Bottom;y++)
                for(int x=b.X;x<=b.Right;x++)
                    t[x,y]=b.Tile=='x'?Style(n).Material:b.Tile;
        if(r.Task=="bridge")Causeway.Plans[n].Build(t);
        foreach(var s in Builder.Sites(r))
        {
            int x=s.X,y=s.Y;
            if(s is Door {Kind:not "sluice"})
            {
                int dx=x==1?1:x==t.W-2?-1:0,dy=y==1?1:y==t.H-2?-1:0;
                if(dx==0 && dy==0)dx=Math.Sign(t.W/2-x);
                for(int k=0;k<12;k++)
                {
                    int u=x+k*dx,v=y+k*dy;
                    if(k>0 && t.Walk(u,v))break;
                    t[u,v]=',';
                    if(dx!=0 && t[u,v+1]=='_')t[u,v+1]='.';
                    if(dy!=0 && t[u+1,v]=='_')t[u+1,v]='.';
                }
            }
            t[x,y]='+';
        }
        if(r.Task=="gust")
            foreach(var point in new Trial(r).Points)
                for(int i=-1;i<=1;i++)t[((int)point.X>>4)+i,(int)point.Y>>4]='j';
        if(r.Task=="fight")
        {
            var formation=r.Cave?new[]{(10,6),(17,5),(13,9)}:r.Id.EndsWith(".H")?
                new[]{(13,5),(9,6),(17,6),(8,9),(18,9)}:new[]{(13,6),(8,5),(18,9),(16,5),(9,9)};
            foreach(var (x,y) in formation)
            {
                if(!t.Walk(x,y))t[x,y]='.';
                spawns.Add(Terrain.Point(x,y));
            }
        }
        return t;
    }
    public static void Outline(Terrain t)
    {
        for(int y=0;y<t.H;y++)
        for(int x=0;x<t.W;x++)
        {
            if(t[x,y]!='_')continue;
            for(int j=-1;j<=1;j++)
            for(int i=-1;i<=1;i++)
                if(t[x+i,y+j] is not ('_' or '#'))t[x,y]='#';
        }
    }
}
