using System.Numerics;
using static System.MathF;
namespace RandoQuest;

sealed partial class Battle
{
    void Think(Mob m)
    {
        if(m.Hit>0) m.Hit--;
        if(m.Stun>0){ m.Stun--;return; }
        if(!m.Boss){Hunt(m);return;}
        Vector2 d=P.Pos-m.Pos;
        float range=d.Length();
        int t=++m.Clock;
        Vector2 f=Dir(d), side=new(-f.Y,f.X), v=f;
        m.Face=f;
        float a=Atan2(f.Y,f.X);
        bool rage=m.Hp*2<=m.MaxHp;
        void Shot(float angle,float speed=1.65f,int life=156)
            => Shots.Add(new(m.Pos,Angle(angle)*speed,life,m.Boss?3:2,"ember",true));
        void Ring(int n,float offset=0,float speed=1.6f)
        {
            for(int i=0;i<n;i++) Shot(i*Tau/n+offset,speed);
        }
        void Fan(int n,float step=.3f,float speed=2)
        {
            for(int i=-n;i<=n;i++) Shot(a+step*i,speed);
        }
        Vector2 Charge(int period,int duration=24)
        {
            int k=t%period;
            if(k<period-duration-27) return f*.75f;
            if(k<period-duration)
            {
                if(k==period-duration-27)m.Aim=f;
                m.Tell=period-duration-k;
                return Vector2.Zero;
            }
            if(k==period-duration)m.Tell=0;
            return m.Aim*6.5f;
        }
        void Breakwater()
        {
            if(m.Retreats!=2)return;
            float bearing=Atan2(m.Aim.Y,m.Aim.X);
            int count=m.Id switch{19 or 24=>8,21 or 26=>12,17 or 20=>6,_=>10};
            for(int j=1;j<count;j++)
            {
                float angle=bearing+j*Tau/count;
                if(!map.Fits(m.Pos+Angle(angle)*21,1,Travel.Shot))continue;
                Shot(angle,m.Id is 23 or 27?1.95f:1.55f,108);
            }
            Burst(m.Pos+m.Aim*23,0xffdb7d,6,.45f);
            Play?.Invoke(Sound.Clang);
        }
        void Summon(int type)
        {
            if(Mobs.Count<6) Spawn(type,map.Move(m.Pos,side*27));
        }
        if(m.Ward>0)
        {
            if(m.Id==19 && m.Ward is <=91 and >52 && !P.Airborne && !P.Dodging)
            {
                float current=P.Bag.Has("tide")?.16f:1.04f;
                P.Pos=map.Move(P.Pos,(side*.55f+f)*current);
                if(m.Ward%5==0)Burst(P.Pos,0x68dbe5,2,.48f);
            }
            int k=--m.Ward;
            if(k==0){m.Ward=132;return;}
            if(k==99)Play?.Invoke(Sound.Warn);
            if(k==86)Breakwater();
            if(m.Exposed)
            {
                if(k==52)
                {
                    m.Tell=0;
                    var flank=new Vector2(-m.Aim.Y,m.Aim.X);
                    m.Core=m.Id switch
                    {
                        17 or 24=>m.Aim,
                        19 or 20 or 21 or 26=>flank*(m.Retreats==1?1:-1),
                        _=>-m.Aim
                    };
                    if(m.Core==Vector2.Zero || !map.Fits(m.Pos+m.Core*33))
                        m.Core=Dir(Terrain.Point(map.W/2,map.H/2)-m.Pos);
                    Burst(m.Pos+m.Core*18,0xffcc66,9);Play?.Invoke(Sound.Clang);
                }
                m.Velocity=Vector2.Zero;return;
            }
            if(k>90)
            {
                if(k>108)m.Aim=f;
                m.Tell=k-90;return;
            }
            m.Tell=0;
            if(m.Charging)
            {
                if(k>63)
                {
                    Vector2 stride=map.Move(m.Pos,m.Aim*4.4f,m.Radius,Travel.Enemy);
                    if(Vector2.DistanceSquared(m.Pos,stride)<1)m.Ward=64;
                    m.Pos=stride;
                    if(Vector2.Distance(P.Pos,m.Pos)<23 && map.Clear(m.Pos,P.Pos))Damage(3,m.Pos);
                }
                if(k==63){Shake=6;Ring(m.Id==27?10:6,a,1.35f);}
            }
            else switch(m.Id)
            {
                case 17: if(k==90){Summon(16);Fan(2,.5f);}break;
                case 19: if(k==90 || k==70)Ring(8,k==90?0:PI/8,1.38f);break;
                case 20: if(k is 90 or 72)Fan(1,.34f,2.1f);break;
                case 21: if(k%5==0){Shot(k*.074f);Shot(PI+k*.074f);}break;
                case 22: if(k==78){Ring(12,.25f);Shake=7;}break;
                case 24:
                    if(!P.Airborne)P.Pos=map.Move(P.Pos,-f*.85f);
                    if(k==70)Ring(7,a);
                    break;
                case 26: if(k is 90 or 68)Ring(8,k==90?PI/4:PI/8,2);break;
            }
            return;
        }
        if(m.Tell==10)Play?.Invoke(Sound.Warn);
        if(m.Tell>0)m.Tell--;
        int period=m.Id switch{17=>rage?85:121,19=>138,20=>210,21=>85,24=>90,26=>60,_=>0};
        if(period>0 && (t+(m.Id==20?102:0))%period==period-19){m.Tell=19;m.Aim=f;}
        switch(m.Id)
        {
            case 17:
                if(t%181==0) Summon(16);
                if(t%(rage?85:121)==0) Fan(2,.42f,1.52f);
                v=f*.78f+side*Cos(t*.031f);
                break;
            case 18:
                v=Charge(132,31);
                if(t%132==0) Ring(rage?12:8,a);
                break;
            case 19:
                v=side*1.35f+f*(range<80?-.33f:.33f);
                if(t%138 is 0 or 20 or 40) Ring(rage?10:7,t*.019f,1.36f);
                break;
            case 20:
                if(t%210==88) { Burst(m.Pos,0xbb77ff,17); Summon(5); }
                if(t%210 is 108 or 134 or 160) Fan(1,.34f,2.3f);
                v=m.Hidden?side*2+f:f*.6f;
                break;
            case 21:
                if(t%9==0){Shot(t*.058f);Shot(t*.058f+PI);}
                if(rage && t%85==0) Fan(1);
                v=Dir(Terrain.Point(map.W/2,map.H/2)-m.Pos)+Angle(t*.03f);
                break;
            case 22:
                if(t%144<75) v=f*1.38f;
                else
                {
                    v=Vector2.Zero;
                    if(t%144==76) {m.Tell=30;m.Aim=f;}
                    if(t%144 is 107 or 136){ Ring(12,t*PI/108,1.3f); Shake=5; }
                }
                break;
            case 23:
                v=Charge(98,18)+side*.4f;
                if(t%14==0){Shot(a+PI/2);Shot(a-PI/2);}
                break;
            case 24:
                if(t%198==0) Summon(8);
                if(t%90==0) Ring(8,t*.04f,1.3f);
                if(t%198<80 && !P.Airborne) P.Pos=map.Move(P.Pos,-f*(rage?.61f:.35f));
                v=side*1.48f+f*.5f;
                break;
            case 25:
                v=Charge(197,34);
                if(t%55==0)
                {
                    for(int j=0;j<7;j++) Shots.Add(new(new(61+j*(map.W*16-122)/6+(t%2)*12,56),new(0,1.57f),138,3,"ice",true));
                }
                break;
            case 26:
                v=side*(t%150<75?1:-1)+f*.54f;
                if(t%60==0) Ring(8,t%120==0?.4f:0,2.1f);
                if(t%120==20) Fan(rage?2:1,.25f,2.6f);
                break;
            case 27:
                int phase=m.Hp*3/m.MaxHp;
                v=Charge(157,27);
                if(t%157==0) {Ring(12,a); if(phase==0) Summon(12);}
                if(t%157 is 32 or 77) Fan(phase<=1?2:1,.32f,2.1f);
                if(phase==0 && t%157>130 && t%6==0) Shot(0,0,85);
                break;
        }
        Vector2 old=m.Pos;
        float speed=m.Type.Speed*(.87f+.13f*Difficulty)*(m.Boss && rage?1.19f:1);
        m.Velocity=Vector2.Lerp(m.Velocity,v*speed,v.LengthSquared()>10?.8f:.29f);
        m.Pos=map.Move(old,m.Velocity,m.Radius,Travel.Enemy);
        if(v.LengthSquared()>10 && Vector2.DistanceSquared(m.Pos,old)<.1f)
        {
            m.Stun=22;m.Aim=m.Velocity=Vector2.Zero;Shake=5;Play?.Invoke(Sound.Stone);
        }
        if(Vector2.Distance(P.Pos,m.Pos)<19 && map.Clear(m.Pos,P.Pos))Damage(3,m.Pos);
    }
}
