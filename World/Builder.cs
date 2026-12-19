using System.Numerics;
namespace RandoQuest;

record Building(int X,int Y,int Style);
record Landscape(Terrain Tiles,List<Building> Houses,List<Vector2> Spawns,List<Passage> Paths)
{
    public Passage? Route(Site s)=>Paths.Find(p=>p.Site==s);
}

static class Builder
{
    static readonly string[][] Forms=Catalog.Rows("landforms").Select(a=>a[0].Split(';')).ToArray();
    static readonly Site[][] Posts=Catalog.Rows("patrols").Select(row=>row.Select(cell=>
    {
        var xy=cell.Split(' ');
        return new Site(int.Parse(xy[0]),int.Parse(xy[1]));
    }).ToArray()).ToArray();
    public static IEnumerable<Site> Sites(Room room)=>room.Doors.Cast<Site>().Concat(room.Checks);
    public static Landscape Build(Room r)
    {
        Dice random=new("terrain/"+r.Id);
        List<Building> houses=new();
        List<Vector2> spawns=new();
        Terrain t=r.Outside?new(55,39):new(27,15);
        var biome=Atlas.Regions[r.Region].Biome;
        Array.Fill(t.Cells,'.');
        void Blob(int cx,int cy,int w,int h,char c)
        {
            for(int y=cy-h;y<=cy+h;y++)
            for(int x=cx-w;x<=cx+w;x++)
            {
                float a=(x-cx)/(float)w,b=(y-cy)/(float)h;
                if(a*a+b*b<.86f+random.Pick(38)/100f) t[x,y]=c;
            }
        }
        void Paint(int cx,int cy,int radius,char c)
        {
            for(int y=cy-radius;y<=cy+radius;y++)
            for(int x=cx-radius;x<=cx+radius;x++)
            {
                if(x<=0 || y<=0 || x>=t.W-1 || y>=t.H-1) continue;
                t[x,y]=(t[x,y] is '~' or '=')?'=':c;
            }
        }
        void Path(int x,int y,int ex,int ey,int radius)
        {
            int cx=x,cy=y;
            bool horizontal=Math.Abs(ex-x)>Math.Abs(ey-y);
            int bend=horizontal?(ex+x)/2:(ey+y)/2;
            while(x!=ex || y!=ey)
            {
                Paint(x,y,radius,',');
                if(x!=ex && (horizontal || y==ey)) x+=Math.Sign(ex-x);
                else y+=Math.Sign(ey-y);
                if((horizontal && x==bend && y==cy) || (!horizontal && y==bend && x==cx)) horizontal=!horizontal;
            }
            Paint(ex,ey,1,',');
        }
        if(r.Outside)
        {
            foreach(var form in Forms[r.Region])
            {
                var a=form.Split(' ',StringSplitOptions.RemoveEmptyEntries);
                int x=int.Parse(a[1]),y=int.Parse(a[2]);
                Blob(r.Layer==0?x:54-x,r.Layer==0?y:38-y,int.Parse(a[3]),int.Parse(a[4]),a[0][0]);
            }
            bool rock=biome is "peak" or "lava" or "sand" or "ruin";
            foreach(var post in Posts[r.Region])
            {
                int x=r.Layer==0?post.X:54-post.X,y=r.Layer==0?post.Y:38-post.Y;
                if(t[x,y]=='.')Blob(x,y,2,1,':');
                if(t[x+2,y]=='.')Blob(x+2,y,1,1,rock?'%':'T');
            }
            for(int x=0;x<t.W;x++)
            for(int y=0;y<t.H;y++)
                if(x<2 || y<2 || x>=t.W-2 || y>=t.H-2) t[x,y]=rock?'#':'T';
            foreach(var site in Sites(r))
            {
                Path(27,19,site.X,site.Y,site is Door {Kind:"road"}?1:0);
                Paint(site.X,site.Y,1,'+');
                if(site is Door {Kind:"vault" or "cave"})
                {
                    for(int i=-2;i<=2;i++)
                    for(int j=1;j<=3;j++)
                    {
                        if(Math.Abs(i)==2 && j==3)continue;
                        int y=site.Y+j;
                        if(y<t.H-2 && t[site.X+i,y] is 'T' or '%')t[site.X+i,y]=j==3?':':',';
                    }
                }
            }
            Paint(27,19,2,'+');
            if(biome=="town")
            {
                var plans=r.Region==5?new[]{(21,13),(33,14),(18,26),(36,26),(13,9),(43,22)}:
                    new[]{(16,18),(22,18),(34,16),(40,16),(28,26),(36,24),(12,26)};
                foreach(var (cx,cy) in plans)
                {
                    if(Sites(r).Any(i=>Math.Abs(i.X-cx)<4 && Math.Abs(i.Y-cy)<5)) continue;
                    for(int y=cy-3;y<=cy+1;y++)
                    for(int x=cx-3;x<=cx+3;x++) if(!t.Walk(x,y)) t[x,y]='.';
                    for(int y=cy-2;y<=cy;y++)
                    for(int x=cx-2;x<=cx+2;x++) t[x,y]='H';
                    houses.Add(new(cx,cy,random.Pick(3)));
                    Paint(cx,cy+1,0,',');
                }
            }
            for(int y=2;y<t.H-2;y++)
            for(int x=2;x<t.W-2;x++)
            {
                if(biome=="snow" && t[x,y]=='%') t[x,y]='i';
                if(r.Layer==1 && t[x,y]=='~' && (x%11==5 || y%9==4))t[x,y]='?';
            }
        }
        else
        {
            bool boss=r.Task=="boss";
            for(int y=0;y<t.H;y++)
            for(int x=0;x<t.W;x++)
            {
                bool wall=x==0 || y==0 || x==26 || y==14;
                int edge=Math.Min(x,26-x)+Math.Min(y,14-y);
                if(wall || edge<(r.Cave?3+random.Pick(3):3))t[x,y]='#';
                else if(x==2||y==2||x==24||y==12)t[x,y]='+';
                else if((x==13 || y==7 || (x>=10 && x<=16 && y>=5 && y<=9)) && !r.Cave)t[x,y]=',';
            }
            if(!boss)
            {
                int pattern=r.Cave?(r.Region+2*r.Layer)%6:(r.Dungeon+r.GX*2+r.GY)%6;
                for(int y=2;y<13;y++)
                for(int x=3;x<24;x++)
                {
                    int dx=Math.Abs(x-13),dy=Math.Abs(y-7);
                    if(dx<2 || dy<2)continue;
                    bool obstacle=pattern switch
                    {
                        0=>dx==8 && dy>=3,1=>dx>8 && dy==4,2=>dx==6 && dy==4,
                        3=>dx>7 && dy==5,4=>dx==9 && dy>=2,_=>dx>=9 && dy>=4
                    };
                    if(obstacle) t[x,y]=r.Cave?'%':pattern%2==0?'#':'~';
                    if(r.Task=="fight" && !r.Cave)
                    {
                        bool cover=r.Dungeon switch
                        {
                            0 or 8=>dx==7 && dy is 2 or 3,
                            1 or 5=>dx==3 && dy==4 || dx==7 && dy==2,
                            2 or 6=>dx is 3 or 4 && dy==3,
                            3 or 7=>dx==7 && dy is 3 or 4,
                            _=>dx==3 && dy==3
                        };
                        if(cover)t[x,y]=r.Dungeon is 2 or 6?'~':'#';
                        if(dx==5 && dy==3 && r.Dungeon is 1 or 4 or 9 or 10)t[x,y]='!';
                    }
                    if(r.Task=="" && dx==4 && dy>=3)t[x,y]='~';
                }
            }
            if(r.Task=="gust")
                foreach(var point in new Trial(r).Points)
                    for(int i=-1;i<=1;i++)t[((int)point.X>>4)+i,(int)point.Y>>4]='j';
            if(r.Task=="stone")
                for(int y=5;y<10;y++)t[13,y]='#';
            if(r.Task=="beam")
                for(int x=9;x<=17;x++)if(x!=13)t[x,7]='+';
            if(r.Task=="grow")
                for(int x=9;x<=17;x++)t[x,8]=':';
            foreach(var s in Sites(r)) Paint(s.X,s.Y,0,'+');
            var formation=r.Cave?new[]{(10,6),(17,5),(13,9)}:r.Id.EndsWith(".H")?
                new[]{(13,5),(9,6),(17,6),(8,9),(18,9)}:new[]{(13,6),(8,5),(18,9),(16,5),(9,9)};
            foreach(var (x,y) in formation)spawns.Add(Terrain.Point(x,y));
        }
        var paths=Passage.Build(r,t);
        if(r.Outside)
        {
            var sites=Sites(r).ToArray();
            foreach(var check in r.Checks)
            {
                if(paths.Any(p=>p.Site==check))continue;
                t.Props[check.X+check.Y*t.W]=check.Kind switch{"Shop"=>8,"Villager"=>4,_=>6};
            }
            foreach(var post in Posts[r.Region])
            {
                int cx=r.Layer==0?post.X:54-post.X,cy=r.Layer==0?post.Y:38-post.Y;
                float best=65;
                Vector2 found=default;
                for(int y=Math.Max(3,cy-7);y<=Math.Min(35,cy+7);y++)
                for(int x=Math.Max(3,cx-7);x<=Math.Min(51,cx+7);x++)
                {
                    float d=(cx-x)*(cx-x)+(cy-y)*(cy-y);
                    if(d>=best || !t.Walk(x,y))continue;
                    Vector2 pos=Terrain.Point(x,y);
                    if(Vector2.Distance(pos,r.Shrine.Pos)<125 || sites.Any(s=>Vector2.Distance(pos,s.Pos)<61) ||
                        spawns.Any(v=>Vector2.Distance(pos,v)<60) || paths.Any(path=>Vector2.Distance(pos,path.Approach)<40))continue;
                    best=d;found=pos;
                }
                if(found!=default)spawns.Add(found);
            }
        }
        return new(t,houses,spawns,paths);
    }
}
