namespace RandoQuest;

sealed class Bag
{
    public Dictionary<string,int> Counts {get;set;}=new();
    public int this[string id]=>Counts.GetValueOrDefault(id);
    public bool Has(string id)=>this[id]>0;
    public void Add(string id,int amount=1)=>Counts[id]=this[id]+amount;
    public Bag Copy()=>new(){Counts=new(Counts)};
    public string[] Active()=>Catalog.Items.Values.Where(i=>i.Kind=="active" && Has(i.Id)).Select(i=>i.Id).ToArray();
    public int MaxHp=>10+this["heart"];
}
