using System.Numerics;
using static System.MathF;
namespace RandoQuest;

enum Sound { Step, Slash, Bow, Hit, Hurt, Bell, Collect, Open, Boom, Die, Dash, Select, Win, Cast, Boss, Denied }
sealed partial class Battle(Hero hero, Terrain map,int difficulty)
{
    public readonly List<Mob> Mobs=new();
    public readonly List<Bolt> Shots=new();
    public readonly List<Spark> Sparks=new();
    public readonly Hero P=hero;
    public Action<Sound>? Play;
    public Action<Vector2>? Ignite;
    public int Shake,Flash,Clock;
    public int Difficulty=difficulty;
    readonly HashSet<Mob> struck=new();
    public static Vector2 Dir(Vector2 v)=>v.LengthSquared()>.0001f?Vector2.Normalize(v):Vector2.Zero;
    public static Vector2 Angle(float a)=>new(Cos(a),Sin(a));
    public void Burst(Vector2 center,int color,int count,float strength=1)
    {
        for(int i=0;i<count;i++)
            Sparks.Add(new(center,Angle(i*2.4f+Clock)*(.45f+i%5*.42f)*strength,9+i%13,color));
    }
    public Mob Spawn(int type,Vector2 pos)
    {
        var m=new Mob(type,pos,type>=17?0:Mobs.Count*37);
        if(m.Boss) m.Hp=m.MaxHp=m.Hp*(Difficulty+3)/3;
        Mobs.Add(m);
        return m;
    }
    public void Damage(int amount,Vector2 from)
    {
        if(P.Invuln>0 || P.Hp<=0) return;
        P.Hp-=Math.Max(1,amount+(Difficulty-1)-P.Bag["mail"]);
        P.Invuln=54+P.Bag["ring"]*14;
        P.Pos=map.Move(P.Pos,Dir(P.Pos-from)*8);
        Shake=6; Flash=8;
        Play?.Invoke(Sound.Hurt);
        Burst(P.Pos,0xff5476,15);
        if(P.Hp<=0 && P.Revive) { P.Revive=false; P.Hp=(P.Bag.MaxHp+1)/2; P.Invuln=120; Burst(P.Pos,0xffde6d,22); }
    }
    void Strike(Mob m,int damage,string kind,Vector2 source)
    {
        if(m.Hp<=0) return;
        bool weak=m.Type.Weak==kind;
        if(m.Ward>0)
        {
            if(weak)m.Ward=Math.Max(0,m.Ward-19);
            Burst(m.Pos,0x83ddff,5);
            return;
        }
        if(!weak && m.Hidden && !P.Bag.Has("lens")) damage=1;
        if((m.Id==6 || m.Id==13 || m.Id==22) && !weak && Vector2.Dot(m.Face,Dir(source-m.Pos))>.25f && m.Tell==0) damage=(damage+1)/2;
        if(weak) damage+=m.Boss?4:3;
        if(kind is "vine" or "lens" or "bell" or "frost") m.Stun=m.Boss?(weak?32:6):84;
        m.Hp-=damage;
        if(m.Boss && m.Retreats<2 && m.Hp*3<=m.MaxHp*(2-m.Retreats))
        {
            m.Hp=m.MaxHp*(2-m.Retreats)/3;
            m.Retreats++;
            m.Ward=108;
            m.Stun=0;
            m.Tell=0;
            m.Aim=new Vector2(P.Pos.X<216?340:92,P.Pos.Y<120?170:70);
            Play?.Invoke(Sound.Boss);
        }
        m.Hit=7;
        if(!m.Boss) m.Pos=map.Move(m.Pos,Dir(m.Pos-source)*7);
        Burst(m.Pos,weak?0xffdc72:0xf9fcff,weak?11:6);
        Play?.Invoke(Sound.Hit);
        if(m.Hp>0) return;
        Burst(m.Pos,m.Type.Color,m.Boss?65:14,1.3f);
        P.Bag.Add("copper",P.Bag.Has("magnet")?3:1);
        if(++P.Kills%5==0 && P.Bag.Has("sap")) P.Hp=Math.Min(P.Hp+1,P.Bag.MaxHp);
        if(m.Id==4) for(int i=-1;i<=1;i+=2) Spawn(16,map.Move(m.Pos,new(i*12,0)));
        if(m.Boss){ Shake=18; Play?.Invoke(Sound.Win); Shots.RemoveAll(b=>b.Hostile); }
    }
    public void Cycle(int amount)
    {
        var items=P.Bag.Active();
        P.Active=items[(Array.IndexOf(items,P.Active)+items.Length+amount)%items.Length];
        Play?.Invoke(Sound.Select);
    }
    void Use()
    {
        var b=P.Bag;
        if(!b.Has(P.Active) || P.Cooldown>0) return;
        string tool=P.Active;
        int wait=tool switch{"bow"=>21,"wind"=>34,"fire"=>29,"hook"=>33,"bomb"=>54,_=>62};
        P.Cooldown=Math.Max(10,wait-4*b["coil"]);
        var aim=P.Face;
        var target=Mobs.Where(m=>m.Hp>0 && Vector2.Dot(Dir(m.Pos-P.Pos),P.Face)>.87f)
            .MinBy(m=>Vector2.DistanceSquared(m.Pos,P.Pos));
        if(target!=null) aim=Dir(target.Pos-P.Pos);
        Play?.Invoke(tool=="bow"?Sound.Bow:Sound.Cast);
        switch(tool)
        {
            case "wind":
                P.DashDir=P.Face; P.Dash=13; P.Invuln=Math.Max(22,P.Invuln); break;
            case "bomb":
                Shots.Add(new(map.Move(P.Pos,P.Face*22),Vector2.Zero,36,9,tool,false));break;
            case "fist":case "bell":case "lens":case "vine":
                int radius=tool switch{"fist"=>44,"bell"=>75,_=>98};
                for(int i=Mobs.Count-1;i>=0;i--)
                    if(Vector2.Distance(Mobs[i].Pos,P.Pos)<radius) Strike(Mobs[i],tool=="fist"?6:2,tool,P.Pos);
                for(float a=0;a<Tau;a+=.15f) Sparks.Add(new(P.Pos,Angle(a)*radius/12,13,Catalog.Get(tool).Color));
                break;
            default:
                int fan=tool=="prism"?2:tool=="frost"?1:0;
                for(int i=-fan;i<=fan;i++)
                {
                    Vector2 dir=Angle(Atan2(aim.Y,aim.X)+i*.28f);
                    int power=tool switch{"bow"=>2+b["quiver"],"fire"=>5,"hook"=>3,_=>3};
                    Shots.Add(new(P.Pos+dir*6,dir*(tool=="hook"?6:4),tool=="hook"?22:55,power,tool,false));
                }
                break;
        }
    }
    void MoveHero(Input input)
    {
        if(P.Invuln>0) P.Invuln--;
        if(P.Recovery>0) P.Recovery--;
        if(P.Cooldown>0) P.Cooldown--;
        if(P.Swing>0) P.Swing--;
        if(P.Rest>0) P.Rest--;
        Vector2 v=Dir(input.Move);
        Bag b=P.Bag;
        if(v!=Vector2.Zero && P.Dash==0) P.Face=v;
        if(input.Hit(Input.Q)) Cycle(-1);
        if(input.Hit(Input.C)) Cycle(1);
        if(input.Hit(Input.R) && P.Salves>0 && P.Hp<b.MaxHp)
        {
            P.Salves--; P.Hp=Math.Min(b.MaxHp,P.Hp+4); Burst(P.Pos,0x89f299,16); Play?.Invoke(Sound.Collect);
        }
        if((input.Hit(Input.Shift)||input.Hit(229)||input.Hit(Input.L)) && P.Rest==0)
        {
            P.Dash=8; P.Rest=b.Has("wing")?23:40; P.DashDir=P.Face; P.Invuln=Math.Max(13,P.Invuln);
            Play?.Invoke(Sound.Dash);
        }
        if(P.Dash>0)
        {
            P.Dash--; Burst(P.Pos,0x8cddd7,2,.4f); P.Pos=map.Move(P.Pos,P.DashDir*4.05f);
        }
        else
        {
            P.Pos=map.Move(P.Pos,v*(1.72f+b["spur"]*.16f)*(P.Swing>0?.77f:1));
            if(v!=Vector2.Zero) P.Stride=(P.Stride+1)%24;
            else P.Stride=0;
        }
        if((input.Is(Input.Space)||input.Is(Input.Z)||input.Is(Input.J)) && P.Recovery==0)
        {
            P.Swing=12; P.Recovery=19; P.SlashDir=P.Face; struck.Clear(); Play?.Invoke(Sound.Slash);
        }
        if(P.Swing>0)
            for(int i=Mobs.Count-1;i>=0;i--)
            {
                Mob m=Mobs[i];
                Vector2 d=m.Pos-P.Pos;
                if(d.Length()<29+6*b["hilt"]+(m.Boss?8:0) && (d.Length()<13 || b.Has("hilt") || Vector2.Dot(Dir(d),P.SlashDir)>-.12f) && struck.Add(m))
                    Strike(m,3+b["edge"],"blade",P.Pos);
            }
        if(input.Is(Input.X)||input.Is(Input.K)) Use();
    }
    public void Tick(Input input)
    {
        Clock++;
        if(Shake>0) Shake--;
        if(Flash>0) Flash--;
        MoveHero(input);
        for(int i=Mobs.Count-1;i>=0;i--) if(Mobs[i].Hp>0) Think(Mobs[i]);
        foreach(var shot in Shots.ToArray())
        {
            if(shot.Life--<=0) continue;
            shot.Pos+=shot.Velocity;
            if(shot.Kind=="bomb")
            {
                if(shot.Life==0)
                {
                    for(int i=Mobs.Count-1;i>=0;i--) if(Vector2.Distance(Mobs[i].Pos,shot.Pos)<51) Strike(Mobs[i],9,"bomb",shot.Pos);
                    Burst(shot.Pos,0xff9f4e,44,1.8f); Shake=9; Play?.Invoke(Sound.Boom);
                }
                continue;
            }
            if(!map.Fits(shot.Pos,1))
            {
                if(shot.Kind=="fire" && !shot.Hostile) Ignite?.Invoke(shot.Pos+Dir(shot.Velocity)*2);
                shot.Life=0; continue;
            }
            if(shot.Hostile)
            {
                if(Vector2.Distance(P.Pos,shot.Pos)<9)
                {
                    if(P.Bag.Has("mirror") && P.Swing==0 && Vector2.Dot(P.Face,Dir(shot.Pos-P.Pos))>.45f) Burst(shot.Pos,0x88ccff,6);
                    else Damage(shot.Power,shot.Pos);
                    shot.Life=0;
                }
                continue;
            }
            for(int i=Mobs.Count-1;i>=0;i--)
            {
                Mob m=Mobs[i];
                if(m.Hp<=0 || Vector2.Distance(m.Pos,shot.Pos)>(m.Boss?17:11)) continue;
                if(shot.Kind=="hook")
                {
                    Vector2 d=m.Pos-P.Pos;
                    P.Pos=map.Move(P.Pos,Dir(d)*Max(0,d.Length()-17));
                    P.Invuln=Math.Max(18,P.Invuln);
                }
                Strike(m,shot.Power,shot.Kind,P.Pos); shot.Life=0; break;
            }
        }
        Mobs.RemoveAll(m=>m.Hp<=0);
        Shots.RemoveAll(s=>s.Life<=0);
        for(int i=Sparks.Count-1;i>=0;i--)
        {
            Spark s=Sparks[i]; s.P+=s.V; s.V*=.92f; s.V.Y+=.035f; s.Life--;
            if(s.Life<=0) Sparks.RemoveAt(i); else Sparks[i]=s;
        }
        if(map[(int)P.Pos.X>>4,(int)P.Pos.Y>>4]=='!' && Clock%100<44) Damage(2,P.Pos-P.Face);
    }
}
