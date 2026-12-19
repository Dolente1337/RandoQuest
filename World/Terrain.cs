using System.Numerics;
namespace RandoQuest;

sealed class Terrain(int width,int height)
{
    public readonly int W=width,H=height;
    public readonly char[] Cells=new char[width*height];
    public char this[int x,int y]
    {
        get => x>=0 && y>=0 && x<W && y<H ? Cells[y*W+x] : '#';
        set {if(x>=0 && y>=0 && x<W && y<H) Cells[y*W+x]=value;}
    }
    public static Vector2 Point(int x,int y) => new(x*16+8,y*16+8);
    public bool Walk(int x,int y) => this[x,y] is '.' or ',' or '=' or ':' or '+' or '!' or '*' or '^';
    public bool Fits(Vector2 p,int r=5)
    {
        int x=(int)p.X, y=(int)p.Y;
        return Walk((x-r)>>4,(y-r)>>4) && Walk((x+r)>>4,(y-r)>>4) &&
               Walk((x-r)>>4,(y+r)>>4) && Walk((x+r)>>4,(y+r)>>4);
    }
    public Vector2 Move(Vector2 pos,Vector2 delta,int r=5)
    {
        int n=(int)Math.Ceiling(delta.Length()/3);
        if(n==0) return pos;
        delta/=n;
        for(int i=0;i<n;i++)
        {
            Vector2 a=new(pos.X+delta.X,pos.Y);
            if(Fits(a,r)) pos=a;
            Vector2 b=new(pos.X,pos.Y+delta.Y);
            if(Fits(b,r)) pos=b;
        }
        return pos;
    }
    public void Camera(Canvas screen,Vector2 pos)
    {
        screen.X=Math.Clamp((int)MathF.Round(pos.X)-216,0,W*16-432);
        screen.Y=Math.Clamp((int)MathF.Round(pos.Y)-120,0,H*16-240)-Canvas.Hud;
    }
}
