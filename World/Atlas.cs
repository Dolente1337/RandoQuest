using System.Numerics;
namespace RandoQuest;

record Region(string Name,string Biome,int Soil,int Leaf,int Path,int Water,int[] Enemies,string Speaker,string Story,string Echo,string Mouth,string Rift,string Cache,string[] Caves);
record Dungeon(string Name,string Place,string Need,int Color,string[] Games,string[] Map,string Story,int[] Enemies);
record Site(int X,int Y)
{
    public Vector2 Pos=>Terrain.Point(X,Y);
}
record Door(int X,int Y,string To,Rule Gate,string Kind):Site(X,Y);
record Check(int X,int Y,string Id,string Room,string Kind,Rule Gate):Site(X,Y)
{
    public string Item="";
    public bool Chest=>Kind is not ("Shop" or "Villager" or "Lookout");
    public bool Royal=>Item!="" && Catalog.Get(Item).Kind is "active" or "passive";
}
sealed class Room(string id,string name,int region,int layer,int dungeon=-1,string task="",int gx=0,int gy=0)
{
    public readonly string Id=id, Name=name, Task=task;
    public readonly int Region=region,Layer=layer,Dungeon=dungeon,GX=gx,GY=gy;
    public readonly List<Door> Doors=new();
    public readonly List<Check> Checks=new();
    public bool Outside=>Id[0] is 's' or 'e';
    public HousePlan? Interior;
    public bool Cave=>Id[0]=='c';
    public string Flag=>"@"+Id;
    public string Label=>Name+(Outside?(Layer==0?" / DAY":" / ECHO"):"");
    public Site Shrine=>new(27,19);
}
sealed class Atlas
{
    static int[] Numbers(string a)=>a.Split(',').Select(int.Parse).ToArray();
    public static readonly Region[] Regions=Catalog.Rows("regions").Select(a=>new Region(a[0],a[1],Catalog.Hex(a[2]),Catalog.Hex(a[3]),Catalog.Hex(a[4]),Catalog.Hex(a[5]),Numbers(a[6]),a[7],a[8],a[9],a[10],a[11],a[12],a[13].Split(','))).ToArray();
    public static readonly Dungeon[] Vaults=Catalog.Rows("dungeons").Select(a=>new Dungeon(a[0],a[1],a[2],Catalog.Hex(a[3]),a[4].Split(','),a[5].Split('/'),a[6],Numbers(a[7]))).ToArray();
    static readonly string[][] secrets=Catalog.Rows("secrets").ToArray();
    public static string SecretTool(int n,char role)=>Tools[(n+(role=='J'?6:4))%Tools.Length];
    public static readonly string[][] Promises=Catalog.Rows("promises").ToArray();
    static readonly Site[][] Markers=Catalog.Rows("sites").Select(row=>row.Select(cell=>
    {
        var xy=Numbers(cell.Replace(' ',','));
        return new Site(xy[0],xy[1]);
    }).ToArray()).ToArray();
    static Site Marker(int region,int layer,int index)
    {
        var point=Markers[region][index];
        return layer==0?point:new(54-point.X,38-point.Y);
    }
    public static readonly string[][] Roads=Catalog.Rows("roads").ToArray();
    public readonly Dictionary<string,Room> Rooms=new();
    public readonly Dictionary<string,Check> Checks=new();
    public readonly Settings Config;
    public const string Home="s5",Final="d10.I";
    public static string Field(int n,int layer)=>(layer==0?"s":"e")+n;
    public static readonly string[] Tools={"hook","fire","fist","tide","lens","wind","bomb","bell","vine","frost","prism","lantern"};
    public static readonly string[] CommonPuzzles={"","flip","aim","race","push"};
    public readonly int[] CaveOrder=Enumerable.Range(0,24).ToArray();
    public readonly string[] Locations=Vaults.Select(d=>d.Place).ToArray();
    public Atlas(Settings config)
    {
        Config=config;
        if(config.Entrances)
        {
            var rng=new Dice(config.Seed+"/caves");
            for(int layer=0;layer<=1;layer++)
            {
                var ids=Enumerable.Range(layer*12,12).ToArray();
                rng.Shuffle(ids);
                ids.CopyTo(CaveOrder,layer*12);
            }
        }
        for(int i=0;i<12;i++)
        {
            for(int layer=0;layer<=1;layer++)
            {
                string id=Field(i,layer);
                var a=Regions[i];
                var room=new Room(id,a.Name,i,layer);
                Rooms.Add(id,room);
                room.Doors.Add(new(27,19,Field(i,1-layer),new("bell"),"mirror"));
                void Spot(int index,string kind,string rule="-")
                {
                    Site position=Marker(i,layer,index);
                    Add(room,position.X,position.Y,kind,rule);
                }
                Spot(0,"Villager",layer==0?"-":Promises[i][0]);
                Spot(2,"Chest");
                Spot(3,"Cache",layer==0?a.Cache:Tools[(i+2)%Tools.Length]);
                Spot(4,"Lookout",layer==1?"lens":"-");
                if(layer==0 || i%3==0) Spot(1,"Shop");
                int destination=CaveOrder[layer*12+i];
                string cave="c"+destination+".";
                string caveName=Regions[destination%12].Caves[layer];
                string gate=layer==0?a.Mouth:a.Rift;
                Site mouth=Marker(i,layer,5);
                room.Doors.Add(new(mouth.X,mouth.Y,cave+"0",new(gate),"cave"));
                string puzzle=destination switch
                {
                    0=>"sweep",5=>"dodge",10=>"still",15=>"tune",20=>"shutters",
                    _=>CommonPuzzles[(destination%12+layer*2)%5]
                };
                var entry=new Room(cave+"0",caveName+" / I",i,layer,-1,(destination%12+layer)%2==0?puzzle:"fight",0,1);
                var end=new Room(cave+"1",caveName+" / II",i,layer,-1,entry.Task=="fight"?puzzle:"fight",0,0);
                Rooms.Add(entry.Id,entry); Rooms.Add(end.Id,end);
                entry.Doors.Add(new(13,13,id,new(),"exit"));
                entry.Doors.Add(new(13,1,end.Id,new(entry.Flag),"door"));
                end.Doors.Add(new(13,13,entry.Id,new(),"door"));
                Add(entry,19,10,"Cave",entry.Flag);
                Add(end,13,3,"Depths",end.Flag);
            }
        }
        foreach(var road in Roads)
        {
            int from=int.Parse(road[0]),to=int.Parse(road[1]);
            for(int l=0;l<=1;l++)
            {
                bool east=to==from+1;
                Room a=Rooms[Field(from,l)],b=Rooms[Field(to,l)];
                Rule need=new(road[2+l]);
                a.Doors.Add(new(east?53:27,east?19:37,b.Id,need,"road"));
                b.Doors.Add(new(east?1:27,east?19:1,a.Id,need,"road"));
            }
        }
        if(config.Entrances)
        {
            var swapped=Locations.Take(10).ToArray();
            new Dice(config.Seed+"/entries").Shuffle(swapped);
            swapped.CopyTo(Locations,0);
        }
        for(int i=0;i<Vaults.Length;i++) BuildDungeon(i);
        Housing.Link(this);
    }
    void Add(Room room,int x,int y,string kind,string rule="-")
    {
        var c=new Check(x,y,room.Id+"/"+kind,room.Id,kind,new(rule));
        room.Checks.Add(c);
        Checks.Add(c.Id,c);
    }
    void BuildDungeon(int i)
    {
        Dungeon def=Vaults[i];
        var outside=Rooms[Locations[i]];
        string prefix="d"+i+".",key="key"+i;
        string gate=i==10?"boss:10+star:3+shard:"+Config.Shards+"+fire+lens+prism+lantern":"-";
        Site vault=Marker(outside.Region,outside.Layer,6);
        outside.Doors.Add(new(vault.X,vault.Y,prefix+"A",new(gate),"vault"));
        Dictionary<char,Room> nodes=new();
        for(int y=0;y<def.Map.Length;y++)
        for(int x=0;x<def.Map[y].Length;x++)
        {
            char role=def.Map[y][x];
            if(role=='.') continue;
            string task=role switch
            {
                'D'=>"bridge",
                'J' or 'K'=>secrets[i][role-'J'],
                'B' or 'E' or 'H'=>"fight",'C'=>def.Games[0],'F'=>def.Games[1],'G'=>def.Games[2],'I'=>"boss",_=>""
            };
            var r=new Room(prefix+role,def.Name+" / "+role,outside.Region,outside.Layer,i,task,x,y);
            Rooms.Add(r.Id,r); nodes.Add(role,r);
            string kind=role switch{'I'=>"Beacon",'J' or 'K'=>"Secret",'C' or 'F' or 'G'=>"Seal",_=>"Chest"};
            if(role=='D')
            {
                var bridge=Causeway.Plans[i];
                Add(r,bridge.X,bridge.Y,kind,r.Flag);
            }
            else if(i!=10 || role!='I') Add(r,role=='A'?8:role=='I'?Chambers.CenterX(i):13,role=='A'?7:4,kind,task==""?"-":r.Flag);
        }
        nodes['A'].Doors.Add(new(18,13,outside.Id,new(),"exit"));
        foreach(var (a,room) in nodes)
        foreach(var (b,next) in nodes)
        {
            int dx=next.GX-room.GX,dy=next.GY-room.GY;
            if(Math.Abs(dx)+Math.Abs(dy)!=1) continue;
            string rule=b switch
            {
                'D' or 'E'=>key,
                'F'=>key+"+"+def.Need,
                'G'=>key+":2+@"+prefix+"C+@"+prefix+"F+"+def.Need,
                'H'=>"@"+prefix+"G",
                'I'=>"@"+prefix+"H",
                'J'=>SecretTool(i,b),
                'K'=>SecretTool(i,b)+"+"+key,
                _=>"-"
            };
            int cx=a=='I'?Chambers.CenterX(i):13,cy=a=='I'?Chambers.CenterY(i):7;
            room.Doors.Add(new(cx+(cx-1)*dx,cy+(cy-1)*dy,next.Id,new(rule),b is 'J' or 'K'?"secret":"door"));
        }
        var way=Causeway.Plans[i];
        var link=new Rule(nodes['D'].Flag);
        nodes['D'].Doors.Add(new(way.HomeX,way.HomeY,nodes[way.Return].Id,link,"sluice"));
        nodes[way.Return].Doors.Add(new(way.U,way.V,nodes['D'].Id,link,"sluice"));
        var landing=nodes[Chambers.Style(i).Lift];
        Rule power=new(nodes['G'].Flag);
        nodes['A'].Doors.Add(new(20,8,landing.Id,power,"lift"));
        landing.Doors.Add(new(6,10,nodes['A'].Id,power,"lift"));
    }
}
