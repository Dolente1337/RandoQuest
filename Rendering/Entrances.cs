using System.Numerics;
using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    void TrailEnd(Session g,Door d,int x,int y,int sx,int sy,int t)
    {
        var next=Atlas.Regions[g.World.Rooms[d.To].Region];
        int fabric=g.Room.Layer==0?next.Leaf:0x9c6ba6;
        int slab=Mix(next.Path,0x927966,110);
        for(int i=-2;i<6;i++)
        {
            int u=x+sx*i*4,v=y+sy*i*4;
            int w=7+i/2;
            if(sx!=0)
            {
                Box(u-2,v-w,4,2*w,Dark(slab,72));
                Box(u-2,v-w+1,3,2*w-3,slab);
                Box(u-2,v-w,3,1,Bright(slab,95));
            }
            else
            {
                Box(u-w,v-2,2*w,4,Dark(slab,92));
                Box(u-w,v-2,2*w,2,slab);
                Box(u-w,v-2,w+2,1,Bright(slab,106));
            }
        }
        for(int s=-1;s<=1;s+=2)
        {
            int u=x+sy*s*14-sx*6,v=y+sx*s*14-sy*6;
            Shadow(u,v+2,7,3);
            Oval(u,v,6,3,Ink);Oval(u,v-1,5,3,Dark(slab,66));
            Box(u-2,v-20,5,21,Ink);Box(u-1,v-19,3,18,0x794635);
            Box(u-1,v-19,1,18,0xe29c5c);
            for(int j=0;j<3;j++)Box(u-3,v-8+j*2,7,1,j==1?0xb97242:Gold);
            int dir=sx==0?sy*s:sx;
            for(int k=0;k<11;k++)
            {
                int h=v-19+(int)Round(Sin(k*.41-t*.09)*1.3);
                Box(u+dir*k,h,1,8-k/4,Ink);
                Box(u+dir*k,h+1,1,6-k/4,k is 1 or 7?Gold:Bright(fabric,58));
            }
            Oval(u,v-21,4,4,Ink);Oval(u,v-21,3,3,Gold);
            Star(u,v-21,2,Paper);Light(u,v-21,17,Gold,82);
        }
    }

    void Threshold(Session g,Door d,int x,int y,int sx,int sy,int t,int accent)
    {
        int n=g.Room.Dungeon;
        int stone=n<0?0x726983:Mix(Chambers.Style(n).Trim,0x636682,142);
        bool unlocked=d.Gate.Ready(g.Bag);
        bool boss=g.World.Rooms[d.To].Task=="boss";
        if(boss)accent=Rose;
        int tint=unlocked?accent:0xb25754;
        float dist=Vector2.Distance(g.Hero.Pos,d.Pos);
        int lift=unlocked?Clamp((int)((65-dist)*.65),13,18):0;
        int size=sx==0?12:8;
        int cx=x+sx*6,cy=y+sy*4;
        Shadow(cx,cy+4,size+9,6);
        for(int j=0;j<7;j++)
        {
            int u=cx+sx*(j*4-7),v=cy+sy*(j*3-5);
            int shade=Dark(stone,j*26+38);
            if(sx!=0)
            {
                Box(u-2,v-11,4,22,Dark(shade,114));
                Box(u-2,v-10,3,20,shade);Box(u-2,v+3-j%2*6,3,1,Dark(shade,96));
            }
            else
            {
                Box(u-size-1,v-2,2*size+3,4,Ink);
                Box(u-size,v-2,2*size+1,2,shade);Box(u-size,v-2,2*size,1,Bright(shade,46));
            }
        }
        int baseY=cy+(sy==1?7:4);
        for(int j=-size;j<=size;j++)
        {
            int rise=(int)(9*Sqrt(1-j*j/(double)(size*size)));
            int top=baseY-11-rise;
            Box(cx+j,top-5,1,5,Ink);
            Box(cx+j,top-4,1,4,j%5==0?Dark(stone,81):stone);
            Dot(cx+j,top-4,Bright(stone,109));
            if(sy!=1)
            {
                Box(cx+j,top,1,baseY-top,Ink);
                if(unlocked)Box(cx+j,baseY-3-rise/3,1,3+rise/3,Dark(tint,180));
            }
            if(j%4==0 && lift<16 && baseY-2-lift>top)
            {
                int end=baseY-2-lift;
                Box(cx+j-1,top,3,end-top,Ink);
                Box(cx+j,top,1,end-top,Muted);
                Dot(cx+j,end,Gold);
            }
        }
        if(!unlocked)
        {
            Box(cx-size,baseY-8-lift,size*2+1,3,Ink);
            Box(cx-size,baseY-7-lift,size*2+1,1,unlocked?Gold:0xc3674b);
        }
        if(unlocked)
        {
            if(sy!=1)Box(cx-size+2,baseY-2,2*size-3,1,tint);
            Light(cx,baseY,15+lift,tint,45+lift*3);
            for(int j=0;j<4;j++)Dot(cx+(j*7+t/14)%(2*size)-size,baseY-((t/5+j*7)%13),tint);
        }
        for(int s=-1;s<=1;s+=2)
        {
            int u=cx+s*(size+2);
            int v=baseY+(sx==0?0:s*sx*3);
            for(int j=0;j<4;j++)
            {
                int width=j is 0 or 3?4:3;
                Box(u-width,v-4-j*5,width*2+1,6,Ink);
                Box(u-width+1,v-3-j*5,width*2-1,4,stone);
                Box(u+1,v-3-j*5,width-1,4,Dark(stone,93));
                Box(u-width+1,v-3-j*5,width*2-2,1,Bright(stone,99));
            }
            if(n is 0 or 8)
            {
                for(int j=0;j<6;j++)
                {
                    int k=u+s*(j%3-2);
                    Oval(k,v-18+j*2,2,1,j%2==0?0x3e835a:0x90b958);
                }
            }
            else if(boss || d.Kind=="exit")Flame(u,v-19,t,tint);
            else {Diamond(u,v-17,2,tint);Dot(u,v-18,White);}
        }
        int keystone=baseY-21;
        Diamond(cx,keystone,5,Ink);Diamond(cx,keystone,4,stone);Diamond(cx,keystone,2,tint);
        if(boss)Stamp(cast["skull"],cx,keystone,hideColors[11]);
        if(!unlocked)
        {
            int v=baseY-7;
            Diamond(cx,v,6,Ink);Diamond(cx,v,5,0xa04d45);Diamond(cx,v,4,Gold);
            Oval(cx,v-1,1,1,Ink);Box(cx,v,1,3,Ink);
        }
    }
}
