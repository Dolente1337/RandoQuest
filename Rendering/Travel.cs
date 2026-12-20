using System.Numerics;
using static RandoQuest.Canvas;
using static System.Math;
namespace RandoQuest;

sealed partial class Game
{
    bool rendered;
    Canvas? departure;
    readonly Hero traveler=new(){Hp=1};
    Vector2 origin,heading;
    int slideX,slideY;
    static Vector2 ScreenPoint(Canvas c,Session g)
    {
        g.Land.Tiles.Camera(c,g.Focus);
        var point=g.Hero.Pos-new Vector2(c.X,c.Y);
        c.X=c.Y=0;
        return point;
    }
    public void Depart(Session g,Door? door)
    {
        Play(door?.Kind switch
        {
            "road"=>Sound.Road,"lift" or "sluice"=>Sound.Hoist,"door" or "secret" or "house" or "house-exit"=>Sound.Door,
            null=>Sound.Bell,_=>Sound.Passage
        });
        if(!rendered)return;
        slideX=slideY=0;
        if(door?.Kind is "road" or "door" or "secret")
        {
            var map=g.Land.Tiles;
            if(door.X==1)slideX=-1;
            else if(door.X==map.W-2)slideX=1;
            else if(door.Y==1)slideY=-1;
            else if(door.Y==map.H-2)slideY=1;
        }
        heading=door==null?g.Hero.Face:Battle.Dir(door.Pos-g.Hero.Pos);
        if(heading==Vector2.Zero)heading=g.Hero.Face;
        departure??=new();
        departure.Clear(Deep);
        origin=ScreenPoint(departure,g);
        WorldLayer(departure,g,true);
    }
    void CrossingFrame(Canvas c,Session g)
    {
        if(departure==null){Playfield(c,g);return;}
        int age=Session.CrossingLength-g.TravelTicks;
        float u=age/(float)Session.CrossingLength;
        u=u*u*(3-2*u);
        bool passage=slideX==0 && slideY==0;
        var end=ScreenPoint(c,g);
        if(passage && age<6)departure.Pixels.CopyTo(c.Pixels,0);
        else
        {
            WorldLayer(c,g,true);
            if(!passage)Pan(c,1-u);
        }
        var facing=passage?(age<6?heading:g.Hero.Face):new Vector2(slideX,slideY);
        var pos=passage?(age<6?origin+heading*age:end-facing*g.TravelTicks):
            Vector2.Lerp(origin,end,u);
        traveler.Pos=pos;traveler.Face=facing;traveler.Bag=g.Bag;
        traveler.Step=age*2.35f;traveler.Stride=1;
        c.Player(traveler,Time,false,false);
        if(passage)
        {
            float radius=age<6?(6-age)/6f:(age-6)/7f;
            c.Iris((int)pos.X,(int)pos.Y-9,radius);
        }
        HudBar(c,g);
    }
    void Pan(Canvas c,float u)
    {
        int start=Hud*Width;
        if(slideX!=0)
        {
            int old=(int)Round(Width*u),fresh=Width-old;
            for(int y=Hud;y<Height;y++)
            {
                int row=y*Width;
                Array.Copy(c.Pixels,row+(slideX<0?old:0),c.Pixels,row+(slideX>0?old:0),fresh);
                Array.Copy(departure!.Pixels,row+(slideX>0?fresh:0),c.Pixels,row+(slideX<0?fresh:0),old);
            }
        }
        else
        {
            int old=Width*(int)Round((Height-Hud)*u),fresh=Width*(Height-Hud)-old;
            Array.Copy(c.Pixels,start+(slideY<0?old:0),c.Pixels,start+(slideY>0?old:0),fresh);
            Array.Copy(departure!.Pixels,start+(slideY>0?fresh:0),c.Pixels,start+(slideY<0?fresh:0),old);
        }
    }
}

sealed partial class Canvas
{
    public void Iris(int x,int y,float t)
    {
        int dx=Max(x,Width-x),dy=Max(y-Hud,Height-y);
        int radius=(int)((Sqrt(dx*dx+dy*dy)+12)*t*t*(3-2*t));
        for(int v=Hud;v<Height;v++)
        {
            int half=(int)Sqrt(Max(0,radius*radius-(v-y)*(v-y)));
            int left=Clamp(x-half,0,Width),right=Clamp(x+half,0,Width);
            Array.Fill(Pixels,Deep,v*Width,left);
            Array.Fill(Pixels,Deep,v*Width+right,Width-right);
            if(half<6 || radius<5)continue;
            for(int i=0;i<5;i++)
            {
                int color=i==1?0x327889:Deep;
                Shade(x-half+i,v,1,1,color,205-39*i);
                Shade(x+half-1-i,v,1,1,color,205-39*i);
            }
        }
    }
}
