using System.Numerics;
namespace RandoQuest;

sealed partial class Trial
{
    public readonly string Task;
    public Vector2[] Points {get;private set;}
    public readonly int[] Order;
    public readonly int[] Lamps=new int[4];
    public int Progress,Timer,Show=200;
    public Vector2 Block=Terrain.Point(12,7);
    public Vector2 Goal=Terrain.Point(16,7);
    public bool Done,Carried;
    public int Sliding;
    Vector2 destination;
    int last=-1;
    public int Pair=-1,Reveal;
    public int Rune(int i)=>Array.IndexOf(Order,i)%2;
    public bool PairShown(int i)=>Lamps[i]==1 || i==Pair || i==Reveal-1;
    public static string Requirement(string task)=>task switch
    {
        "kindle"=>"lantern","torch"=>"fire","ice"=>"frost","fuse" or "fuselink"=>"bomb","stone"=>"fist","trace" or "focus" or "align"=>"lens","chord"=>"bell","gust"=>"wind",
        "chime"=>"bell","grow"=>"vine","beam"=>"prism","aim" or "relay"=>"bow",_=>""
    };
    public bool Push=>Task is "push" or "stone" or "weights";
    public string OrderText=>string.Join(" ",Order.Select(x=>x+1));
    string BaseHint=>Task switch
    {
        "bridge"=>Bridge!.Instruction+(Timer>0?$"  {Timer/60f:F1}":""),
        "kindle"=>"LIGHT BOTH BRAZIERS WITH THE LANTERN BEFORE THE FIRST FADES",
        "current"=>RiverTool=="tide"?"WADE ACROSS EACH CURRENT TOWARD THE CENTER":
            "CROSS FROM BOTH BANKS TO THE CENTER WITH "+Catalog.Name(RiverTool),
        "relay"=>"STAND ON 1 AND SHOOT 2, 3, 4 IN ORDER.",
        "pairs"=>"FLIP RUNES WITH {Roll}. MATCH BOTH PAIRS.",
        "step"=>"STEP IN ORDER   "+OrderText,
        "aim"=>"SHOOT ALL TARGETS WITH YOUR BOW  [{Use}]",
        "race"=>"TOUCH EVERY PLATE IN 8 SEC   "+(Timer>0?$"{Timer/60f:F1}":""),
        "push"=>"STAND BEHIND STONE. {Roll} PUSHES. {Hint} RESETS.",
        "stone"=>Carried?"FACE THE PLATE AND SET THE STONE DOWN  [{Use}]":"LIFT THE STONE WITH THE GAUNTLETS  [{Use}]",
        "flip"=>"{Roll} TOGGLES NEIGHBORS TOO. LIGHT ALL FOUR.",
        "fuse"=>"BOMB EACH CRACK  [{Use}]",
        "weights"=>"PUSH THE STONE ONTO ITS PLATE. STAND ON THE OTHER.",
        _ when Fixture=>FixtureHint,
        "ice"=>"HIT EVERY FLAME WITH THE FROST NEEDLE  [{Use}]",
        "gust"=>"GLIDE OVER EACH PLATE WITH THE CLOAK  [{Use}]",
        "chime"=>"SOUND THE DUSK BELL WITH {Use}  "+OrderText,
        "grow"=>"PLAY THE ROOT FLUTE WITH {Use}  "+OrderText,
        "beam"=>"{Roll} ROTATES. AIM INWARD AND FIRE THE SUN PRISM AT THE CENTER.",
        "torch"=>"LIGHT THE TORCHES WITH THE EMBER WAND  [{Use}]",
        _=>""
    };
    public Trial(Room room)
    {
        Task=room.Task;
        Circuit=room.Id.EndsWith(".G")?room.Dungeon:-1;
        var rng=new Dice(room.Id+" puzzle");
        Points=new[]{Terrain.Point(7,5),Terrain.Point(10,9),Terrain.Point(16,9),Terrain.Point(19,5)};
        if(Task=="current")
        {
            RiverTool=Atlas.SecretTool(room.Dungeon,room.Id[^1]);
            Points=new[]{Terrain.Point(9,7),Terrain.Point(17,7)};
        }
        else if(Task=="kindle")Points=new[]{Terrain.Point(8,6),Terrain.Point(18,9)};
        else if(Task=="bridge")
        {
            Bridge=Causeway.Plans[room.Dungeon];
            Points=Bridge.Stations;
        }
        else if(Task=="relay")
        {
            Points=room.Id=="d10.K"?
                new[]{Terrain.Point(13,8),Terrain.Point(9,8),Terrain.Point(13,5),Terrain.Point(17,8)}:
                new[]{Terrain.Point(13,7),Terrain.Point(8,7),Terrain.Point(13,10),Terrain.Point(18,7)};
            Lamps[0]=1;
            Progress=1;
        }
        else
        {
            Vector2[] Place(params (int x,int y)[] points)=>points.Select(v=>Terrain.Point(v.x,v.y)).ToArray();
            Points=Task switch
            {
                "gust"=>Place((8,5),(11,9),(15,9),(18,5)),
                "fuse"=>Place((7,6),(10,10),(17,4),(20,8)),
                "beam"=>Place((8,5),(8,9),(18,9),(18,5)),
                "grow"=>Place((9,9),(11,6),(15,6),(17,9)),
                "chime"=>Place((7,7),(11,4),(15,10),(19,7)),
                "ice"=>Place((9,5),(11,9),(17,5),(15,9)),
                "torch"=>Place((8,8),(11,5),(15,5),(18,8)),
                "veil"=>Place((8,9),(11,5),(15,9),(18,5)),
                "race" when room.Dungeon==6=>Place((7,7),(13,10),(19,7),(13,5)),
                "aim" when room.Dungeon==2=>Place((9,5),(10,9),(16,5),(17,9)),
                "aim" when room.Id=="c17.0"=>Place((8,5),(12,4),(16,7),(19,7)),
                "aim" when room.Id=="c12.1"=>Place((9,4),(13,6),(17,5),(20,6)),
                "aim" when room.Id=="c22.1"=>Place((7,6),(12,5),(15,6),(19,7)),
                "race" when room.Id=="c18.1"=>Place((8,7),(12,4),(17,7),(12,11)),
                "race" when room.Id=="c23.0"=>Place((9,6),(13,4),(17,7),(13,10)),
                "flip" when room.Id=="c21.0"=>Place((8,8),(12,5),(15,8),(19,6)),
                "flip" when room.Id=="c16.1"=>Place((6,7),(12,8),(14,5),(18,9)),
                "pairs" when room.Id=="d8.J"=>Place((8,6),(12,9),(14,5),(18,8)),
                "flip" when room.Dungeon==5=>Place((8,9),(12,6),(14,6),(18,9)),
                "pairs" when room.Dungeon%2==0=>Place((8,5),(8,9),(18,9),(18,5)),
                _=>Points
            };
        }
        SetFixtures();
        if(Push)
        {
            int side=rng.Pick(2)==0?1:-1;
            int row=room.Id switch{"c14.1"=>6,"c19.0"=>8,_=>7};
            Block=Terrain.Point(13-side,row);
            Goal=Terrain.Point(13+3*side,Task=="stone"?5:row);
        }
        Order=new[]{0,1,2,3};
        rng.Shuffle(Order);
        if(Task=="flip")
        {
            for(int i=0;i<4;i++) Lamps[i]=1;
            Flip(Order[0]);Flip(Order[1]); if(rng.Pick(2)>0) Flip(Order[2]);
        }
        if(Task=="beam") for(int i=0;i<4;i++) Lamps[i]=1+rng.Pick(3);
    }
    void Flip(int i)
    {
        for(int k=Math.Max(0,i-1);k<=Math.Min(3,i+1);k++) Lamps[k]^=1;
    }
    public bool Grip(Battle fight)
    {
        Hero p=fight.P;
        if(!Carried)
        {
            if(Vector2.Distance(Block,p.Pos)>26)return false;
            fight.Map.Block=null;
            p.Carry=Carried=true;
        }
        else
        {
            Vector2 face=Math.Abs(p.Face.X)>Math.Abs(p.Face.Y)?new(Math.Sign(p.Face.X),0):new(0,Math.Sign(p.Face.Y));
            Vector2 next=Terrain.Point((int)p.Pos.X>>4,(int)p.Pos.Y>>4)+face*16;
            if(Vector2.Distance(next,p.Pos)<12 || !fight.Map.Fits(next,7) || next.X<72 || next.X>360 || next.Y<56 || next.Y>184)
            {fight.Play?.Invoke(Sound.Denied);return true;}
            fight.Map.Block=next;
            if(!fight.Map.Fits(p.Pos))
            {
                fight.Map.Block=null;
                fight.Play?.Invoke(Sound.Denied);
                return true;
            }
            Block=next;
            p.Carry=Carried=false;
            Done=Block==Goal;
        }
        fight.Play?.Invoke(Sound.Stone);
        return true;
    }
    public bool AtControl(Vector2 pos)
    {
        if(Priming || Done)return false;
        return Task switch
        {
            "push" or "weights"=>Vector2.Distance(Block,pos)<=25,
            "tune" or "shutters" or "align"=>FixtureControl(pos)>=0,
            "pairs"=>Points.Any(v=>Vector2.Distance(pos,v)<20),
            "beam" or "flip" when Circuit is not (0 or 5)=>Points.Any(v=>Vector2.Distance(pos,v)<22),
            _=>false
        };
    }
    public bool Update(Battle fight,bool interact)
    {
        if(Done)return false;
        if(Priming){Prime(fight);return false;}
        if(Bridge!=null)return DriveBridge(fight);
        if(Task=="current")return Soundings(fight);
        if(Task=="kindle")return Kindle(fight);
        Hero p=fight.P;
        if(Show>0)Show--;
        if(Task=="stone")return false;
        if(Push)
        {
            if(Task=="weights" && Block==Goal && Vector2.Distance(p.Pos,Points[0])<13)Done=true;
            if(Sliding>0)
            {
                Block+=(destination-Block)/Sliding;
                if(--Sliding==0){Block=destination;Done=Task!="weights" && Block==Goal;}
                fight.Map.Block=Block;
                return true;
            }
            var diff=Block-p.Pos;
            if(diff.Length()<=25 && interact)
            {
                Vector2 v=Math.Abs(diff.X)>Math.Abs(diff.Y)?new(Math.Sign(diff.X),0):new(0,Math.Sign(diff.Y));
                if(v==Vector2.Zero) v=Vector2.UnitX;
                var next=Block+v*16;
                if(next.X>=72 && next.X<=360 && next.Y>=56 && next.Y<=184 && fight.Map.Fits(next,7,Travel.Foot,true))
                {
                    destination=next;Sliding=9;
                    fight.Play?.Invoke(Sound.Stone);
                }
                else fight.Play?.Invoke(Sound.Denied);
                return true;
            }
            return false;
        }
        if(Fixture)return WorkFixtures(fight,interact);
        if(Task=="pairs")
        {
            Show=p.Reveal;
            if(Timer>0)
            {
                if(--Timer==0){Pair=-1;Reveal=0;}
                return false;
            }
            if(!interact)return false;
            int k=Array.FindIndex(Points,a=>Vector2.Distance(p.Pos,a)<20);
            if(k<0 || k==Pair || Lamps[k]==1)return false;
            fight.Play?.Invoke(Sound.Bell);
            if(Pair<0) Pair=k;
            else if(Rune(Pair)==Rune(k))
            {
                Lamps[k]=Lamps[Pair]=1;Pair=-1;Done=Lamps.All(v=>v==1);
            }
            else { Reveal=k+1;Timer=58; }
            return true;
        }
        if(Task=="relay")
        {
            if(Vector2.Distance(p.Pos,Points[0])<15 && fight.Shots.Any(b=>b.Kind=="bow" && Vector2.Distance(b.Pos,Points[Progress])<13))
            {
                fight.Play?.Invoke(Sound.Bell);Lamps[Progress++]=1; Done=Progress==4;
            }
            return false;
        }
        if(Task=="beam" && Lamps.All(k=>k==0) && fight.Shots.Any(b=>b.Kind=="prism" && Vector2.Distance(b.Pos,Terrain.Point(13,7))<15))
        {Done=true;fight.Burst(Terrain.Point(13,7),0xffd079,22);return true;}
        if(Task=="race" && Timer>0 && --Timer==0){Array.Clear(Lamps);Progress=0;}
        bool used=false;
        int near=-1;
        for(int i=0;i<4;i++)
        {
            float dist=Vector2.Distance(p.Pos,Points[i]);
            if(dist<13) near=i;
            bool pressed=dist<22 && interact;
            if(Task is "flip" or "beam")
            {
                if(Circuit==0)pressed=HitAt(fight,Points[i]);
                if(Circuit==5)pressed=dist<21 && fight.Used=="fist";
                if(!pressed)continue;
                if(Task=="flip")Flip(i);else Lamps[i]=(Lamps[i]+1)%4;
                Done=Task=="flip" && Lamps.All(k=>k==1); used=true;
            }
            else if(Task is "chime" or "grow" or "step")
            {
                if(!(Task=="step"?near==i && last!=i:dist<22 && fight.Used==Tool))continue;
                if(i==Order[Progress])
                {Lamps[i]=1;Done=++Progress==4;}
                else {Array.Clear(Lamps); Progress=0;fight.Play?.Invoke(Sound.Denied);}
                used=pressed;
            }
            else
            {
                if(Lamps[i]!=0)continue;
                bool touch=Task switch
                {
                    "race"=>near==i && (Circuit!=8 || fight.Used=="vine"),
                    "gust"=>dist<18 && p.Glide is >2 and <23,
                    "fuse"=>fight.Blasts.Any(v=>Vector2.Distance(v,Points[i])<42),
                    _=>fight.Shots.Any(b=>!b.Hostile && b.Kind==Tool && Vector2.Distance(b.Pos,Points[i])<13)
                };
                if(!touch) continue;
                if(Task=="race" && Timer==0) Timer=Circuit==8?720:480;
                Lamps[i]=1; Done=++Progress==4;
            }
            fight.Burst(Points[i],0xffda73,9);
            fight.Play?.Invoke(Sound.Bell);
            if(Done)break;
        }
        last=near;
        return used;
    }
}
