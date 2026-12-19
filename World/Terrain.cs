using System.Numerics;
using static System.MathF;
namespace RandoQuest;

enum Travel { Foot, Shot, Chain, Glide, Enemy, Reach }

sealed class Terrain(int width,int height)
{
    public readonly int W=width,H=height;
    public readonly char[] Cells=new char[width*height];
    public Vector2? Block {get;set;}
    public readonly byte[] Props=new byte[width*height];
    public char this[int x,int y]
    {
        get => x>=0 && y>=0 && x<W && y<H ? Cells[y*W+x] : '#';
        set {if(x>=0 && y>=0 && x<W && y<H) Cells[y*W+x]=value;}
    }
    public static Vector2 Point(int x,int y) => new(x*16+8,y*16+8);
    public char At(Vector2 p)=>this[(int)Floor(p.X/16),(int)Floor(p.Y/16)];
    public bool Walk(int x,int y) => Ground(this[x,y]);
    public static bool Ground(char c)=>c is '.' or 'y' or ',' or '=' or ':' or '+' or '!' or '*' or '^' or 'w' or 'o';
    static bool Pass(char c,Travel mode)
    {
        if(Ground(c))return mode!=Travel.Enemy || c is not ('*' or 'w' or '^' or 'o');
        return mode switch
        {
            Travel.Shot=>c is '~' or '?' or 'g' or 'a' or 'u' or 'l' or 's' or 'v' or 'j' or 'f',
            Travel.Chain=>c is '~' or 'g' or 'a' or 'u',
            Travel.Glide=>c is '~' or 'g' or 'j' or 'f',
            _=>false
        };
    }
    static Vector2 Contact(Vector2 p,float r,Vector2 center,float size)
    {
        Vector2 d=p-center;
        Vector2 edge=d-Vector2.Clamp(d,new(-size),new(size));
        float k=edge.LengthSquared();
        if(k>=r*r)return Vector2.Zero;
        if(k>.00001f)return edge*((r+.001f)/Sqrt(k)-1);
        return Abs(d.X)>Abs(d.Y)?new(CopySign(size+r,d.X)-d.X,0):new(0,CopySign(size+r,d.Y)-d.Y);
    }
    Vector2 Correction(Vector2 p,float r,Travel mode,bool ignoreBlock)
    {
        if(!ignoreBlock && Block is Vector2 block)
        {
            Vector2 push=Contact(p,r,block,7);
            if(push!=Vector2.Zero)return push;
        }
        int x0=(int)Floor((p.X-r)/16),y0=(int)Floor((p.Y-r)/16);
        int x1=(int)Floor((p.X+r)/16),y1=(int)Floor((p.Y+r)/16);
        for(int y=y0;y<=y1;y++)
        for(int x=x0;x<=x1;x++)
        {
            char cell=this[x,y];
            if(Pass(cell,mode))
            {
                if(mode is Travel.Shot or Travel.Reach || Props[x+y*W]==0)continue;
                Vector2 repel=Contact(p,r,Point(x,y),Props[x+y*W]);
                if(repel!=Vector2.Zero)return repel;
                continue;
            }
            Vector2 push=Contact(p,r,Point(x,y),cell=='T'?5:cell is '%' or 'i'?7:8);
            if(push!=Vector2.Zero)return push;
        }
        return Vector2.Zero;
    }
    public bool Fits(Vector2 p,float r=5,Travel mode=Travel.Foot,bool ignoreBlock=false)
        =>Correction(p,r,mode,ignoreBlock)==Vector2.Zero;

    public Vector2 Move(Vector2 pos,Vector2 delta,float r=5,Travel mode=Travel.Foot)
    {
        int n=(int)Ceiling(delta.Length()/1.5f);
        if(n==0)return pos;
        delta/=n;
        for(int i=0;i<n;i++)
        {
            Vector2 next=pos+delta;
            for(int j=0;j<4;j++)
            {
                Vector2 push=Correction(next,r,mode,false);
                if(push==Vector2.Zero){pos=next;break;}
                if(push.LengthSquared()>4)break;
                next+=push;
            }
        }
        return pos;
    }
    public Vector2 Step(Vector2 pos,Vector2 stride)
    {
        Vector2 next=Move(pos,stride);
        if(stride.LengthSquared()<.16f || Vector2.DistanceSquared(pos,next)>.04f)return next;
        Vector2 axis=Battle.Dir(stride);
        Vector2 side=new(-axis.Y,axis.X);
        for(int i=1;i<=7;i++)
        for(int sign=-1;sign<=1;sign+=2)
        {
            Vector2 edge=pos+side*(sign*i);
            if(!Fits(edge+axis*4) || !Clear(pos,edge,5,Travel.Foot))continue;
            return Move(pos,side*(sign*Min(i,stride.Length()*.78f)));
        }
        return next;
    }
    public bool Clear(Vector2 start,Vector2 end,float r=1,Travel mode=Travel.Shot)
    {
        int n=(int)Ceiling(Vector2.Distance(start,end)/1.5f);
        for(int i=1;i<=n;i++)if(!Fits(Vector2.Lerp(start,end,(float)i/n),r,mode))return false;
        return true;
    }
    public Vector2 Safe(Vector2 pos,float radius=5,Travel mode=Travel.Foot)
    {
        if(Fits(pos,radius,mode))return pos;
        Vector2 best=default;
        float dist=float.PositiveInfinity;
        for(int y=1;y<H-1;y++)
        for(int x=1;x<W-1;x++)
        {
            Vector2 v=Point(x,y);
            float d=Vector2.DistanceSquared(pos,v);
            if(d<dist && Fits(v,radius,mode)){dist=d;best=v;}
        }
        if(!float.IsFinite(dist))throw new InvalidDataException("No safe landing");
        return best;
    }
    public void Camera(Canvas screen,Vector2 pos)
    {
        screen.X=Math.Clamp((int)Round(pos.X)-216,0,W*16-432);
        screen.Y=Math.Clamp((int)Round(pos.Y)-120,0,H*16-240)-Canvas.Hud;
    }
}
