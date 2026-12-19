using System.Numerics;
using static System.MathF;
namespace RandoQuest;

sealed partial class Battle
{
    readonly Dictionary<float,(int[] Steps,int Target,int Until)> paths=new();
    readonly Queue<int> frontier=new();
    static readonly (int,int)[] neighbors={(0,-1),(-1,0),(1,0),(0,1)};
    Vector2 Pursue(Mob m,Vector2 target)
    {
        if(map.Clear(m.Pos,target,m.Radius,Travel.Enemy))return Dir(target-m.Pos);
        int dest=((int)target.Y>>4)*map.W+((int)target.X>>4);
        paths.TryGetValue(m.Radius,out var cache);
        var routes=cache.Steps;
        if(routes==null || Clock>=cache.Until || cache.Target!=dest)
        {
            routes??=new int[map.Cells.Length];
            Array.Fill(routes,-1);
            paths[m.Radius]=(routes,dest,Clock+14);
            routes[dest]=dest;frontier.Enqueue(dest);
            while(frontier.TryDequeue(out int k))
            foreach(var (dx,dy) in neighbors)
            {
                int x=k%map.W+dx,y=k/map.W+dy,next=x+y*map.W;
                if(!map.Walk(x,y) || routes[next]!=-1 || !map.Fits(Terrain.Point(x,y),m.Radius,Travel.Enemy))continue;
                routes[next]=k;frontier.Enqueue(next);
            }
        }
        int cell=((int)m.Pos.Y>>4)*map.W+((int)m.Pos.X>>4);
        int point=routes[cell];
        if(point<0)return Dir(target-m.Pos);
        for(int i=0;i<3 && routes[point]>=0 && routes[point]!=point;i++)
        {
            int k=routes[point];
            if(!map.Clear(m.Pos,Terrain.Point(k%map.W,k/map.W),m.Radius,Travel.Enemy))break;
            point=k;
        }
        Vector2 v=Terrain.Point(point%map.W,point/map.W);
        if(!map.Clear(m.Pos,v,m.Radius,Travel.Enemy))v=Terrain.Point(cell%map.W,cell/map.W);
        return Dir(v-m.Pos);
    }
    Vector2 Steer(Mob m,Vector2 wish,Vector2 side)
    {
        if(wish==Vector2.Zero)return wish;
        Vector2 move=wish;
        foreach(var other in Mobs)
        {
            if(other==m || other.Hp<=0)continue;
            Vector2 away=m.Pos-other.Pos;
            float space=m.Radius+other.Radius+9;
            if(away.LengthSquared()>=space*space || Vector2.Dot(away,wish)>0)continue;
            move+=Dir(away)*((space-away.Length())/space)+side*m.Surround*.42f;
        }
        bool Clear(Vector2 v)
        {
            Vector2 point=m.Pos+Dir(v)*12;
            return map.At(point)!='!' && map.Clear(m.Pos,point,m.Radius,Travel.Enemy);
        }
        if(Clear(move))return Dir(move)*wish.Length();
        if(Clear(wish))return wish;
        if(Clear(side*m.Surround))return side*m.Surround;
        if(Clear(-side*m.Surround)){m.Surround*=-1;return side*m.Surround;}
        return wish;
    }
    void Hunt(Mob m)
    {
        Vector2 d=P.Pos-m.Pos;
        float range=d.Length();
        int t=++m.Clock;
        if(range>260 && m.Alert==0)return;
        Vector2 f=Dir(d),side=new(-f.Y,f.X),v=Vector2.Zero;
        bool sight=range<163 && map.Clear(m.Pos,P.Pos);
        bool ranged=m.Id is 3 or 9 or 10 or 12 or 14;
        if(sight || range<38)m.Alert=165;
        else if(m.Alert>0)m.Alert--;
        if(m.Timer>0)m.Timer--;
        if(m.Tell>0)m.Tell--;
        float speed=m.Type.Speed*(.87f+.13f*Difficulty);
        switch(m.State)
        {
            case Intent.Patrol:
                if(m.Alert>0)
                {
                    m.State=Intent.Notice;m.Timer=13;m.Face=f;
                    break;
                }
                Vector2 roam=m.Home+Angle(t*.014f+m.Id)*26;
                v=Dir(roam-m.Pos)*.59f;
                if(t%160<38)v=Vector2.Zero;
                if(v!=Vector2.Zero)m.Face=Dir(v);
                break;
            case Intent.Notice:
                m.Face=f;
                if(m.Timer==0)m.State=Intent.Hunt;
                break;
            case Intent.Hunt:
                if(m.Alert==0){m.State=Intent.Patrol;break;}
                m.Face=f;
                float reach=m.Charging?112:ranged?129:m.Id is 5 or 15?44:25;
                if(range<reach && sight && (ranged || map.Clear(m.Pos,m.Pos+f*Min(32,Max(0,range-14)),m.Radius,Travel.Enemy)) && (!ranged || t%95>=45 || range<32))
                {
                    m.State=Intent.Windup;
                    m.Timer=m.Tell=m.Charging?29:ranged?22:m.Id==16?10:17;
                    m.Aim=f;
                    break;
                }
                v=Pursue(m,P.Pos);
                if(!sight)break;
                v=m.Id switch
                {
                    1=>v*.87f+side*Sin(t*.18f),
                    3 or 9=>range<65?-f:range<104?side*.75f:v,
                    4=>v*(1+.72f*Cos(t*.09f)),
                    5=>side+v*.74f,
                    6=>t%120<60?side+v*.57f:v*1.35f,
                    8=>v*(m.Hidden?1.84f:.71f),
                    11=>v+side*Sin(t*.065f),
                    12=>v*.72f+new Vector2(-P.Velocity.X,P.Velocity.Y)*.43f,
                    13=>t%117<24?Vector2.Zero:v,
                    14=>range>78?v:side,
                    15=>t%63<18?side*1.84f:v,
                    _=>v
                };
                if(m.Id==9 && range>60)
                {
                    var wounded=Mobs.Where(a=>a!=m && a.Hp>0 && a.Hp<a.MaxHp && !a.Boss).MinBy(a=>Vector2.DistanceSquared(a.Pos,m.Pos));
                    if(wounded!=null && Vector2.DistanceSquared(wounded.Pos,m.Pos)>73*73)v=Dir(wounded.Pos-m.Pos);
                }
                v=Steer(m,v,side);
                if(m.Id==11 && t%30==0)Shots.Add(new(m.Pos,Vector2.Zero,79,2,"ember",true));
                break;
            case Intent.Windup:
                if(m.Timer>12)m.Aim=m.Id==12?Dir(d+P.Velocity*Min(18,range/3)):f;
                if(m.Timer==10)Play?.Invoke(Sound.Warn);
                m.Face=m.Aim;
                if(m.Timer>0)break;
                m.State=Intent.Attack;m.Timer=m.Charging?23:8;
                if(!ranged)break;
                int count=m.Id switch{10=>4,14=>3,_=>1};
                for(int i=0;i<count;i++)
                {
                    float angle=Atan2(m.Aim.Y,m.Aim.X)+(m.Id==10?PI/2*i:(i-(count-1)*.5f)*.38f);
                    Shots.Add(new(m.Pos,Angle(angle)*(m.Id==12?2.45f:1.75f),135,2,"ember",true));
                }
                if(m.Id==9)
                    foreach(var ally in Mobs)
                        if(ally!=m && ally.Hp>0 && !ally.Boss && Vector2.Distance(m.Pos,ally.Pos)<104 && map.Clear(m.Pos,ally.Pos))
                        {
                            ally.Hp=Math.Min(ally.MaxHp,ally.Hp+2);
                            Burst(ally.Pos,0xaff574,6);
                        }
                break;
            case Intent.Attack:
                if(!ranged)
                {
                    speed=m.Charging?m.Id==7?4.8f:3.85f:m.Id is 5 or 15?3.5f:1.96f;
                    v=m.Aim;
                    if(range<m.Radius+11 && Vector2.Dot(m.Aim,f)>.12f && sight)Damage(2,m.Pos);
                }
                if(m.Timer==0){m.State=Intent.Recover;m.Timer=m.Charging?40:ranged?47:28;}
                break;
            case Intent.Recover:
                if(m.Timer==0)m.State=Intent.Hunt;
                else if(m.Timer<19 && range<31)v=-f*.82f;
                break;
        }
        m.Velocity=Vector2.Lerp(m.Velocity,v*speed,m.State==Intent.Attack?.78f:.38f);
        Vector2 next=map.Move(m.Pos,m.Velocity,m.Radius,Travel.Enemy);
        if(m.Charging && m.State==Intent.Attack && Vector2.DistanceSquared(m.Pos,next)<.1f)
        {
            m.State=Intent.Recover;m.Timer=31;m.Stun=18;
            m.Impulse=-m.Aim*2.1f;m.Velocity=Vector2.Zero;
            Burst(m.Pos,0xf2bc78,6);
            Play?.Invoke(Sound.Stone);
        }
        m.Pos=next;
    }
}
