using System.Text.Json;
namespace RandoQuest;

sealed class Save
{
    public int Version {get;set;}=1;
    public Settings Config {get;set;}=new();
    public string Room {get;set;}=Atlas.Home;
    public string Anchor {get;set;}=Atlas.Home;
    public HashSet<string> Seen {get;set;}=new();
    public HashSet<string> Beacons {get;set;}=new();
    public HashSet<string> Taken {get;set;}=new();
    public HashSet<string> Paths {get;set;}=new();
    public Bag Pack {get;set;}=new();
    public int Health {get;set;}
    public int Salves {get;set;}
    public bool Revive {get;set;}
    public string Active {get;set;}="bow";
    public float X {get;set;}
    public float Y {get;set;}
    public long Frames {get;set;}
    public int Deaths {get;set;}
    public int Kills {get;set;}
    public bool Finished {get;set;}
    public string Time()=>$"{Frames/216000:D2}:{Frames/3600%60:D2}:{Frames/60%60:D2}";
}
sealed class Store
{
    public readonly string Root;
    public Store(string? directory=null)
    {
        Root=directory??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RandoQuest");
        Directory.CreateDirectory(Root);
    }
    public string Slot(int slot)=>Path.Combine(Root,$"mira-{slot+1}.json");
    public Save? Load(int slot)
    {
        foreach(string file in new[]{Slot(slot),Slot(slot)+".bak"})
        {
            if(!File.Exists(file)) continue;
            try
            {
                var state=JsonSerializer.Deserialize<Save>(File.ReadAllText(file));
                if(state is {Version:1} && state.Pack.Has("bow")) return state;
            }
            catch(Exception e) when (e is IOException or JsonException) { Console.Error.WriteLine("Unreadable save file. Trying backup."); }
        }
        return null;
    }
    public void Write(int slot,Save state)
    {
        string path=Slot(slot);
        using(var file=new FileStream(path+".tmp",FileMode.Create,FileAccess.Write,FileShare.None))
        {
            JsonSerializer.Serialize(file,state); file.Flush(true);
        }
        if(File.Exists(path)) File.Copy(path,path+".bak",true);
        File.Move(path+".tmp",path,true);
    }
    public string Log(Run run,int slot)
    {
        string path=Path.Combine(Root,$"spoiler-{slot+1}.txt");
        File.WriteAllText(path,run.Spoiler());
        return path;
    }
}
