using System.Numerics;
using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    void Chain(Vector2 a,Vector2 b)
    {
        int n=Max(1,(int)(Vector2.Distance(a,b)/4));
        for(int j=0;j<=n;j++)
        {
            Vector2 v=Vector2.Lerp(a,b,(float)j/n);
            int x=(int)v.X,y=(int)v.Y-5;
            Frame(x-2,y-1,5,3,Ink);Box(x-1,y-1,3,2,j%2==0?Paper:Sea);
        }
    }
    public void Player(Hero p,int time,bool wet,bool treasure,bool stone=false)
    {
        int x=(int)Round(p.Pos.X),y=(int)Round(p.Pos.Y);
        var action=Action(p,wet,treasure);
        if(action==Pose.Roll){Tumble(p,x,y,time);return;}
        Vector2 facing=treasure?Vector2.UnitY:p.Swing>0?p.SlashDir:p.Face;
        if(p.Pull>0)Chain(p.Pos,p.Anchor);
        Shadow(x,y+4,wet?6:9,3);
        if(p.Glide>0)
        {
            int h=(int)Round(Sin(PI*p.Glide/24)*12);
            y-=h;
            for(int i=1;i<=16;i++)
            {
                int k=y-10+i*i/36;
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Box(x+i*sign,k,1,9-i/3,Ink);Box(x+i*sign,k+1,1,6-i/3,0x42a7a5);
                    Dot(x+i*sign,k+2,Sea);
                }
            }
        }
        if(p.Hurt>0){x+=(int)(p.Impulse.X*1.3);y+=(int)(p.Impulse.Y-2*Sin(p.Hurt*.34));}
        if(p.Swing>0)
        {
            float lean=p.Swing>11?-1:p.Slashing?2:1;
            x+=(int)(facing.X*lean);y+=(int)(facing.Y*lean);
        }
        RoyalBody(p,x,y,facing,time,action,wet);
        if(p.Hurt>0 || p.Invuln<60 && p.Invuln>0 && time%7<3)
            Light(x,y-7,16,p.Hurt>0?Rose:White,p.Hurt>0?161:75);
        if(p.Radiance>0)
        {
            Light(x,y-7,35,Gold,81);
            for(int j=0;j<4;j++)
            {
                double a=time*.067+j*PI/2;
                Star(x+(int)(Cos(a)*13),y-6+(int)(Sin(a)*6),1,Gold);
            }
        }
        if(p.Opening>0)
        {
            Light(x,y-12,26,Sea,56);
            Star(x+8,y-18,2+time/6%2,Paper);
        }
        if(p.Carry && !treasure)
        {
            if(stone)ReefStone(x,y-29);
            else Cracked(x,y-30,0xc49b7b);
        }
        if(p.Cast>0 && p.Swing==0 && !p.Carry && !p.Airborne)
        {
            int reach=9+thrust[p.Cast-1];
            int hx=x+(int)(facing.X*reach),hy=y-8+(int)(facing.Y*reach);
            if(action==Pose.Cast){hx=x+(facing.X<0?-1:1)*reach;hy=y-10-thrust[p.Cast-1];}
            if(p.Active=="bow")
            {
                Vector2 side=new(-facing.Y*8,facing.X*8);
                int dx=(int)side.X,dy=(int)side.Y,ax=hx-(int)(facing.X*4),ay=hy-(int)(facing.Y*4);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Line(hx,hy,ax+sign*dx,ay+sign*dy,Gold);
                    Line(hx+1,hy+1,ax+sign*dx,ay+sign*dy,0xba602d);
                    Line(ax+sign*dx,ay+sign*dy,ax-(int)(facing.X*(p.Cast-3)),ay-(int)(facing.Y*(p.Cast-3)),Paper);
                }
                Star(hx,hy,2,Sea);
            }
            else Icon(p.Active,hx,hy);
        }
        if(p.Swing==0)return;
        double arc=p.BladeAngle;
        int length=p.Reach;
        y-=5;
        if(p.Slashing)
        for(int j=0;j<Min(26,(12-p.Swing)*9);j++)
        {
            int r=length-j/10;
            int color=j<6?White:p.Countercut?Sea:j<16?Gold:0xe98749;
            int dx=(int)(Cos(arc-p.Sweep*j*.046)*r),dy=(int)(Sin(arc-p.Sweep*j*.046)*r);
            Box(x+dx,y+dy,j<20?3:2,2,color);
        }
        if(p.Swing<5)length=12+p.Swing*3;
        int ex=(int)(Cos(arc)*length),ey=(int)(Sin(arc)*length);
        for(int j=-2;j<=2;j++)
            Line(x+ex/5-(int)Round(Sin(arc)*j),y+ey/5+(int)Round(Cos(arc)*j),x+ex,y+ey,j==-2||j==2?Ink:j==0?White:0x88dde2);
        Diamond(x+ex/3,y+ey/3,3,Gold);
        if(p.Slashing)Star(x+ex,y+ey,2,White);
    }
    public void Monster(Mob m,int t,bool lens,string counter,Terrain map)
    {
        int x=(int)m.Pos.X,y=(int)m.Pos.Y;
        int v=m.Id;
        bool boss=m.Boss;
        int r=boss?14:v==16?4:7;
        int bob=(int)Round(Sin((m.Clock+v*11)*.15)*(m.Velocity.LengthSquared()>.06f?2:.66f));
        if(m.State==Intent.Windup)bob+=2;
        if(m.Flinch>0)bob-=2;
        if(m.Exposed || m.State==Intent.Recover)bob+=2;
        Shadow(x,y+4,r+1,boss?5:3);
        if(m.Hidden && !lens && !m.Exposed && m.Tell==0){Star(x,y-4,2,0xa898ec);return;}
        int col=m.Hit>0?White:m.Stun>0?0x88ebf5:m.Type.Color;
        bool gold=m.Exposed && counter is "" or "tide";
        if(gold)Light(x,y,33,Gold,82);
        else if(m.Ward>0)
        {
            for(int j=0;j<20;j++)
            {
                double a=t*.064+j*PI/10;
                Diamond(x+(int)(24*Cos(a)),y-6+(int)(24*Sin(a)),j%5==0?3:1,Sea);
            }
            Light(x,y-6,35,Sea,65);
        }
        if(v==19 && m.Ward is <=108 and >52)
        {
            int radius=(108-m.Ward)*3;
            for(int j=0;j<52;j++)
            {
                double angle=j*Tau/52+t*.02;
                Box(x+(int)(radius*Cos(angle)),y+(int)(radius*Sin(angle)),3,1,j%2==0?Sea:Paper);
            }
        }
        if(m.State==Intent.Notice)Center("!",y-r*2-11,Paper,1,x,true);
        if(m.Tell>0)
        {
            int c=m.Tell<=10?Rose:Gold;
            int reach=m.Charging?105:m.Id is 3 or 9 or 10 or 12 or 14 || boss?77:21;
            int count=m.Id switch{10=>4,14=>3,_=>1};
            for(int i=0;i<count;i++)
            {
                float turn=m.Id==10?i*MathF.PI/2:(i-(count-1)*.5f)*.38f;
                var dir=Battle.Angle(MathF.Atan2(m.Aim.Y,m.Aim.X)+turn);
                for(int k=6;k<=reach;k+=4)
                {
                    Vector2 goal=m.Pos+dir*k;
                    if(!map.Fits(goal,m.Charging?m.Radius:1,m.Charging?Travel.Enemy:Travel.Shot))break;
                    Box((int)goal.X,(int)goal.Y,m.Tell<=10?3:2,2,c);
                }
            }
            if(m.Retreats==2 && m.Ward>90)
                for(int j=1;j<24;j++)
                {
                    var dot=m.Pos+Battle.Angle(MathF.Atan2(m.Aim.Y,m.Aim.X)+j*MathF.Tau/24)*30;
                    Dot((int)dot.X,(int)dot.Y,c);
                }
            x-=(int)(m.Aim.X*Min(4,(24-m.Tell)/4));
            y-=(int)(m.Aim.Y*Min(4,(24-m.Tell)/4));
            if(m.Tell<7)Light(x,y-6,25,c,110);
            Star(x,y-r*2-9,m.Tell<8?5:3,c);
        }
        y+=bob-r/2;
        int dark=Dark(col,112),mid=Dark(col,49),light=Bright(col,92);
        void Horn(int a,int side,int h)
        {
            for(int k=0;k<h;k++)
            {
                int w=(h-k)/4;
                int u=x+side*(a+k/3);
                Box(u-w-1,y-r/2-k,2*w+3,2,Ink);
                Box(u-w,y-r/2-k,2*w+1,1,k>h/2?Paper:Gold);
            }
        }
        foreach(int s in new[]{-1,1})
        {
            if(v is 1 or 5 or 7 or 12 or 19 or 23 or 26 or 27)
            {
                for(int l=0;l<(boss?4:2);l++)
                {
                    int ax=x+s*(r+3+l),ay=y-r/2+bob*2+l*4;
                    Oval(ax,ay,boss?10-l:5,4,Ink);Oval(ax,ay-1,boss?9-l:4,3,l%2==1?mid:light);
                    Box(ax-2,ay-2,5,1,White);
                }
            }
            if(v is 0 or 4 or 9 or 17 or 25)
            {
                for(int l=0;l<3;l++)
                {
                    int ax=x+s*(r-1-l*r/3),ay=y-r-l*3;
                    Oval(ax,ay+2,boss?6:3,boss?8:4,Ink);
                    Oval(ax,ay+1,boss?5:2,boss?7:3,v==25?0xbdedf7:0x51965b);
                    Box(ax,ay-2,1,4,0xb6d455);
                }
            }
            if(v is 2 or 6 or 13 or 18 or 22 or 27) Horn(r-2,s,r+3);
            if(v is 3 or 6 or 15 or 20 or 22)
            {
                for(int j=0;j<3;j++)
                {
                    int by=y+j*4-r/2;
                    Line(x,y,x+s*(r+5),by,Ink);
                    Box(x+s*(r+5)-1,by,3,4,mid);
                    Dot(x+s*(r+5),by,light);
                }
            }
            if(v is 10 or 14 or 21 or 26)
                for(int i=0;i<6;i++)
                {
                    double a=PI*i/6+t*.023;
                    Diamond(x+s*(int)(Cos(a)*(r+2)),y+s*(int)(Sin(a)*(r+2)),boss?5:3,i%2==0?Gold:col);
                }
            if(v is 8 or 11 or 24)
            {
                for(int j=1;j<=4;j++)Oval(x+s*j,y+j*3,r-j,r-j,Dark(col,50+j*22));
            }
            if(boss)
            {
                Oval(x+s*(r+2),y+9-bob,6,6,Ink);Oval(x+s*(r+2),y+8-bob,5,5,mid);
                Diamond(x+s*(r+2),y+8-bob,3,Gold);
            }
        }
        Carapace(m,x,y,t,col,counter);
        if(gold)
        {
            double axis=Atan2(m.Core.Y,m.Core.X);
            for(int j=-12;j<=12;j++)
            {
                double a=axis+j*.09;
                Box(x+(int)(Cos(a)*22)-1,y+(int)(Sin(a)*22)-1,3,3,Gold);
            }
            int cx=x+(int)(m.Core.X*21),cy=y+(int)(m.Core.Y*21);
            Diamond(cx,cy,6,Ink);Diamond(cx,cy,5,Gold);Star(cx,cy,3,White);
        }
        if(m.Bound>0 || m.Chill>0)
        {
            for(int i=-7;i<=7;i++)
            {
                int u=x+i,w=y+4+(int)(Sin(i*.68+t*.04)*2);
                if(m.Bound>0)
                {
                    Box(u,w,1,3,0x385537);Dot(u,w,0xbce977);
                    if(i%4==0)Oval(u,w-2,2,1,0x75b966);
                }
                else Box(u,w,1,2+Abs(i%3)*2,i%2==0?Paper:0x74dffa);
            }
        }
        if(lens && !m.Boss && !m.Hidden && m.Tell==0)Icon(m.Type.Weak,x,y-r-15);
        if(m.Stun>0) Star(x+4,y-r-6,3,Sea);
        if(m.Hp<m.MaxHp && !boss)
        {Box(x-8,y-r-6,16,3,Ink);Box(x-7,y-r-5,Max(1,14*m.Hp/m.MaxHp),1,Rose);}
    }
    public void Actors(Session g,int time,bool hideHero)
    {
        Depth(g,time,hideHero);
        foreach(var b in g.Battle.Shots)
        {
            int x=(int)b.Pos.X,y=(int)b.Pos.Y;
            if(b.Kind=="bomb")
            {
                Shadow(x,y+4,7,2);
                int wick=1+b.Life/6;
                Line(x,y-4,x+wick,y-6-wick,Gold);
                Oval(x,y,6,6,Ink);Oval(x-1,y-2,4,3,b.Life<14 && b.Life%4<2?Rose:Cloth);
                Box(x-3,y-4,2,1,Muted);Star(x+wick,y-6-wick,2,time%4<2?Gold:Rose);
                Light(x+wick,y-6-wick,14,0xff7831,94);continue;
            }
            int c=b.Hostile?(b.Kind=="ice"?0x76c4ff:0xff493d):Catalog.Get(b.Kind).Color;
            if(b.Kind=="hook"){Chain(g.Hero.Pos,b.Pos);Icon("hook",x,y-5);continue;}
            if(b.Kind=="fist"){Shadow(x,y+3,6,2);Rock(x,y-6,0xc49b7b);continue;}
            if(b.Kind=="bow")
            {
                Vector2 tail=b.Pos-Battle.Dir(b.Velocity)*12;
                if(b.Power>=7)Light(x,y,16,Gold,134);
                Line(x,y-3,(int)tail.X,(int)tail.Y-3,Gold);Diamond(x,y-3,2,Paper);continue;
            }
            for(int i=0;i<4;i++) Dot((int)(x-b.Velocity.X*i),(int)(y-b.Velocity.Y*i),c);
            Diamond(x,y,5,Ink);Diamond(x,y,4,c);Diamond(x,y,2,White);Light(x,y,11,c,62);
        }
        foreach(var p in g.Battle.Sparks)Box((int)p.P.X,(int)p.P.Y,p.Life>5?2:1,2,p.C);
    }
}
