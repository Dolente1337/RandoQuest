using System.Numerics;
namespace RandoQuest;

sealed class Trial
{
    public readonly string Task;
    public readonly Vector2[] Points;
    public readonly int[] Order;
    public readonly int[] Lamps=new int[4];
    public int Progress,Timer,Show=200;
    public Vector2 Block=Terrain.Point(12,7);
    public Vector2 Goal=Terrain.Point(16,7);
    public bool Done;
    int last=-1;
    public int Pair=-1,Reveal;
    public int Rune(int i)=>Array.IndexOf(Order,i)%2;
    public bool PairShown(int i)=>Lamps[i]==1 || i==Pair || i==Reveal-1;
    public string Tool=>Task switch
    {
        "torch"=>"fire","ice"=>"frost","fuse"=>"bomb","stone"=>"fist","veil"=>"lens","gust"=>"wind",
        "chime"=>"bell","grow"=>"vine","beam"=>"prism","aim" or "relay"=>"bow",_=>""
    };
    public bool Push=>Task is "push" or "stone";
    public string OrderText=>string.Join(" ",Order.Select(x=>x+1));
    public string Hint=>Task switch
    {
        "relay"=>"STÅ PÅ PLATTA 1. SKJUT 2, 3 OCH 4 I ORDNING.",
        "pairs"=>"VÄND RUNOR MED E. HITTA TVÅ LIKADANA PAR.",
        "step"=>"TRAMPA I ORDNING  "+OrderText,
        "aim"=>"SKJUT ALLA RUNTAVLOR MED BÅGEN  [X]",
        "race"=>"RÖR ALLA PLATTOR PÅ 8 SEK   "+(Timer>0?$"{Timer/60f:F1}":""),
        "push" or "stone"=>"STÅ BAKOM STENEN. E KNUFFAR. H NOLLSTÄLLER.",
        "flip"=>"E VÄXLAR ÄVEN GRANNARNA. TÄND ALLA FYRA.",
        "fuse"=>"LÄGG BOMBER VID ALLA SPRICKOR  [X]",
        "veil"=>Show>0?"MINNS ORDNINGEN  "+OrderText:"X MED LINSEN VISAR ORDNINGEN IGEN",
        "ice"=>"TRÄFFA ALLA ELDAR MED RIMNÅLEN  [X]",
        "gust"=>"KORSA ALLA PLATTOR MED MANTELNS SPRÅNG  [X]",
        "chime"=>"SLÅ AN KLOCKORNA MED E  "+OrderText,
        "grow"=>"VÄCK SKOTTEN MED E I ORDNING  "+OrderText,
        "beam"=>"E VRIDER PRISMAN. RIKTA ALLA MOT MITTEN.",
        "torch"=>"TÄND ELDARNA MED GLÖDSTAVEN  [X]",
        _=>""
    };
    public Trial(Room room)
    {
        Task=room.Task;
        var rng=new Dice(room.Id+" puzzle");
        Points=new[]{Terrain.Point(7,5),Terrain.Point(10,9),Terrain.Point(16,9),Terrain.Point(19,5)};
        if(Task=="relay")
        {
            Points=new[]{Terrain.Point(13,7),Terrain.Point(8,7),Terrain.Point(13,10),Terrain.Point(18,7)};
            Lamps[0]=1;
            Progress=1;
        }
        else if(Task is not ("beam" or "gust"))
        {
            if(rng.Pick(2)==0)Points=new[]{Terrain.Point(8,9),Terrain.Point(11,5),Terrain.Point(15,9),Terrain.Point(18,5)};
            if(rng.Pick(3)==0)Points=new[]{Terrain.Point(8,5),Terrain.Point(8,9),Terrain.Point(18,9),Terrain.Point(18,5)};
        }
        if(Task=="push" || Task=="stone")
        {
            int side=rng.Pick(2)==0?1:-1;
            Block=Terrain.Point(13-side,7);
            Goal=Terrain.Point(13+3*side,Task=="stone"?5:7);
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
    public bool Update(Battle fight,Input input)
    {
        if(Done || Hint=="") return false;
        Hero p=fight.P;
        if(Show>0)Show--;
        if(Push)
        {
            var diff=Block-p.Pos;
            if(diff.Length()<=25 && input.Hit(Input.E))
            {
                Vector2 v=Math.Abs(diff.X)>Math.Abs(diff.Y)?new(Math.Sign(diff.X),0):new(0,Math.Sign(diff.Y));
                if(v==Vector2.Zero) v=Vector2.UnitX;
                var next=Block+v*16;
                if(next.X>=72 && next.X<=360 && next.Y>=56 && next.Y<=184) Block=next;
                fight.Play?.Invoke(Sound.Step);
                Done=Block==Goal;
                return true;
            }
            return false;
        }
        if(Task=="pairs")
        {
            if(Timer>0)
            {
                if(--Timer==0){Pair=-1;Reveal=0;}
                return false;
            }
            if(!input.Hit(Input.E))return false;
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
        if(Task=="veil" && (input.Is(Input.X) || input.Is(Input.K)) && p.Active=="lens") Show=180;
        if(Task=="race" && Timer>0 && --Timer==0){Array.Clear(Lamps);Progress=0;}
        bool used=false;
        int near=-1;
        for(int i=0;i<4;i++)
        {
            float dist=Vector2.Distance(p.Pos,Points[i]);
            if(dist<13) near=i;
            bool pressed=dist<22 && input.Hit(Input.E);
            if(Task is "flip" or "beam")
            {
                if(!pressed)continue;
                if(Task=="flip")Flip(i);else Lamps[i]=(Lamps[i]+1)%4;
                Done=Lamps.All(k=>k==(Task=="beam"?0:1)); used=true;
            }
            else if(Task is "chime" or "grow" or "veil" or "step")
            {
                if(!(Task is "step" or "veil"?near==i && last!=i:pressed))continue;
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
                    "race"=>near==i,
                    "gust"=>dist<18 && p.Active=="wind" && p.Dash>0,
                    "fuse"=>fight.Shots.Any(b=>b.Kind=="bomb" && b.Life<=2 && Vector2.Distance(b.Pos,Points[i])<42),
                    _=>fight.Shots.Any(b=>!b.Hostile && b.Kind==Tool && Vector2.Distance(b.Pos,Points[i])<13)
                };
                if(!touch) continue;
                if(Task=="race" && Timer==0) Timer=480;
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
