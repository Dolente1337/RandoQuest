using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    void Engraving(int x,int y,int radius,int c,int sides,int turn)
    {
        double offset=turn*.005;
        for(int i=0;i<sides;i++)
        {
            double a=offset+i*Tau/sides,b=a+Tau/sides;
            int x1=x+(int)(Cos(a)*radius),y1=y+(int)(Sin(a)*radius);
            int x2=x+(int)(Cos(b)*radius),y2=y+(int)(Sin(b)*radius);
            Line(x1,y1,x2,y2,c);Diamond(x1,y1,2,c);
        }
    }
    void ReefStone(int x,int y,bool goal=false)
    {
        Shadow(x+2,y+5,11,4);
        int edge=goal?Sea:0xe7be82;
        for(int i=-9;i<=9;i++)
        {
            int side=Max(0,Abs(i)-6),u=x+i;
            int top=y-8+side-(goal?0:5);
            Box(u,top,1,y+8-side-top,Ink);
            if(side>=3)continue;
            if(!goal)
            {
                Box(u,top+2,1,18-side*2,0x523946);
                Box(u,y+2,1,4-side,i>4?0x69423c:0x90614c);
                Dot(u,y+2,0xb47c50);
            }
            Box(u,top+1,1,12-side*2,goal?0x28616c:0xb47750);
            Box(u,top+1,1,2,edge);
            if(i%4==0)Dot(u,top+1,Paper);
        }
        int cy=y-(goal?1:6);
        Oval(x,cy,7,6,Ink);Oval(x,cy,6,5,goal?0x143348:0x7d4739);
        for(int k=-2;k<=2;k++)
        {
            Line(x,cy+3,x+2*k,cy-3+Abs(k),edge);
            Dot(x+2*k,cy-3+Abs(k),Paper);
        }
        Box(x-2,cy+3,5,1,edge);Dot(x-4,cy+2,edge);
        if(goal)Light(x,y,16,Sea,55);
        else
        {
            Box(x-7,y+3,2,3,0x4d3344);Box(x+5,y+3,2,3,0x4d3344);
            Dot(x-6,y+3,Gold);Dot(x+5,y+3,Gold);
        }
    }
    void Urchin(int x,int y,int phase)
    {
        bool high=phase<44;
        int rim=high?0xb65553:phase>=80?Rose:0x536281;
        Oval(x,y+1,8,6,Ink);Oval(x,y,7,5,rim);Oval(x,y,6,4,0x291e34);
        int rise=high?6:phase>=84?1:0;
        for(int i=-1;i<=1;i++)
        {
            int u=x+4*i,v=y+2-Abs(i);
            Oval(u,v,2,1,Ink);
            if(rise>0)
            {
                int h=rise+(i==0?2:0);
                for(int j=0;j<h;j++)
                {
                    int k=u+j*i/4;
                    Dot(k,v-j,high?Gold:Rose);
                    if(j<h-2)Dot(k+1,v-j,0xe46645);
                    if(j<h-4)Dot(k-1,v-j,Paper);
                }
                Dot(u+h*i/4,v-h,White);
            }
            else Dot(u,v,rim);
        }
        if(phase>=80 || high)Light(x,y,12,Rose,high?47:phase%9*11);
    }
    void Column(int x,int y,int n,int t)
    {
        int col=n<0?Muted:Chambers.Style(n).Trim;
        int shade=Dark(col,127),lit=Bright(col,52);
        Shadow(x+3,y+4,13,5);
        Box(x-8,y-7,17,14,Ink);Box(x-7,y-6,15,11,shade);
        Box(x-6,y-5,13,8,col);
        Box(x-6,y-24,13,26,Ink);Box(x-5,y-23,11,24,shade);
        for(int i=-4;i<=3;i+=3)Box(x+i,y-22,2,22,Dark(col,36+(i+4)*11));
        Box(x-4,y-22,1,22,lit);
        Box(x-8,y-26,17,7,Ink);Box(x-7,y-25,15,5,shade);
        Box(x-7,y-25,15,2,lit);Box(x-6,y-26,13,1,col);
        if(n is 0 or 8)
        {
            for(int j=0;j<20;j++)
            {
                int u=x+(int)(6*Sin(j*.3+t*.019));
                Dot(u,y-25+j,0x82bd5c);
                if(j%4==0)Oval(u-1,y-25+j,2,1,0x4ca060);
            }
            Diamond(x+4,y-25,3,0xfe8f8c);Dot(x+4,y-26,White);
        }
        else
        {
            Diamond(x,y-16,4,Ink);Diamond(x,y-16,3,col);
            Dot(x,y-17,Paper);
        }
    }
    void Sconce(int x,int y,int n,int t,int accent)
    {
        Box(x-4,y,9,5,Ink);Box(x-3,y+1,7,1,accent);
        Box(x-2,y+3,5,4,Dark(accent,96));
        if(n is 0 or 8)
        {
            for(int j=-1;j<=1;j++)
            {
                Line(x,y,x+j*6,y+11,0x659759);
                Oval(x+j*5,y+7,3,2,0x539a70);Dot(x+j*5,y+6,0xc0e77b);
            }
        }
        else if(n is 3 or 9 or -1)
        {
            Diamond(x,y-6,6,Dark(accent,103));Diamond(x-1,y-7,4,accent);
            Star(x-2,y-9,2,Paper);
        }
        else if(n==7)
        {
            Oval(x,y-4,5,5,0xe5d5c6);Box(x-3,y-2,7,4,0xc4a390);
            Box(x-3,y-5,2,3,Ink);Box(x+1,y-5,2,3,Ink);Dot(x,y-2,Ink);
        }
        else
        {
            int u=(int)(Sin(x+t*.14)*2);
            Oval(x,y-4,4,5,accent);Line(x,y-5,x+u,y-12,accent);
            Oval(x+u,y-7,2,4,accent);Oval(x,y-3,2,3,Paper);Dot(x+u,y-13-t/6%5,accent);
        }
        Light(x,y-3,44+t/7%3,accent,72);
    }
    public void Temple(Session g,int t)
    {
        var map=g.Land.Tiles;
        int n=g.Room.Dungeon;
        int accent=n>=0?Atlas.Vaults[n].Color:Atlas.Regions[g.Room.Region].Leaf;
        Cornice(map,n,t);
        if(g.Room.Task=="boss")
        {
            int cx=map.W*8,cy=map.H*8;
            int carving=Mix(Chambers.Style(n).Floor,accent,51);
            Engraving(cx,cy,85,carving,n%5+5,0);
            Engraving(cx,cy,49,carving,n%5+5,t);
            Engraving(cx,cy,43,carving,n%5+5,-t);
            Diamond(cx,cy,15,carving);Diamond(cx,cy,12,Dark(carving,68));
            Diamond(cx,cy,6,carving);
        }
        for(int j=0;j<map.H;j++)
        for(int i=0;i<map.W;i++)
        {
            int x=i*16,y=j*16;
            if(map[i,j]=='#' && map.Walk(i,j+1))
            {
                Shade(x,y+15,16,5,Ink,97);Shade(x,y+20,16,3,Ink,37);
                if((i+2*j)%5==1 && map[i,j+1]!='+' && map[i-1,j]=='#' && map[i+1,j]=='#')
                    Sconce(x+8,y+7,n,t,accent);
            }
            if(map[i,j]==':' && n>=0)
                for(int l=1;l<16;l+=3+Noise(i+l,j)%4)
                {
                    int h=Noise(i+l,j)%8+4;
                    Line(x+l,y+13,x+l+(int)(2*Sin(t*.06+l)),y+13-h,0x66ae63);
                    Oval(x+l+1,y+12-h,2,1,0xafe08a);
                }
        }
    }
}
