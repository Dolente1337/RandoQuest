using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    public void HouseGround(Session g,int time)
    {
        var plan=g.Room.Interior!;
        int left=plan.Left*16,right=(plan.Right+1)*16,top=plan.Top*16,bottom=(plan.Bottom+1)*16;
        int oak=g.Room.Layer==0?0x593a34:0x37314d;
        int wall=Mix(oak,plan.Color,90),linen=Mix(plan.Color,0xffdb9c,98);
        Box(0,0,Width,Height,0x0d1523);
        Shadow((left+right)/2,bottom,125,10);
        Box(left-3,top-5,right-left+6,bottom-top+6,Ink);
        for(int y=top;y<bottom;y+=8)
        {
            Box(left,y,right-left,8,Dark(oak,20+Noise(y,plan.X)%24));
            Box(left,y,right-left,1,Dark(oak,82));
            for(int x=left-18+(y/8%3)*16;x<right-4;x+=48)
            {
                if(x>left)Box(x,y+1,1,7,Dark(oak,69));
                if(x+21>left)Box(x+21,y+3,Min(10,right-x-21),1,Bright(oak,12));
            }
        }
        Box(left,top,right-left,24,wall);
        Box(left,top,right-left,3,Ink);
        Box(left+3,top+23,right-left-6,5,Dark(oak,75));
        Box(left+4,top+21,right-left-8,1,linen);
        for(int x=left+22;x<right-20;x+=48)
        {
            Box(x-10,top+4,21,15,Ink);
            Box(x-8,top+6,17,11,g.Room.Layer==0?0x71a4a1:0x756086);
            Line(x,top+6,x,top+16,wall);Line(x-8,top+11,x+8,top+11,wall);
            Line(x-9,top+18,x+10,top+18,linen);
            Light(x,top+26,31,g.Room.Layer==0?0xffbe71:0xa583d6,63);
        }
        for(int k=0;k<2;k++)
        {
            int side=k==0?left:right-12;
            Box(side,top,12,bottom-top,Dark(wall,83));Box(side+3,top+4,5,bottom-top-8,wall);
            for(int joint=top+20;joint<bottom;joint+=16)Box(side+1,joint,10,1,Dark(wall,130));
        }
        int cx=216,cy=(top+bottom)/2+13;
        int carpet=Dark(plan.Color,25);
        Box(cx-33,cy-19,66,38,Dark(carpet,85));
        Frame(cx-31,cy-17,62,34,linen);
        Box(cx-29,cy-15,58,30,carpet);
        for(int i=-24;i<=24;i+=12)Diamond(cx+i,cy,5,i==0?linen:Dark(carpet,82));
        for(int i=-28;i<=28;i+=3){Dot(cx+i,cy-20,linen);Dot(cx+i,cy+19,linen);}
        Box(left,bottom-10,190-left,10,Dark(wall,90));
        Box(242,bottom-10,right-242,10,Dark(wall,90));
        Box(193,bottom-10,46,12,Dark(oak,94));Box(194,bottom-11,44,2,linen);
        for(int i=204;i<=228;i+=12)Box(i,bottom+1,2,3,linen);
        Star(216,bottom-5,3,linen);
        Light(cx,cy,116,0xffad6a,18+(int)(Sin(time*.06)*4));
    }
    void HouseFurniture(int x,int y,string art,int accent,int time)
    {
        const int frame=0x34212c,wood=0x835041,trim=0xca8d59,warm=0xffbf6a;
        int fabric=Mix(accent,Gold,53);
        Shadow(x+1,y+7,17,5);
        switch(art)
        {
            case "hearth":case "kiln":
                Box(x-15,y-20,31,27,frame);
                Box(x-14,y-20,29,25,0x6a4449);
                for(int row=0;row<5;row++)
                {
                    Box(x-14,y-19+5*row,28,1,0x9a6f60);
                    Box(x-9+5*(row%2),y-17+5*row,1,3,frame);
                }
                Oval(x,y-5,10,9,frame);Box(x-10,y-5,21,9,frame);
                Flame(x,y-2,time,warm);Box(x-16,y+5,33,3,trim);break;
            case "bed":
                Box(x-12,y-19,25,28,frame);Box(x-10,y-18,21,24,trim);
                Box(x-9,y-14,19,19,Paper);Box(x-9,y-6,19,13,fabric);
                Frame(x-8,y-5,17,10,Dark(fabric,58));Diamond(x,y,3,Gold);
                Box(x-13,y+5,27,4,wood);break;
            case "loom":
                for(int i=-12;i<=12;i+=24)Box(x+i-2,y-22,5,31,frame);
                Box(x-14,y-20,29,5,trim);Box(x-13,y+3,27,4,trim);
                Box(x-8,y-16,17,19,fabric);
                for(int i=-7;i<=7;i+=3)Line(x+i,y-17,x+i,y+3,Gold);
                for(int i=-13;i<=-1;i+=4)Box(x-8,y+i,17,2,accent);
                break;
            case "boat":
                for(int i=-17;i<=17;i++)
                {
                    int h=6-Abs(i)/4;
                    Box(x+i,y-h-2,1,h*2+4,frame);Box(x+i,y-h-2,1,h*2,trim);
                    Dot(x+i,y+2,Dark(wood,50));
                }
                for(int i=-9;i<=9;i+=9)Box(x+i,y-7,2,11,wood);
                Line(x-12,y+7,x+12,y-13,Gold);break;
            case "rack":case "shelf":
                Box(x-14,y-17,29,24,frame);Box(x-13,y-16,27,21,wood);
                for(int row=0;row<2;row++)
                {
                    Box(x-12,y-8+row*11,25,2,trim);
                    for(int i=-10;i<11;i+=5)
                    {
                        int color=(i+row)%3==0?Gold:i%2==0?fabric:Paper;
                        Box(x+i,y-12+row*11,3,4,color);
                    }
                }
                break;
            case "jar":case "barrel":
                Oval(x,y-3,9,11,frame);Oval(x-1,y-4,7,10,art=="jar"?fabric:wood);
                Box(x-8,y-9,17,2,trim);Box(x-8,y+1,17,2,trim);
                Oval(x,y-11,6,3,frame);Box(x-3,y-11,6,1,Gold);break;
            default:
                Box(x-14,y-10,29,17,frame);Box(x-13,y-10,27,6,trim);
                Box(x-12,y-3,25,7,wood);Line(x-10,y-2,x+10,y-2,Dark(wood,56));
                if(art is "desk" or "table")
                {
                    Box(x-9,y-12,9,5,Paper);Line(x-8,y-10,x-2,y-10,wood);
                    Oval(x+7,y-10,4,3,fabric);Dot(x+7,y-12,Gold);
                }
                else Box(x-2,y-4,5,3,Gold);
                break;
        }
    }
}
