namespace RandoQuest;

sealed class Dice
{
    ulong state;
    public Dice(string seed)
    {
        state=14695981039346656037;
        foreach(byte b in System.Text.Encoding.UTF8.GetBytes(seed)) state=unchecked((state^b)*1099511628211);
    }
    public uint Next()
    {
        unchecked
        {
            ulong z=state+=0x9E3779B97F4A7C15;
            z=(z^(z>>30))*0xBF58476D1CE4E5B9;
            z=(z^(z>>27))*0x94D049BB133111EB;
            return (uint)((z^(z>>31))>>32);
        }
    }
    public int Pick(int n)=>(int)(Next()%(uint)n);
    public T One<T>(IList<T> list)=>list[Pick(list.Count)];
    public void Shuffle<T>(IList<T> list)
    {
        for(int i=list.Count-1;i>0;i--)
        {
            int k=Pick(i+1);
            (list[k],list[i])=(list[i],list[k]);
        }
    }
}
record Settings(string Seed="BEACON",int Difficulty=1,bool Items=true,bool Keys=true,bool Bosses=true,bool Entrances=false,bool Start=false,int Shards=14,bool Timer=true);
