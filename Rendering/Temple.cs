using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    void Engraving(int x,int y,int radius,int c,int sides,int turn)
    {
        double offset=turn*.005;
        for(int i=0;i<sides;i++)
        {
            double a=offset+i*Tau/sides,b=a+Tau/sides;
            int x1=x+(int)(Cos(a)*radius),y1=y+(int)(Sin(a)*radius);
            int x2=x+(int)(Cos(b)*radius),y2=y+(int)(Sin(b)*radius);
            Line(x1,y1,x2,y2,c);Diamond(x1,y1,2,c);
        }
    }
    public void Temple(Session g,int t)
    {
        Room r=g.Room;
        int n=r.Dungeon;
        int accent=n>=0?Atlas.Vaults[n].Color:Atlas.Regions[r.Region].Leaf;
        int carving=Mix(0x302a40,accent,51);
        if(n>=0 && r.Task is ("boss" or ""))
        {
            Engraving(216,120,r.Task=="boss"?74:44,carving,n%5+5,0);
            Engraving(216,120,38,carving,n%5+5,t);
            Engraving(216,120,31,carving,n%5+5,-t);
            Diamond(216,120,15,carving);Diamond(216,120,12,Dark(carving,68));
            Diamond(216,120,6,carving);
        }
        foreach(int sign in new[]{-1,1})
        {
            int side=216+sign*185;
            switch(n)
            {
                case 0:case 8:
                    for(int i=0;i<13;i++)
                    {
                        int y=26+i*15,x=side-sign*(int)(8+8*Sin(i));
                        int col=n==0?0x587743:0x39847c;
                        Line(side,y-13,x,y+1,col);Oval(x,y,5,3,Dark(col,48));Oval(x-2,y-2,4,2,col);
                        if(i%3==0)Diamond(x-2,y-3,2,i%2==0?Rose:Paper);
                    }
                    break;
                case 1:case 5:
                    for(int i=0;i<10;i++)
                    {
                        int x=side-sign*(i%2*4),y=29+i*20;
                        Frame(x-4,y-8,9,16,Dark(accent,124));Frame(x-3,y-7,7,14,Dark(accent,151));
                        Box(x-1,y+1,3,12,Dark(accent,116));
                    }
                    break;
                case 2:case 6:
                    for(int j=0;j<7;j++)
                    {
                        int y=28+j*29;
                        for(int i=0;i<25;i++)
                        {
                            int wave=(int)(Sin(t*.05+i*.39)*2);
                            Dot(side-sign*(i-7),y+wave,Dark(accent,66));
                            Dot(side-sign*(i-7),y+wave+4,Dark(accent,97));
                        }
                    }
                    break;
                case 3:case 7:
                    for(int y=32;y<220;y+=40)
                    {
                        var k=n==3?Dark(accent,82):0xb3a7ae;
                        if(n==3)
                        {
                            for(int l=0;l<=4;l++)Line(side,y,side-sign*(l*4),y+28-l*6,k);
                            Line(side,y+17,side-sign*12,y+7,k);
                        }
                        else
                        {
                            Oval(side,y,6,5,k);Box(side-3,y+3,7,4,k);
                            Box(side-4,y-1,3,3,Ink);Box(side+2,y-1,3,3,Ink);
                            Dot(side,y+5,Ink);
                        }
                    }
                    break;
                case 4:case 9:case 10:
                    for(int j=0;j<5;j++)
                    {
                        int y=47+j*36;
                        if(j==2)continue;
                        Diamond(side,y,9,Dark(accent,92));Diamond(side,y,7,Dark(accent,168));
                        Star(side,y,3,accent);Light(side,y,28,accent,38);
                    }
                    break;
                default:
                    for(int j=0;j<8;j++)
                    {
                        int x=side+Noise(j,side)%12,y=26+j*26;
                        Diamond(x,y,6,Dark(accent,48));Diamond(x-1,y-2,3,Bright(accent,74));
                    }
                    break;
            }
        }
        if(n<0)return;
        for(int x=72;x<410;x+=48)
        {
            if(Abs(x-216)<29)continue;
            int len=Noise(x,n)%9+13;
            if(n is 0 or 3 or 8)
            {
                for(int j=0;j<len;j++)
                {
                    int u=x+(int)(4*Sin(j*.3+t*.035));
                    Dot(u,13+j,accent);
                    if(j%5==1)Oval(u+1,13+j,2,1,Dark(accent,61));
                }
            }
            else
            {
                Box(x-6,9,13,len,Dark(accent,85));Box(x-5,10,1,len-2,Dark(accent,17));Box(x+4,10,1,len-2,Dark(accent,17));
                Diamond(x,8+len,6,Dark(accent,85));Diamond(x,5+len,3,accent);Dot(x,5+len,White);
            }
        }
    }
}
