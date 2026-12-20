using System.Numerics;
namespace RandoQuest;

sealed partial class Trial
{
    public readonly int Circuit;
    public readonly List<Vector2> Covers=new();
    public Crossing? Channel {get;private set;}
    public bool Priming=>Covers.Count>0 || Channel!=null;
    public string Tool=>RiverTool=="tide"?"":RiverTool!=""?RiverTool:Shooting?"bow":Circuit switch
    {
        0=>"bow",1 when Priming=>"bomb",2 or 6 when Priming=>Channel!.Shape.Choices[0],
        3 when Priming=>"lens",4 when Priming=>"frost",5=>"fist",7=>"bell",8=>"vine",
        9=>"prism",10 when Priming=>"fire",_=>Requirement(Task)
    };
    static readonly Rule[] wards=Atlas.Vaults.Select(d=>new Rule(d.Need)).ToArray();
    public static bool Possible(Room room,Bag bag)
    {
        string tool=Requirement(room.Task);
        if(room.Task=="current")return bag.Has(Atlas.SecretTool(room.Dungeon,room.Id[^1]));
        if(room.Task=="bridge")
        {
            var b=Causeway.Plans[room.Dungeon];
            return b.Drive=="run" || bag.Has(b.Drive=="strike"?"blade":"bow") || bag.Has(b.Alternate);
        }
        if(tool!="" && tool!="bow" && !bag.Has(tool))return false;
        if(!room.Id.EndsWith(".G") && room.Task!="boss")return true;
        if(room.Dungeon==10 && (!bag.Has("fire") || !bag.Has("prism")))return false;
        return wards[room.Dungeon].Allows(bag);
    }
    public string Hint=>Circuit switch
    {
        0=>"SHOOT THE BELLS. EACH ARROW ALSO TOGGLES ITS NEIGHBORS.",
        1 when Priming=>"BLAST THE TWO STONE CAPS BEFORE STEPPING ON THE PLATES.",
        2 when Priming=>Tool==""?"SWIM THROUGH THE RIP TO TRIP THE SLUICE.":"REEL EAST TO THE RING TO LIFT THE SLUICE.",
        3 when Priming=>"RAISE THE LENS BESIDE EACH WISP TO REVEAL THE TARGETS.",
        4 when Priming=>"COOL BOTH VENTS BEFORE MOVING THE BLOCK.",
        5=>"SLAM THE PLATES WITH THE GAUNTLETS. NEIGHBORS TURN TOO.",
        6 when Priming=>"RIDE THE UPDRAFT EAST TO START THE RACE.",
        7=>"RING THE BELL ON EACH STEP    "+OrderText,
        8=>"WAKE ALL FOUR BUDS WITH THE FLUTE IN 12 SEC   "+(Timer>0?$"{Timer/60f:F1}":""),
        9=>"STRIKE ALL FOUR SUN DISCS WITH REFRACTED LIGHT.",
        10 when Priming=>"THAW THE FROZEN MIRRORS WITH EMBERS.",
        _=>BaseHint
    };
    public void Prepare(Battle fight)
    {
        if(Task=="current")PrepareRiver(fight);
        if(Bridge is {Alternate:"hook" or "wind"} b)
        {
            var span=new Crossing(new(b.Alternate=="wind"?'j':'a',b.Alternate,""),b.Release,b.Landing,
                new[]{Vector2.Lerp(b.Release,b.Landing,1f/3),Vector2.Lerp(b.Release,b.Landing,2f/3)});
            fight.Spans=fight.Spans.Append(span).ToArray();
        }
        if(Circuit is 1 or 3 or 10)
        {
            Covers.Add(Points[0]);Covers.Add(Points[3]);
        }
        if(Circuit==4)
        {
            Covers.Add(Terrain.Point(10,7));Covers.Add(Terrain.Point(16,7));
        }
        if(Circuit is 2 or 6)
        {
            bool boots=Circuit==2 && fight.P.Bag.Has("tide");
            var shape=Circuit==6?new Obstacle('j',"wind",""):boots?new Obstacle('w',"",""):new Obstacle('u',"hook","");
            var tiles=Enumerable.Range(14,3).Select(x=>Terrain.Point(x,7)).ToArray();
            Channel=new(shape,Terrain.Point(13,7),Terrain.Point(17,7),tiles);
            foreach(var pos in tiles)fight.Map[(int)pos.X>>4,7]=shape.Tile;
            fight.Spans=fight.Spans.Append(Channel).ToArray();
        }
    }
    bool HitAt(Battle fight,Vector2 point)
    {
        var shot=fight.Shots.Find(b=>!b.Hostile && b.Kind==Tool && Vector2.DistanceSquared(b.Pos,point)<169);
        if(shot==null)return false;
        fight.Shots.Remove(shot);return true;
    }
    void Prime(Battle fight)
    {
        var p=fight.P;
        if(Channel is Crossing span)
        {
            if(Tool==""?fight.Map.At(p.Pos)!='w' || p.Pos.X<span.End.X-19:
                !p.Landed || Vector2.Distance(p.Pos,span.End)>7 || p.Origin.X>span.Start.X+15)return;
            foreach(var pos in span.Tiles)fight.Map[(int)pos.X>>4,7]='=';
            Channel=null;
            fight.Burst(span.End,0x68eafa,18);fight.Play?.Invoke(Sound.Open);
            return;
        }
        for(int i=Covers.Count-1;i>=0;i--)
        {
            var v=Covers[i];
            bool hit=Circuit switch
            {
                1=>fight.Blasts.Any(b=>Vector2.Distance(b,v)<43 && fight.Map.Clear(b,v)),
                3=>fight.Used=="lens" && Vector2.Distance(p.Pos,v)<38,
                _=>HitAt(fight,v)
            };
            if(!hit)continue;
            Covers.RemoveAt(i);fight.Burst(v,0xf5c27b,14);fight.Play?.Invoke(Sound.Open);
        }
    }
}
