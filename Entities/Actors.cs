using System.Numerics;
namespace RandoQuest;

sealed class Hero
{
    public const int RollLength=22, SwingLength=15;
    public Vector2 Pos,Face=Vector2.UnitY,RollDir,SlashDir,Velocity,Impulse;
    public int Hp,Invuln,Swing,Recovery,Cooldown,Roll,Rest,Stride,Kills,Salves;
    public int Hurt,Fall,Buffer,RollBuffer,Cast,Reveal,Glide,Pull;
    public float Step;
    public bool Backhand,Countercut,Slipped;
    public int Follow,Opening,Radiance;
    public int RollFrame=>RollLength-Roll;
    public int Reach=>Bag.Has("hilt")?32:26;
    public int Sweep=>Backhand?-1:1;
    public float Arc=>Bag.Has("hilt")?.88f:.48f;
    public Vector2 Landing,Origin,Anchor;
    public bool Airborne=>Glide>0 || Pull>0;
    public bool Dodging=>RollFrame is >=3 and <=15;
    public bool Slashing=>Swing is >=5 and <=11;
    public float BladeAngle=>MathF.Atan2(SlashDir.Y,SlashDir.X)+Sweep*(Swing switch
    {
        >11=>-3*Arc+(Swing-12)*.19f,
        >=5=>(8-Swing)*Arc,
        _=>3*Arc+(5-Swing)*.08f
    });
    public void Arrive(Vector2 position)
    {
        Pos=Origin=position;
        Carry=Landed=Backhand=Countercut=Slipped=false;
        Follow=Opening=Radiance=0;
        Invuln=75;
        Swing=Recovery=Roll=Stride=Hurt=Fall=Buffer=RollBuffer=Cast=Glide=Pull=0;
        Step=0;
        Velocity=Impulse=Vector2.Zero;
    }
    public bool Revive,Carry,Landed;
    public string Active="bow";
    public Bag Bag=new();
    public void Heal()
    {
        Hp=Bag.MaxHp; Revive=Bag.Has("charm"); Salves=Bag["salve"];
    }
    public void Pickup(string id)
    {
        Bag.Add(id,id=="copper"?6:1);
        switch(id)
        {
            case "heart": Hp=Bag.MaxHp;break;
            case "nectar": Salves=Bag["salve"]; Hp=Bag.MaxHp; Bag.Add("copper",2); break;
            case "fruit": Hp=Math.Min(Bag.MaxHp,Hp+4); Bag.Add("copper",2);break;
            case "salve": Salves++;break;
            case "charm": Revive=true;break;
        }
    }
}

enum Intent { Patrol, Notice, Hunt, Windup, Attack, Recover }

sealed class Mob(int id, Vector2 pos,int offset)
{
    public readonly Species Type=Catalog.Foes[id];
    public int Id=>Type.Id;
    public bool Boss=>Id>=17;
    public int Hp=Catalog.Foes[id].Hp, MaxHp=Catalog.Foes[id].Hp, Clock=offset, Hit, Stun, Tell, Ward, Retreats;
    public Vector2 Pos=pos, Aim, Face=Vector2.UnitY,Velocity,Impulse;
    public float Radius=>Boss?11:Id==16?3.5f:Id is 2 or 6 or 13?7:5.5f;
    public float HurtRadius=>Radius+(Boss?4:2);
    public float Mass=>Boss?6:Id is 2 or 6 or 13?2:Id is 1 or 5 or 16?.65f:1;
    public int Flinch,Timer,Alert,Post=-1,Surround,Bound,Chill;
    public Intent State;
    public readonly Vector2 Home=pos;
    public bool Exposed=>Ward is >0 and <=52;
    public Vector2 Core {get;set;}
    public bool Charging=>Id is 2 or 7 or 13 or 18 or 23 or 25 or 27;
    public bool Hidden=>Stun<=0 && (Id==8 && Clock%150<62 || Id==20 && Clock%210<90);
}

sealed class Bolt(Vector2 pos,Vector2 velocity,int life,int power,string kind,bool hostile)
{
    public Vector2 Pos=pos, Velocity=velocity;
    public int Life=life, Power=power;
    public string Kind=kind;
    public bool Hostile=hostile;
    public Vector2? Target {get;set;}
}

struct Spark(Vector2 position,Vector2 velocity,int life,int color)
{
    public Vector2 P=position,V=velocity;
    public int Life=life,C=color;
}
