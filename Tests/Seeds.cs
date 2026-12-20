using System.Diagnostics;
namespace RandoQuest;

static partial class Checks
{
    static void Expect(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    public static void Seeds(int count)
    {
        Stopwatch watch=Stopwatch.StartNew();
        int low=1000,high=0,late=0,shuffled=0;
        var layouts=new HashSet<string>();
        for(int n=0;n<count;n++)
        {
            Settings s=new("TEST-"+n,n%3,n%7!=4,n%5!=3,n%4!=3,n%2==0,n%3==0,n%25);
            var run=new Run(s);
            var world=run.World;
            var proof=run.Proof;
            Expect(proof.Won && proof.Found.Count==280 && proof.Inventory["boss"]==10 && proof.Inventory["shard"]==24 && proof.Inventory["star"]==3,s.ToString());
            Expect(Atlas.Tools.All(proof.Inventory.Has),"tool");
            Expect(world.Checks.Values.Count(c=>c.Item.StartsWith("key"))==22,"keys");
            for(int d=0;d<11;d++)
            {
                string key="key"+d;
                var first=world.Rooms["d"+d+".A"].Checks.Concat(world.Rooms["d"+d+".B"].Checks).Concat(world.Rooms["d"+d+".C"].Checks);
                Expect(first.Any(c=>c.Item==key),"First key behind its own lock");
                Expect("ABCDE".Count(role=>world.Rooms["d"+d+"."+role].Checks[0].Item==key)==2,"Second key beyond paired lock");
            }
            Expect(world.Checks.Values.All(c=>c.Item!="" && Catalog.Get(c.Item)!=null),"item");
            Expect(world.Checks.Values.All(c=>c.Royal==(Atlas.Tools.Contains(c.Item) || c.Item=="bow")),"Chest size by reward");
            Expect(world.Rooms.Values.Single(r=>r.Task=="step").Id=="d0.C","Only Bellroot has ordered floor tiles");
            if(!s.Bosses) Expect(world.Checks.Values.All(c=>c.Kind!="Beacon"||c.Item=="shard"),"boss");
            Expect(world.CaveOrder.Distinct().Count()==24 && world.Locations.Distinct().Count()==11,"Entrance bijection");
            if(s.Entrances) {shuffled++;layouts.Add(string.Join(",",world.Locations.Concat(world.CaveOrder.Select(i=>i.ToString()))));}
            if(world.Checks.Values.Any(c=>c.Kind=="Beacon" && Atlas.Tools.Contains(c.Item)))late++;
            Expect(run.Spoiler()==new Run(s).Spoiler(),"repeatability "+s.Seed);
            low=Math.Min(low,proof.Spheres.Count); high=Math.Max(high,proof.Spheres.Count);
        }
        Console.WriteLine($"{count} verified. {shuffled} shuffled entrances ({layouts.Count} layouts), {late} runs with tools on bosses, {low}-{high} spheres, {watch.Elapsed.TotalSeconds:F2}s.");
    }
}
