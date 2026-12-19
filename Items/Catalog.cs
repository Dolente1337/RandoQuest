namespace RandoQuest;

record Item(string Id,string Name,string Kind,int Color,string Info);
record Species(int Id,string Name,int Hp,float Speed,int Color,string Weak,string Info);
static class Catalog
{
    public static IEnumerable<string[]> Rows(string file) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Content","English",file+".txt"))
        .Where(x=>x.Length>0 && !x.StartsWith('#')).Select(x=>x.Split('|'));
    public static int Hex(string s) => Convert.ToInt32(s,16);
    public static readonly Dictionary<string,Item> Items=Rows("items").Select(a=>new Item(a[0],a[1],a[2],Hex(a[3]),a[4])).ToDictionary(i=>i.Id);
    public static readonly Species[] Foes=Rows("foes").Select(a=>new Species(int.Parse(a[0]),a[1],int.Parse(a[2]),int.Parse(a[3])/100f,Hex(a[4]),a[5],a[6])).ToArray();
    public static Item Get(string id) => Items[id.StartsWith("key") ? "key":id];
    public static string Name(string id) => id.StartsWith("key") ? "Key "+(int.Parse(id[3..])+1) : Get(id).Name;
}
