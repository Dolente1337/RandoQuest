using static System.Math;
using static RandoQuest.Canvas;
namespace RandoQuest;

sealed partial class Canvas
{
    static readonly int[] fittings=Palette("knghopwbst",0x120f25,0x382341,0xffd26c,0xa75229,0xf18a32,0xc0faff,0xfffee1,0x216692,0x5ef2da,0x168897);
    static readonly string[] scallop={
        "...kk.kkk.kk...","..kpwkwpwkwpk..",".kpwwppwppwwpk.","kpbpwpswpswpbpk",
        "kspbwpkwkpwbpsk","ktspbpswspbpstk",".kbtksspssktbk.","..kttbpwpbttk..",
        "...kbttsttbk...","....kkbbbkk....","......kkk......"
    };
    static readonly string[] brooch={
        "...k...","..kwk..",".kwpgk.","kgpsbhk",".kbbhk.","..khk..","...k..."
    };
    static readonly string[] crest={
        ".....k.....","....kwk....","k..kgpgk..k","kgkkhghkkgk",
        "kpgogwghogk",".khggggghk.",".kgwhhhhgk.","..kkkkkkk.."
    };
    public void Shell(int x,int y,int t,string item,bool taken,bool ready)
    {
        Shadow(x+1,y+4,12,4);
        Stamp(scallop,x,y-10,fittings);
        Oval(x,y+1,9,4,Ink);Oval(x,y,8,3,0x276389);
        Oval(x,y-1,7,2,0x102343);
        for(int i=-8;i<=8;i++)
        {
            int v=y+3-i*i/20;
            Box(x+i,v-1,1,3,i%3==0?0x298f9b:Sea);
            Dot(x+i,v-1,Paper);Dot(x+i,v+2,Ink);
        }
        if(taken)return;
        int h=y-21+(int)Round(2*Sin(t*.062+x));
        if(!ready){Star(x,h,4,Muted);return;}
        Light(x,h,21,Sea,68);
        Icon(item,x,h);
        int k=(t+x)%86;
        if(k<20)Star(x+10,h+3-k/3,k is >5 and <14?2:1,Paper);
        if(k>40 && k<55)Star(x-9,h-6,1,Sea);
    }

    public void Chest(int x,int y,bool royal,bool open,bool ready,int age,int time)
    {
        int r=royal?14:10;
        int oak=royal?0x116382:0xab512e;
        int grain=royal?0x209ba4:0xd77937;
        int dark=royal?0x192e57:0x682d2a;
        int gold=ready||open?Gold:0x9ca6b7;
        int bronze=ready||open?0xb8662b:0x565875;
        int lip=y-(royal?5:3),bottom=y+5;
        int step=open?Clamp((age-2)/2,0,6):0;
        Shadow(x+2,y+5,r+3,4);
        Oval(x+1,bottom-1,r+1,2,0x24182c);
        for(int i=-r;i<=r;i++)
        {
            int side=Abs(i),u=x+i;
            int edge=side==r?2:side==r-1?1:0;
            Box(u,lip,1,bottom-lip+1-edge,Ink);
            if(side>=r)continue;
            for(int j=lip+1;j<bottom-edge;j++)
            {
                int n=Noise((i+19)/3,j-lip);
                int color=(j-lip)%4==0?dark:n%5==1?grain:oak;
                if((j-lip)%4==1)color=grain;
                Dot(u,j,i>r/2?Dark(color,54):color);
            }
            Dot(u,bottom-edge-1,dark);
        }
        for(int s=-1;s<=1;s+=2)
        {
            int u=x+(r-3)*s;
            Box(u-2,lip,5,bottom-lip,Ink);Box(u-1,lip+1,3,bottom-lip-1,bronze);
            Box(u-1,lip+1,2,bottom-lip-2,gold);
            for(int j=lip+2;j<=bottom-2;j+=4){Dot(u,j,Paper);Dot(u+1,j+1,0x683733);}
            Box(u-2,bottom,5,2,Ink);Box(u-1,bottom,3,1,bronze);
            if(royal)
            {
                int v=x+6*s;
                for(int k=0;k<4;k++)
                {
                    Box(v+s*k,bottom-4-k,1,3,0x123353);
                    Dot(v+s*k,bottom-4-k,gold);
                    Dot(v+s*k,bottom-3-k,Sea);
                }
            }
        }
        Box(x-r+1,lip,2*r-1,2,Ink);Box(x-r+2,lip,2*r-3,1,gold);
        int height=royal?11:8;
        int hinge=lip-6;
        int top=lip-height-(step==0?0:step<4?step:6);
        int front=lip-(step==0?0:step<4?step*2:6);
        for(int i=-r;i<=r;i++)
        {
            int u=x+i,side=Abs(i);
            int curve=side==r?5:side==r-1?3:side==r-2?2:side>r-6?1:0;
            int v=top+curve;
            Box(u,v,1,front-v+1,Ink);
            if(side==r)continue;
            bool strap=Abs(side-r+3)<=1;
            for(int j=v+1;j<front;j++)
            {
                int row=j-top;
                int color=row<3?grain:row==3 || row==6?dark:oak;
                if(Noise(i/3+9,row)%4==0 && row>3)color=Dark(color,34);
                if(step>=3)color=row<3?dark:royal?0x382452:0x502539;
                else if(row>1 && (Noise((i+18)/4,row)%5==0 || i==4 && row==4))color=Bright(color,36);
                if(strap && (step<3 || j==v+1))color=side==r-2?bronze:gold;
                if(i>r-5 && !strap)color=Dark(color,68);
                Dot(u,j,color);
            }
            Dot(u,v+1,strap?Paper:i<1?Bright(grain,87):grain);
            if(strap)Dot(u,front-2,Paper);
            else if(step>=3 && side==r-5)Dot(u,front-3,bronze);
        }
        if(royal)
        {
            if(step<3)Stamp(crest,x,top-5,fittings);
            else Stamp(brooch,x,top+1,fittings);
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<5;j++)
            {
                int u=x+s*(r-1+j);
                int v=front-j*2-2;
                Box(u,v,1,9-j,Ink);
                Box(u,v+1,1,7-j,j%2==0?bronze:0x14798f);
                Dot(u,v+1,Paper);Dot(u,v+2,gold);
            }
        }
        if(step>0)
        {
            int mouth=Max(hinge,front);
            Box(x-r+1,mouth,2*r-1,lip-mouth,Ink);
            Box(x-r+2,mouth,2*r-3,1,bronze);
            Box(x-r+3,mouth+1,2*r-5,lip-mouth-1,0x301b39);
            if(age<26)
            {
                int strength=Clamp((26-age)*8,0,132);
                Shade(x-r+3,mouth,2*r-5,lip-mouth,Paper,strength);
                Light(x,lip-6,royal?27:18,royal?Sea:Gold,strength/2);
            }
        }
        if(step<3)
        {
            int v=front+(open && age<3?1:0);
            Box(x-3,v-2,7,6,Ink);Box(x-2,v-1,5,4,bronze);
            Box(x-2,v-1,4,3,gold);Dot(x-2,v-1,Paper);
            if(royal)Stamp(brooch,x,v-3,fittings);
            else {Dot(x,v,Ink);Dot(x,v+1,Ink);}
            if(!ready && !open){Diamond(x,v,3,0x852d42);Dot(x,v-1,Rose);}
            int shine=(time+x)%97;
            if(ready && !open && shine<17)Star(x-r+3,top+1,shine is >4 and <12?2:1,White);
        }
        else
        {
            for(int k=-1;k<=1;k+=2)Box(x+k*(r-3)-1,hinge-1,3,2,bronze);
            Box(x-2,lip+1,5,2,Ink);Box(x-1,lip+2,3,1,bronze);
        }
    }
}

