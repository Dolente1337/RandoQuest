namespace RandoQuest;

readonly record struct Term(string Id,int Count)
{
    public static Term Parse(string value)
    {
        string[] s=value.Split(':');
        return new(s[0],s.Length>1?int.Parse(s[1]):1);
    }
    public string Label
    {
        get
        {
            if(Id.StartsWith('@')) return "Clear room "+Id.Split('.')[^1];
            if(Id=="boss") return Count+" beacons";
            return Catalog.Name(Id)+(Count==1?"":" x"+Count);
        }
    }
}
sealed class Rule
{
    public readonly string Text;
    public readonly Term[][] Parts,Conditions;
    public readonly Obstacle[] Terrain;
    public Rule(string text="-")
    {
        Text=text;
        Parts=text.Split('+',StringSplitOptions.RemoveEmptyEntries).Where(t=>t!="-")
            .Select(t=>t.Split('/').Select(Term.Parse).ToArray()).ToArray();
        Conditions=Parts.Where(g=>!Atlas.Tools.Contains(g[0].Id)).ToArray();
        Terrain=Parts.Where(g=>Atlas.Tools.Contains(g[0].Id)).Select(Obstacle.For).ToArray();
    }
    public bool Allows(Bag bag)
    {
        foreach(var obstacle in Terrain)if(!obstacle.Possible(bag))return false;
        return Ready(bag);
    }
    public bool Ready(Bag bag)
    {
        foreach(var group in Conditions)
        {
            bool yes=false;
            foreach(var term in group) if(bag[term.Id]>=term.Count){yes=true;break;}
            if(!yes) return false;
        }
        return true;
    }
    public string Missing(Bag bag)=>string.Join(" + ",Parts.Where(g=>!g.Any(t=>bag[t.Id]>=t.Count))
        .Select(g=>string.Join(" / ",g.Select(t=>t.Label))));
}
