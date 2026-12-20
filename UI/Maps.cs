using static RandoQuest.Canvas;
namespace RandoQuest;

sealed partial class Game
{
    static string DoorStatus(Session g,Door d)
    {
        if(g.Accessible(d))return "OPEN";
        if(!d.Gate.Allows(g.Bag))return d.Gate.Missing(g.Bag);
        var span=g.Land.Route(d)?.Next(g.Land.Tiles);
        return span==null?"CLOSED":"USE "+Catalog.Name(span.Shape.Choices.First(g.Bag.Has));
    }
    void MapPage(Canvas c,Session g)
    {
        c.Card(10,9,412,252,Sea);
        c.Text(AtlasView?"BEACONS":g.Room.Label,25,22,Gold);
        c.Right(AtlasView?(MapLayer==0?"DAY":"ECHO"):g.Room.Dungeon>=0?Chambers.Name(g.Room):"LOCAL",405,22,Sea);
        if(AtlasView)
        {
            for(int j=0;j<12;j++)
            {
                string id=Atlas.Field(j,MapLayer);
                int x=22+98*(j%4),y=45+54*(j/4);
                bool seen=g.Data.Seen.Contains(id),warp=g.Data.Beacons.Contains(id);
                c.Box(x,y,93,48,seen?Cloth:Ink);c.Frame(x,y,93,48,j==MapRegion?Gold:seen?Muted:Cloth);
                c.Center(Atlas.Regions[j].Name,y+8,seen?Paper:Muted,1,x+46);
                if(warp)c.Diamond(x+10,y+25,4,Sea);
                if(g.Room.Region==j && g.Room.Layer==MapLayer)c.Star(x+80,y+25,4,Gold);
                int index=Array.IndexOf(g.World.Locations,id);
                if(index>=0 && seen)
                    c.Center(g.Bag.Has("@d"+index+".I")?"CLEAR":"BEACON "+(index+1),y+22,Sea,1,x+46);
                if(seen && g.Bag.Has("map"))
                {
                    int n=g.World.Checks.Values.Count(s=>g.World.Rooms[s.Room].Region==j && g.World.Rooms[s.Room].Layer==MapLayer && !g.Data.Taken.Contains(s.Id));
                    c.Center(n+" LEFT",y+34,Muted,1,x+46);
                }
            }
            int dungeon=Array.IndexOf(g.World.Locations,Atlas.Field(MapRegion,MapLayer));
            c.Center(dungeon<0?"GREEN DIAMOND  /  ACTIVE BEACON":Atlas.Vaults[dungeon].Name,211,Gold);
            c.Center(Labels("{Roll}  TRAVEL   {Previous} / {Next}  LAYER"),225,Paper);
        }
        else
        {
            if(g.Room.Outside)
            {
                var t=g.Land.Tiles;
                for(int y=0;y<t.H;y++)
                for(int x=0;x<t.W;x++)
                    c.Box(25+x*4,51+y*4,4,4,t[x,y] switch{'~' or 'y' or '*' or '?' or 'w' or 'v' or 'u' or 's'=>0x38689b,'^'=>Sea,',' or '+'=>0xba9966,'='=>0x855144,'H'=>0xb95638,_=>t.Walk(x,y)?0x69905d:0x27443e});
                foreach(var site in Builder.Sites(g.Room))
                {
                    if(site is Check f && g.Data.Taken.Contains(f.Id))continue;
                    int col=site is Door d?d.Kind switch{"mirror"=>Sea,"vault"=>Rose,"road"=>White,_=>0xbd90ff}:Gold;
                    c.Diamond(27+site.X*4,53+site.Y*4,5,Ink);c.Diamond(27+site.X*4,53+site.Y*4,3,col);
                }
                c.Star(25+(int)g.Hero.Pos.X/4,51+(int)g.Hero.Pos.Y/4,5,Time%40<20?White:Rose);
                int line=54;
                foreach(var d in g.Room.Doors)
                {
                    c.Text(Short(g.World.Rooms[d.To].Name,23),261,line,g.Accessible(d)?Sea:d.Gate.Allows(g.Bag)?Gold:Rose);
                    c.Text(Short(DoorStatus(g,d),23),261,line+10,Muted);line+=23;
                }
                c.Center("GOLD  ITEM    RED  TEMPLE    PURPLE  CAVE    WHITE  ROAD",220,Gold);
            }
            else
            {
                string prefix=g.Room.Id.Split('.')[0]+".";
                var rooms=g.World.Rooms.Values.Where(x=>x.Id.StartsWith(prefix,StringComparison.Ordinal)).ToArray();
                foreach(var r in rooms)
                foreach(var d in r.Doors)
                    if(d.Kind is not ("exit" or "lift" or "sluice"))
                    {
                        var dest=g.World.Rooms[d.To];
                        c.Line(50+r.GX*42,60+r.GY*32,50+dest.GX*42,60+dest.GY*32,Muted);
                    }
                foreach(var r in rooms)
                {
                    int x=50+r.GX*42,y=60+r.GY*32;
                    c.Box(x-15,y-11,31,23,Ink);c.Frame(x-15,y-11,31,23,r==g.Room?Gold:g.Data.Seen.Contains(r.Id)?Sea:Muted);
                    c.Center(r.Id[^1].ToString(),y-3,r.Task=="boss"?Rose:Paper,1,x);
                    if(r.Doors.Any(d=>d.Kind=="sluice" && d.Gate.Allows(g.Bag)))c.Diamond(x-10,y-4,2,Sea);
                    if(r.Doors.Any(d=>d.Kind=="lift" && d.Gate.Allows(g.Bag)))c.Star(x-9,y+3,3,Sea);
                    if(r.Checks.Any(s=>!g.Data.Taken.Contains(s.Id)))c.Diamond(x+9,y-5,2,Gold);
                }
                int line=54;
                foreach(var d in g.Room.Doors)
                {
                    c.Text(Short((d.Kind=="lift"?"LIFT  ":d.Kind=="sluice"?"SHAFT  ":"")+g.World.Rooms[d.To].Label,23),258,line,g.Accessible(d)?Sea:d.Gate.Allows(g.Bag)?Gold:Rose);
                    line=c.Wrap(DoorStatus(g,d),258,line+12,23,Muted,10)+9;
                }
                c.Center("GOLD  ITEM LEFT    GREEN  VISITED    RED LETTER  BOSS",220,Gold);
            }
        }
        if(!AtlasView)
            c.Center($"LAST BEACON    {g.Bag["boss"]}/10 MEMORIES    {g.Bag["star"]}/3 KEYS    {g.Bag["shard"]}/{g.Data.Config.Shards} SHARDS",231,Sea);
        c.Center(Labels("{Bag}  SWITCH MAP      {Map}  CLOSE"),242,Muted);
    }
}
