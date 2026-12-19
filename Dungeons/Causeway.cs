using System.Numerics;
namespace RandoQuest;

record Causeway(string Name,int X,int Y,string Drive,string Alternate,char Return,int U,int V)
{
    public static readonly Causeway[] Plans=Catalog.Rows("causeways").Select(a=>
        new Causeway(a[0],int.Parse(a[1]),int.Parse(a[2]),a[3],a[4],a[5][0],int.Parse(a[6]),int.Parse(a[7]))).ToArray();
    public int Inward=>Math.Sign(13-X);
    public int Lip=>X+4*Inward;
    public int HomeX=>X-Inward;
    public int HomeY=>Y+Math.Sign(7-Y);
    public Vector2 Landing=>Terrain.Point(X+Inward,Y);
    public Vector2 Release=>Terrain.Point(Lip,Y);
    public Vector2[] Stations=>Drive switch
    {
        "pin"=>new[]{Release},
        "twin"=>new[]{Terrain.Point(Lip,Y-1),Terrain.Point(Lip,Y+1)},
        _=>new[]{Terrain.Point(26-Lip,14-Y),Release}
    };
    public string Instruction=>Drive switch
    {
        "run"=>"RACE FROM THE GOLD PEDAL TO THE WINCH",
        "strike"=>"SLASH THE GOLD GONG, THEN THE WINCH",
        "twin"=>"STAND ON EACH PEDAL AND SHOOT ITS PIN",
        _=>"STAND ON THE PEDAL AND SHOOT ACROSS THE GAP"
    };
    public void Build(Terrain t)
    {
        for(int i=-2;i<=3;i++)
        for(int j=-2;j<=2;j++)
            t[X+i*Inward,Y+j]=Math.Abs(i)<=1 && Math.Abs(j)<=1?'.':'a';
        if(Alternate=="wind")
            for(int j=2;j<=3;j++)t[X+Inward*j,Y]='j';
        for(int y=Math.Min(Y-1,7);y<=Math.Max(Y+1,7);y++)
            for(int x=Math.Min(Lip,13);x<=Math.Max(Lip,13);x++)t[x,y]=',';
        if(Drive is "run" or "strike")
        {
            int u=26-Lip,v=14-Y;
            for(int y=Math.Min(v,7);y<=Math.Max(v,7);y++)t[u,y]=',';
            for(int x=11;x<=15;x++)t[x,7]=',';
        }
    }
    public void Lower(Terrain t)
    {
        for(int j=2;j<=3;j++)t[X+Inward*j,Y]='=';
    }
}

sealed partial class Trial
{
    public readonly Causeway? Bridge;
    public bool Shooting=>Bridge?.Drive is "pin" or "twin";
    public Vector2 Pin(int j)=>new(Bridge!.Landing.X,Points[j].Y);
    public bool Armed;
    bool DriveBridge(Battle fight)
    {
        var bridge=Bridge!;
        var p=fight.P;
        bool Near(Vector2 v,int reach)=>Vector2.Distance(p.Pos,v)<=reach;
        if(Timer>0 && --Timer==0){Progress=0;Lamps[0]=0;fight.Play?.Invoke(Sound.Denied);}
        bool bypass=bridge.Alternate switch
        {
            "bomb"=>fight.Blasts.Any(v=>Vector2.Distance(v,bridge.Release)<37 && fight.Map.Clear(v,bridge.Release)),
            "wind"=>p.Landed && Vector2.Distance(p.Pos,Terrain.Point(bridge.X,bridge.Y))<35,
            "hook"=>p.Landed && Near(bridge.Landing,9),
            "fire" or "frost" or "prism"=>fight.Shots.Any(b=>b.Kind==bridge.Alternate && !b.Hostile && Vector2.Distance(b.Pos,bridge.Landing)<14),
            _=>fight.Used==bridge.Alternate && Near(bridge.Release,24)
        };
        bool advance=false;
        if(!bypass)
        {
            var next=Points[Progress];
            Armed=Near(next,13);
            if(Shooting && Armed)
            {
                var bolt=fight.Shots.Find(b=>b.Kind=="bow" && Vector2.Distance(b.Pos,Pin(Progress))<10);
                if(bolt!=null){fight.Shots.Remove(bolt);advance=true;}
            }
            if(bridge.Drive=="strike" && Near(next,24) && p.Slashing && fight.Map.Clear(p.Pos,next))
            {
                Vector2 v=next-p.Pos;
                advance=v.Length()<9 || Vector2.Dot(Battle.Dir(v),Battle.Angle(p.BladeAngle))>.86f;
            }
            if(bridge.Drive=="run" && Armed)advance=true;
            if(!advance)return false;
            Lamps[Progress]=1;
            fight.Burst(next,0xffd164,8);
            fight.Play?.Invoke(Sound.Bell);
            if(++Progress<Points.Length)
            {
                if(!Shooting)Timer=bridge.Drive=="strike"?230:158;
                Armed=false;
                return false;
            }
        }
        Done=true;
        bridge.Lower(fight.Map);
        fight.Burst(Vector2.Lerp(bridge.Release,bridge.Landing,.5f),0xf0af6b,18);
        fight.Play?.Invoke(Sound.Chain);
        return true;
    }
}
