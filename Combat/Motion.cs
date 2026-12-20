using System.Numerics;
using static System.MathF;
namespace RandoQuest;

sealed partial class Battle
{
    bool explicitAim;
    public bool WaitForRelease;
    int running;
    static float Segment(Vector2 a,Vector2 b,Vector2 p)
    {
        Vector2 v=b-a;
        float t=Math.Clamp(Vector2.Dot(p-a,v)/Max(.001f,v.LengthSquared()),0,1);
        return Vector2.Distance(p,a+t*v);
    }
    void Separate()
    {
        for(int pass=0;pass<3;pass++)
        for(int i=0;i<Mobs.Count;i++)
        {
            var a=Mobs[i];
            if(a.Hp<=0)continue;
            for(int j=i+1;j<=Mobs.Count;j++)
            {
                Mob? b=j==Mobs.Count?null:Mobs[j];
                if(b==null?(P.Dodging || P.Airborne):b.Hp<=0)continue;
                Vector2 pos=b?.Pos??P.Pos;
                float r=a.Radius+(b?.Radius??5);
                Vector2 gap=pos-a.Pos;
                if(gap.LengthSquared()>=r*r)continue;
                Vector2 normal=gap==Vector2.Zero?Vector2.UnitX:Dir(gap);
                float share=a.Mass/(a.Mass+(b?.Mass??1.25f));
                float overlap=r-gap.Length()+.01f;
                Vector2 moved=b==null?map.Move(pos,normal*overlap*share):
                    map.Move(pos,normal*overlap*share,b.Radius,Travel.Enemy);
                a.Pos=map.Move(a.Pos,-normal*(overlap-Vector2.Dot(moved-pos,normal)),a.Radius,Travel.Enemy);
                if(b==null)P.Pos=moved;
                else b.Pos=moved;
            }
        }
    }
    void Footsteps(Vector2 old)
    {
        float distance=Vector2.Distance(old,P.Pos);
        if(distance<.08f){P.Stride=0;return;}
        bool water=map.At(P.Pos) is '*' or 'w' or 'y';
        float step=P.Step;
        P.Step=(step+distance)%32;
        P.Stride=1+(int)(P.Step*23/32);
        if((int)(step/16)==(int)(P.Step/16))return;
        Play?.Invoke(water?Sound.Splash:Sound.Step);
        if(water || map.At(P.Pos)==':')Burst(P.Pos,water?0x87edff:0x9ece71,4,.32f);
    }
    void MoveHero(Input input,bool rollHeld)
    {
        if(P.Invuln>0)P.Invuln--;
        if(P.Recovery>0)P.Recovery--;
        if(P.Cooldown>0)P.Cooldown--;
        if(P.Reveal>0)P.Reveal--;
        if(P.Cast>0)P.Cast--;
        if(P.Swing>0)P.Swing--;
        if(P.Rest>0)P.Rest--;
        if(P.Follow>0)P.Follow--;
        if(P.Opening>0)P.Opening--;
        if(P.Radiance>0)P.Radiance--;
        if(P.Roll>0)P.Roll--;
        if(P.Buffer>0)P.Buffer--;
        if(P.RollBuffer>0)P.RollBuffer--;
        if(input.Hit(Act.Previous))Cycle(-1);
        if(input.Hit(Act.Next))Cycle(1);
        if(input.Hit(Act.Heal) && P.Salves>0 && P.Hp<P.Bag.MaxHp)
        {
            P.Salves--;P.Hp=Math.Min(P.Bag.MaxHp,P.Hp+4);
            Burst(P.Pos,0x89f299,16);Play?.Invoke(Sound.Collect);
        }
        if(P.Hurt>0)
        {
            P.Hurt--;P.Pos=map.Move(P.Pos,P.Impulse);
            P.Impulse*=.77f;P.Velocity=Vector2.Zero;return;
        }
        if(P.Airborne){Flight();return;}
        Vector2 v=input.Move;
        if(v.LengthSquared()>1)v=Dir(v);
        explicitAim=input.Aim!=Vector2.Zero;
        if(P.Roll==0)
        {
            if(explicitAim)P.Face=Dir(input.Aim);
            else if(v!=Vector2.Zero)P.Face=Dir(v);
        }
        if((rollHeld || P.RollBuffer>0) && P.Rest==0 && P.Swing<5)
        {
            P.Slipped=false;P.Follow=0;
            P.Roll=Hero.RollLength;P.Rest=P.Bag.Has("wing")?35:48;
            P.RollDir=v==Vector2.Zero?P.Face:Dir(v);
            if(P.Bag.Has("tide") && map.At(P.Pos) is '*' or 'w' or 'y')
            {
                P.Rest-=8;
                Burst(P.Pos,0x68dbe5,13);
                Play?.Invoke(Sound.Splash);
                for(int i=Mobs.Count-1;i>=0;i--)
                {
                    var m=Mobs[i];
                    if(Vector2.Distance(P.Pos,m.Pos)<33 && map.Clear(P.Pos,m.Pos))Strike(m,2,"tide",P.Pos);
                }
            }
            P.RollBuffer=P.Cast=P.Swing=P.Stride=0;P.Velocity=Vector2.Zero;
            Play?.Invoke(Sound.Roll);
        }
        if(P.Roll>0)
        {
            float u=(P.RollFrame+.5f)/Hero.RollLength;
            float speed=.48f+3.45f*Pow(Sin(PI*Pow(u,.8f)),1.6f);
            Vector2 next=map.Move(P.Pos,P.RollDir*speed);
            if(P.Roll%4==0 && next!=P.Pos)Burst(P.Pos,map.At(P.Pos) is '*' or 'w' or 'y'?0x87edff:0xe9cc91,2,.34f);
            if(P.Roll==4)Play?.Invoke(Sound.Land);
            P.Pos=next;
            if(P.Roll<=3)P.Velocity=v*(4-P.Roll)*.31f;
            return;
        }
        Vector2 old=P.Pos;
        float pace=1.76f+P.Bag["spur"]*.16f;
        if(Trail && v.LengthSquared()>.72f && !input.Is(Act.Walk) && !P.Carry && map.At(old) is ',' or '+' or '='
            && !Mobs.Any(m=>m.Alert>0 && Vector2.DistanceSquared(m.Pos,old)<112*112))
            running=Math.Min(24,running+1);
        else running=Math.Max(0,running-4);
        pace+=Max(0,running-8)*.031f;
        if(map.At(old)=='y')pace*=.89f;
        if(map.At(old) is 'w' or '*')pace*=.7f;
        if(input.Is(Act.Walk))pace*=.55f;
        if(P.Carry)pace*=.74f;
        if(P.Swing>0)pace*=P.Slashing?.63f:.82f;
        if(v==Vector2.Zero)
        {
            float brake=P.Carry?.48f:.69f;
            P.Velocity=Dir(P.Velocity)*Max(0,P.Velocity.Length()-brake);
        }
        else
        {
            Vector2 heading=Dir(v);
            float forward=Vector2.Dot(P.Velocity,heading);
            Vector2 lateral=P.Velocity-heading*forward;
            float accel=forward<0?1.12f:forward<.25f?.94f:.46f;
            if(P.Carry)accel*=.74f;
            float target=pace*v.Length();
            float speed=Min(target,Max(0,forward)+accel);
            P.Velocity=heading*speed+lateral*.32f;
        }
        P.Pos=map.Step(old,P.Velocity);
        P.Velocity=P.Pos-old;
        Footsteps(old);
        if(!input.Is(Act.Use))WaitForRelease=false;
        bool item=!WaitForRelease && input.Is(Act.Use);
        if(item && P.Swing==0 && P.Recovery==0 && (!P.Carry || P.Active!="fist" || input.Hit(Act.Use)))Use();
        if(P.Airborne)return;
        if((P.Buffer>0 || input.Is(Act.Attack)) && P.Recovery==0 && P.Cast==0 &&
            !Shots.Any(s=>!s.Hostile && s.Kind=="hook" && s.Life>0))
        {
            P.Backhand=P.Follow>0 && !P.Backhand;
            P.Countercut=P.Opening>0;
            P.Follow=31;P.Buffer=P.Opening=P.Cast=0;
            P.Swing=Hero.SwingLength;P.Recovery=P.Countercut?23:P.Backhand?21:19;
            P.SlashDir=P.Face;struck.Clear();
        }
        if(!P.Slashing)return;
        if(P.Swing==11)Play?.Invoke(Sound.Slash);
        float end=P.BladeAngle;
        float start=end-(P.Swing==11?0:P.Arc*P.Sweep);
        float radius=P.Bag.Has("hilt")?7:4;
        for(int i=Mobs.Count-1;i>=0;i--)
        {
            var m=Mobs[i];
            if(m.Hp<=0 || struck.Contains(m) || Vector2.DistanceSquared(P.Pos,m.Pos)>Pow(P.Reach+m.HurtRadius+radius,2))continue;
            Vector2 d=m.Pos-P.Pos;
            float offset=IEEERemainder(Atan2(d.Y,d.X)-start,Tau)*P.Sweep;
            float closest=offset>=0 && offset<=Abs(end-start)?start+P.Sweep*offset:
                Vector2.Dot(d,Angle(start))>Vector2.Dot(d,Angle(end))?start:end;
            if(Segment(P.Pos,P.Pos+Angle(closest)*P.Reach,m.Pos)>m.HurtRadius+radius || !map.Clear(P.Pos,m.Pos))continue;
            struck.Add(m);
            Strike(m,3+P.Bag["edge"]+(P.Countercut?3:0),"blade",P.Pos);
        }
    }
    bool Impact(Bolt shot,Vector2 previous)
    {
        int n=(int)Ceiling(shot.Velocity.Length());
        for(int i=1;i<=n;i++)
        {
            Vector2 point=Vector2.Lerp(previous,shot.Pos,(float)i/n);
            bool wall=!map.Fits(point,1,Travel.Shot);
            if(!wall && PrimeCharge(shot,point))return true;
            if(!wall && (shot.Hostile || shot.Kind is not ("fire" or "prism" or "frost") || map.At(point) is '.' or '+' or ',' or '='))continue;
            Vector2 hit=wall?point+Dir(shot.Velocity)*1.5f:point;
            if(!shot.Hostile && shot.Kind is "fire" or "prism" or "frost" && Field?.Invoke(shot.Kind,hit)==true || wall)
            {
                Burst(point,shot.Hostile?0xff7a62:Catalog.Get(shot.Kind).Color,4,.65f);
                if(shot.Kind=="fist")Play?.Invoke(Sound.Stone);
                shot.Life=0;return true;
            }
        }
        return false;
    }
    public Crossing? AimAt(string tool)
    {
        Crossing? best=null;
        float range=tool=="wind"?78:126;
        foreach(var span in Spans)
        {
            if(!span.Shape.Accepts(tool) || span.Open(map) && map.At(span.Tiles[0])!='w')continue;
            Vector2 d=span.End-P.Pos;
            if(d.Length()>range || Vector2.Dot(Dir(d),P.Face)<.94f || Vector2.Dot(span.Direction,P.Face)<.65f ||
                !map.Clear(P.Pos,span.End,5,tool=="wind"?Travel.Glide:Travel.Chain))continue;
            range=d.Length();best=span;
        }
        return best;
    }
    void Reel(Vector2 anchor,Vector2 end)
    {
        if(P.Airborne || P.Roll>0 || P.Hurt>0 || !map.Fits(end) || !map.Clear(P.Pos,end,5,Travel.Chain))return;
        P.Pull=Math.Max(5,(int)Ceiling(Vector2.Distance(P.Pos,end)/4.3f));
        P.Origin=P.Pos;P.Anchor=anchor;P.Landing=end;
        P.Swing=0;P.Velocity=Vector2.Zero;
        Play?.Invoke(Sound.Clang);Burst(anchor,0xffdca1,6);
    }
    void BeginGlide()
    {
        P.Origin=P.Pos;P.RollDir=P.Face;P.Glide=24;
        P.Velocity=Vector2.Zero;struck.Clear();
        var span=AimAt("wind");
        if(span!=null){P.Landing=span.End;return;}
        P.Landing=P.Pos;
        for(int i=1;i<=68;i++)
        {
            Vector2 v=P.Pos+P.Face*i;
            if(!map.Fits(v,5,Travel.Glide))break;
            if(map.Fits(v))P.Landing=v;
        }
    }
    void Flight()
    {
        if(P.Pull>0)
        {
            P.Pos=map.Move(P.Pos,(P.Landing-P.Pos)/P.Pull,5,Travel.Chain);
            if(--P.Pull>0)return;
        }
        else
        {
            float u=(25-P.Glide)/24f;
            Vector2 next=Vector2.Lerp(P.Origin,P.Landing,u*u*(3-2*u));
            P.Pos=map.Move(P.Pos,next-P.Pos,5,Travel.Glide);
            if(P.Glide%3==0)Burst(P.Pos,0xa2f9dd,2,.25f);
            for(int i=Mobs.Count-1;i>=0;i--)
            {
                var m=Mobs[i];
                if(Vector2.Distance(m.Pos,P.Pos)<=m.HurtRadius+9 && map.Clear(P.Pos,m.Pos) && struck.Add(m))Strike(m,4,"wind",P.Pos);
            }
            if(--P.Glide>0)return;
        }
        if(!map.Fits(P.Pos))P.Pos=map.Safe(P.Origin);
        else P.Landed=true;
        P.Invuln=Math.Max(P.Invuln,6);
        Play?.Invoke(Sound.Land);
    }
}
