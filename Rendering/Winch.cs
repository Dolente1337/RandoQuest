using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    void Pedal(int x,int y,int c,bool pressed)
    {
        Shadow(x+1,y+5,11,5);
        Oval(x,y+2,10,9,Ink);
        Oval(x,y+1,9,8,Dark(c,150));
        if(!pressed)y-=2;
        Oval(x,y,10,9,Ink);Oval(x,y,9,8,c);
        Oval(x,y,8,7,Dark(c,129));Oval(x,y,7,6,Panel);
        for(int s=-1;s<=1;s+=2)
        {
            Box(x+s*9-1,y-1,3,3,Dark(c,40));Dot(x+s*9,y,White);
        }
        Box(x-3,y-8,6,1,Bright(c,105));
    }
    void Shaft(int x,int y,int t,bool open)
    {
        Shadow(x,y+4,12,5);
        Oval(x,y,11,8,Ink);
        Oval(x,y-1,10,7,open?Sea:0xad804d);
        Oval(x,y,9,6,Ink);
        if(open)
        {
            for(int s=-1;s<=1;s+=2)Box(x+s*5,y-7,2,12,0xb46238);
            for(int j=0;j<3;j++)
            {
                Box(x-4,y-6+4*j,10,2,Dark(Gold,55*j));
                Box(x-4,y-6+4*j,9,1,Dark(Paper,68*j));
            }
            Light(x,y,19,Sea,63);Dot(x-6+t/6%12,y-8-t/3%5,Sea);
        }
        else
        {
            for(int k=-2;k<=2;k++)
            {
                int h=6-Abs(k);
                Box(x+k*3-1,y-h,2,h*2,0x927057);
                Box(x+k*3-1,y-h,1,h*2,0xce9451);
            }
            Box(x-10,y-1,20,3,Ink);Box(x-10,y,20,1,Muted);
        }
    }
    void SideVault(Trial puzzle,int t)
    {
        for(int i=0;i<2;i++)
        {
            int x=(int)puzzle.Points[i].X,y=(int)puzzle.Points[i].Y;
            bool on=puzzle.Lamps[i]!=0;
            if(puzzle.Task=="current")
            {
                Pedal(x,y,on?Sea:Gold,on);
                if(!on)Icon(puzzle.RiverTool,x,y);
            }
            else
            {
                Shadow(x,y+5,9,3);
                Box(x-4,y-6,9,12,Ink);Box(x-3,y-5,7,9,0x755065);
                Box(x-7,y-8,15,4,Gold);Box(x-6,y-8,13,2,Deep);
                if(on)
                {
                    Flame(x,y-12,t,0xff8844);
                    Box(x-10,y+7,20*puzzle.Timer/200,2,Gold);
                }
                else Icon("lantern",x,y-14);
            }
        }
        if(puzzle.Task=="current")Light(216,120,23,Sea,70);
    }
    void Drawbridge(Trial trial,int t)
    {
        var b=trial.Bridge!;
        int x=(int)b.Release.X,y=(int)b.Release.Y;
        int far=(int)b.Landing.X;
        for(int s=-1;s<=1;s+=2)
        {
            int v=y+9*s;
            for(int i=6;i<46;i+=3)
            {
                int dip=(int)(Sin(i*PI/48)*4);
                Box(x-b.Inward*i,v+dip,2,2,0xb79564);
            }
            Box(x-2,v-5,5,9,Ink);Box(x-1,v-4,3,7,0xad653a);
            Box(x-2,v-5,5,2,Gold);
        }
        for(int k=0;k<4;k++)
        {
            int u=x-b.Inward*(8+k*2);
            Box(u,y-7,2,15,0x572f2c);Box(u,y-7,1,15,0xc58249);Dot(u,y-5,Gold);
        }
        for(int i=0;i<trial.Points.Length;i++)
        {
            int px=(int)trial.Points[i].X,py=(int)trial.Points[i].Y;
            bool next=i==trial.Progress;
            int color=next?Gold:i<trial.Progress?Sea:Muted;
            Pedal(px,py,color,i<trial.Progress || next && trial.Armed);
            if(next)Light(px,py,22+t/8%3,color,75);
            if(trial.Shooting)
            {
                int u=far+3*b.Inward;
                Oval(u,py,7,7,Ink);Oval(u,py,6,6,color);Oval(u,py,4,4,0x922c3b);
                Star(u,py,2,Paper);
                if(next && trial.Armed)
                    for(int j=t/2%6+11;j<37;j+=6)Dot(px-j*b.Inward,py,White);
                Center((i+1).ToString(),py-3,color,1,px);
            }
            else if(b.Drive=="strike")
            {
                Oval(px,py,6,5,Dark(color,85));Oval(px,py,4,3,color);Dot(px-1,py-2,White);
                Box(px-5,py-6,11,2,Gold);
            }
            else Center((i+1).ToString(),py-3,color,1,px);
        }
        Icon(b.Alternate,x+b.Inward*19,y);
    }
}