sealed partial class Game
{
    void ShowPrize(Canvas c,Session g)
    {
        var prize=g.Prize!;
        if(Mode==Screen.Talk && (g.Hero.Hp<=0 || prize.Royal))return;
        int age=g.Age-(prize.Chest?Session.RevealFrame:0);
        if(age<0)return;
        g.Land.Tiles.Camera(c,g.Focus);
        int cx=c.X,cy=c.Y;
        c.X=c.Y=0;
        int limit=Mode==Screen.Talk?150:Height-32;
        float u=Clamp(age/(prize.Royal?16f:10f),0,1);
        float glide=1-(1-u)*(1-u);
        int x=(int)g.Hero.Pos.X-cx,y=Clamp((int)g.Hero.Pos.Y-cy-41,Hud+29,limit);
        if(prize.Chest)
        {
            x+=(int)((prize.Pos.X-cx-x)*(1-glide));
            y+=(int)((prize.Pos.Y-cy-10-y)*(1-glide)-Sin(u*PI)*11);
        }
        if(prize.Royal && u==1)y+=(int)Round(Sin(age*.11)*1.5);
        y=Max(Hud+10,y);
        int glow=prize.Royal?Sea:Gold;
        if(age<38)
        {
            for(int j=0;j<7;j++)
            {
                double a=j*Tau/7+age*.042;
                int r=9+age/2;
                c.Star(x+(int)(r*Cos(a)),Max(Hud+2,y+(int)(r*Sin(a))),age<17?2:1,j%2==0?Gold:Sea);
            }
            c.Light(x,y,29,glow,Max(0,122-3*age));
        }
        if(prize.Royal && age>=16)
        {
            int light=Min(72,Max(0,(Session.MainItemHold-age)*6));
            c.Light(x,y,27,Sea,light);
            for(int j=0;j<3;j++)
            {
                double orbit=age*.047+j*Tau/3;
                c.Star(x+(int)(14*Cos(orbit)),y+(int)(9*Sin(orbit)),1,j==1?White:Gold);
            }
        }
        c.Icon(prize.Item,x,y);
        if(prize.Chest && (u<1 || Mode==Screen.Talk))return;
        string label=Catalog.Name(prize.Item);
        int w=label.Length*6+10;
        int center=Clamp(x,w/2+2,Width-w/2-2);
        c.Card(center-w/2,y-25,w,15,glow);
        c.Center(label,y-21,Paper,1,center);
    }
}
