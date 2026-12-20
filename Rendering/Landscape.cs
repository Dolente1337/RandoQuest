using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    static int Noise(int x,int y)
    {
        unchecked
        {
            uint a=(uint)(x*15383179+y*54452333);
            a=(a^(a>>15))*2246822519;
            return (int)(a^(a>>13))&int.MaxValue;
        }
    }
    static int Dark(int col,int amount)=>Mix(col,0x12112d,amount);
    static int Bright(int col,int amount)=>Mix(col,0xffefb7,amount);
    public void Shadow(int x,int y,int rx,int ry)
    {
        for(int i=-ry;i<=ry;i++)
        {
            int w=(int)Round(rx*Sqrt(1f-i*i/((ry+.25f)*(ry+.25f))));
            Shade(x-w,y+i,2*w+1,1,0x09172a,93);
        }
    }
    public void Ground(Session g,int time)
    {
        var t=g.Land.Tiles;
        var reg=Atlas.Regions[g.Room.Region];
        bool outside=g.Room.Outside, echo=g.Room.Layer==1, cave=g.Room.Cave;
        int accent=g.Room.Dungeon>=0?Atlas.Vaults[g.Room.Dungeon].Color:reg.Leaf;
        int soil=outside?reg.Soil:cave?Mix(0x252237,accent,41):Chambers.Style(g.Room.Dungeon).Floor;
        int leaf=reg.Leaf, water=reg.Water, path=reg.Path;
        if(echo && outside)
        {
            soil=Mix(soil,0x44406e,170);leaf=Mix(leaf,0x584092,162);
            path=Mix(path,0x735187,164);water=Mix(water,0x43297c,172);
        }
        int region=g.Room.Region+(echo?12:0);
        if(!outside)Vista(g,time);
        int xmin=Max(0,X/16-1),xmax=Min(t.W,(X+Width)/16+2),ymin=Max(0,Y/16-1),ymax=Min(t.H,(Y+Height)/16+4);
        for(int iy=ymin;iy<ymax;iy++)
        for(int ix=xmin;ix<xmax;ix++)
        {
            int x=ix*16,y=iy*16,n=Noise(ix,iy);
            char tile=t[ix,iy];
            if(tile=='_')continue;
            if(tile is 'a' or 'g' or 'l' or 'j')
            {
                Chasm(t,ix,iy,tile,time,n);
                continue;
            }
            if(tile is '~' or 'y' or '*' or '=' or '?' or '^' or 'u' or 'v' or 's' or 'w' or 'f' or 'L' or 'o')
            {
                bool boiling=tile is 'f' or 'L' || g.Molten && tile=='~';
                int w=boiling?0xb63b23:tile is 'u' or 's' or 'v' or 'w'?0x267ca2:outside?water:Mix(0x0d152b,accent,44);
                if(tile=='y')w=Mix(w,soil,83);
                else if(tile is '~' or '*' && !boiling && !outside)w=Mix(w,0x16638f,93);
                if(tile is '~' or '*' or 'y' && outside && !boiling)
                {
                    bool shallow=t[ix+1,iy]=='y'||t[ix,iy+1]=='y'||t[ix-1,iy]=='y'||t[ix,iy-1]=='y';
                    if(!shallow && tile!='y')w=Dark(w,44);
                    w=Bright(w,(int)(10+9*Sin(ix*.8+iy*1.3+time*.027)));
                }
                int ripple=(int)(Sin(time*.05+iy*1.6+ix*.6)*2);
                Box(x,y,16,16,w);
                if(tile!='=' && !Wet(t[ix,iy-1]))
                {
                    Box(x,y,16,5,Dark(w,92));Box(x,y,16,2,Dark(w,166));Box(x,y+5,16,1,Bright(w,103));
                }
                if(!Wet(t[ix-1,iy]))Shore(x,y,w,time,1);
                if(!Wet(t[ix+1,iy]))Shore(x+15,y,w,time,-1);
                if(!Wet(t[ix,iy+1]))
                {
                    Box(x,y+15,16,1,Bright(w,132));
                    for(int i=0;i<16;i+=2)
                    {
                        int k=(int)Round(1+Sin(time*.045+(x+i)*.3));
                        Box(x+i,y+14-k,2,k+1,Bright(w,76));
                    }
                }
                int height=y+7+n%7;
                Box(x+4+ripple,height,3+(n&3),1,Bright(w,54));
                Box(x+3-ripple,height+1,2,1,Bright(w,27));
                if((n+time/25)%11==0)Star(x+9,height-2,1,0xbdebec);
                if(boiling)
                {
                    Box(x+2,height-3,9+ripple,2,0xf77126);Box(x+4+ripple,height-3,5,1,Gold);
                    Dot(x+6,y+(n+time/4)%14,0xffcb71);
                }
                else if(tile is 'u' or 'v' or 'w' or 's')
                {
                    int flow=(iy*5+time/3)%16;
                    for(int i=0;i<5;i++)Dot(x+(i+flow)%16,y+4+(int)Round(Sin((i+flow)*.4)),0x90d6ea);
                    if(tile=='v')Icon("vine",x+8,y+7);
                }
                if(tile=='?' && (n+time/25)%5==0)Star(x+7,y+6,2,0xa592e3);
                if(tile=='^')
                {
                    for(int i=0;i<16;i++)
                    {
                        int gap=Max(0,Abs(i-8)-5);
                        Box(x+i,y+gap,1,16-gap*2,0x504783);
                        Box(x+i,y+gap+1,1,11-gap*2,0x7867ae);
                        Dot(x+i,y+gap+1,0xcac1ff);
                        if((i+time/4+n%16)%16<2)Dot(x+i,y+11-gap,Sea);
                    }
                    Stamp(brooch,x+8,y+4,fittings);
                }
                if(tile=='o')
                {
                    for(int i=0;i<16;i++)
                    {
                        int cut=Max(0,Abs(i-8)-6);
                        Box(x+i,y+cut,1,16-cut*2,0x517798);
                        Box(x+i,y+cut,1,13-cut*2,i>11?0x6eb2c7:0x95d4db);
                        Dot(x+i,y+cut,0xe5fff5);
                    }
                    int u=x+4+n%3;
                    Line(u,y+8,u+5,y+3,White);Line(u+4,y+9,u+6,y+7,Paper);
                    Line(x,y+6,x+2,y+8,0x568cb0);Line(x+2,y+8,x+4,y+7,0x568cb0);
                }
                if(tile=='=')
                {
                    int pier=echo?0x816182:0xa96849;
                    Box(x,y,16,16,Dark(pier,90));
                    for(int k=0;k<2;k++)
                    {
                        int by=y+k*8,plank=Bright(pier,(n+k*23)%32);
                        Box(x,by,16,7,plank);
                        Box(x,by,16,1,Bright(plank,42));Box(x+3,by+3,n%7+2,1,Dark(plank,20));
                        Dot(x+1,by+4,Dark(plank,113));Dot(x+14,by+4,Dark(plank,113));
                    }
                    if(t[ix-1,iy]=='~')Box(x,y,2,16,Dark(pier,62));
                    if(t[ix+1,iy]=='~')Box(x+14,y,2,16,Dark(pier,62));
                }
                if(outside && !boiling && tile is '~' or 'y' or '*')
                {
                    for(int v=0;v<16;v+=2)
                    {
                        int q=(int)(Sin((x+y+v)*.042+time*.031)*5);
                        if(Wet(t[ix-1,iy]))Shade(x+q-4,y+v,9,2,w,63);
                        if(Wet(t[ix,iy-1]))Shade(x+v,y+q-3,2,8,w,60);
                    }
                }
                if(!boiling)Reflection(g,ix,iy,x,y,w,time,n,region,tile);
                continue;
            }
            if(!outside)
            {
                int baseCol=Dark(soil,n%19);
                Box(x,y,16,16,Dark(soil,49));
                Box(x,y,15,15,baseCol);
                Box(x+1,y,13,1,Bright(baseCol,12));
                if(n%4==0){Box(x+4,y+11,4,1,Dark(soil,41));Dot(x+8,y+10,Dark(soil,55));}
                if(!cave && tile=='.')
                {
                    int d=g.Room.Dungeon;
                    if(d==6)Tile("hull",x,y,masonry[d]);
                    else if((ix+2*iy)%4==0 && d is 5 or 7 or 9 or 10)Tile("tile",x,y,masonry[d]);
                    else if(n%7==0)Tile("slab",x,y,masonry[d]);
                }
                if(tile is ',' or '+')
                {
                    int c=Mix(baseCol,accent,39);
                    Box(x,y,15,15,c);
                    if(tile=='+') {Diamond(x+7,y+7,3,Mix(c,accent,40));Diamond(x+7,y+7,1,c);}
                    else if((ix+iy)%2==0)Frame(x+3,y+3,9,9,Mix(c,accent,24));
                }
                if(tile=='!')Urchin(x+8,y+8,g.Battle.Clock%100);
                if(tile=='#')
                {
                    if(cave)Cliff(x,y,Mix(0x28253c,accent,36),n,t[ix,iy-1]!='#');
                    else Wall(x,y,Chambers.Style(g.Room.Dungeon).Trim,n,t.Walk(ix,iy+1));
                }
                continue;
            }
            int pool=Noise(ix/4,iy/3);
            int grass=Mix(Dark(soil,n%7),pool%2==0?reg.Leaf:reg.Path,5+pool%19);
            Box(x,y,16,16,grass);
            if(tile is ',' or '+')
            {
                int sand=Mix(grass,path,188+n%31);
                if(reg.Biome=="town" && tile=='+')sand=Mix(sand,0xcc8660,45);
                Box(x,y,16,16,sand);
                for(int k=0;k<16;k+=2)
                {
                    int h=(Noise(x+k,y)%5);
                    if(t[ix,iy-1] is '.' or 'T' or ':')Box(x+k,y,2,h,grass);
                    if(t[ix,iy+1] is '.' or 'T' or ':')Box(x+k,y+16-h,2,h,grass);
                    if(t[ix-1,iy] is '.' or 'T' or ':')Box(x,y+k,h,2,grass);
                    if(t[ix+1,iy] is '.' or 'T' or ':')Box(x+16-h,y+k,h,2,grass);
                }
                if(reg.Biome=="town" && (tile=='+' || n%9==1))
                    Tile("brick",x,y,pavers[region],n%2==1?-1:1);
                if(reg.Biome=="sand" && n%4==2)Tile("dune",x,y,turf[region]);
                if(n%4==1){Box(x+5,y+9,4,1,Dark(sand,40)); Box(x+6,y+8,3,1,Bright(sand,64));}
                if(n%2==0) Box(x+11,y+3,2,1,Dark(sand,18));
                if(tile=='+' && reg.Biome=="town" && n%7==0)
                {
                    Box(x+2,y+5,9,4,Dark(sand,24));Box(x+2,y+4,9,4,Bright(sand,24));
                    Box(x+8,y+10,6,3,Dark(sand,19));Box(x+8,y+9,6,3,Bright(sand,16));
                }
            }
            else
            {
                if(tile is '.' or ':')
                {
                    int c=Dark(grass,19);
                    for(int j=0;j<n%4;j++)
                    {
                        int k=Noise(n,j),u=x+2+k%11,v=y+2+k/16%12;
                        Box(u,v,2,1,c);Dot(u+2,v-1,Bright(grass,44));Dot(u-1,v-1,c);
                    }
                }
                Meadow(g,x,y,n,time,tile,region);
            }
        }
    }
    static bool Wet(char c)=>c is '~' or 'y' or '*' or '=' or '?' or '^' or 'w' or 's' or 'v' or 'u' or 'f' or 'L' or 'o';
    void Shore(int x,int y,int w,int time,int sign)
    {
        for(int i=0;i<16;i+=2)
        {
            int k=(int)Round(1+Sin(time*.04+(y+i)*.26));
            Box(x+(sign<0?-k:0),y+i,k+1,2,Bright(w,76));
            if(k==2)Dot(x+sign*(k+1),y+i,Bright(w,145));
        }
    }
    void Wall(int x,int y,int accent,int n,bool top)
    {
        int c=Mix(0x38344a,accent,67);
        Box(x,y,16,16,Deep);
        Box(x,y-2,15,13,Dark(c,n%28));Box(x,y-3,15,2,Bright(c,39));
        Box(x,y+1,16,1,Dark(c,107));Box(x,y+2,1,8,Dark(c,95));
        Box(x+1,y+11,14,1,Mix(c,accent,49));
        Box(x+1,y+12,14,2,Dark(c,85));
        if(top && n%5==1){Diamond(x+7,y+6,3,Ink);Diamond(x+7,y+6,2,accent);}
    }
    void Cliff(int x,int y,int c,int n,bool rim,bool baseEdge=false)
    {
        int col=Mix(c,0x535475,41),shade=Dark(c,66);
        Box(x,y,16,16,col);
        int run=0;
        for(int i=0;i<16;i+=run)
        {
            int noise=Noise(x+i,y/32);
            run=Min(16-i,3+(noise%7));
            int top=noise%5;
            Box(x+i,y,run,16,Dark(col,noise%49));
            Box(x+i,y+top,1,16-top,shade);
            Box(x+i+1,y+top,1,5+noise%7,Bright(col,39));
            if((noise&7)<3)Box(x+i+1,y+top+8,run-1,2,shade);
        }
        if(baseEdge)
        {
            Box(x,y+13,16,3,Dark(col,101));
            Shade(x,y+16,16,4,0x15122e,61);
            for(int j=0;j<3;j++)
            {
                int k=Noise(n,j),u=x+k%14;
                Box(u,y+13-k%3,3,k%3+3,shade);
                Box(u,y+13-k%3,2,1,Bright(col,34));
            }
        }
        if(!rim)
        {
            if(n%4==1)
            {
                for(int i=1;i<14;i++)
                {
                    int drop=(i+3)/6;
                    Box(x+i,y+drop+2,1,5,Dark(col,72));Box(x+i,y+drop+1,1,3,Bright(col,26));
                }
            }
            if(n%9==2)
            {
                Diamond(x+5,y+5,3,Dark(col,88));Diamond(x+5,y+4,2,Bright(c,76));
                Box(x+8,y+7,2,2,Bright(col,74));
            }
            return;
        }
        for(int j=0;j<16;j+=2)
        {
            int drop=Noise((x+j)/5,y)%4;
            int rise=Noise((x+j)/8,y)%4;
            Box(x+j,y-4-rise,2,11+drop+rise,shade);
            Box(x+j,y-4-rise,2,8+drop+rise,Bright(col,65));
            Box(x+j,y-4-rise,2,2,Bright(col,95));
            Box(x+j,y+3+drop,2,1,Dark(col,8));
        }
        int u0=x+n%9;
        Line(u0,y+1,u0+3,y-2,shade);Box(u0+3,y-2,3,1,shade);
    }
    public void Tree(int x,int y,int c,int n,int time)
    {
        Shadow(x+2,y+4,12,5);
        Box(x-4,y-8,8,14,0x392937);Box(x-2,y-6,4,11,0x794837);Box(x-2,y,1,4,0xb47142);
        for(int s=-1;s<=1;s+=2)
        {
            Line(x+s*2,y,x+s*8,y+5,0x562e2e);Line(x+s*2,y,x+s*7,y+4,0x935038);
            Line(x+s*2,y+2,x+s*4,y+6,0x794837);
        }
        int offset=(int)Round(Sin(time*.035+x*.13));
        y-=8;x+=offset;
        c=Bright(c,n%21);
        y-=n%6;
        int mid=Mix(c,0xa0ca47,75),sun=Bright(mid,69);
        void Bush(int dx,int dy,int r,int col)
        {
            Oval(x+dx,y+dy+1,r+1,r,Dark(c,151));
            Oval(x+dx,y+dy,r,r-1,Dark(col,35));
            Oval(x+dx-1,y+dy-2,r-1,r-2,col);
            Box(x+dx-3,y+dy-r+2,4,2,Bright(col,39));
        }
        Bush(0,0,9,Dark(c,48));Bush(-6,-3,6,c);Bush(6,-4,6,c);Bush(1,-9,8,mid);Bush(-4,-9,5,mid);
        for(int i=0;i<15;i++)
        {
            int a=Noise(n,i),bx=x-8+a%16,by=y-12+a/23%14;
            Box(bx,by,2,2,by<y-8?sun:mid);Dot(bx+2,by-1,mid);
            if(i%3==0)Line(bx,by+2,bx+2,by+1,Dark(c,76));
            if(a%21==0){Box(bx,by,3,3,0xe76550); Dot(bx,by,Gold);}
        }
    }
    void Pine(int x,int y,int col)
    {
        int n=Noise(x,y);
        Shadow(x,y+4,11,5);Box(x-3,y-7,6,13,0x392937);Box(x-2,y-6,2,11,0x9f7154);
        y-=n%6;x+=n/3%5-2;
        for(int l=0;l<3;l++)
        {
            int v=y-4-l*7;
            for(int j=0;j<=10-l*2;j++)
            {
                int h=v-10+j/2+j*j/24;
                int c=Dark(col,22+n%66);
                for(int s=-1;s<=1;s+=2)
                {
                    int u=x+s*j,k=Noise(u,v)%4;
                    Box(u,h,1,8+k,Dark(c,96));
                    Box(u,h,1,6+k,c);
                    Box(u,h-1,1,3+k,s==1?0x8db6cd:0xc2e8eb);
                    Box(u,h-2,1,2,0xf2f9f4);
                    if(k==0)Dot(u,h+5,0xd7e6f4);
                }
            }
        }
        Diamond(x,y-31,2,0xeafeff);
    }
    void Cactus(int x,int y,int col)
    {
        Shadow(x,y+4,7,3);
        Box(x-4,y-13,8,19,Dark(col,126));Box(x-3,y-14,6,18,Bright(col,37));
        Box(x-2,y-13,2,15,Bright(col,96));Box(x+4,y-5,4,4,col);Box(x+6,y-9,3,6,col);
        Diamond(x,y-15,3,Rose); Dot(x,y-16,White);
    }
    public void Rock(int x,int y,int col)
    {
        Shadow(x,y+5,9,4);
        Oval(x,y,8,7,Dark(col,127));Box(x-6,y-5,13,8,col);
        Box(x-4,y-7,8,3,Bright(col,63));Box(x-5,y-4,4,5,Bright(col,41));
        Box(x+2,y+1,4,3,Dark(col,61));Box(x-3,y-6,4,1,Bright(col,111));
    }
    void House(int x,int y,int style,bool echo)
    {
        int roof=echo?0x564f9a:style==0?0xb55140:style==1?0x437b88:0x984547;
        int oak=0x66323a,wood=0x985444,wall=echo?0xa9aed0:0xe6b87f;
        Shadow(x,y,46,9);
        Box(x-39,y-37,78,38,Ink);
        Box(x-37,y-36,74,34,wall);
        for(int a=-2;a<=2;a++) Box(x+a*18-1,y-28,3,26,oak);
        Box(x-36,y-6,72,5,wood); Box(x-36,y-6,72,1,oak);
        Box(x-32,y-62,10,24,Ink);Box(x-31,y-61,8,23,wood);Box(x-33,y-63,12,3,oak);
        for(int k=0;k<5;k++)
        {
            int w=31+k*3,top=y-58+k*7;
            Box(x-w-1,top-1,w*2+2,10,Ink);Box(x-w,top,w*2,7,Dark(roof,30));
            for(int j=-w;j<w-2;j+=6)
            {
                int tile=Bright(roof,Noise(k,j)%31);
                Box(x+j,top+1,5,5,tile);Box(x+j,top+1,5,1,Bright(tile,45)); Box(x+j+1,top+6,3,1,Dark(tile,55));
            }
            Box(x-w,top,2,7,Gold);
        }
        Box(x-33,y-60,66,4,oak);Box(x-32,y-60,64,1,Gold);
        for(int a=-1;a<=1;a+=2)
        {
            int xx=x+a*25;
            Box(xx-7,y-20,14,13,oak);Box(xx-5,y-18,10,9,0xffcb70);
            Box(xx-4,y-17,8,5,0xffec9e);Box(xx-1,y-18,2,9,oak);Box(xx-5,y-14,10,1,oak);
            Box(xx-8,y-8,16,2,wood);
            for(int j=-7;j<=7;j+=2)
            {
                int h=Noise(xx,j)%4;
                Box(xx+j,y-9-h,2,h+2,0x41633e);
                if(h>=2)Box(xx+j,y-10-h,2,2,style==0?0xfd7581:0xffe68d);
            }
            Light(xx,y-13,24,0xffcf6e,echo?44:25);
        }
        Box(x-9,y-21,18,21,Ink);Box(x-7,y-19,14,19,oak);
        for(int j=-6;j<=4;j+=4) Box(x+j,y-17,3,17,wood);
        Diamond(x,y-14,3,Gold);Box(x+4,y-8,2,2,Gold); Box(x-11,y,22,3,0x97644c);Box(x-11,y,22,1,wall);
        for(int i=0;i<15;i++)Box(x-i,y-38+i,2*i+1,1,oak);
        for(int j=-12;j<=12;j++)
        {
            int yy=y-42+Abs(j);
            Box(x+j,yy,1,5,Ink);Box(x+j,yy,1,3,roof);
            Dot(x+j,yy,Bright(roof,96));
        }
        for(int j=0;j<2;j++)
        {
            int u=x+17+j*7;
            Box(u,y-54,5,7,Ink);Box(u+1,y-53,3,4,0xffd184);
            Box(u,y-55,5,1,Gold);Box(u,y-51,5,1,oak);
        }
        Diamond(x,y-28,6,Ink);Diamond(x,y-28,4,Gold);Diamond(x,y-28,2,Paper);
    }
}
