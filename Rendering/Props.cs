using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    public void Chest(int x,int y,bool open,int trim=Gold,int age=12)
    {
        Shadow(x,y+5,10,3);Box(x-8,y-6,17,12,Ink);Box(x-7,y-5,15,10,0x96442d);
        Box(x-6,y+1,13,1,0xd66d37);Box(x-6,y+4,13,1,0x643144);
        Box(x-6,y-2,2,7,trim);Box(x+5,y-2,2,7,trim);
        if(open)
        {
            int lift=Min(6,age/2);
            Box(x-8,y-5-lift,17,4+lift,Ink);Box(x-7,y-4-lift,15,5,0xa84b33);Box(x-6,y-3-lift,13,3,Ink);
            if(age<16)Light(x,y-5,16+age,Gold,128-7*age);
            Box(x-7,y-4,15,4,0x322338);Box(x-7,y-1,15,1,0x925439);
        }
        else
        {
            Box(x-7,y-8,15,7,Ink);Box(x-6,y-7,13,6,0xc45c37);
            Box(x-6,y-6,13,2,0xf59045);Box(x-7,y-2,15,1,trim);
            Box(x-6,y-7,2,5,trim);Box(x+5,y-7,2,5,trim);
            Box(x-2,y-3,5,6,Ink);Box(x-1,y-2,3,4,trim);Dot(x,y-1,White);Dot(x,y,Ink);
        }
    }
    public void Flame(int x,int y,int t,int c)
    {
        Light(x,y,27,c,65+(int)(Sin(t*.18)*16));
        Diamond(x,y,4,Dark(c,50));Diamond(x,y-2,3,c);Diamond(x+(int)Round(Cos(t*.2)),y-5-t/10%2,1,c);
        Diamond(x,y,2,Paper);
        Dot(x-3+(t/7)%6,y-6-t/6%7,Gold);
    }
    public void Beacon(int x,int y,int t,bool on,int region)
    {
        int c=on?Sea:0xe9a34e;
        int accent=Catalog.Hex(Builder.Trails[region][3]);
        for(int s=-1;s<=1;s+=2)
        {
            int u=x+s*13;
            if(region is 0 or 6)
            {
                for(int l=0;l<9;l++)
                {
                    int py=y-17-l*l/8;
                    Box(u+s*l,py,1,7-l/2,Ink);
                    Box(u+s*l,py+1,1,5-l/2,l%3==0?Paper:0x45b2bb);
                }
                Star(u,y-7,2,Paper);
            }
            else if(region is 1 or 8)
            {
                for(int j=0;j<21;j++)
                {
                    int stem=u+(int)(3*Sin(j*.3+t*.03));
                    Dot(stem,y-20+j,0x45734c);
                    if(j%4==0)Oval(stem+s*2,y-20+j,3,2,0x85be51);
                }
                Diamond(u,y-21,3,accent);Dot(u,y-22,White);
            }
            else if(region is 2 or 3 or 10)
            {
                for(int j=0;j<2;j++)
                {
                    int l=u+s*j*5,v=y-9+j*3;
                    Diamond(l,v,5,Ink);Diamond(l,v,4,Dark(accent,78));Line(l,v-7,l,v+4,accent);
                    Star(l-1,v-2,2,Paper);
                }
            }
            else
            {
                Box(u-2,y-20,5,15,Dark(accent,110));
                Box(u-1,y-20,3,12,accent);Diamond(u,y-7,2,Gold);
                if(region is 4 or 5)
                {
                    Box(u-4,y-20,9,1,Ink);Box(u-3,y-19,7,1,Gold);
                    Diamond(u,y-14,2,Paper);
                }
                else if(region==9)Stamp(cast["skull"],u,y-11,hideColors[11]);
                else Line(u,y-20,u+s*7,y-29,Gold);
            }
        }
        Shadow(x,y+4,18,6);
        for(int i=0;i<3;i++)
        {
            Box(x-14+i*3,y+1-i*4,29-i*6,5,Ink);
            Box(x-13+i*3,y+1-i*4,27-i*6,3,i==2?Muted:0x606580);
            Box(x-13+i*3,y-i*4,27-i*6,1,0xecc88c);
        }
        for(int s=-1;s<=1;s+=2)
        {
            int k=x+s*8;
            Box(k-2,y-24,5,18,Ink);Box(k-1,y-24,3,16,0x666284);Box(k-1,y-24,1,16,Paper);
            Diamond(k,y-24,4,Ink);Diamond(k,y-24,2,Gold);
        }
        int a=y-16+(int)Round(2*Sin(t*.065));
        Diamond(x,a,7,Ink);Diamond(x,a,6,c);Diamond(x,a,4,Dark(c,80));Star(x,a,3,White);Light(x,a,25,c,79);
        Dot(x+(int)(9*Sin(t*.077)),a-8-t%9,White);
    }
    public void Portal(int x,int y,int col,bool cavern)
    {
        Shadow(x,y+3,21,6);
        if(cavern)
        {
            for(int i=-2;i<=2;i++)Rock(x+i*7,y-15+Abs(i)*5,0x737574);
            Oval(x,y-3,10,10,Deep);
            Box(x-10,y+2,21,6,0x8e816b);Box(x-11,y+3,23,1,0xb6ab83);
            Box(x-7,y+6,15,1,0xddc994);
        }
        else
        {
            Box(x-21,y-27,43,33,Ink);Box(x-20,y-25,41,28,0x555470);
            Box(x-11,y-20,23,26,Deep);
            for(int s=-1;s<=1;s+=2)
            {
                int k=x+16*s;
                for(int i=0;i<5;i++)
                {
                    Box(k-4,y-i*6,9,5,0x93939a);Box(k+1,y-i*6,4,5,0x6a6777);Box(k-4,y-i*6,9,1,0xdac99b);
                }
                Flame(k,y-30,x+y+gameTime,col);
            }
            Box(x-22,y-29,45,6,Ink);Box(x-21,y-28,43,2,Gold);
            Diamond(x,y-26,10,Ink);Diamond(x,y-26,7,col);Diamond(x,y-26,4,Dark(col,101));Star(x,y-26,2,Paper);
            for(int i=0;i<3;i++){Box(x-12-i*2,y+2+i*3,25+i*4,3,0x535363);Box(x-12-i*2,y+2+i*3,25+i*4,1,Muted);}
        }
    }
    int gameTime;
    void Thing(Session g,int t,Site site)
    {
        gameTime=t;
        var r=g.Room;
        int accent=r.Dungeon<0?Gold:Atlas.Vaults[r.Dungeon].Color;
        if(site is Door d)
        {
            int x=d.X*16+8,y=d.Y*16+8;
            if(x<X-32||x>X+Width+32||y<Y-32||y>Y+Height+48)return;
            bool open=d.Gate.Ready(g.Bag);
            if(d.Kind=="lift")
            {
                int rail=open?Gold:Muted;
                Box(x-10,y-9,21,19,Ink);
                for(int i=-8;i<=8;i+=4)
                {
                    Box(x+i,y-7,3,15,0x76504b);Box(x+i,y-7,1,14,0xb47d58);
                }
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Box(x+sign*10-1,y-22,3,31,Ink);
                    for(int j=0;j<7;j++)Frame(x+sign*10-1,y-22+4*j,3,5,rail);
                }
                Box(x-10,y-23,21,3,rail);
                Diamond(x,y-20,5,Ink);Diamond(x,y-20,3,open?Sea:Rose);
                if(open){Light(x,y-20,22,Sea,64);Star(x,y-20,2,Paper);}
                else Box(x-9,y,19,3,rail);
                return;
            }
            if(d.Kind=="mirror"){Beacon(x,y,t,g.Data.Beacons.Contains(r.Id),r.Region);return;}
            if(d.Kind=="vault"||d.Kind=="cave")
            {
                Portal(x,y,d.Kind=="vault"?Atlas.Vaults[g.World.Rooms[d.To].Dungeon].Color:Gold,d.Kind=="cave");
            }
            else
            {
                int sx=d.X==1?-1:d.X>=g.Land.Tiles.W-2?1:0,sy=d.Y==1?-1:d.Y>=g.Land.Tiles.H-2?1:0;
                if(d.Kind=="secret" && !g.Accessible(d) && g.Land.Route(d)?.Next(g.Land.Tiles)!=null)
                {
                    Rock(x,y,0x927678);
                    Line(x,y-5,x-3,y,Ink);Line(x-3,y,x+2,y,Ink);Line(x+2,y,x-1,y+6,Ink);
                    return;
                }
                int color=d.Kind=="road"?Gold:d.Kind=="exit"?Sea:accent;
                if(!r.Outside)
                {
                    Box(x-10+sx*7,y-10+sy*7,21,21,Ink);
                    Frame(x-9+sx*7,y-9+sy*7,19,19,Dark(color,43));
                    Box(x-6+sx*8,y-6+sy*8,13,13,Deep);
                }
                else
                {
                    Shadow(x,y+5,10,3);Box(x-2,y-1,5,10,Ink);Box(x-1,y,2,8,0x874838);
                    Box(x-10,y-10,21,14,Ink);Box(x-9,y-9,19,12,0x723e31);
                    Box(x-8,y-9,17,1,0xe59850);y-=3;
                }
                if(open && g.Accessible(d))
                {
                    if(!r.Outside && System.Numerics.Vector2.DistanceSquared(g.Hero.Pos,d.Pos)<1100)
                    {
                        Light(x,y,21,color,85);
                        int gap=Min(8,(int)(34-System.Numerics.Vector2.Distance(g.Hero.Pos,d.Pos)));
                        for(int sign=-1;sign<=1;sign+=2)
                            Box(x+sy*gap*sign-Abs(sx)*7,y+sx*gap*sign-Abs(sy)*7,2+13*Abs(sx),2+13*Abs(sy),color);
                    }
                    int d1=(t/12)%3;
                    for(int i=-4;i<=4;i++)Box(x+sx*(d1-Abs(i))+sy*i-1,y+sy*(d1-Abs(i))+sx*i,3,2,color);
                }
            }
            if(!open)
            {
                Frame(x-4,y-8,9,9,Ink);Frame(x-3,y-7,7,7,Paper);
                Box(x-6,y-4,13,10,Ink);Box(x-5,y-3,11,8,Rose);
                Box(x-1,y-1,3,4,Ink);
            }
        }
        else if(site is Check c)
        {
            int x=c.X*16+8,y=c.Y*16+8;
            bool taken=g.Data.Taken.Contains(c.Id);
            if(c.Kind=="Villager")
            {
                Local(x,y,t,r.Region,r.Layer==1,System.Numerics.Vector2.Distance(g.Hero.Pos,c.Pos)<43);
                if(!taken){int bob=t/22%2;Diamond(x,y-27+bob,8,Ink);Center("!",y-30+bob,Gold,1,x);}
            }
            else if(c.Kind=="Shop")
            {
                Shadow(x,y+6,18,4);
                Box(x-16,y-20,33,28,Ink);Box(x-15,y-4,31,11,0x945837);
                Box(x-14,y,29,1,0xc18343);
                for(int i=0;i<7;i++)
                {
                    int color=i%2==0?0xe15d41:Paper;
                    Box(x-17+i*5,y-22,5,10,color);Box(x-17+i*5,y-14,5,4,Dark(color,39));
                }
                Center(taken?"SOLD":"5",y-6,Gold,1,x,true);
            }
            else if(c.Kind=="Lookout" || c.Kind=="Beacon")
            {
                Shadow(x,y+4,10,3);
                Box(x-7,y-4,15,10,Ink);Box(x-6,y-4,13,8,0x647080);Box(x-7,y-4,15,2,Paper);
                if(!taken)
                {
                    int yy=y-13+(int)(2*Sin(t*.07));
                    int color=g.Accessible(c)?Sea:Muted;
                    Diamond(x,yy,6,Ink);Diamond(x,yy,5,color);Star(x,yy,2,Paper);
                    Light(x,yy,20,color,72);
                }
            }
            else
            {
                Chest(x,y,taken,g.Accessible(c)?Gold:Muted,c.Id==g.ChestId?g.Age:12);
                if(!taken && t%80<18)Star(x+4,y-7,2,White);
                if(!taken && !g.Accessible(c))Diamond(x,y,2,Rose);
            }
        }
    }
    public void Mechanism(Trial puzzle,int t)
    {
        if(puzzle.Priming)
        {
            if(puzzle.Channel is Crossing span)
            {
                int x=(int)span.End.X,y=(int)span.End.Y;
                Frame(x-7,y-7,15,15,Gold);Diamond(x,y,5,Sea);Diamond(x,y,3,Ink);
                Light(x,y,28,Sea,70);
            }
            foreach(var point in puzzle.Covers)
            {
                int x=(int)point.X,y=(int)point.Y;
                Shadow(x,y+5,10,4);
                switch(puzzle.Circuit)
                {
                    case 1:Cracked(x,y,0xbb835c);break;
                    case 3:Star(x,y+(int)(Sin(t*.1)*3),4,0xe796fa);Light(x,y,24,0xab72ed,98);break;
                    case 4:Frame(x-7,y-5,15,11,Rose);Flame(x,y,t,0xff8844);break;
                    case 10:Rock(x,y,0x459ad0);Diamond(x,y-5,7,0xa9faff);Star(x-3,y-7,2,Paper);break;
                }
            }
            if(!puzzle.Push)return;
        }
        if(puzzle.Push)
        {
            int x=(int)puzzle.Goal.X,y=(int)puzzle.Goal.Y;
            Frame(x-9,y-9,19,19,Sea);Diamond(x,y,6,Sea);Diamond(x,y,4,Panel);
            if(puzzle.Carried)return;
            x=(int)puzzle.Block.X;y=(int)puzzle.Block.Y;
            Box(x-9,y-10,19,20,Deep);Box(x-8,y-9,17,18,0x826b63);Box(x-7,y-9,15,14,0xd2a870);
            Frame(x-6,y-8,13,12,0x734342);Diamond(x,y-3,4,0x734342);Diamond(x,y-3,2,Gold);
            return;
        }
        if(puzzle.Task=="beam")
        {
            Diamond(216,120,10,Ink);Diamond(216,120,8,puzzle.Lamps.All(k=>k==0)?Gold:Muted);
            Star(216,120,4,Paper);
        }
        for(int i=0;i<4;i++)
        {
            int x=(int)puzzle.Points[i].X,y=(int)puzzle.Points[i].Y;
            if(puzzle.Task=="veil" && puzzle.Show==0)
            {
                Star(x,y,1,0x846da9);continue;
            }
            int k=puzzle.Lamps[i];
            bool on=puzzle.Task=="beam"?k==0:k!=0;
            int c=on?Sea:Gold;
            Shadow(x,y+6,12,4);Box(x-10,y-10,21,21,Ink);
            Frame(x-9,y-9,19,19,c);Frame(x-7,y-7,15,15,Dark(c,99));
            if(on)Light(x,y,32,c,65);
            if(puzzle.Circuit is 0 or 5 or 7 or 8 or 9)
            {
                Icon(puzzle.Circuit switch{0 or 7=>"bell",5=>"fist",8=>"vine",_=>"prism"},x,y);
                Center((i+1).ToString(),y-20,c,1,x,true);
                continue;
            }
            switch(puzzle.Task)
            {
                case "pairs":
                    if(!puzzle.PairShown(i))Center("?",y-3,c,1,x);
                    else if(puzzle.Rune(i)==0)Star(x,y,5,c);
                    else {Diamond(x,y,5,c);Diamond(x,y,3,Ink);}
                    break;
                case "aim":Oval(x,y,6,6,c);Oval(x,y,4,4,Ink);Diamond(x,y,2,c);break;
                case "beam":
                    double a=Atan2(120-y,216-x)+k*PI/2;
                    Line(x,y,x+(int)(Cos(a)*18),y+(int)(Sin(a)*18),c);
                    Diamond(x,y,4,c);
                    if(on)Line(x,y,216,120,Gold);
                    break;
                case "torch":case "ice":
                    if(on==(puzzle.Task=="torch"))Flame(x,y,t,0xff8844);else Diamond(x,y,5,Sea);break;
                case "fuse":if(!on)Cracked(x,y,0xa28a75);else Diamond(x,y,4,Sea);break;
                case "gust":
                    Gust(puzzle.Points[i]+new System.Numerics.Vector2(0,32),-System.Numerics.Vector2.UnitY,t);
                    Icon("wind",x,y);break;
                case "grow":case "chime":
                    Icon(puzzle.Tool,x,y);Center((i+1).ToString(),y-20,c,1,x,true);break;
                default:Center((i+1).ToString(),y-3,c,1,x);break;
            }
        }
    }
}
