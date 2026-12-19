using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    public void Panorama(int time,bool day)
    {
        int skyTop=day?0x326390:0x151e46;
        for(int y=0;y<165;y++)
        {
            int c=y<92?Mix(skyTop,day?0x73cdbf:0x78518c,y*256/92):Mix(day?0x73cdbf:0x78518c,0xffac72,(y-92)*256/73);
            Box(0,y,Width,1,c);
        }
        for(int i=1;i<=88;i++)
        {
            int n=Noise(i,4),x=n%Width,y=n/253%99;
            if((time/24+i)%11==0)Star(x,y,1,Paper); else Dot(x,y,Muted);
        }
        int sun=day?78:315;
        Light(sun,118,78,0xff9f65,103);
        Oval(sun,118,29,29,0xffdb94);Oval(sun,114,25,25,0xffedb5);
        for(int i=0;i<18;i++)
        {
            int seed=Noise(i,13),px=((seed%620)+time/(13+i%4))%620-110,py=75+seed/73%75;
            int c=py>110?0xf9a579:0x956297;
            for(int j=0;j<4;j++)Box(px+j*10,py-j*2,55-j*14,2,c);
        }
        for(int k=0;k<3;k++)
        {
            int color=new[]{0x805985,0x514976,0x30365d}[k];
            for(int x=0;x<432;x++)
            {
                double peaks=Abs(Sin(x*.037+k*7))+Abs(Cos(x*.056+k*12));
                int y=(int)(153+k*8-peaks*(21-k*3)+4*Sin(x*.38)+Noise(x/3,k)%5);
                Box(x,y,1,174-y,color);
                if(k==0 && y<124) Box(x,y,1,(124-y)/2,0xec9985);
                if(k==2 && x%4==0)
                    for(int i=0;i<6;i++)Box(x-i/2,y-6+i,i+1,3,color);
            }
        }
        for(int y=164;y<Height;y++)
        {
            Box(0,y,Width,1,Mix(0x596598,0x192442,(y-164)*2));
            for(int i=0;i<10;i++)
            {
                int n=Noise(i,y),x=(n%480+(int)(6*Sin(y+time*.018)))-24;
                Box(x,y,n%19+2,1,Abs(x-sun)<12+(y-164)/4?0xf7a578:0x414f80);
            }
        }
        for(int x=0;x<432;x++)
        {
            int y=(int)(177+Min(x,432-x)*.63+Sin(x*.08)*6+Noise(x/4,99)%6);
            Box(x,y,1,Height-y,0x151d38);Box(x,y,1,3,0x393856);
        }
        int baseX=64;
        for(int y=0;y<75;y++)
        {
            int w=7+y/13;
            Box(baseX-w,128+y,2*w,1,Ink);Box(baseX+1,128+y,w-2,1,y/14%2==0?0xc47766:0x65517a);
        }
        Box(baseX-14,126,29,5,Deep);Box(baseX-10,107,21,20,Deep);
        Box(baseX-7,110,15,14,0xffb05b);
        for(int i=0;i<14;i++)Box(baseX-i,95+i,2*i+1,1,Ink);
        Line(baseX,89,baseX,100,Ink);
        for(int i=0;i<118;i++)
        {
            int r=1+i/9;
            Shade(baseX+i,116-i/9-r,1,2*r,Gold,Max(0,123-i));
        }
        Light(baseX,116,43,Gold,144);Star(baseX,116,6,White);
        for(int i=0;i<7;i++)
        {
            int x=220+(i*19+time/4)%175,y=97+i%3*7;
            int flap=(int)(Sin(i+time*.12)*2);
            Line(x-3,y+flap,x,y+1,Ink); Line(x,y+1,x+3,y+flap,Ink);
        }
        for(int i=0;i<45;i++)
        {
            int x=i*7%123;
            int y=201+x/2+Noise(i,3)%15;
            if(i%2==0)x=431-x;
            Tree(x,y,0x21435a,i,time);
        }
    }
    public void Logo(int t)
    {
        string s="RANDOQUEST";
        int x=67;
        for(int i=0;i<10;i++)
        {
            int y=30+(int)(Pow(4.5-i,2)*.34);
            int a=5;
            if(i==0||i==5)y-=4;
            int b=i==0||i==5?6:5;
            var rows=Letters[s[i]];
            for(int layer=0;layer<=2;layer++)
            for(int line=0;line<7;line++)
            for(int j=0;j<5;j++)
            {
                if((rows[line]&(16>>j))==0)continue;
                int u=x+j*a,v=y+line*b;
                if(layer==0)Box(u-2,v-2,a+4,b+9,Deep);
                if(layer==1)Box(u,v+3,a,b+1,i<5?0x9b4838:0x247181);
                if(layer==2)
                {
                    Box(u,v,a,b,Mix(White,i<5?0xffab3d:0x52d8bf,line*38));
                    if(line==0 || (rows[line-1]&(16>>j))==0)Box(u,v,a,1,White);
                }
            }
            x+=30;
        }
        for(int k=0;k<2;k++)
        {
            int u=k==0?51:378;
            Diamond(u,56,7,Ink);Diamond(u,56,5,k==0?Gold:Sea);Diamond(u,56,2,Paper);
        }
        Star(87,34,2+t/12%4,White);
        Center("T H E   T E N   B E A C O N S",88,Paper,1,216,true);
    }
}
