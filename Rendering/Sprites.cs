using System.Numerics;
using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    static readonly string[] Front={
        "       kk      ",
        "     kkwk k    ",
        "    kwwwkwk    ",
        "   kwwwggwwk   ",
        "  kwgggggggwk  ",
        " kwgwwwwwwggk  ",
        " kwgwssswswgk  ",
        "  kgskbssbsgk  ",
        "  kgskbssbsk   ",
        "  kksssssokk   ",
        "   krryrrrk    ",
        "  ktrrrrtttk   ",
        "  ktbtyttbtk   ",
        "  kskttttksk   ",
        "  kskbyybksk   ",
        "   kttbbttk    ",
        "   kbbbbbbk    ",
        "    kkk kk     "};
    static readonly string[] Back={
        "       kk      ",
        "    kkkwk k    ",
        "   kwwwwwwk    ",
        "  kwwwggwwwk   ",
        "  kwgggggggwk  ",
        " kwgwgwwwwggk  ",
        " kwgwwwwwwggk  ",
        "  kgwwwwwggk   ",
        "  kggggggggk   ",
        "   kggggggk    ",
        "   krrrrrrk    ",
        "  kttrrrrttk   ",
        "  ktbggggbtk   ",
        "  kskgyygksk   ",
        "  kskggggksk   ",
        "   kttbbttk    ",
        "   kbbbbbbk    ",
        "    kkk kk     "};
    static readonly string[] Side={
        "       kk      ",
        "    kkkwkk     ",
        "   kwwwwwwk    ",
        "  kwwwwgwwwk   ",
        "  kwggggggggk  ",
        " kwgwwwwwwwggk ",
        " kwgwwgssswgk  ",
        " kwgggssbssgk  ",
        "  kggossbssk   ",
        "   kggsssssk   ",
        "   krrrrrrk    ",
        "  kgttrrttk    ",
        "  kgytttbtk    ",
        "  kggkssktk    ",
        "  kggksskak    ",
        "   kttbbttk    ",
        "   kbbbbbbk    ",
        "    kkk kk     "};
    public void Person(int x,int y,int step,Vector2 face,int time,bool npc=false,int color=0,bool shadow=true)
    {
        if(shadow)Shadow(x,y+3,8,3);
        int walk=step==0?0:(int)Round(2*Sin(step*PI/12));
        int coat=npc?color:0x358fa4,hair=npc?0xf9aa60:0xfff1ce,scarf=npc?0xffcd6c:0xed484b;
        int bob=step!=0?(int)Round(1-Cos(step*PI/6)):time%140<70?0:1;
        for(int i=-1;i<=1;i+=2)
        {
            int leg=x+i*3+(int)(face.X*walk*i),foot=y+2+i*walk;
            Box(leg-2,y-2,5,foot-y+4,Ink);Box(leg-1,foot-1,3,2,0x925439);
        }
        if(!npc)
        {
            int dir=face.X<0?1:-1;
            for(int j=0;j<13;j++)
            {
                int k=y-6+(int)(Sin(j*.3+time*.16)*(1+j*.21))+j/4;
                Box(x+dir*j,k,2,4,0x8c293d);Box(x+dir*j,k,2,2,scarf);
            }
        }
        var a=Abs(face.X)>.5?Side:face.Y<0?Back:Front;
        for(int j=0;j<a.Length;j++)
        for(int i=0;i<a[j].Length;i++)
        {
            int col=a[j][i] switch{
                'k'=>Ink,'w'=>hair,'g'=>npc?0xa86651:0xc2b09a,'s'=>0xf1ad78,'b'=>0x29304d,
                'r'=>scarf,'t'=>coat,'o'=>0xe78265,'y'=>Gold,'a'=>0x89503a,_=>-1};
            if(col>=0) Dot(x+(face.X<0?7-i:i-7),y-17+j-bob,col);
        }
        if(npc){Box(x-8,y-13-bob,17,2,Dark(coat,50));Box(x-5,y-17-bob,11,4,coat);Box(x-4,y-15-bob,9,1,Gold);}
    }
    void Tumble(Hero p,int x,int y,int time)
    {
        float u=(Hero.RollLength-p.Roll)/(Hero.RollLength-1f);
        Vector2 v=p.RollDir;
        int direction=v.X<0 || v.X==0 && v.Y<0?-1:1;
        if(u<.13f || u>.86f)
        {
            int tuck=(int)Round(Min(u,1-u)*30);
            Shadow(x,y+3,8+tuck,3);
            Person(x+(int)(v.X*tuck),y+tuck,0,v,time,shadow:false);
            return;
        }
        double phase=(u-.13)/.73;
        double spin=Tau*phase*direction;
        Shadow(x,y+3,8,3);
        y-=4+(int)Round(3*Sin(PI*phase));
        int dx=(int)Round(5*Sin(spin)),dy=-(int)Round(5*Cos(spin));
        for(int i=14;i>0;i--)
        {
            int sx=x-(int)(v.X*i),sy=y-(int)(v.Y*i*.62+3*Sin(i*.32-spin));
            Box(sx-1,sy,3,3,0x802439);Box(sx-1,sy,3,2,0xf34c50);
        }
        Oval(x,y,8,8,Ink);Oval(x,y,7,7,0x1d5269);Oval(x-1,y-1,6,6,0x369bac);
        for(int k=-1;k<=1;k+=2)
        {
            int ex=x-dx+dy*k/2,ey=y-dy-dx*k/2;
            Oval(ex,ey,3,3,Ink);Oval(ex,ey-1,2,2,0x9b593d);
        }
        Line(x-dy,y+dx,x+dy,y-dx,Gold);
        Oval(x+dx,y+dy,6,5,Ink);Oval(x+dx,y+dy,5,4,0xc0ad95);
        Oval(x+dx-1,y+dy-1,4,3,0xffefcf);
        Oval(x+dx/2,y+dy/2,4,3,0xe34943);
        Box(x+dx/2-2,y+dy/2-1,4,1,0xff9d64);
    }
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
    void Player(Hero p,int time,bool wet)
    {
        int x=(int)Round(p.Pos.X),y=(int)Round(p.Pos.Y);
        if(p.Roll>0){Tumble(p,x,y,time);return;}
        Vector2 facing=p.Swing>0?p.SlashDir:p.Face;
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
        Person(x,y,p.Hurt>0?0:p.Stride,facing,time,shadow:false);
        if(wet && !p.Airborne)
        {
            Box(x-6,y,13,4,0x3d8aa3);Box(x-8,y,8,1,0x99f5ea);
            Box(x+2,y+1,6,1,Paper);
        }
        if(p.Hurt>0 || p.Invuln<60 && p.Invuln>0 && time%7<3)
            Light(x,y-7,16,p.Hurt>0?Rose:White,p.Hurt>0?161:75);
        if(p.Carry)
        {
            Box(x-8,y-18,3,10,0xe7a172);Box(x+6,y-18,3,10,0xe7a172);
            Rock(x,y-22,0xc49b7b);Diamond(x,y-24,3,Gold);
        }
        if(p.Cast>0 && p.Swing==0 && !p.Carry && !p.Airborne)
        {
            int reach=10+(9-p.Cast)/2;
            Icon(p.Active,x+(int)(facing.X*reach),y-6+(int)(facing.Y*reach));
        }
        if(p.Swing==0)return;
        double arc=p.BladeAngle;
        int length=p.Bag.Has("hilt")?32:26;
        y-=5;
        if(p.Slashing)
        for(int j=0;j<Min(26,(12-p.Swing)*9);j++)
        {
            int r=length-j/10;
            int color=j<6?White:j<16?Gold:0xe98749;
            int dx=(int)(Cos(arc-j*.046)*r),dy=(int)(Sin(arc-j*.046)*r);
            Box(x+dx,y+dy,j<20?3:2,2,color);
        }
        if(p.Swing<5)length=12+p.Swing*3;
        int ex=(int)(Cos(arc)*length),ey=(int)(Sin(arc)*length);
        for(int j=-2;j<=2;j++)
            Line(x+ex/5-(int)Round(Sin(arc)*j),y+ey/5+(int)Round(Cos(arc)*j),x+ex,y+ey,j==-2||j==2?Ink:j==0?White:0x88dde2);
        Diamond(x+ex/3,y+ey/3,3,Gold);
        if(p.Slashing)Star(x+ex,y+ey,2,White);
    }
    public void Monster(Mob m,int t,bool lens)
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
        if(m.Exposed)Light(x,y,33,Gold,82);
        else if(m.Ward>0)
        {
            for(int j=0;j<20;j++)
            {
                double a=t*.064+j*PI/10;
                Diamond(x+(int)(24*Cos(a)),y-6+(int)(24*Sin(a)),j%5==0?3:1,Sea);
            }
            Light(x,y-6,35,Sea,65);
        }
        if(m.State==Intent.Notice)Center("!",y-r*2-11,Paper,1,x,true);
        if(m.Tell>0)
        {
            int c=t%8<4?Rose:Gold;
            int reach=m.Charging?105:m.Id is 3 or 9 or 10 or 12 or 14?77:21;
            for(int k=6;k<=reach;k+=4)
                Box(x+(int)(m.Aim.X*k),y+(int)(m.Aim.Y*k),3,2,c);
            Center("!",y-r*2-15,c,2,x,true);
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
        Oval(x,y,r+1,r,Ink); Oval(x,y-1,r,r-1,dark);Oval(x,y-3,r-1,r-3,col);
        Box(x-r/2,y-r+1,r/2+1,2,light);
        if(v is 13 or 22 or 18 or 2) {Box(x-r,y-4,2*r,4,mid);Box(x-1,y-r,3,r+3,Gold);}
        if(boss) {Diamond(x,y-9,6,Ink);Diamond(x,y-9,4,Gold);Diamond(x,y-9,2,White);}
        Box(x-r+2,y-2,2*r-3,boss?9:5,Ink);
        if(v is 5 or 10 or 11 or 19 or 21 or 24)
        {
            Diamond(x,y+1,boss?5:2,0xff755d);Dot(x,y,White);
        }
        else
        {
            for(int s=-1;s<=1;s+=2)
            {
                int u=x+s*(r/2-1)+(int)Round(m.Face.X);
                Box(u-1,y,2,boss?4:2,m.Tell>0?Rose:Paper);
                if(boss)Line(u,y,u+4*s,y-2,Gold);
            }
        }
        if(m.Exposed)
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
        if(m.Stun>0) Star(x+4,y-r-6,3,Sea);
        if(m.Hp<m.MaxHp && !boss)
        {Box(x-8,y-r-6,16,3,Ink);Box(x-7,y-r-5,Max(1,14*m.Hp/m.MaxHp),1,Rose);}
    }
    public void Actors(Session g,int time)
    {
        Depth(g,time);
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
                Line(x,y-3,(int)tail.X,(int)tail.Y-3,Gold);Diamond(x,y-3,2,Paper);continue;
            }
            for(int i=0;i<4;i++) Dot((int)(x-b.Velocity.X*i),(int)(y-b.Velocity.Y*i),c);
            Diamond(x,y,5,Ink);Diamond(x,y,4,c);Diamond(x,y,2,White);Light(x,y,11,c,62);
        }
        foreach(var p in g.Battle.Sparks)Box((int)p.P.X,(int)p.P.Y,p.Life>5?2:1,2,p.C);
    }
}
