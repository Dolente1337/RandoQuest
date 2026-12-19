using System.Numerics;
using static System.MathF;
namespace RandoQuest;

sealed partial class Battle
{
    void Think(Mob m)
    {
        if(m.Hit>0) m.Hit--;
        if(m.Stun>0){ m.Stun--;return; }
        Vector2 d=P.Pos-m.Pos;
        float range=d.Length();
        if(range>220 && !m.Boss) return;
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
                m.Aim=f;
                m.Tell=period-duration-k;
                return Vector2.Zero;
            }
            return m.Aim*6.5f;
        }
        void Summon(int type)
        {
            if(Mobs.Count<6) Spawn(type,map.Move(m.Pos,side*27));
        }
        if(m.Ward>0)
        {
            m.Ward--;
            m.Pos=map.Move(m.Pos,Dir(m.Aim-m.Pos)*Min(3.35f,Vector2.Distance(m.Pos,m.Aim)));
            if(m.Ward%36==0)
            {
                if(m.Id%3==0) Fan(2,.36f,1.67f);
                else if(m.Id%3==1) Ring(7,t*.017f,1.3f);
                else {Shot(a,2.4f);Shot(a+.37f);Shot(a-.37f);}
            }
            return;
        }
        if(m.Tell>0) m.Tell--;
        switch(m.Id)
        {
            case 1: v=f*.83f+side*Sin(t*.18f);break;
            case 2: v=Charge(140);break;
            case 3: v=range<64?-f:range<107?side:f; if(t%90==0) Shot(a);break;
            case 4: v=f*(1+.8f*Cos(t*.09f));break;
            case 5: v=side+f*(range<27?-.15f:.65f); if(t%117>89)v=f*2;break;
            case 6: v=t%120<85?side+f*.42f:f*1.6f;break;
            case 7: v=Charge(106,18);break;
            case 8: v=f*(m.Hidden?2.1f:.45f); break;
            case 9:
                if(t%164==0)
                {
                    foreach(Mob ally in Mobs.Where(o=>o!=m && !o.Boss && o.Hp>0))
                    { ally.Hp=Math.Min(ally.MaxHp,ally.Hp+2); Burst(ally.Pos,0xaff574,6); }
                    Shot(a);
                }
                v=range<80?-f:f; break;
            case 10: if(t%93==0) Ring(4,t%2*.78f);break;
            case 11:
                if(t%21==0) Shot(0,0,94);
                v=f+side*Sin(t*.065f);
                break;
            case 12: v=f*.7f+new Vector2(-P.Face.X,P.Face.Y); if(t%110==0) Shot(a,2.4f); break;
            case 13: v=t%127<58?Vector2.Zero:Charge(127,16); break;
            case 14: if(t%112==0) Fan(1,.38f); v=range>72?f:side;break;
            case 15: v=t%63<18?side*2.35f:f;break;
            case 16: v=f;break;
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
                v=Dir(new Vector2(216,120)-m.Pos)+Angle(t*.03f);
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
                if(t%198<80) P.Pos=map.Move(P.Pos,-f*(rage?.61f:.35f));
                v=side*1.48f+f*.5f;
                break;
            case 25:
                v=Charge(197,34);
                if(t%55==0)
                {
                    for(int j=0;j<7;j++) Shots.Add(new(new(39+j*57+(t%2)*18,28),new(0,1.57f),138,3,"ice",true));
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
        m.Pos=map.Move(old,v*speed);
        if(m.Pos==old && v!=Vector2.Zero) m.Pos=map.Move(old,side*(t%100<50?1:-1)*speed);
        if(Vector2.Distance(P.Pos,m.Pos)<(m.Boss?19:12)) Damage(m.Boss?3:2,m.Pos);
    }
}
