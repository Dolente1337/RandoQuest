using System.Numerics;
using static RandoQuest.Input;
namespace RandoQuest;

static partial class Checks
{
    public static void Physics()
    {
        Paths(new Atlas(new()));
        ChamberChecks();
        Portraits();
        Mechanics();
        Timing();
        Telegraphs();
        Combinations();
        Crossings();
    }
    static void Combinations()
    {
        var t=new Terrain(27,15);Array.Fill(t.Cells,'.');
        Hero p=new(){Face=Vector2.UnitX};
        p.Arrive(Terrain.Point(10,7));p.Heal();
        foreach(var tool in Atlas.Tools)p.Pickup(tool);
        p.Pickup("bow");
        var fight=new Battle(p,t,1);
        void Use(string item)
        {
            for(int i=0;i<80 && (p.Cooldown>0 || fight.Stop>0);i++)fight.Tick(new());
            p.Active=item;fight.Tick(Key(X));
            Expect(fight.Used==item,"Could not combine "+item);
        }
        Use("bomb");Use("bow");
        for(int i=0;i<8 && fight.Blasts.Count==0;i++)fight.Tick(new());
        Expect(fight.Blasts.Count==1 && fight.Clock<30,"Shooting the fuse");
        Use("bomb");
        Vector2 origin=fight.Shots.Single().Pos;
        t[14,7]='#';
        Use("wind");
        for(int i=0;i<28 && fight.Blasts.Count==0;i++)fight.Tick(new());
        Expect(fight.Blasts.Count==1 && fight.Blasts[0].X>origin.X+12 && fight.Blasts[0].X<=220,"Bomb launch against cover");
        t[14,7]='.';
        while(p.Glide>0 || p.Cooldown>0)fight.Tick(new());
        fight.Shots.Add(new(p.Pos+new Vector2(26,0),-Vector2.UnitX,50,2,"ember",true));
        Use("lantern");Expect(p.Radiance>0 && fight.Shots.Count==0,"Lantern did not catch a shot");
        Use("bow");
        Expect(p.Radiance==0 && fight.Shots.Single().Power==7,"No stored light in bow");
        fight.Shots.Clear();
        var target=fight.Spawn(13,p.Pos+new Vector2(27,0));
        target.Stun=150;target.Hp=target.MaxHp=55;
        Use("vine");int hp=target.Hp;
        Expect(target.Bound>0,"Vines failed to bind");
        Use("fire");for(int i=0;i<16;i++)fight.Tick(new());
        Expect(target.Hp<=hp-9 && target.Bound==0,"Ember failed to ignite vines");
        target.Pos=p.Pos+new Vector2(25,0);target.Impulse=Vector2.Zero;
        Use("frost");for(int i=0;i<12;i++)fight.Tick(new());
        Expect(target.Chill>0,"Frost failed to chill");
        hp=target.Hp;Use("fist");
        Expect(target.Hp<=hp-10 && target.Chill==0,"Gauntlets failed to shatter frost");
        Console.WriteLine("Aimed fuse shots, wind launch, stored light, ignition and ice shattering OK.");
    }
    static void Telegraphs()
    {
        Terrain t=new(27,15);Array.Fill(t.Cells,'.');
        Hero p=new();p.Heal();
        p.Arrive(Terrain.Point(15,7));
        Battle fight=new(p,t,1);
        var knight=fight.Spawn(13,Terrain.Point(10,7));
        for(int i=0;i<27 && knight.Tell==0;i++)fight.Tick(new());
        Expect(knight.Tell>12 && knight.State==Intent.Windup,"No charge warning");
        while(knight.Tell>10)fight.Tick(new());
        p.Pos=Terrain.Point(14,5);
        t[13,7]='p';
        for(int i=0;i<32 && knight.Stun==0;i++)fight.Tick(new());
        Expect(knight.Stun>0 && knight.Aim.X>.98f && knight.Pos.X<208,"Baited charge should hit the pillar");
        t[13,7]='.';
        fight=new(p,t,1);
        var guardian=fight.Spawn(26,Terrain.Point(7,7));
        guardian.Ward=87;guardian.Retreats=2;guardian.Aim=Vector2.UnitX;
        fight.Tick(new());
        Expect(fight.Shots.Count==11 && fight.Shots.All(b=>Battle.Dir(b.Velocity).X<.99f),"Second ward safe lane");
        Console.WriteLine("Charge lock, wall stagger and second ward opening OK.");
    }
    static void Timing()
    {
        Terrain t=new(27,15);Array.Fill(t.Cells,'.');
        Hero p=new();p.Heal();
        Vector2 start=Terrain.Point(9,8);
        p.Arrive(start);p.Invuln=0;
        Battle fight=new(p,t,1);
        for(int i=0;i<Hero.RollLength;i++)
        {
            fight.Tick(i==0?new(){Held={D},Pressed={E}}:new());
            Expect(p.RollFrame==i && p.Dodging==(i>=3 && i<=15),"Roll timing "+i);
            if(i==4)fight.Damage(3,p.Pos+Vector2.UnitX);
        }
        Expect(p.Slipped && p.Opening>0 && p.Hp==p.Bag.MaxHp,"Missing clean dodge");
        var victim=fight.Spawn(13,p.Pos+new Vector2(26,0));victim.Stun=60;
        fight.Tick(Key(Space));
        for(int i=0;i<11 && fight.Stop==0;i++)fight.Tick(new());
        Expect(p.Countercut && fight.Stop==5 && victim.Hp<victim.MaxHp,"Countercut");
        p.Arrive(start);p.Bag.Add("hilt");
        fight=new(p,t,1);
        var seed=fight.Spawn(16,start+Battle.Angle(.44f)*32);seed.Stun=50;
        fight.Tick(new(){Pressed={Space},Held={D}});
        for(int i=0;i<11;i++)fight.Tick(new());
        Expect(seed.Hp<seed.MaxHp,"Skipped target between sword samples");
        p.Arrive(start);fight=new(p,t,1);
        for(int i=0;i<4;i++)fight.Tick(Key(D));
        float speed=p.Velocity.X;
        fight.Tick(Key(A));
        Expect(speed>1.7f && p.Velocity.X<-.9f,"Turn response");
        fight.Tick(new());fight.Tick(new());
        Expect(p.Velocity==Vector2.Zero,"Trailing movement");
        t[10,8]='#';
        p.Arrive(new(155,129));
        for(int i=0;i<19;i++){fight.Tick(Key(D));Expect(t.Fits(p.Pos),"Corner penetration");}
        Expect(p.Pos.X>164 && p.Pos.Y<=123.1f,"Corner catch");
        Console.WriteLine("All 22 roll frames, countercut, extended arc, pivot, braking and corner assist OK.");
    }
    static void Mechanics()
    {
        var t=new Terrain(27,15);
        Array.Fill(t.Cells,'.');
        for(int y=0;y<t.H;y++)t[17,y]='#';
        t[13,6]='#';
        Vector2 start=Terrain.Point(12,6);
        Vector2 slide=t.Move(start,new(13,28));
        Expect(slide.Y>start.Y+25 && slide.X>start.X+5 && t.Fits(slide),"Rounded corner");
        Expect(t.Fits(new(211,115))==false && !t.Clear(new(180,88),new(390,88)),"Solid wall");
        var p=new Hero();
        p.Bag.Add("bow");p.Heal();
        p.Arrive(Terrain.Point(15,9));p.Invuln=0;
        var fight=new Battle(p,t,1);
        fight.Tick(new(){Held={D,Up,Space}});
        Expect(p.Pos.X>248 && p.SlashDir==-Vector2.UnitY && !p.Slashing,"Independent aim and windup");
        var m=fight.Spawn(13,p.Pos-new Vector2(0,21));m.Stun=100;
        for(int i=0;i<3;i++)fight.Tick(new());
        Expect(m.Hp==m.MaxHp,"Early sword damage");
        for(int i=0;i<5;i++)fight.Tick(new());
        Expect(m.Hp<m.MaxHp && fight.Stop>0,"Active frames and hitstop");
        int health=m.Hp;
        Vector2 old=m.Pos;
        fight.Tick(new());
        Expect(fight.Frozen && m.Pos==old,"Hitstop failed");
        while(p.Recovery>3)fight.Tick(new());
        Expect(m.Hp==health && m.Pos.Y<old.Y,"Repeated hit or no recoil");
        fight.Tick(Key(Space));fight.Tick(new());fight.Tick(new());
        Expect(p.Swing==Hero.SwingLength,"Short attack buffer");
        while(p.Recovery>0)fight.Tick(new());
        fight.Tick(new(){Held={Right},Pressed={Shift}});
        Expect(!p.Dodging && p.Roll>0,"Instant roll immunity");
        for(int i=0;i<4;i++)fight.Tick(new());
        Expect(p.Dodging,"No dodge window");
        fight.Damage(3,p.Pos);
        Expect(p.Hp==p.Bag.MaxHp,"Roll took damage");
        for(int i=0;i<19;i++)fight.Tick(Key(Shift));
        Expect(p.Roll==0 && p.Rest>0 && p.Pos.X<=267 && t.Fits(p.Pos),"Repeated roll or wall tunneling");
        fight.Damage(3,p.Pos);
        Expect(p.Hurt>0 && p.Hp<p.Bag.MaxHp,"Recovery immunity");
        var arena=new Terrain(27,15);Array.Fill(arena.Cells,'.');
        p.Arrive(Terrain.Point(10,7));p.Heal();
        fight=new(p,arena,1);
        for(int y=4;y<11;y++)arena[11,y]='#';
        var a=fight.Spawn(6,Terrain.Point(14,7));
        var b=fight.Spawn(16,a.Pos);
        fight.Tick(new());
        Expect(Vector2.Distance(a.Pos,b.Pos)>=a.Radius+b.Radius-.02f,"Stacked enemies");
        b.Alert=260;
        for(int i=0;i<550;i++)
        {
            fight.Tick(new());
            Expect(arena.Fits(a.Pos,a.Radius,Travel.Enemy) && arena.Fits(b.Pos,b.Radius,Travel.Enemy),"Enemy wall penetration");
        }
        Expect(b.Pos.X<176 || a.Pos.X<176,"No path around wall");
        p.Arrive(Terrain.Point(9,7));p.Heal();
        fight=new(p,arena,1);
        var target=fight.Spawn(2,Terrain.Point(13,7));target.Stun=100;
        fight.Shots.Add(new(p.Pos,new(92,0),2,8,"bow",false));
        fight.Tick(new());
        Expect(fight.Shots.Count==0 && target.Hp==target.MaxHp,"Fast arrow through cover");
        p.Arrive(Terrain.Point(9,7));
        p.Cooldown=0;
        fight=new(p,arena,1);
        fight.Tick(Key(Space));
        while(p.Recovery>1)
        {
            fight.Tick(Key(X));
            Expect(fight.Used=="","Item interrupted sword recovery");
        }
        fight.Tick(new(){Pressed={X,Space}});
        Expect(p.Swing==0 && p.Cast==9 && p.Cooldown==34 && fight.Used=="bow","Bow cooldown or simultaneous attack");
        for(int i=0;i<8;i++)
        {
            fight.Tick(Key(Space));
            Expect(p.Swing==0,"Sword interrupted item animation");
        }
        fight.Tick(Key(Space));
        Expect(p.Swing==Hero.SwingLength && p.Cooldown>0,"Bow reload blocked sword after cast");
        var boss=fight.Spawn(18,Terrain.Point(19,7));boss.Ward=132;
        fight.Shots.Add(new(boss.Pos,Vector2.UnitY,10,3,"bow",false));
        fight.Tick(new());
        Expect(boss.Ward>0 && boss.Hp==boss.MaxHp,"Ward ignored");
        boss.Ward=51;boss.Core=Vector2.UnitY;
        fight.Shots.Add(new(boss.Pos,Vector2.UnitY,10,3,"bow",false));fight.Tick(new());
        Expect(boss.Ward>0 && boss.Hp==boss.MaxHp,"Hit through armored side");
        boss.Core=-Vector2.UnitY;
        fight.Shots.Add(new(boss.Pos,Vector2.UnitY,10,3,"bow",false));fight.Tick(new());
        Expect(boss.Ward==0 && boss.Stun>0 && boss.Hp<boss.MaxHp,"Missed recovery window");
        Console.WriteLine("Motion, roll, aim, hitstop, separation, cover, pursuit and guardian counters OK.");
    }
    static void Crossings()
    {
        string temp=Directory.CreateTempSubdirectory("rq-routes-").FullName;
        try
        {
            var game=new Game(new Store(temp));game.Start(new(),intro:false);
            var s=game.Live!;
            var p=s.Hero;
            int attempts=0,paths=0;
            foreach(var room in s.World.Rooms.Values)
            foreach(var path in Builder.Build(room).Paths)
            {
                paths++;
                foreach(var test in path.Spans)
                foreach(string tool in test.Shape.Choices)
                {
                    p.Bag=s.Data.Pack=s.Run.Start.Copy();
                    p.Pickup(tool);p.Heal();
                    if(!room.Outside)p.Bag.Add(room.Flag);
                    s.Data.Paths.Clear();
                    s.Enter(room.Id,"",path.Approach);
                    s.Battle.Mobs.Clear();
                    var route=s.Land.Route(path.Site)!;
                    int index=path.Spans.IndexOf(test);
                    for(int i=0;i<index;i++)
                        foreach(var cell in route.Spans[i].Tiles)s.Land.Tiles[(int)cell.X>>4,(int)cell.Y>>4]='.';
                    var span=route.Spans[index];
                    p.Arrive(span.Start);p.Face=span.Direction;
                    string label=room.Id+" "+span.Shape.Tools+" via "+tool;
                    Expect(s.Land.Tiles.Fits(p.Pos),label+" start");
                    if(tool!="tide")
                    {
                        Expect(!span.Open(s.Land.Tiles),label+" opened on pickup");
                        p.Active=tool;p.Cooldown=0;
                        game.Tick(Key(X));
                        if(tool=="bomb")Expect(!span.Open(s.Land.Tiles) && s.Battle.Shots.Any(b=>b.Kind=="bomb"),label+" fuse");
                        for(int i=0;i<60;i++)game.Tick(new());
                    }
                    Expect(span.Open(s.Land.Tiles),label+" still blocked");
                    if(tool=="hook" || tool=="wind")Expect(Vector2.Distance(p.Pos,span.End)<2,label+" landing");
                    else
                    {
                        int key=span.Direction.X>0?Right:span.Direction.X<0?Left:span.Direction.Y>0?Down:Up;
                        for(int i=0;i<85 && Vector2.Distance(p.Pos,span.End)>3;i++)game.Tick(Key(key));
                        Expect(Vector2.Distance(p.Pos,span.End)<4,label+" walking route");
                    }
                    if(tool!="tide")
                    {
                        s.Enter(room.Id,"",span.End);
                        Expect(s.Land.Route(path.Site)!.Spans[index].Open(s.Land.Tiles),label+" reset");
                    }
                    attempts++;
                }
            }
            Console.WriteLine($"{attempts} tool alternatives exercised across {paths} physical approaches.");
        }
        finally{Directory.Delete(temp,true);}
    }
}
