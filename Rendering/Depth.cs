using System.Numerics;
using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    readonly List<(int Y,int X,object? Body)> scene=new();
    readonly int[] silhouette=new int[24*32];
    void Silhouette(Vector2 pos,bool capture)
    {
        int left=(int)pos.X-X-12,top=(int)pos.Y-Y-24;
        for(int j=0;j<32;j++)
        for(int i=0;i<24;i++)
        {
            int x=left+i,y=top+j;
            if(x<0 || y<0 || x>=Width || y>=Height)continue;
            int k=y*Width+x;
            if(capture)silhouette[j*24+i]=Pixels[k];
            else
            {
                int dx=i-12,dy=j-16;
                int a=Clamp(250-dx*dx*2-dy*dy,0,180);
                Pixels[k]=Mix(Pixels[k],silhouette[j*24+i],a);
            }
        }
    }
    void Depth(Session g,int time,bool hideHero)
    {
        var t=g.Land.Tiles;
        var reg=Atlas.Regions[g.Room.Region];
        bool echo=g.Room.Layer==1;
        int leaf=echo?Mix(reg.Leaf,0x584092,162):reg.Leaf;
        scene.Clear();
        for(int iy=Max(0,Y/16-1);iy<Min(t.H,(Y+Height)/16+4);iy++)
        for(int ix=Max(0,X/16-1);ix<Min(t.W,(X+Width)/16+2);ix++)
        {
            char tile=t[ix,iy];
            if(tile=='#' && !g.Room.Outside)continue;
            if(g.Room.Outside && (iy==0 || ix==0 || iy==t.H-1 || ix==t.W-1) && (tile is 'T' or '#'))
            {
                bool road=false;
                foreach(var d in g.Room.Doors)
                    if(d.Kind=="road" && Abs(d.X-ix)<=1 && Abs(d.Y-iy)<=1){road=true;break;}
                if(road)continue;
            }
            if(tile is 'p' or '#' or 'T' or 'i' or '%' or 'C' or 'D' or 'B' or 'I' or 'V' or 'F' or 'M' or 'Z' or 'R' or 'b' or 'P' or 'Q' or 'n' or 'N')
                scene.Add((iy*16+8,ix*16+8,null));
        }
        foreach(var b in g.Land.Houses)scene.Add((b.Y*16+14,b.X*16+8,b));
        foreach(var furniture in g.Room.Interior?.Furnishings??Array.Empty<Furnishing>())
            scene.Add((furniture.Y*16+8,furniture.X*16+8,furniture));
        foreach(var s in Builder.Sites(g.Room).Where(site=>site is not Door {Kind:"house" or "house-exit"}))scene.Add((s.Y*16+(s is Door {Kind:"road"}?19:8),s.X*16+8,s));
        foreach(var m in g.Battle.Mobs)scene.Add(((int)m.Pos.Y,(int)m.Pos.X,m));
        if(g.Puzzle is {Push:true} trial)scene.Add(((int)trial.Block.Y,(int)trial.Block.X,trial));
        if(!hideHero)scene.Add(((int)g.Hero.Pos.Y+(g.Hero.Airborne?9:0),(int)g.Hero.Pos.X,g.Hero));
        foreach(var span in g.Battle.Spans)
        {
            if(span.Open(t) && t.At(span.Tiles[0])!='w')continue;
            if(span.Shape.Accepts("hook"))
            {
                Vector2 v=span.End-span.Direction*7;
                scene.Add(((int)v.Y+2,(int)v.X,span));
            }
            if(span.Shape.Accepts("wind"))Gust(span.Start,span.Direction,time);
        }
        scene.Sort(static (a,b)=>a.Y==b.Y?a.X.CompareTo(b.X):a.Y.CompareTo(b.Y));
        bool under=false;
        foreach(var (y,x,body) in scene)
        {
            if(x<X-56 || x>X+Width+56 || y<Y-32 || y>Y+Height+70)continue;
            switch(body)
            {
                case Building b:House(x,y,b.Style,echo);break;
                case Furnishing furniture:HouseFurniture(x,y,furniture.Art,g.Room.Interior!.Color,time);break;
                case Site site:Thing(g,time,site);break;
                case Mob m:Monster(m,time,g.Hero.Reveal>0,g.Battle.Counter(m),t);break;
                case Trial active:Mechanism(active,time);break;
                case Hero p:
                    Player(p,time,t.At(p.Pos) is '*' or 'w' or 'y',g.Lifting,g.Puzzle?.Carried==true);
                    Silhouette(p.Pos,true);under=true;
                    break;
                case Crossing span:
                    bool aimed=g.Hero.Active=="hook" && g.Battle.AimAt("hook")==span;
                    Shadow(x,y,8,3);
                    Box(x-4,y-8,9,10,Ink);Box(x-3,y-6,7,7,0x834c37);Box(x-3,y-5,2,6,0xc17c4d);
                    Oval(x,y-8,7,6,Ink);Oval(x,y-8,6,5,aimed?Sea:Gold);Oval(x,y-8,3,3,Ink);
                    Box(x-4,y-12,5,1,Paper);
                    if(aimed){Light(x,y-8,21,Sea,83);Star(x,y-18,3,Sea);}
                    break;
                default:
                    int ix=x>>4,iy=y>>4,n=Noise(ix,iy);
                    switch(t[ix,iy])
                    {
                        case 'p':Column(x,y,g.Room.Dungeon,time);break;
                        case 'T':
                            if(reg.Biome is "sand" or "lava")Cactus(x,y,leaf);
                            else if(reg.Biome=="snow")Pine(x,y,leaf);
                            else if(reg.Biome is "coast" or "lake" or "bog" && n%3!=0)Willow(x,y,leaf,n,time);
                            else Tree(x,y,leaf,n,time);
                            break;
                        case '#':Cliff(x-8,y-8,Dark(reg.Path,echo?150:92),n,t[ix,iy-1]!='#',t[ix,iy+1]!='#');break;
                        case 'I':case 'i':
                            Rock(x,y,0x6699c9);
                            Diamond(x,y-4,6,0xc3ebff);Diamond(x+1,y-3,4,0x77bbc8);Star(x-3,y-6,2,White);
                            break;
                        case '%':case 'C':case 'D':case 'Z':case 'N':
                            Cracked(x,y,Dark(reg.Path,75));
                            if(t[ix,iy]=='D')Star(x,y-9,3,0xba9aff);
                            if(t[ix,iy]=='N')Light(x,y,18,0x14162d,178);
                            break;
                        case 'M':case 'R':
                            Rock(x,y,0xaa8064);Frame(x-6,y-6,13,10,0x653f33);
                            Diamond(x,y-2,4,Gold);Diamond(x,y-2,2,Ink);
                            if(t[ix,iy]=='R')Icon("vine",x-5,y-7);
                            break;
                        case 'P':case 'Q':
                            Rock(x,y,0x57447c);Diamond(x,y-7,8,Ink);Diamond(x,y-7,6,0xf4cb72);
                            Diamond(x,y-7,4,0xdd81c4);Star(x-1,y-8,3,White);Light(x,y,21,Gold,74);
                            break;
                        case 'V':case 'B':case 'F':
                            bool green=t[ix,iy]=='V';
                            for(int i=-7;i<8;i+=3)
                            {
                                int d=(int)(Sin(time*.05+i)*2);
                                Line(x+i,y+7,x-i+d,y-11,Ink);
                                Line(x+i+1,y+6,x-i+1+d,y-10,green?0x75b24f:0x9e4e32);
                                Oval(x+i,y-5+d,3,2,green?0xc0e77b:0xe98e42);
                            }
                            if(green)Icon("vine",x,y-6);
                            break;
                        case 'b':
                            Box(x-8,y-13,17,3,Gold);Box(x-8,y-10,2,15,0x734547);
                            Box(x+7,y-10,2,15,0x734547);Icon("bell",x,y-4);
                            break;
                        case 'n':
                            for(int i=0;i<5;i++)
                                Oval(x+(int)(Sin(time*.06+i)*4),y-i*4,11-i,7,Mix(Deep,0x67558e,i*27));
                            Star(x,y-8,2,0xe29d4f);break;
                    }
                    break;
            }
        }
        if(under)Silhouette(g.Hero.Pos,false);
        if(!hideHero && g.Hero.Reveal>0)
        {
            int x=(int)g.Hero.Pos.X,y=(int)g.Hero.Pos.Y;
            for(int j=0;j<7;j++)
            {
                double a=time*.026+j*Tau/7;
                Dot(x+(int)(Cos(a)*19),y+(int)(Sin(a)*8),0xd2a5ff);
            }
        }
    }
    void Cracked(int x,int y,int c)
    {
        Rock(x,y,c);Line(x+2,y-7,x-3,y-2,Ink);Line(x-3,y-2,x+2,y,Ink);
        Line(x+2,y,x-1,y+5,Ink);Line(x-2,y-2,x-6,y,Ink);
    }
    void Gust(Vector2 point,Vector2 dir,int t)
    {
        Vector2 side=new(-dir.Y,dir.X);
        int phase=(t+(int)point.X+(int)point.Y)%54;
        Light((int)point.X,(int)point.Y,17,Sea,42);
        for(int j=-1;j<=1;j++)
        {
            int age=(phase+54+j*18)%54;
            for(int i=0;i<20;i++)
            {
                float distance=(age-i)*.65f;
                if(distance<0 || distance>26)continue;
                float bend=(float)Sin((age-i)*.18+j*1.6)*2;
                Vector2 v=point+dir*distance+side*(j*5+bend);
                int alpha=Min(250,Min(27-(int)distance,21-i)*18);
                Shade((int)v.X,(int)v.Y,2,2,0x337488,alpha/2);
                Shade((int)v.X,(int)v.Y,1,1,i<6?Paper:Sea,alpha);
            }
            if(age>39)continue;
            Vector2 leaf=point+dir*(age*.65f)+side*(j*5+2*(float)Sin(age*.18+j*1.6));
            int x=(int)leaf.X,y=(int)leaf.Y;
            int k=age%19<9?1:-1;
            Line(x-2,y+k,x+1,y-k,0x458e8d);
            Line(x-1,y+k,x+2,y-k,age%19<4?Gold:Sea);
            Dot(x,y,Paper);
        }
    }
    void Willow(int x,int y,int leaf,int n,int t)
    {
        Shadow(x+3,y+4,14,5);
        int height=19+n%11;
        for(int j=0;j<height;j++)
        {
            int u=x+(int)(Sin(j*.15+n%5)*3);
            Box(u-4,y-j,8,4,0x201e34);Box(u-3,y-j,5,3,0x734039);
            Box(u-2,y-j,2,2,0xb06a44);
        }
        int top=y-height;
        for(int k=-3;k<=3;k++)
        {
            int u=x+k*4,v=top+k*k;
            int color=Bright(leaf,Noise(n,k)%51);
            Oval(u,v,7,9,Dark(color,95));Oval(u-1,v-2,6,7,color);
            for(int j=0;j<10+Noise(k,n)%11;j++)
            {
                int a=u+(int)(j*.21*Sin(t*.032+k*.17+j*.19));
                Box(a,v-3+j,3,2,Dark(color,90));
                Dot(a,v-3+j,j%3==1?Bright(color,88):color);
                if(j%4==0)Box(a-1,v-3+j,2,1,Bright(color,42));
            }
            Box(u-2,v-8,4,2,Bright(color,72));Dot(u+1,v-9,Paper);
        }
    }
    void Chasm(Terrain t,int ix,int iy,char tile,int time,int n)
    {
        int x=ix*16,y=iy*16;
        Box(x,y,16,16,0x11112b);
        if(t[ix,iy-1]!=tile)
        {
            Box(x,y,16,8,0x302a49);Box(x,y,16,2,0x726384);
            Box(x+n%6+3,y+3,4,8,0x24203d);Box(x+11,y+2,2,3,0x554760);
        }
        if(t[ix-1,iy]!=tile)Box(x,y,2,16,0x403859);
        if(t[ix+1,iy]!=tile)Box(x+14,y,2,16,0x403859);
        int height=15-((n&15)+time/4)%16;
        if(tile=='l'){Star(x+8,y+height,2,0xab9bef);Dot(x+5,y+7,Sea);}
        else if(tile is 'g' or 'j')Box(x+n%11+2,y+height,1,3,0x63acbe);
        else Dot(x+3,y+height,0x6a779e);
    }
}
