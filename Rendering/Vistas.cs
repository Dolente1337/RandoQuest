using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    void Vista(Session g,int t)
    {
        int n=g.Room.Dungeon;
        int trim=n<0?0x5b7999:Chambers.Style(n).Trim;
        int horizon=Mix(0x0d1023,trim,n==6?91:44);
        int far=Mix(0x090c1e,trim,27),near=Mix(0x090a17,trim,13);
        int left=X,top=Y;
        X=Y=0;
        for(int j=0;j<60;j++)
            Box(0,Hud+j*4,Width,4,Mix(far,horizon,Min(255,j*6)));
        int seed=g.Room.GX+g.Room.GY*7+g.Room.Region;
        int drift=left/3;
        for(int i=-2;i<14;i++)
        {
            int k=Noise(i,seed);
            int x=i*42-drift+k%17,y=Height-27-k%102;
            int color=i%2==0?far:near;
            switch(n)
            {
                case 0:case 8:
                    for(int j=0;j<Height;j+=4)
                    {
                        int u=x+(int)(Sin(j*.019+i)*15);
                        int w=3+Abs(120-j)/14;
                        Box(u-w,j,2*w,5,color);
                        if((j+4*i)%36==0)
                        {
                            int dir=j%8==0?1:-1;
                            for(int l=1;l<25;l+=2)Box(u+l*dir,j-l*l/28,3,7-l/5,color);
                            Oval(u+dir*22,j-18,19,10,color);
                            Oval(u+dir*31,j-13,12,8,color);
                            if(n==8)Box(u+dir*22-9,j-28,16,2,horizon);
                        }
                    }
                    break;
                case 1:case 5:
                    Box(x-10,y,21,Height,near);Box(x-12,y,25,6,far);
                    for(int j=0;j<7;j++)Box(x-8+j*3,y+9,1,80,far);
                    if(n==1)
                    {
                        int depth=45+k%100;
                        for(int q=Hud;q<depth;q+=7)Frame(x-1,q,3,8,color);
                        int r=12+k%12;
                        Oval(x,depth,r,r,color);Oval(x,depth,r-4,r-4,horizon);
                        for(int q=0;q<7;q++)
                        {
                            double angle=t*.005+q*Tau/7;
                            Line(x,depth,x+(int)(Cos(angle)*r),depth+(int)(Sin(angle)*r),color);
                        }
                    }
                    else
                    {
                        for(int j=0;j<28;j++)Box(x-14+j,y-Abs(14-j)/3,1,5,near);
                        for(int j=-7;j<=7;j+=7)Box(x+j-1,y+11,3,19,horizon);
                    }
                    break;
                case 2:case 4:
                    Box(x,y,20,Height,far);
                    Box(x-3,y-2,26,6,far);
                    if(n==2)
                    {
                        for(int j=0;j<3;j++)
                            Line(x+3+j*5,y,x+12+j*4,y-15-k%12,far);
                    }
                    else
                    {
                        for(int j=0;j<9;j++)Box(x+3+j,y-6-j*2,4,36,color);
                        Box(x+3,y+6,3,56,Mix(near,trim,63));
                    }
                    break;
                case 3:case 10:
                    int star=42+k%201;
                    Line(x,star,x+42,42+Noise(i+1,seed)%201,far);
                    if(n==3)
                    {
                        Line(x-19,Hud,x+26,Height,far);
                        Line(x-22,Hud,x+23,Height,far);
                        Line(x-10,Height,x+35,Hud,far);
                    }
                    else
                    {
                        int h=k%28+18;
                        Box(x-5,y-h,11,h+100,color);
                        for(int j=0;j<9;j++)Box(x-j,y-h-15+j*2,j*2+1,3,color);
                        Box(x-2,y-h+2,5,5,Mix(trim,far,107));
                    }
                    Star(x,star,2,Mix(trim,far,126));break;
                case 6:
                    for(int j=0;j<3;j++)
                    {
                        int u=(x+640+t/(4+j))%620-110,v=42+(k+j*83)%187;
                        Oval(u,v,33,5,horizon);Oval(u+5,v-4,17,7,horizon);
                    }
                    if(i%3==0)
                    {
                        Box(x-2,y-61,4,Height,color);Box(x-26,y-28,50,3,color);
                        Line(x,y-59,x+64,y+100,color);Line(x,y-59,x-40,y+95,color);
                        for(int j=0;j<17;j++)Box(x-18+j,y-54+j/3,1,8,color);
                    }
                    break;
                case 7:
                    for(int j=-2;j<=2;j++)
                    {
                        int v=y+Abs(j)*12;
                        Box(x+j*7-3,v-65,6,Height,color);
                        Oval(x+j*7,v-65,3,2,far);
                        Box(x+j*7-2,v-53,4,5,horizon);
                    }
                    break;
                case 9:
                    int h0=41+k%87;
                    for(int j=-16;j<=16;j++)
                    {
                        int u=x+j,v=y-h0+Abs(j)*2;
                        Box(u,v,1,h0+65,j<0?near:far);
                        if(j<0)Box(u,v,1,10+j/2,Mix(horizon,trim,30));
                    }
                    break;
                default:
                    for(int j=-20;j<=20;j++)
                    {
                        int h=Abs(j)*2+Noise(x+j,5)%5;
                        Box(x+j,Hud,1,78-h,color);
                        Box(x+j,y+h,1,143,color);
                    }
                    break;
            }
        }
        if(n is 2 or 4)
        {
            int water=Mix(near,n==2?0x178ab7:0xc13e1d,75);
            Box(0,198,Width,80,water);
            for(int j=0;j<105;j++)
            {
                int k=Noise(j,5),u=k%Width+(int)(Sin(t*.03+j)*5);
                Box(u,198+j*7%73,k%24+2,1,j%3==0?far:Mix(water,trim,44));
            }
        }
        X=left;Y=top;
    }
    void Cornice(Terrain map,int n,int t)
    {
        int color=n>=0?Chambers.Style(n).Trim:0x5b7999;
        for(int j=0;j<map.H;j++)
        for(int i=0;i<map.W;i++)
        {
            if(map[i,j]!='#' || map[i,j+1]!='_')continue;
            int x=i*16,y=j*16+15,k=Noise(i,j);
            int h=n<0?8+k%16:18;
            for(int a=0;a<h;a++)
            {
                int c=Mix(0x090a17,color,Max(3,53-3*a));
                Box(x,y+a,16,1,c);
                if(a%6==0)Box(x,y+a,16,1,Dark(c,94));
                Box(x+(a/6%2)*8,y+a,1,1,Ink);
            }
            if(n is 0 or 8 && k%4!=0)
            {
                for(int l=0;l<1+k%2;l++)
                for(int a=0;a<(k%19+4+l*4);a++)
                {
                    int u=x+3+l*7+(int)(Sin(a*.31+i+t*.036)*2);
                    Dot(u,y+a,color);
                    if(a%4==0)Oval(u+1,y+a,2,1,Dark(color,56));
                }
            }
            if(n is 1 or 6 or 7 && k%3==0)
                for(int a=0;a<4+k%6;a++)Frame(x+5,y-2+a*5,4,6,Dark(color,126));
            if(n is 3 or 9 && k%4==1)
            {
                for(int a=0;a<7;a++)Box(x+5+a,y,1,22-Abs(3-a)*5,Dark(color,a*25+56));
            }
        }
    }
}
