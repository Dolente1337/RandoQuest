using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    static readonly Dictionary<string,string[]> cast=Sheet("cast");
    static readonly int[] wool={0x235c98,0x469657,0xb06736,0x7197c4,0xb34749,0x92295d,0x2d8293,0xda8058,0x747ea1,0x67658c,0xa04038,0x596ac5};
    static readonly int[] hair={0x794647,0xe89c49,0x93492e,0xe9f9ff,0x4e2e48,0xffe6c6,0x342c48,0x52253d,0xb4793b,0xe9d2c0,0x3e2833,0x9ca7d2};
    static readonly string[] hats={"straw","braid","miner","hood","turban","braid","straw","turban","hood","hood","miner","turban"};
    static readonly int[][] people=Enumerable.Range(0,24).Select(n=>
    {
        int i=n%12,coat=n<12?wool[i]:Mix(wool[i],0x41b7f4,165);
        int face=i is 1 or 3 or 5 or 9?0xffbd83:i is 0 or 4 or 6 or 7?0xc47754:0xe79858;
        return Palette("knwhdpsclg",Ink,0x292039,Bright(hair[i],107),hair[i],Dark(coat,124),Dark(face,57),face,coat,Bright(coat,78),Gold);
    }).ToArray();
    void Local(int x,int y,int t,int i,bool echo,bool near)
    {
        int[] colors=people[i+(echo?12:0)];
        Shadow(x+1,y+3,9,4);
        int bob=(int)Round(Sin(t*.055+i)*.76);
        int v=y-17+bob;
        Stamp(cast["local"],x,v,colors);
        Stamp(cast[hats[i]],x,v-(i==5?0:4),colors);
        if(i is 2 or 6 or 8 or 11)Stamp(cast["beard"],x,v+6,colors);
        if(i is 1 or 5)
        {
            Diamond(x+5,v+2,3,i==5?Rose:Sea);Dot(x+5,v+2,Gold);
            Box(x-3,v+11,7,5,0xf2dfa4);Box(x-3,v+11,7,1,Gold);Dot(x,v+12,Rose);
        }
        if(i is 0 or 3 or 7 or 9 or 11)
        {
            Box(x-9,y-14,2,18,0x673d39);
            Frame(x-11,y-17,6,6,Ink);Box(x-10,y-16,4,4,Gold);Star(x-9,y-15,2,White);
            Light(x-9,y-15,18,Gold,66);
        }
        if(near)
        {
            int dy=(int)(Sin(t*.19)*2);
            Arm(x+5,y-7,x+8,y-10+dy,true);
        }
    }
    static readonly string[] hides={
        "beetle","moth","helm","maw","bloom","moth","tower","bird","mask","bloom","eye","skull","moth","helm","maw","beetle","bud",
        "bloom","helm","maw","moth","eye","tower","bird","skull","mask","beetle","ferryman"
    };
    static int[] Hide(int color)=>Palette("kncdlwgrh",Ink,0x241733,color,Dark(color,118),Bright(color,91),White,Gold,Rose,0x8c542d);
    static readonly int[][] hideColors=Catalog.Foes.Select(m=>Hide(m.Color)).ToArray();
    static readonly int[] hitColors=Hide(0xffefd7),stunColors=Hide(0x82e0ed);
    void Carapace(Mob m,int x,int y,int t,int c,string counter)
    {
        int v=m.Id;
        int scale=m.Boss?2:1,sign=m.Face.X<0?-1:1;
        int stride=(int)Round(Sin(m.Clock*.24)*Min(1,m.Velocity.Length())*3);
        if(v is 0 or 2 or 6 or 13 or 14 or 17 or 18 or 22 or 25)
        {
            for(int s=-1;s<=1;s+=2)
            {
                int px=x+(4*scale+stride)*s,py=y+6*scale+Max(0,stride*s);
                Box(px-3*scale,py-2*scale,6*scale,5*scale,Ink);
                Box(px-2*scale,py,4*scale,2*scale,Dark(c,49));
                Box(px-2*scale,py,3*scale,1,Bright(c,60));
            }
        }
        if(m.State==Intent.Attack){x+=(int)(m.Face.X*3);y+=(int)(m.Face.Y*3);}
        if(m.Flinch>0)x-=sign*2;
        if(v==27)
        {
            int hand=x+sign*20;
            int swing=(int)(Sin(t*.085)*5);
            Line(hand-4*sign,y+18,hand+swing,y-24,Gold);
            Line(hand-3*sign,y+18,hand+1+swing,y-24,0x894637);
            Diamond(hand+swing,y-24,6,Ink);Diamond(hand+swing,y-24,5,Gold);Star(hand+swing,y-24,3,Rose);
        }
        if(v==8 || v==19)
        {
            for(int j=13;j>0;j--)
            {
                int a=x-j*sign*scale,b=y+(int)Round(Sin((t+j*2)*.14)*4);
                Box(a,b,scale,2+scale*(14-j)/3,Dark(c,j*8));Dot(a,b,c);
            }
        }
        if(v is 2 or 13 or 18 or 22)
        {
            int u=x+sign*(scale*8+(m.Tell>0?2:0)),top=y-6*scale;
            for(int j=0;j<12*scale;j++)
            {
                int w=Max(1,scale*4-Max(0,j-scale*8));
                Box(u-w,top+j,w*2+1,1,Ink);
                Box(u-w+1,top+j,w*2-1,1,j<scale*2?Gold:Dark(c,62));
                Dot(u,top+j,Bright(c,76));
            }
            Diamond(u,top+scale*5,scale*2,m.Tell>0?Rose:Gold);
        }
        if(v is 1 or 5 or 12 or 23)
            for(int j=-1;j<=1;j+=2)
            {
                int tilt=(int)(Sin(m.Clock*.38)*4);
                for(int l=2;l<=10*scale;l++)
                {
                    int u=x+j*l,h=(l/scale+tilt)*l/12;
                    Box(u,y-h-5,1,8,Ink);Box(u,y-h-4,1,6,Dark(c,l%3==0?60:13));
                    Dot(u,y-h-4,Paper);
                }
            }
        var image=cast[hides[v]];
        var palette=m.Hit>0?hitColors:m.Stun>0?stunColors:hideColors[v];
        Stamp(image,x,y-image.Length*scale/2-1,palette,sign,scale);
        if(m.Tell>0 || m.State==Intent.Windup)
        {
            Light(x,y,scale*11,Rose,64);
            for(int j=-1;j<=1;j+=2)Star(x+j*3*scale,y,scale,Rose);
        }
        if(counter!="")
        {
            int frame=t/5%8;
            Diamond(x,y-26+steps[frame],10,Deep);
            Icon(counter,x,y-26+steps[frame]);
        }
    }
}
