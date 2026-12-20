using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    public void TitleCoast(int t)
    {
        const int horizon=145,moon=345;
        for(int y=0;y<Height;y++)
        {
            int color=y<horizon?Mix(0x101b33,0x724b62,y*255/horizon):
                Mix(0x304c67,0x14283c,(y-horizon)*255/(Height-horizon));
            Box(0,y,Width,1,color);
        }
        for(int i=0;i<100;i++)
        {
            int n=Noise(i,31),x=n%Width,y=n/439%125;
            int color=i%4==0?0xcfa986:0x77718c;
            if((t/25+i)%23==0)Star(x,y,1,color);else Dot(x,y,color);
        }
        Light(moon,88,83,0xeba878,90);
        Oval(moon,88,40,40,0xf2bc8c);Oval(moon-2,85,36,37,0xffdca9);
        for(int j=0;j<7;j++)
            Box(moon-35+j*6,100+j*4,68-j*9,2,j%2==0?0xeabc9a:0xd9a489);
        for(int x=0;x<Width;x++)
        {
            int y=horizon-3-(int)(Abs(Sin(x*.023))*9+Abs(Cos(x*.056))*7);
            Box(x,y,1,horizon-y,0x262b45);
            if(x%3==0)Dot(x,y,0x6d5065);
        }
        for(int y=horizon+1;y<Height;y+=2)
        {
            int wobble=(int)(Sin(y*.22+t*.035)*8);
            for(int j=0;j<8;j++)
            {
                int n=Noise(y,j),x=(n%475+wobble)-13;
                int c=Abs(x-moon)<(y-horizon)/4+12?0xbf8576:0x48677f;
                Box(x,y,2+n/211%19,1,c);
            }
            if(y%5==1)Box(moon-13+wobble,y,14+y%17,1,0xc69680);
        }
        int tower=340;
        int baseY=215;
        // A stepped black-rock headland catches the light from the last beacon.
        for(int x=241;x<Width;x++)
        {
            int crest=235-(x-241)/5+(int)(Sin(x*.086)*8)+Noise(x/3,48)%4;
            Box(x,crest,1,Height-crest,0x172b38);
            Box(x,crest-2,1,3,0x5e5460);
            if(x%3==0)Box(x,crest+3,1,4+Noise(x,1)%11,0x354953);
        }
        for(int y=148;y<=baseY;y++)
        {
            int w=7+(y-148)/11;
            Box(tower-w,y,w*2+1,1,0x191b30);
            Box(tower,y,w-1,1,0x675060);
            if(y%10==0)Box(tower-6,y,13,1,0x362b43);
        }
        Box(tower-14,147,29,5,0x13182b);
        Box(tower-10,130,21,18,0x252037);
        Box(tower-7,133,15,12,0xffcf81);
        Box(tower-1,132,2,14,0x6a4d54);
        for(int i=0;i<=12;i++)Box(tower-i,118+i,2*i+1,1,0x221b32);
        Line(tower,111,tower,119,0x261d35);
        for(int x=351;x<Width;x++)
        {
            int w=1+(x-351)/10,y=139-(x-351)/11;
            Shade(x,y-w,1,2*w,Gold,Max(0,112-(x-351)));
        }
        Light(tower,139,49,0xffae61,121);
        Star(tower,139,5+t/21%2,Paper);
        var heroine=new Hero{Pos=new(285,225),Face=System.Numerics.Vector2.UnitX,Hp=1};
        Player(heroine,t,false,false);
        for(int x=0;x<258;x++)Shade(x,0,1,Height,0x0c1425,Min(169,(258-x)*2));
    }

    public void TitleWordmark(int time)
    {
        const string title="RANDOQUEST";
        int x=26;
        foreach(char letter in title)
        {
            var rows=Letters[letter];
            for(int row=0;row<7;row++)
            for(int col=0;col<5;col++)
            {
                if((rows[row]&(16>>col))==0)continue;
                int px=x+4*col,py=37+5*row;
                Box(px-1,py-1,6,8,0x0d1426);
            }
            x+=25;
        }
        x=26;
        foreach(char letter in title)
        {
            var rows=Letters[letter];
            for(int row=0;row<7;row++)
            for(int col=0;col<5;col++)
            {
                if((rows[row]&(16>>col))==0)continue;
                int px=x+4*col,py=37+5*row;
                int gold=Mix(0xfff0cc,0xca845b,row*255/8);
                Box(px,py+1,4,6,0x8b534e);Box(px,py,4,5,gold);
                if(row==0 || (rows[row-1]&(16>>col))==0)Box(px,py,4,1,0xffffe7);
            }
            x+=25;
        }
        Text("T H E   T E N   B E A C O N S",27,82,0x9de8db);
        Line(26,94,267,94,0x866a66);
        Diamond(267,94,3,Gold);
        Star(42,36,1+time/22%3,Paper);
    }
}
