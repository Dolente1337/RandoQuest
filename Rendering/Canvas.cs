namespace RandoQuest;

sealed partial class Canvas
{
    public const int Width=432, Height=270, Hud=30;
    public readonly int[] Pixels=new int[Width*Height];
    public int X,Y;
    public void Clear(int c) { Array.Fill(Pixels,c); X=Y=0; }
    public void Dot(int x,int y,int c)
    {
        x-=X; y-=Y;
        if((uint)x<Width && (uint)y<Height) Pixels[x+y*Width]=c;
    }
    public void Box(int x,int y,int w,int h,int c)
    {
        x-=X; y-=Y;
        int xmax=Math.Min(Width,x+w), ymax=Math.Min(Height,y+h);
        x=Math.Max(x,0);
        if(x>=xmax) return;
        for(int v=Math.Max(0,y);v<ymax;v++) Pixels.AsSpan(v*Width+x,xmax-x).Fill(c);
    }
    public void Frame(int x,int y,int w,int h,int c)
    {
        Box(x,y,w,1,c); Box(x,y+h-1,w,1,c); Box(x,y,1,h,c); Box(x+w-1,y,1,h,c);
    }
    public static int Mix(int a,int b,int strength)
    {
        int f=256-strength;
        return (int)((((uint)(a&0xff00ff)*(uint)f+(uint)(b&0xff00ff)*(uint)strength)>>8)&0xff00ff) |
            (((a&0xff00)*f+(b&0xff00)*strength)>>8 & 0xff00);
    }
    public void Shade(int x,int y,int w,int h,int c,int alpha)
    {
        x-=X; y-=Y;
        for(int v=Math.Max(0,y);v<Math.Min(Height,y+h);v++)
            for(int i=Math.Max(0,x)+v*Width;i<Math.Min(Width,x+w)+v*Width;i++)
                Pixels[i]=Mix(Pixels[i],c,alpha);
    }
    public void Oval(int x,int y,int rx,int ry,int c)
    {
        if(ry==0) {Box(x-rx,y,rx*2+1,1,c);return;}
        for(int v=-ry;v<=ry;v++)
        {
            int k=(int)(rx*Math.Sqrt(1-v*v/(double)(ry*ry))+.4);
            Box(x-k,y+v,k*2+1,1,c);
        }
    }
    public void Line(int x,int y,int a,int b,int c)
    {
        int dx=Math.Abs(a-x), sx=x<a?1:-1, dy=-Math.Abs(b-y), sy=y<b?1:-1, error=dx+dy;
        while(true)
        {
            Dot(x,y,c);
            if(x==a && y==b) break;
            int t=2*error;
            if(t>=dy){error+=dy; x+=sx;}
            if(t<=dx){error+=dx;y+=sy;}
        }
    }
    public void Dump(string path)
    {
        using var f=File.Create(path);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P6\n{Width} {Height}\n255\n"));
        foreach(int c in Pixels){ f.WriteByte((byte)(c>>16)); f.WriteByte((byte)(c>>8)); f.WriteByte((byte)c); }
    }
}
