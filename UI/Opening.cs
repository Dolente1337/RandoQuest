using static RandoQuest.Canvas;
using static System.Math;
namespace RandoQuest;

sealed partial class Game
{
    public const int OpeningLength=18*60;
    int OpeningScene=>OpeningFrame*504/OpeningLength;
    public int OpeningFrame;
    void AdvanceOpening(Input i)
    {
        if(++OpeningFrame>=OpeningLength || i.Accept || i.Cancel || i.Click==1)
        {
            Mode=Screen.Play;Fade=13;
            Notify("FIND YLVA WEST OF THE BEACON    /    PRESS {Roll} NEARBY",180);
            return;
        }
        int f=OpeningScene;
        if(f==(OpeningFrame-1)*504/OpeningLength)return;
        if(f==34)Play(Sound.Bell);
        if(f==114)Play(Sound.Chain);
        if(f==180)Play(Sound.Splash);
        if(f==334)Play(Sound.Collect);
    }
    void Opening(Canvas c)
    {
        int f=OpeningScene;
        c.Panorama(f,false);
        c.SkyTide(f);
        int part=f/168;
        string line=part switch
        {
            0=>"Father chained the tide to the stars.",
            1=>"The village lived. Our shoals fell silent.",
            _=>"I will bring the sea home."
        };
        c.Box(0,0,Width,17,Ink);c.Box(0,218,Width,52,Ink);
        c.Center(line,230,Paper);
        c.Text("NERELLE   /   THE SHOAL",12,250,Sea);
        c.Right(Labels("{Roll}   SKIP"),418,250,Muted);
        int edge=Min(f%168,167-f%168);
        if(edge<12)c.Shade(0,219,Width,26,Ink,248-20*edge);
        if(f>480)c.Shade(0,0,Width,Height,Deep,(f-480)*10);
    }
}

sealed partial class Canvas
{
    public void SkyTide(int t)
    {
        double u=Clamp((t-92)/192d,0,1);
        u=u*u*(3-2*u);
        for(int j=0;j<21;j++)
        {
            int n=Noise(j,5),x=n%Width,y=181+n%24;
            if(t<90)continue;
            double v=Clamp((t-90-j*3)/180d,0,1);
            y-=(int)(v*v*(3-2*v)*150);
            x+=(int)(8*Sin(t*.042+j));
            for(int k=0;k<12;k++)Shade(x,y+k*2,2,2,Sea,130-k*10);
            Oval(x,y,2,3,Sea);Dot(x-1,y-1,Paper);
        }
        for(int x=0;x<Width;x++)
        {
            int depth=(int)(u*(36+6*Sin(x*.028+t*.024)+4*Sin(x*.051-t*.033)+2*Sin(x*.19+t*.04)));
            if(depth<1)continue;
            int y=17+depth;
            Box(x,17,1,depth,0x18446c);
            Box(x,y-depth/2,1,depth/2,0x226488);
            Box(x,y-6,1,6,0x2d98ac);Box(x,y-2,1,2,0x80e5d8);
            if(Noise(x/6,t/8)%5==0)Dot(x,y,Paper);
        }
        for(int i=0;i<10;i++)
        {
            double progress=Clamp((t-35-i*9)/30d,0,1);
            if(progress<=0)continue;
            int x=64+(i+1)*28;
            int y=(int)(116-progress*(38+24*Sin(i*.41)+19*u));
            if(i>0 && progress>=1)
                for(int j=1;j<27;j+=3)
                    Dot(x-j,y+(int)(24*(Sin(i*.41)-Sin((i-j/28d)*.41))),Gold);
            Light(x,y,16,Gold,79);
            Star(x,y,2+(int)((1-progress)*5),Paper);
            Dot(x,y,Gold);
            if(t>314+i*7)
            {
                double d=Clamp((t-314-i*7)/85d,0,1);
                int sx=(int)(x+(345-x)*d),sy=(int)(y+(174-y)*d-48*Sin(d*PI));
                Star(sx,sy,3,Sea);
                Light(sx,sy,17,Sea,100);
            }
        }
        if(t>=274)
        {
            int lift=Max(0,334-t);
            Y=-lift;
            Overlook(t);
            Y=0;
            if(t>=400){Light(345,174,34,Gold,94);Star(345,174,4+t/13%2,Paper);}
        }
    }
}
