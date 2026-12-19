using System.Numerics;
namespace RandoQuest;

sealed class Hero
{
    public Vector2 Pos,Face=Vector2.UnitY,DashDir,SlashDir;
    public int Hp,Invuln,Swing,Recovery,Cooldown,Dash,Rest,Stride,Kills,Salves;
    public bool Revive;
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

sealed class Mob(int id, Vector2 pos,int offset)
{
    public readonly Species Type=Catalog.Foes[id];
    public int Id=>Type.Id;
    public bool Boss=>Id>=17;
    public int Hp=Catalog.Foes[id].Hp, MaxHp=Catalog.Foes[id].Hp, Clock=offset, Hit, Stun, Tell, Ward, Retreats;
    public Vector2 Pos=pos, Aim, Face=Vector2.UnitY;
    public bool Hidden=>Stun<=0 && (Id==8 && Clock%150<62 || Id==20 && Clock%210<90);
}

sealed class Bolt(Vector2 pos,Vector2 velocity,int life,int power,string kind,bool hostile)
{
    public Vector2 Pos=pos, Velocity=velocity;
    public int Life=life, Power=power;
    public string Kind=kind;
    public bool Hostile=hostile;
}

struct Spark(Vector2 position,Vector2 velocity,int life,int color)
{
    public Vector2 P=position,V=velocity;
    public int Life=life,C=color;
}
