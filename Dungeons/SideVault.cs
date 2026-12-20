using System.Numerics;
namespace RandoQuest;

sealed partial class Trial
{
    public readonly string RiverTool="";
    public readonly List<Crossing> River=new();
    int bank;
    void PrepareRiver(Battle fight)
    {
        char tile=RiverTool switch{"tide"=>fight.P.Bag.Has("tide")?'w':'s',"wind"=>'j',_=>'a'};
        foreach(var start in Points)
        {
            Vector2 end=Terrain.Point(13,7);
            var cells=Enumerable.Range(1,3).Select(i=>Vector2.Lerp(start,end,i*.25f)).ToArray();
            River.Add(new(new(tile,RiverTool,""),start,end,cells));
            foreach(var pos in cells)fight.Map[(int)pos.X>>4,7]=tile;
        }
        fight.Spans=fight.Spans.Concat(River).ToArray();
    }
    bool Soundings(Battle fight)
    {
        var p=fight.P;
        for(int i=0;i<2;i++)
        {
            if(Lamps[i]!=0)continue;
            var span=River[i];
            if(Vector2.Distance(p.Pos,span.Start)<11){bank=i;Armed=true;}
            if(!Armed || bank!=i)continue;
            if(Math.Abs(p.Pos.Y-span.Start.Y)>9){Armed=false;continue;}
            if(RiverTool=="tide")
            {
                if(Vector2.Distance(p.Pos,span.End)>7)continue;
            }
            else if(!p.Landed || Vector2.Distance(p.Origin,span.Start)>13 || Vector2.Distance(p.Pos,span.End)>8)continue;
            Lamps[i]=1;Armed=false;
            foreach(var point in span.Tiles)fight.Map[(int)point.X>>4,7]='=';
            fight.Play?.Invoke(Sound.Chain);fight.Burst(span.Start,0x88fcff,14);
            Done=++Progress==2;
        }
        return false;
    }
    bool Kindle(Battle fight)
    {
        if(Timer>0 && --Timer==0){Array.Clear(Lamps);Progress=0;fight.Play?.Invoke(Sound.Denied);}
        if(fight.Used!="lantern")return false;
        for(int i=0;i<2;i++)
        {
            if(Lamps[i]!=0 || Vector2.Distance(Points[i],fight.P.Pos)>34 || !fight.Map.Clear(fight.P.Pos,Points[i]))continue;
            fight.Play?.Invoke(Sound.Bell);fight.Burst(Points[i],0xff9951,9);
            Lamps[i]=1;Done=++Progress==2;Timer=200;
        }
        return false;
    }
}
