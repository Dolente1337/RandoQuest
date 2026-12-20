using System.Numerics;
using static System.MathF;
namespace RandoQuest;

enum Sound { Step, Slash, Bow, Hit, Hurt, Bell, Collect, Open, Boom, Die, Roll, Select, Win, Cast, Boss, Denied,
    Land, Splash, Clang, Chain, Stone, Leaves, Chest, Fuse, Fall, Warn, Treasure, Door, Road, Hoist, Passage, Speech }
sealed partial class Battle(Hero hero, Terrain map,int difficulty)
{
    public readonly List<Mob> Mobs=new();
    public readonly List<Bolt> Shots=new();
    public readonly List<Spark> Sparks=new();
    public readonly Hero P=hero;
    public Action<Sound>? Play;
    public Func<string,Vector2,bool>? Field;
    public Crossing[] Spans=Array.Empty<Crossing>();
    public readonly List<Vector2> Blasts=new();
    public string Used="";
    public int Shake,Flash,Clock,Stop,DefeatedPosts;
    public bool Trail;
    public Terrain Map=>map;
    public bool Frozen {get;private set;}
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
        m.Surround=Mobs.Count%2==0?1:-1;
        m.Pos=map.Safe(pos,m.Radius,Travel.Enemy);
        if(m.Boss) m.Hp=m.MaxHp=m.Hp*(Difficulty+3)/3;
        Mobs.Add(m);
        return m;
    }
    void Slip()
    {
        if(P.Slipped || P.RollFrame>8)return;
        P.Slipped=true;P.Opening=40;
        Burst(P.Pos,0x9affef,9,.65f);
        Play?.Invoke(Sound.Bell);
    }
    public void Damage(int amount,Vector2 from)
    {
        if(P.Invuln>0 || P.Hp<=0 || P.Airborne)return;
        if(P.Dodging){Slip();return;}
        P.Hp-=Math.Max(1,amount+(Difficulty-1)-P.Bag["mail"]);
        P.Invuln=54+P.Bag["ring"]*14;
        P.Impulse=(P.Pos==from?-P.Face:Dir(P.Pos-from))*3.2f;
        P.Follow=P.Opening=0;
        P.Swing=P.Roll=P.Cast=0;
        P.Hurt=9;Stop=4;
        Shake=6; Flash=8;
        Play?.Invoke(Sound.Hurt);
        Burst(P.Pos,0xff5476,15);
        if(P.Hp<=0 && P.Revive) { P.Revive=false; P.Hp=(P.Bag.MaxHp+1)/2; P.Invuln=120; Burst(P.Pos,0xffde6d,22); }
    }
    public string Counter(Mob m)
    {
        if(m.Retreats!=1 || m.Ward==0)return "";
        return m.Id switch
        {
            17=>"bow",19 when P.Bag.Has("tide")=>"tide",27=>"lantern",_=>m.Type.Weak
        };
    }
    void Strike(Mob m,int damage,string kind,Vector2 source)
    {
        if(m.Hp<=0) return;
        bool weak=m.Type.Weak==kind;
        if(m.Ward>0)
        {
            bool counter=m.Exposed && Vector2.Dot(Dir(source-m.Pos),m.Core)>.16f;
            string answer=Counter(m);
            bool broken=answer switch
            {
                ""=>counter || weak && kind!="blade",
                "tide"=>counter || kind=="hook",
                "lens"=>P.Reveal>0 || kind=="lens",
                "bow"=>kind is "bow" or "fire",
                _=>kind==answer
            };
            if(!broken)
            {
                if(m.Hit==0){Burst(m.Pos,0x83ddff,5);Play?.Invoke(Sound.Clang);}
                m.Hit=3;
                return;
            }
            m.Ward=m.Tell=0;
            m.Stun=42;m.Velocity=Vector2.Zero;
            Stop=5;Shake=6;Burst(m.Pos,0xffd784,20);
            Play?.Invoke(Sound.Bell);
        }
        if(m.Stun>0 && m.Charging && !m.Boss && kind=="blade")damage+=2;
        if(m.Bound>0 && kind=="fire" || m.Chill>0 && kind is "fist" or "bomb")
        {
            damage+=4;
            Burst(m.Pos,m.Bound>0?0xff994a:0xb8fcff,16,1.3f);
            Play?.Invoke(m.Bound>0?Sound.Leaves:Sound.Clang);
            m.Bound=m.Chill=0;Shake=5;
        }
        if(!m.Boss && kind=="vine")m.Bound=120;
        if(!m.Boss && kind=="frost")m.Chill=110;
        if(!weak && m.Hidden && P.Reveal==0) damage=1;
        if(m.Stun==0 && (m.Id==6 || m.Id==13 || m.Id==22) && !weak && Vector2.Dot(m.Face,Dir(source-m.Pos))>.25f && m.Tell==0) damage=(damage+1)/2;
        if(weak) damage+=m.Boss?4:3;
        if(kind is "vine" or "lens" or "bell" or "frost") m.Stun=Math.Max(m.Stun,m.Boss?(weak?25:5):76);
        m.Hp-=damage;
        if(m.Boss && m.Retreats<2 && m.Hp*3<=m.MaxHp*(2-m.Retreats))
        {
            m.Hp=m.MaxHp*(2-m.Retreats)/3;
            m.Retreats++;
            m.Ward=132;
            m.Stun=0;
            m.Tell=0;
            m.Aim=Dir(P.Pos-m.Pos);
            Play?.Invoke(Sound.Boss);
        }
        m.Hit=7;
        m.Alert=190;
        float force=kind switch{"bomb"=>5,"fist"=>4.6f,"bow"=>1.25f,"blade"=>2.6f,"wind"=>3.1f,_=>1.6f};
        if(kind=="blade" && P.Countercut)force=4.4f;
        if(kind!="hook")m.Impulse=(m.Pos==source?P.Face:Dir(m.Pos-source))*force/m.Mass;
        if(!m.Boss && (force>=2 || weak))
        {
            m.Flinch=(int)(7/m.Mass)+1;
            if(weak || force>4 || m.Mass<1.5f)
            {
                m.Tell=0;m.State=Intent.Recover;m.Timer=9;
            }
        }
        if(kind is "blade" or "fist" or "bomb")
        {
            bool heavy=force>4 || m.Boss && weak;
            Stop=Math.Max(Stop,heavy?5:weak || m.Hp<=0?4:m.Mass>1?3:2);
            if(kind=="blade")
            {
                Vector2 v=Dir(m.Pos-source);
                Vector2 impact=m.Pos-v*m.Radius;
                for(int i=-2;i<=2;i++)
                    Sparks.Add(new(impact,v*1.8f+new Vector2(-v.Y,v.X)*i,7+Math.Abs(i),heavy?0xffc257:0xd9fcff));
            }
        }
        if(force>=4)Shake=Math.Max(Shake,5);
        Burst(m.Pos,weak?0xffdc72:0xf9fcff,weak?11:6);
        Play?.Invoke(Sound.Hit);
        if(m.Hp>0) return;
        Burst(m.Pos,m.Type.Color,m.Boss?65:14,1.3f);
        if(m.Post>=0)DefeatedPosts|=1<<m.Post;
        P.Bag.Add("copper",P.Bag.Has("magnet")?3:1);
        if(++P.Kills%5==0 && P.Bag.Has("sap")) P.Hp=Math.Min(P.Hp+1,P.Bag.MaxHp);
        Play?.Invoke(Sound.Fall);
        if(m.Id==4) for(int i=-1;i<=1;i+=2) Spawn(16,map.Move(m.Pos,new(i*12,0)));
        if(m.Boss){ Shake=18; Play?.Invoke(Sound.Win); Shots.RemoveAll(b=>b.Hostile); }
    }
    public void Cycle(int amount)
    {
        if(P.Carry){Play?.Invoke(Sound.Denied);return;}
        var items=P.Bag.Active();
        P.Active=items[(Array.IndexOf(items,P.Active)+items.Length+amount)%items.Length];
        Play?.Invoke(Sound.Select);
    }
    void Use()
    {
        var b=P.Bag;
        if(!b.Has(P.Active) || P.Cooldown>0) return;
        string tool=P.Active;
        if(tool=="bomb" && Shots.Any(b=>b.Kind=="bomb" && b.Life>0))return;
        Used=tool;
        int wait=tool switch{"bow"=>34,"wind"=>34,"fire"=>29,"hook"=>33,"bomb"=>16,"fist"=>27,"vine" or "bell" or "prism"=>36,_=>62};
        P.Cooldown=Math.Max(10,wait-4*b["coil"]);
        var aim=P.Face;
        P.Cast=9;
        var target=Mobs.Where(m=>m.Hp>0 && tool=="bow" && !explicitAim && Vector2.Dot(Dir(m.Pos-P.Pos),P.Face)>.92f && map.Clear(P.Pos,m.Pos))
            .MinBy(m=>Vector2.DistanceSquared(m.Pos,P.Pos));
        if(target!=null) aim=Dir(target.Pos-P.Pos);
        Play?.Invoke(tool switch{"bow"=>Sound.Bow,"hook"=>Sound.Chain,"bell"=>Sound.Bell,"bomb"=>Sound.Step,_=>Sound.Cast});
        switch(tool)
        {
            case "wind":
                LaunchCharge(aim);BeginGlide();break;
            case "hook":
                Crossing? anchor=AimAt("hook");
                if(anchor!=null)aim=Dir(anchor.End-P.Pos);
                Shots.Add(new(P.Pos,aim*6,22,3,"hook",false){Target=anchor?.End});break;
            case "bomb":
                Play?.Invoke(Sound.Fuse);
                Shots.Add(new(map.Move(P.Pos,P.Face*22),Vector2.Zero,36,9,tool,false));break;
            case "lantern":case "fist":case "bell":case "lens":case "vine":
                if(Field?.Invoke(tool,P.Pos)==true && tool=="fist")break;
                if(tool=="lens")P.Reveal=450;
                if(tool=="lantern")CatchLight();
                if(tool=="fist")LaunchCharge(aim);
                int radius=tool switch{"fist"=>44,"lantern"=>48,"bell"=>75,_=>98};
                for(int i=Mobs.Count-1;i>=0;i--)
                    if(Vector2.Distance(Mobs[i].Pos,P.Pos)<radius && map.Clear(P.Pos,Mobs[i].Pos)) Strike(Mobs[i],tool=="fist"?6:2,tool,P.Pos);
                for(float a=0;a<Tau;a+=.15f) Sparks.Add(new(P.Pos,Angle(a)*radius/12,13,Catalog.Get(tool).Color));
                break;
            default:
                int fan=tool=="prism"?2:tool=="frost"?1:0;
                for(int i=-fan;i<=fan;i++)
                {
                    Vector2 dir=Angle(Atan2(aim.Y,aim.X)+i*.28f);
                    int power=tool switch{"bow"=>2+b["quiver"],"fire"=>5,_=>3};
                    if(P.Radiance>0 && tool is "bow" or "prism")power+=tool=="bow"?5:2;
                    float speed=tool switch{"bow"=>5.2f,"fire"=>3.45f,"prism"=>5.7f,_=>4.35f};
                    Shots.Add(new(P.Pos,dir*speed,tool=="fire"?43:55,power,tool,false));
                }
                if(tool is "bow" or "prism")P.Radiance=0;
                break;
        }
    }
    public void Tick(Input input,bool rollConsumed=false)
    {
        if(input.Hit(Act.Attack)) P.Buffer=6;
        if(rollConsumed)P.RollBuffer=0;
        else if(input.Hit(Act.Roll))P.RollBuffer=5;
        Frozen=Stop>0;
        if(Frozen){Stop--;return;}
        Clock++;P.Landed=false;Used="";Blasts.Clear();
        if(Shake>0) Shake--;
        if(Flash>0) Flash--;
        MoveHero(input,!rollConsumed && input.Is(Act.Roll));
        for(int i=Mobs.Count-1;i>=0;i--)
        {
            Mob m=Mobs[i];
            if(m.Hp<=0)continue;
            if(m.Bound>0)m.Bound--;
            if(m.Chill>0)m.Chill--;
            if(m.Impulse.LengthSquared()>.005f)
            {
                m.Pos=map.Move(m.Pos,m.Impulse,m.Radius,Travel.Enemy);
                m.Impulse*=.78f;
            }
            if(m.Flinch>0){m.Flinch--;m.Hit=Math.Max(0,m.Hit-1);continue;}
            Think(m);
        }
        Separate();
        foreach(var shot in Shots.ToArray())
        {
            if(shot.Life--<=0) continue;
            Vector2 previous=shot.Pos;
            if(shot.Kind=="bomb")
            {
                if(shot.Velocity!=Vector2.Zero)
                {
                    shot.Pos=map.Move(previous,shot.Velocity,4);
                    shot.Velocity=Vector2.DistanceSquared(previous,shot.Pos)<1?Vector2.Zero:shot.Velocity*.96f;
                }
                if(shot.Life==0)
                {
                    Blasts.Add(shot.Pos);
                    Field?.Invoke("bomb",shot.Pos);
                    for(int i=Mobs.Count-1;i>=0;i--)
                        if(Vector2.Distance(Mobs[i].Pos,shot.Pos)<51 && map.Clear(shot.Pos,Mobs[i].Pos))
                            Strike(Mobs[i],9,"bomb",shot.Pos);
                    Burst(shot.Pos,0xff9f4e,44,1.8f); Shake=9; Play?.Invoke(Sound.Boom);
                }
                continue;
            }
            shot.Pos+=shot.Velocity;
            if(Impact(shot,previous))continue;
            if(shot.Target is Vector2 ring)
            {
                if(Segment(previous,shot.Pos,ring)<3)
                {
                    Reel(ring,ring);
                    shot.Life=0;
                }
                continue;
            }
            if(shot.Hostile)
            {
                if(!P.Airborne && Segment(previous,shot.Pos,P.Pos)<7)
                {
                    if(P.Dodging){if(P.Invuln==0)Slip();continue;}
                    if(P.Bag.Has("mirror") && P.Swing==0 && Vector2.Dot(P.Face,Dir(previous-P.Pos))>.45f)
                    {
                        Burst(shot.Pos,0x88ccff,6);
                        Play?.Invoke(Sound.Clang);
                    }
                    else Damage(shot.Power,previous);
                    shot.Life=0;
                }
                continue;
            }
            for(int i=Mobs.Count-1;i>=0;i--)
            {
                Mob m=Mobs[i];
                if(m.Hp<=0 || Segment(previous,shot.Pos,m.Pos)>m.HurtRadius+2) continue;
                if(shot.Kind=="hook")
                {
                    Vector2 d=m.Pos-P.Pos;
                    Reel(m.Pos,P.Pos+Dir(d)*Max(0,d.Length()-m.Radius-8));
                }
                Strike(m,shot.Power,shot.Kind,m.Pos-Dir(shot.Velocity)); shot.Life=0; break;
            }
        }
        Mobs.RemoveAll(m=>m.Hp<=0);
        Shots.RemoveAll(s=>s.Life<=0);
        for(int i=Sparks.Count-1;i>=0;i--)
        {
            Spark s=Sparks[i]; s.P+=s.V; s.V*=.92f; s.V.Y+=.035f; s.Life--;
            if(s.Life<=0) Sparks.RemoveAt(i); else Sparks[i]=s;
        }
        if(map.At(P.Pos)=='!' && Clock%100<44) Damage(2,P.Pos-P.Face);
    }
}
