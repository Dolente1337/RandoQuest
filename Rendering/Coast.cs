using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    static readonly Dictionary<string,string[]> atlas=Sheet("tiles");
    static readonly int[][] turf=Enumerable.Range(0,24).Select(n=>
    {
        var r=Atlas.Regions[n%12];
        int soil=r.Soil,leaf=r.Leaf,petal=Catalog.Hex(Builder.Trails[n%12][3]);
        if(n>=12){soil=Mix(soil,0x44406e,170);leaf=Mix(leaf,0x584092,162);petal=0xa98bff;}
        return Palette("dslmabfgwh",Dark(soil,100),Dark(soil,54),Bright(soil,70),Bright(soil,20),
            Dark(leaf,29),Bright(leaf,92),petal,Gold,Paper,White);
    }).ToArray();
    static readonly int[][] pavers=Enumerable.Range(0,24).Select(n=>
    {
        int c=n<12?0xcca972:0x836784;
        return Palette("dslm",Dark(c,39),Dark(c,18),Bright(c,48),Bright(c,18));
    }).ToArray();
    static readonly int[][] masonry=Enumerable.Range(0,11).Select(n=>
    {
        var style=Chambers.Style(n);
        int c=style.Floor;
        return Palette("dslm",Dark(c,65),Dark(c,35),Mix(c,style.Trim,68),Mix(c,style.Trim,19));
    }).ToArray();

    void Tile(string name,int x,int y,int[] colors,int dir=1)=>Stamp(atlas[name],x+(dir>0?8:7),y,colors,dir);
    void Meadow(Session g,int x,int y,int n,int time,char tile,int region)
    {
        var paint=turf[region];
        string cover=Builder.Trails[region%12][2];
        int wind=(int)Round(Sin(x*.041+time*.052));
        int dx=x+8-(int)g.Hero.Pos.X,dy=y+8-(int)g.Hero.Pos.Y;
        bool bend=Abs(dx)<17 && Abs(dy)<17;
        int move=bend?Sign(dx)*3:wind;
        int sign=dx<0?-1:1;
        if(tile==':')
        {
            if(n%7==1)return;
            if(n%4==0)Tile("patch",x,y,paint);
            Tile(((n/3)%6) switch{0 or 1=>"tuft",2=>"frond",_=>"anemone"},x+move+n%5-2,y+n/7%5-2,paint,sign);
            return;
        }
        if(tile!='.')return;
        if(n%7==0)Tile(cover,x,y,cover=="brick"?pavers[region]:paint,n%2==1?-1:1);
        else if(n%19==1)Tile("shale",x,y,paint);
        else if(n%9==4 && region%12 is not (2 or 3 or 7 or 9 or 10 or 11))Tile("tuft",x+move+n%5-2,y+n/7%5-2,paint,sign);
        else if(n%9==4 && region%12 is 2 or 7)Tile("dune",x,y,paint);
        if(n%11==0 && region%12 is 0 or 1 or 5 or 6 or 8)Tile("patch",x,y,paint,sign);
        if(g.Land.Tiles[x/16,y/16-1]=='T')Tile("root",x,y-1,paint,sign);
    }
    void Reflection(Session g,int ix,int iy,int x,int y,int w,int time,int n,int region,char tile)
    {
        var map=g.Land.Tiles;
        if(tile is 'y' or '~' or '*')
        {
            char top=map[ix,iy-1];
            int shade=top switch{'T' or '#'=>136,'='=>86,_=>0};
            if(shade>0)
                for(int i=1;i<13;i++)
                {
                    int u=x+(int)(Sin(i*1.6+time*.08)*2);
                    Shade(u+i/4,y+i,15-i/2,1,0x0b2542,shade*(14-i)/14);
                }
            if(tile=='y' && n%5==0)Tile("rush",x,y-1,turf[region]);
            else if(n%14==1 && region%12 is 5 or 6 or 8)Tile("lily",x,y,turf[region],n%2==0?1:-1);
            if(!Wet(map[ix,iy+1]))
                for(int j=0;j<16;j+=2)
                {
                    int crest=(int)Round(1.7+Sin((j+x)*.35+time*.06)*1.6);
                    Box(x+j,y+12-crest,2,1,Mix(w,Paper,125));
                    if(n%5==1 && j%3==0)Dot(x+j,y+11-crest,Paper);
                }
            int u0=(int)Round(Sin(time*.027+y*.027)*21);
            int shine=Abs((x+122+u0)%155-74);
            if(shine<26)
            {
                for(int j=0;j<3;j++)
                {
                    int k=Noise(iy*13+j,x+time/19);
                    int length=2+(k%9);
                    Shade(x+k%(16-length),y+(k/13)%15,length,1,0xc3fff7,(26-shine)*3);
                }
            }
        }
        if(tile!='=')return;
        bool edge=!Wet(map[ix-1,iy]) || map[ix-1,iy]!='=' && map[ix+1,iy]=='=';
        if(edge && (iy+ix)%2==0)
        {
            Box(x,y-2,4,9,0x452a35);Box(x+1,y-2,2,7,0xb96a48);
            Box(x,y-3,4,2,0xf5c582);Dot(x+2,y-2,Ink);
        }
    }
    public void Air(Session g,int t)
    {
        int left=X,top=Y;
        X=Y=0;
        bool field=g.Room.Outside;
        int region=g.Room.Region;
        if(field && g.Room.Layer==0 && region is 1 or 5 or 6 or 8)
        {
            int drift=(int)(Sin(t*.01)*13);
            for(int y=Hud;y<Height;y+=2)
            {
                int start=(y/2+left+top/2+drift)%270;
                for(int i=-1;i<=2;i++)
                {
                    int x=i*270+110-start;
                    Shade(x,y,58,2,0xffe6a3,10);
                    Shade(x+12,y,21,2,0xfff0b2,8);
                    Shade(x+66,y,9,2,0xfff7cb,10);
                }
            }
        }
        if(field && (g.Room.Layer==1 || region is 0 or 8 or 11))
        {
            int fog=g.Room.Layer==1?0xae86ea:0xb6dfdf;
            for(int k=0;k<8;k++)
            {
                int u=(k*123+t/(3+k%4)-left/2+1280)%640-96;
                int v=57+(k*71+480-top/3)%191;
                for(int j=-9;j<=9;j++)
                {
                    int w=80-j*j;
                    if(w>0)Shade(u-w+j*2,v+j*2,2*w,2,fog,(10-Abs(j))*2);
                }
            }
        }
        int count=field && region==3?93:field && region is 1 or 8 or 10?43:22;
        for(int i=0;i<count;i++)
        {
            int v=Noise(i,region),x=(v%Width+Width-left%Width+t/(2+i%4))%Width;
            int y=(v/17%240+480-top%240+t/(3+i%3))%240;
            if(field && region==3)
            {
                Box(x,Hud+y,i%3==0?2:1,1,0xeafeff);
                if(i%4==0)Dot(x,Hud+y+1,Paper);
            }
            else if(field && region==10)Box(x,Hud+239-y,1,2,i%5==0?Gold:Rose);
            else if(field && region is 1 or 8)
            {
                Box(x,Hud+y,2,1,i%4==0?Gold:0x9fe278);
                Dot(x+1,Hud+y-1,0xc9f48a);
            }
            else if((t/12+i)%5<=1)Dot(x,Hud+y,!field||g.Room.Layer==1?Sea:Paper);
        }
    }
}
