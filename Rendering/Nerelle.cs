using System.Numerics;
using static System.Math;
namespace RandoQuest;

enum Pose { Idle, Walk, Run, Roll, Slash, Shoot, Hurt, Cast, Swim, Climb, Lift, Defeat, Glide }

sealed partial class Canvas
{
    static readonly int[] steps={0,2,3,2,0,-2,-3,-2};
    static readonly int[] run={0,3,5,4,0,-3,-5,-4};
    static readonly int[] thrust={0,1,3,4,4,3,2,0,0};
    public static Pose Action(Hero p,bool water,bool treasure)
    {
        if(p.Hp<=0)return Pose.Defeat;
        if(p.Hurt>0)return Pose.Hurt;
        if(p.Roll>0)return Pose.Roll;
        if(p.Glide>0)return Pose.Glide;
        if(p.Pull>0)return Pose.Climb;
        if(p.Swing>0)return Pose.Slash;
        if(p.Carry || treasure)return Pose.Lift;
        if(p.Cast>0)return p.Active is "hook" or "fire" or "frost" or "bow" or "prism"?Pose.Shoot:Pose.Cast;
        if(water)return Pose.Swim;
        if(p.Stride==0)return Pose.Idle;
        return p.Velocity.LengthSquared()<1.45f?Pose.Walk:Pose.Run;
    }
    void Crown(int x,int y,int direction,bool side,bool back,bool closed,int t,int size=1)
    {
        int wave=(int)Round(Sin(t*.12));
        string fin=closed?"lobe":wave<0?"fold":"fan";
        if(side)Pearl("plume",x-direction*5*size,y-size,direction,size);
        if(side)Pearl("ear",x+direction*3*size,y+size*(3-wave),direction,size);
        if(!side)
            for(int j=-1;j<=1;j+=2)Pearl(fin,x+j*9*size,y+(3-wave)*size,j,size);
        Pearl(side?"profile":back?"nape":"face",x,y,direction,size);
        if(side)Pearl(fin,x-direction*6*size,y+(4-wave)*size,-direction,size);
        if(!back && !side)
        {
            for(int j=-1;j<=1;j+=2)
            {
                Box(x+5*j*size,y+10*size,size,size,0xfc8474);
                Box(x+4*j*size,y+11*size,size,size,0xf1957a);
            }
            if(!closed && t%180<49)Box(x,y+11*size,size,size,0x235578);
        }
        if(!back && (closed || t%173>=166))
        {
            for(int j=side?1:-1;j<=1;j+=2)
            {
                int u=x+(side?3*direction:j*3)*size;
                Box(u-size,y+7*size,3*size,3*size,0x68e4d7);
                Box(u-size,y+9*size,3*size,size,Ink);
            }
        }
        Pearl("crown",x+(side?direction*2*size:0),y-4*size,direction,size);
        if(!closed && t%89<7)Star(x,y-2*size,2*size,White);
    }
    void Arm(int x,int y,int endX,int endY,bool cuff)
    {
        for(int d=-1;d<=1;d++)
        {
            Line(x+d,y-1,endX+d,endY-1,Ink);Line(x+d,y+1,endX+d,endY+1,Ink);
        }
        Line(x,y,endX,endY,0x29babc);
        Box(endX-2,endY-2,5,5,Ink);
        Box(endX-1,endY-1,3,3,cuff?Gold:0x5cdbcc);
        Box(endX-1,endY-1,2,1,0xc0fff0);
    }
    void Tumble(Hero p,int x,int y,int time)
    {
        int frame=p.RollFrame;
        int direction=p.RollDir.X<0 || p.RollDir.X==0 && p.RollDir.Y<0?-1:1;
        Shadow(x,y+3,frame is >=4 and <=16?7:10,3);
        if(p.Dodging)
        {
            for(int j=0;j<7;j++)
            {
                double glint=(frame+j)*.31*direction;
                int u=x+(int)(Cos(glint)*12),v=y-7+(int)(Sin(glint)*10);
                Box(u,v,2,1,j<4?Sea:Paper);
            }
        }
        if(frame<3 || frame>=19)
        {
            int tuck=frame<3?frame:21-frame;
            Pearl("coat",x,y-10+tuck);
            Crown(x+(int)(p.RollDir.X*tuck),y-21+tuck*2,direction,Abs(p.RollDir.X)>.5,p.RollDir.Y<0,true,time);
            return;
        }
        double a=Tau*(frame-3)/16*direction;
        y-=5+(int)Round(3*Sin((frame-3)*PI/16));
        int dx=(int)Round(8*Sin(a)),dy=-(int)Round(8*Cos(a));
        Pearl("streamer",x-(int)(p.RollDir.X*10),y-4+dy/2,direction);
        Pearl("curl",x,y-6,direction);
        Pearl("fold",x+dx/2,y+dy/2-5,direction);
        Dot(x-dx/2,y-dy/2,White);
        for(int j=-1;j<=1;j+=2)
        {
            int u=x+dx+j*dy/2,v=y+dy-j*dx/2;
            Line(x+dx/2,y+dy/2,u,v,Ink);
            Diamond(u,v,2,0x5be3d3);
            Box(x-dx+j*dy/3-1,y-dy-j*dx/3-1,3,3,Ink);
        }
        Diamond(x+dx,y+dy,4,Ink);Diamond(x+dx,y+dy,3,Gold);
        Diamond(x+dx,y+dy,2,Rose);Dot(x+dx-1,y+dy-1,White);
    }
    void RoyalBody(Hero p,int x,int y,Vector2 facing,int time,Pose action,bool wet)
    {
        bool side=Abs(facing.X)>.56f,back=!side && facing.Y<0;
        int dir=facing.X<0?-1:1;
        int k=(int)(p.Step/4)%8,wave=(int)Round(Sin(time*.12)),foot=0;
        bool fallen=action==Pose.Defeat;
        int bob=0,lean=0;
        switch(action)
        {
            case Pose.Idle:bob=time%102<48?0:1;break;
            case Pose.Slash:
                foot=p.Slashing?4:2;
                lean=side?dir*(p.Swing>11?-2:p.Slashing?2:0):0;
                bob=p.Swing>11?-1:p.Swing>7?1:0;break;
            case Pose.Walk:foot=steps[k];bob=k%4==2?1:0;break;
            case Pose.Run:foot=run[k];bob=(k%4) switch{1 or 2=>2,_=>0};lean=dir;break;
            case Pose.Swim:bob=wave-2;foot=steps[time/4%8];break;
            case Pose.Climb:bob=2+wave;lean=dir*2;foot=steps[time/2%8];break;
            case Pose.Glide:bob=2;foot=3;break;
            case Pose.Hurt:lean=-dir*2;bob=p.Hurt/4;break;
            case Pose.Lift:bob=wave+1;break;
            case Pose.Shoot:lean=side?dir*(p.Cast>6?-2:1):0;break;
            case Pose.Cast:bob=thrust[p.Cast-1]/2;break;
            case Pose.Defeat:bob=-Min(7,p.Fall/6);lean=-Min(5,p.Fall/9);break;
        }
        if(wet && !p.Airborne)
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int l=1;l<10;l++)
                    Dot(x+s*(l+5),y+3-(l+wave)*(l+wave)/16,l%4==1?White:0x90f4f0);
                if(p.Stride>0)Dot(x+s*(8+time/3%5),y-7+(time+s*3)%6,Paper);
            }
        }
        else
        {
            for(int s=-1;s<=1;s+=2)
            {
                int px=x+s*(side?1+dir*foot:3),py=y-2-(side?Max(0,s*foot):s*foot/2);
                if(fallen)py=y-2;
                Pearl("boot",px,py,dir);
                if(p.Bag.Has("tide"))Box(px-1,py+2,3,1,Sea);
            }
        }
        int chest=y-8-bob;
        int drift=action switch{Pose.Run or Pose.Swim=>6,Pose.Glide=>9,Pose.Slash=>p.Slashing?6:1,_=>2};
        int flutter=action is Pose.Run or Pose.Swim?time*2:time;
        if(!back && !fallen)
        {
            int tail=x-dir*(6+drift);
            for(int j=0;j<6+drift;j++)
            {
                int v=chest+j/3+(int)(2*Sin(flutter*.12+j*.52));
                Box(x-dir*j,v,3,5,Ink);Box(x-dir*j,v+1,3,3,0x155989);
                Dot(x-dir*j,v+1,Sea);
            }
            Pearl("swallow",tail,chest-3+(int)(2*Sin(flutter*.12+drift*.52)), -dir);
        }
        Pearl(side?"tunic":back?"backcoat":"coat",x+lean,chest-5,dir);
        if(back)Pearl("swallow",x+wave,chest-1,wave<0?-1:1);
        else if(!side)Pearl("sash",x+lean,chest-3,dir);
        else
        {
            Line(x-dir*4+lean,chest-3,x+dir*3+lean,chest,0xff7963);
            Dot(x+dir*3+lean,chest,Gold);
        }
        if(wet && !p.Airborne)
        {
            Box(x-7,y,15,4,0x277f9c);Box(x-8+wave,y,8,1,0x99f5ea);
            Box(x+2,y+1,6,1,Paper);
        }
        if(!fallen || p.Fall<38)
        {
            int head=chest-14+(action==Pose.Hurt?2:0);
            Crown(x+lean,head,dir,side,back,fallen || action==Pose.Hurt,time);
        }
        else
        {
            Pearl("profile",x-3,y-11,-1);Pearl("lobe",x+3,y-9,1);
            Pearl("crown",x-13,y-8+Min(4,(p.Fall-38)/3));
            for(int j=0;j<5;j++)Frame(x+j*4-10,y-6-(p.Fall/2+j*7)%34,3,3,Sea);
            return;
        }
        for(int s=-1;s<=1;s+=2)
        {
            int ax=x+lean+5*s,ay=chest,endX=ax+s,endY=ay+4;
            switch(action)
            {
                case Pose.Idle:endX+=s*wave;endY+=wave;break;
                case Pose.Lift:endX=x+s*9;endY=chest-12+wave;break;
                case Pose.Glide:endX=x+s*11;endY=chest-3;break;
                case Pose.Swim:endX=x+s*(9+foot);endY=chest+2+s*wave;break;
                case Pose.Walk:case Pose.Run:endX-=side?s*foot:0;endY-=s*foot/2;break;
                case Pose.Slash:
                    if(s==dir){endX=x+(int)(Cos(p.BladeAngle)*8);endY=y-5+(int)(Sin(p.BladeAngle)*8);}
                    break;
                case Pose.Climb:
                    endX=x+(int)(facing.X*10)+s*2;endY=chest+(int)(facing.Y*8)+s*foot;break;
                case Pose.Shoot:
                    int draw=s==dir?7+thrust[p.Cast-1]:4-thrust[p.Cast-1];
                    endX=x+(int)(facing.X*draw)+s*2;endY=chest+(int)(facing.Y*draw);break;
                case Pose.Cast:endX=x+s*(5+thrust[p.Cast-1]);endY=chest-thrust[p.Cast-1]-1;break;
                case Pose.Hurt:endX+=s*3;endY=chest-3;break;
            }
            Arm(ax,ay,endX,endY,p.Active=="fist" || action==Pose.Lift);
        }
    }
}
