namespace RandoQuest;

sealed partial class Canvas
{
    static Dictionary<string,string[]> Sheet(string id)=>Catalog.Rows(id).ToDictionary(a=>a[0],a=>a[1].Split('/'));
    static readonly Dictionary<string,string[]> royal=Sheet("nerelle");
    static readonly int[] nacre=Palette("knvbtaswghrf",0x0b102c,0x1e2851,0x126898,0x344ab8,0x10b6bc,0x63ebdb,0xbaffef,0xfffcf1,0xffcf53,0xb06432,0xff7668,0xb63159);
    static int[] Palette(string indices,params int[] colors)
    {
        int[] values=new int[128];
        Array.Fill(values,-1);
        for(int i=0;i<indices.Length;i++)values[indices[i]]=colors[i];
        return values;
    }
    void Stamp(string[] sprite,int x,int y,int[] colors,int dir=1,int scale=1)
    {
        int half=sprite[0].Length/2;
        for(int j=0;j<sprite.Length;j++)
        for(int i=0;i<sprite[j].Length;i++)
        {
            int c=colors[sprite[j][i]];
            if(c<0)continue;
            int px=x+(i-half)*dir*scale;
            if(scale==1)Dot(px,y+j,c);
            else Box(px,y+j*scale,scale,scale,c);
        }
    }
    void Pearl(string id,int x,int y,int sign=1,int size=1)=>Stamp(royal[id],x,y,nacre,sign,size);
}
