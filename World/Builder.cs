using System.Numerics;
namespace RandoQuest;

record Building(int X,int Y,int Style);
record Landscape(Terrain Tiles,List<Building> Houses,List<Vector2> Spawns);

static class Builder
{
    static readonly string[][] Forms=Catalog.Rows("landforms").Select(a=>a[0].Split(';')).ToArray();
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
            bool horizontal=random.Pick(2)==0;
            while(x!=ex || y!=ey)
            {
                Paint(x,y,radius,',');
                if(x!=ex && (horizontal || y==ey)) x+=Math.Sign(ex-x);
                else y+=Math.Sign(ey-y);
                if(random.Pick(6)==0) horizontal=!horizontal;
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
            for(int i=0;i<50;i++)
                Blob(random.Pick(t.W),random.Pick(t.H),1+random.Pick(3),1+random.Pick(2),random.Pick(3)==0?':':rock?'%':'T');
            for(int x=0;x<t.W;x++)
            for(int y=0;y<t.H;y++)
                if(x<2 || y<2 || x>=t.W-2 || y>=t.H-2) t[x,y]=rock?'#':'T';
            foreach(var site in Sites(r))
            {
                Path(27,19,site.X,site.Y,site is Door {Kind:"road"}?1:0);
                Paint(site.X,site.Y,1,'+');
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
            for(int i=0;i<200 && spawns.Count<9;i++)
            {
                int x=3+random.Pick(49),y=3+random.Pick(33);
                Vector2 pos=Terrain.Point(x,y);
                if(t.Walk(x,y) && Vector2.Distance(pos,r.Shrine.Pos)>115 &&
                    Sites(r).All(s=>Vector2.Distance(pos,s.Pos)>48) && spawns.All(s=>Vector2.Distance(s,pos)>50))
                    spawns.Add(pos);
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
                int pattern=random.Pick(6);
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
                    if(dx==5 && dy==3 && r.Task=="fight" && !r.Cave)t[x,y]='!';
                    if(r.Task=="" && dx==4 && dy>=3)t[x,y]='~';
                }
            }
            foreach(var s in Sites(r)) Paint(s.X,s.Y,0,'+');
            foreach(var (x,y) in new[]{(13,6),(8,5),(18,9),(16,5),(9,9)}) spawns.Add(Terrain.Point(x,y));
        }
        return new(t,houses,spawns);
    }
}
