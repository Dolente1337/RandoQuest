using System.Text;
namespace RandoQuest;

sealed class Run
{
    public readonly Atlas World;
    public readonly Bag Start=new();
    public readonly Proof Proof;
    public Run(Settings s)
    {
        if(s.Shards is <0 or >24 || s.Difficulty is <0 or >2) throw new ArgumentOutOfRangeException(nameof(s));
        World=new Atlas(s);
        Start.Add("blade"); Start.Add("bow"); Start.Add("copper",8);
        if(s.Start)
        {
            var rng=new Dice(s.Seed+"/start");
            Start.Add(rng.One(Atlas.Tools)); Start.Add(rng.One(new[]{"heart","salve","mail","spur","hilt"}));
        }
        var keys=new Dice(s.Seed+"/keys");
        for(int i=0;i<11;i++)
        {
            string first=s.Keys?keys.One(new[]{"A","B","C"}):"B";
            string second=s.Keys?keys.One(new[]{"A","B","C","D","E"}.Where(v=>v!=first).ToArray()):"E";
            foreach(string role in new[]{first,second}) World.Rooms["d"+i+"."+role].Checks.Single().Item="key"+i;
        }
        int shards=24;
        if(!s.Bosses)
            foreach(var c in World.Checks.Values.Where(c=>c.Kind=="Beacon")) {c.Item="shard"; shards--;}
        var loot=new Dice((s.Items?s.Seed:"fixed")+"/loot");
        var sequence=Atlas.Tools.Where(t=>!Start.Has(t)).Concat(new[]{"star","star","star"}).ToList();
        loot.Shuffle(sequence);
        HashSet<string> previous=new();
        foreach(string tool in sequence)
        {
            var p=Solver.Verify(World,Start);
            var open=World.Checks.Values.Where(c=>c.Item=="" && p.Regions.Contains(c.Room) && c.Gate.Allows(p.Inventory)).ToList();
            var fresh=open.Where(c=>!previous.Contains(c.Id)).ToList();
            var pool=fresh.Count>0 && loot.Pick(5)!=0?fresh:open;
            var bosses=pool.Where(c=>c.Kind=="Beacon").ToList();
            if(bosses.Count>0 && loot.Pick(3)!=0) pool=bosses;
            if(pool.Count==0) throw new InvalidDataException("No legal location for "+tool);
            loot.One(pool).Item=tool;
            previous=open.Select(c=>c.Id).ToHashSet();
        }
        var available=World.Checks.Values.Where(c=>c.Item=="" && !c.Room.StartsWith("d10.")).ToList();
        loot.Shuffle(available);
        foreach(var c in available.Take(shards)) c.Item="shard";
        var upgrades=Catalog.Items.Values.Where(v=>v.Kind=="stat").Select(i=>i.Id).ToList();
        upgrades.AddRange("heart heart heart heart heart heart heart heart heart edge edge quiver quiver salve salve coil spur ring".Split());
        loot.Shuffle(upgrades);
        var rest=World.Checks.Values.Where(c=>c.Item=="").ToList();
        loot.Shuffle(rest);
        foreach(Check c in rest.OrderByDescending(c=>c.Kind=="Beacon"))
        {
            if(upgrades.Count>0) {c.Item=upgrades[^1]; upgrades.RemoveAt(upgrades.Count-1);}
            else c.Item=loot.One(new[]{"fruit","nectar","copper","copper"});
        }
        if(!s.Items && s.Bosses)
        {
            var dice=new Dice(s.Seed+"/boss");
            var bossLoot=rest.Where(c=>c.Kind=="Beacon").ToList();
            var mix=bossLoot.Select(c=>c.Item).ToList();
            dice.Shuffle(mix);
            for(int i=0;i<mix.Count;i++) bossLoot[i].Item=mix[i];
        }
        Proof=Solver.Verify(World,Start);
        if(!Proof.Won || Proof.Found.Count!=World.Checks.Count || Proof.Regions.Count!=World.Rooms.Count)
            throw new InvalidDataException("Incomplete seed "+s+" / "+string.Join(" ",World.Rooms.Keys.Except(Proof.Regions)));
    }
    public string Spoiler()
    {
        var sb=new StringBuilder("RANDOQUEST  /  SPOILER\n");
        sb.AppendLine(World.Config.ToString());
        sb.AppendLine("Start  "+string.Join(", ",Start.Counts.Keys.Select(Catalog.Name)));
        sb.AppendLine("\nENTRANCES");
        for(int i=0;i<11;i++) sb.AppendLine(World.Rooms[World.Locations[i]].Label+" -> "+Atlas.Vaults[i].Name);
        for(int i=0;i<24;i++)
        {
            var outer=World.Rooms[Atlas.Field(i%12,i/12)];
            var cave=World.Rooms["c"+World.CaveOrder[i]+".0"];
            sb.AppendLine(outer.Label+" -> "+cave.Name);
        }
        int n=0;
        foreach(var step in Proof.Spheres)
        {
            sb.AppendLine("\nSPHERE "+(++n));
            foreach(string id in step.Tasks) sb.AppendLine("  Clear "+World.Rooms[id].Label+"  ["+id+"]");
            foreach(string id in step.Finds)
            {
                var c=World.Checks[id];
                sb.AppendLine("  "+World.Rooms[c.Room].Label+" / "+c.Kind+" ("+c.X+","+c.Y+") -> "+Catalog.Name(c.Item));
            }
        }
        sb.AppendLine("\n"+Proof.Found.Count+" checks. Final goal "+(Proof.Won?"OK":"LOCKED"));
        return sb.ToString();
    }
}
