using System.Numerics;
namespace RandoQuest;

sealed partial class Trial
{
    public bool Fixture=>Task is "sweep" or "dodge" or "still" or "tune" or "shutters"
        or "fuselink" or "trace" or "chord" or "focus" or "align";
    public Vector2 Center=>Terrain.Point(13,7);
    public int Mark(int i)=>Task=="tune"?2-i:i+1;
    string FixtureHint=>Task switch
    {
        "sweep"=>"CUT THE TWIN REEDS AT EACH SEAL WITH {Attack}.",
        "dodge"=>"ROLL THROUGH BOTH RINGS WITH {Roll}.",
        "still"=>"STAND STILL ON THE PEARL SEAL UNTIL IT FILLS.",
        "tune"=>"TURN THE LINKED DIALS WITH {Roll}. MATCH THE GOLD MARKS.",
        "shutters"=>"PULL THE LEVER WITH {Roll}. STEP ON THE OPEN SEAL.",
        "fuselink"=>"CATCH BOTH FUSES IN THE SAME BOMB BLAST.",
        "trace"=>"USE THE LENS. TOUCH ALL FOUR REVEALED SEALS.",
        "chord"=>"RING THE DUSK BELL BETWEEN THE TWO RESONATORS.",
        "focus"=>"STAND ON THE CENTER SEAL. AIM THE LENS AT EACH EYE.",
        _=>Show>0?"MATCH EACH DIAL TO ITS REVEALED MARK WITH {Roll}.":"USE THE LENS TO REVEAL THE DIAL MARKS."
    };
    void SetFixtures()
    {
        Vector2[] Place(params (int x,int y)[] tiles)=>tiles.Select(p=>Terrain.Point(p.x,p.y)).ToArray();
        Points=Task switch
        {
            "sweep" or "tune" or "shutters"=>Place((10,7),(16,7)),
            "dodge"=>Place((11,7),(15,7)),
            "still"=>Place((13,7)),
            "weights"=>Place((13,9)),
            "fuselink"=>Place((8,7),(12,7),(14,7),(18,7)),
            "trace"=>Place((9,5),(11,8),(15,8),(17,5)),
            "chord"=>Place((9,6),(17,8)),
            "focus"=>Place((13,5),(13,9)),
            "align"=>Place((11,5),(13,9),(15,7)),
            _=>Points
        };
        if(Task=="tune")Lamps[1]=3;
        if(Task is "align" or "trace")Show=0;
    }
    int FixtureControl(Vector2 pos)
    {
        if(Task=="shutters")return Vector2.Distance(pos,Center)<20?0:-1;
        return Array.FindIndex(Points,p=>Vector2.Distance(pos,p)<19);
    }
    bool WorkFixtures(Battle fight,bool interact)
    {
        Hero p=fight.P;
        if(Task=="fuselink")
        {
            Done=fight.Blasts.Any(v=>Points.Skip(1).Take(2).All(fuse=>
                Vector2.DistanceSquared(v,fuse)<42*42 && fight.Map.Clear(v,fuse)));
            return false;
        }
        if(Task=="chord")
        {
            Done=fight.Used=="bell" && Points.All(v=>Vector2.DistanceSquared(v,p.Pos)<69*69 && fight.Map.Clear(p.Pos,v));
            return false;
        }
        if(Task=="still")
        {
            if(Vector2.DistanceSquared(p.Pos,Center)<10*10 && p.Velocity.LengthSquared()<.01f && p.Roll==0)
                Done=++Progress>=60;
            else Progress=0;
            return false;
        }
        if(Task is "trace" or "align")Show=p.Reveal;
        if(Task=="align" && !interact)
        {
            CheckMarks();
            return false;
        }
        if(interact)
        {
            int i=FixtureControl(p.Pos);
            if(i<0)return false;
            if(Task=="shutters")Progress=Progress==1?2:1;
            if(Task=="tune")
            {
                Lamps[i]=(Lamps[i]+1)%4;
                Lamps[1-i]=3-Lamps[i];
                Done=Lamps[0]==Mark(0);
            }
            if(Task=="align")
            {
                Lamps[i]=(Lamps[i]+1)%4;
                CheckMarks();
            }
            fight.Play?.Invoke(Sound.Bell);
            return true;
        }
        int lit=0;
        for(int i=0;i<Points.Length;i++)
        {
            Vector2 v=Points[i]-p.Pos;
            bool touch=Task switch
            {
                "sweep"=>p.Slashing && v.Length()<24 && Vector2.Dot(Battle.Dir(v),p.SlashDir)>.8f && fight.Map.Clear(p.Pos,Points[i]),
                "dodge"=>p.Dodging && v.Length()<13,
                "shutters"=>Progress==i+1 && v.Length()<12,
                "trace"=>Show>0 && v.Length()<12,
                "focus"=>fight.Used=="lens" && Vector2.Distance(p.Pos,Center)<12 && Vector2.Dot(p.Face,Battle.Dir(v))>.93f,
                _=>false
            };
            if(touch && Lamps[i]==0)
            {
                Lamps[i]=1;
                fight.Burst(Points[i],0xffda73,9);
                fight.Play?.Invoke(Sound.Bell);
            }
            if(Lamps[i]==1)lit++;
        }
        if(Task is not ("tune" or "align"))Done=lit==Points.Length;
        return false;
    }
    void CheckMarks()=>Done=Show>0 && Enumerable.Range(0,Points.Length).All(i=>Lamps[i]==Mark(i));
}
