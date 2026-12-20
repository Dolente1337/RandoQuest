using static RandoQuest.Canvas;
using static System.Math;
namespace RandoQuest;

sealed partial class Game
{
    const int ChartSea=0x152a3a,ChartLine=0x365568,ChartInk=0x0d1d2b,ChartGold=0xe6b97e;
    static string DoorStatus(Session g,Door d)
    {
        if(g.Accessible(d))return "OPEN";
        if(!d.Gate.Allows(g.Bag))return d.Gate.Missing(g.Bag);
        var span=g.Land.Route(d)?.Next(g.Land.Tiles);
        return span==null?"CLOSED":"USE "+Catalog.Name(span.Shape.Choices.First(g.Bag.Has));
    }
    void MapPage(Canvas c,Session g)
    {
        c.Card(10,9,412,252,0x92745c,ChartInk);
        c.Frame(15,14,402,242,0x385263);
        c.Text(AtlasView?"ATLAS OF THE TEN BEACONS":Short(g.Room.Label,42),25,22,ChartGold);
        string chart=AtlasView?(MapLayer==0?"DAY WATERS":"ECHO WATERS"):g.Room.Interior!=null?"INTERIOR":g.Room.Outside?"REGIONAL CHART":"ROOM PLAN";
        c.Right(chart,404,22,Sea);
        c.Line(23,36,408,36,ChartLine);
        if(AtlasView)WorldChart(c,g);
        else LocalChart(c,g);
        c.Line(23,234,408,234,ChartLine);
        c.Center(Labels("{Bag}  SWITCH MAP       {Map}  CLOSE"),242,Paper);
    }
    static (int X,int Y) ChartNode(int j)=>(66+100*(j%4),72+52*(j/4));
    void WorldChart(Canvas c,Session g)
    {
        for(int x=23;x<409;x+=12)
        for(int y=44;y<201;y+=12) c.Dot(x,y,ChartLine);
        foreach(var road in Atlas.Roads)
        {
            var a=ChartNode(int.Parse(road[0]));
            var b=ChartNode(int.Parse(road[1]));
            c.Line(a.X,a.Y,b.X,b.Y,0x527080);
        }
        for(int j=0;j<12;j++)
        {
            var (x,y)=ChartNode(j);
            string id=Atlas.Field(j,MapLayer);
            bool seen=g.Data.Seen.Contains(id),warp=g.Data.Beacons.Contains(id),selected=j==MapRegion;
            var region=Atlas.Regions[j];
            int shade=seen?Mix(region.Leaf,ChartSea,120):0x253d4a;
            if(MapLayer==1)shade=Mix(shade,0x604672,98);
            if(selected)c.Frame(x-46,y-24,93,48,ChartGold);
            c.Box(x-44,y-22,89,44,ChartSea);
            for(int i=-34;i<=34;i++)
            {
                int n=(j*31+i*i+77)%13;
                int edge=Abs(i)/7+n/4;
                c.Box(x+i,y-18+edge,1,29-edge*2,shade);
                c.Dot(x+i,y+10-edge,seen?0x5a8272:ChartLine);
            }
            c.Diamond(x,y-8,9,ChartInk);
            if(warp){c.Diamond(x,y-8,6,Sea);c.Star(x,y-8,3,Ink);}
            else c.Star(x,y-8,4,seen?ChartGold:Muted);
            if(g.Room.Region==j && g.Room.Layer==MapLayer)c.Star(x+35,y-13,4,White);
            c.Center(Short(region.Name,15),y+5,seen||selected?Paper:Muted,1,x,true);
            if(seen && g.Bag.Has("map"))
            {
                int remaining=g.World.Checks.Values.Count(s=>g.World.Rooms[s.Room].Region==j && g.World.Rooms[s.Room].Layer==MapLayer && !g.Data.Taken.Contains(s.Id));
                c.Center(remaining+" LEFT",y+14,Paper,1,x,true);
            }
        }
        string destination=Atlas.Field(MapRegion,MapLayer);
        int dungeon=Array.IndexOf(g.World.Locations,destination);
        string status=g.Data.Beacons.Contains(destination)?"ACTIVE BEACON":"BEACON NOT ACTIVE";
        if(dungeon>=0 && g.Data.Seen.Contains(destination))
            status=Atlas.Vaults[dungeon].Name+(g.Bag.Has("@d"+dungeon+".I")?" CLEARED":"")+"  /  "+status;
        c.Center(Short(status,62),206,ChartGold);
        c.Center(Labels("{Roll}  TRAVEL      {Previous} / {Next}  DAY AND ECHO"),220,Paper);
    }
    void LocalChart(Canvas c,Session g)
    {
        c.Box(20,42,231,163,ChartSea);
        c.Frame(20,42,231,163,ChartLine);
        c.Line(256,43,256,203,ChartLine);
        if(g.Room.Outside || g.Room.Interior!=null)TerrainChart(c,g);
        else RoomChart(c,g);
        c.Text("PASSAGES",267,47,ChartGold);
        int line=61;
        foreach(var d in g.Room.Doors.Where(d=>d.Kind!="house"))
        {
            if(line>189)break;
            string name=(d.Kind=="lift"?"LIFT " :d.Kind=="sluice"?"SHAFT ":"")+g.World.Rooms[d.To].Name;
            if(d.Kind=="mirror")name="BEACON TO "+(g.Room.Layer==0?"ECHO":"DAY");
            c.Text(Short(name,23),267,line,Paper);
            bool open=g.Accessible(d);
            c.Dot(267,line+12,open?Sea:Rose);
            c.Text(Short(DoorStatus(g,d),22),273,line+9,open?Sea:0xe9a7a4);
            line+=21;
        }
        string key=g.Room.Outside?"FIND *   BEACON +   HOUSE [H]   TEMPLE RED   CAVE VIOLET":
            g.Room.Interior!=null?"WHITE STAR  YOUR POSITION     GOLD  DOOR":
            "GOLD  FIND LEFT    GREEN  VISITED    RED  BOSS";
        c.Center(key,211,ChartGold);
        c.Center($"{g.Bag["boss"]}/10 MEMORIES    {g.Bag["star"]}/3 KEYS    {g.Bag["shard"]}/{g.Data.Config.Shards} SHARDS",223,Sea);
    }
    void TerrainChart(Canvas c,Session g)
    {
        var t=g.Land.Tiles;
        int scale=g.Room.Outside?4:8,left=21+(229-t.W*scale)/2,top=43+(161-t.H*scale)/2;
        for(int y=0;y<t.H;y++)
        for(int x=0;x<t.W;x++)
        {
            char cell=t[x,y];
            int color=cell switch
            {
                '~' or 'y' or '*' or '?' or 'w' or 'v' or 'u' or 's'=>0x2d617d,
                '^'=>Sea,',' or '+'=>0xa5885d,'='=>0x977649,'H'=>0xb97056,'_'=>ChartSea,
                '#' when g.Room.Interior!=null=>0xab7961,
                _=>t.Walk(x,y)?(g.Room.Interior==null?0x41685a:0x73574c):0x28463f
            };
            c.Box(left+x*scale,top+y*scale,scale,scale,color);
            if(((x+2*y)%7==0 && t.Walk(x,y)) || cell=='~')
                c.Dot(left+x*scale,top+y*scale,Mix(color,0xc0cbbb,42));
        }
        foreach(var site in Builder.Sites(g.Room))
        {
            if(site is Check find && g.Data.Taken.Contains(find.Id))continue;
            int x=left+site.X*scale+scale/2,y=top+site.Y*scale+scale/2;
            if(site is Door {Kind:"house"})
            {
                c.Box(x-3,y-3,7,6,ChartInk);c.Text("H",x-2,y-3,ChartGold);continue;
            }
            int color=site is Door door?door.Kind switch
            {
                "mirror"=>Sea,"vault"=>Rose,"road"=>White,"house-exit"=>ChartGold,_=>0xbd90ff
            }:Gold;
            c.Diamond(x,y,5,ChartInk);c.Diamond(x,y,3,color);
        }
        c.Star(left+(int)g.Hero.Pos.X*scale/16,top+(int)g.Hero.Pos.Y*scale/16,5,White);
    }
    void RoomChart(Canvas c,Session g)
    {
        string prefix=g.Room.Id.Split('.')[0]+".";
        var rooms=g.World.Rooms.Values.Where(room=>room.Id.StartsWith(prefix,StringComparison.Ordinal)).ToArray();
        int maxX=rooms.Max(r=>r.GX),maxY=rooms.Max(r=>r.GY);
        int left=135-maxX*20,top=123-maxY*15;
        foreach(var room in rooms)
        foreach(var door in room.Doors)
        {
            var dest=g.World.Rooms[door.To];
            if(!rooms.Contains(dest))continue;
            if(door.Kind is "lift" or "sluice" && !door.Gate.Allows(g.Bag)) continue;
            c.Line(left+room.GX*40,top+room.GY*30,left+dest.GX*40,top+dest.GY*30,
                door.Kind is "lift" or "sluice"?Sea:0x778784);
        }
        foreach(var room in rooms)
        {
            int x=left+room.GX*40,y=top+room.GY*30;
            bool visited=g.Data.Seen.Contains(room.Id);
            int color=room==g.Room?ChartGold:visited?Sea:0x73949a;
            c.Box(x-13,y-10,27,21,visited?0x284654:ChartInk);
            c.Frame(x-14,y-11,29,23,color);
            c.Center(room.Id[^1].ToString(),y-3,room.Task=="boss"?Rose:Paper,1,x);
            if(room.Checks.Any(s=>!g.Data.Taken.Contains(s.Id)))c.Diamond(x+9,y-6,2,Gold);
            if(room.Doors.Any(d=>d.Kind is "lift" or "sluice" && d.Gate.Allows(g.Bag)))c.Star(x-9,y+5,2,Sea);
        }
    }
}
