using System.Numerics;
namespace RandoQuest;

sealed partial class Session
{
    string FieldKey(int i)=>Room.Id+"/"+i;
    void OpenTile(int x,int y)
    {
        var t=Land.Tiles;
        if(!Room.Outside || x<=1 || y<=1 || x>=t.W-2 || y>=t.H-2)return;
        int index=x+y*t.W;
        t[x,y]='.';
        Data.Paths.Add(FieldKey(index));
        Battle.Burst(Terrain.Point(x,y),0xffcf72,15);
    }
    void Ignite(Vector2 point)
    {
        int x=(int)point.X>>4,y=(int)point.Y>>4;
        if(Land.Tiles[x,y] is 'T' or 'i')OpenTile(x,y);
    }
    void Fieldcraft(Input input)
    {
        if(!Room.Outside)return;
        var t=Land.Tiles;
        foreach(var b in Battle.Shots)
        {
            if(b.Kind=="bomb" && !b.Hostile && b.Life==1)
            {
                int cx=(int)b.Pos.X>>4,cy=(int)b.Pos.Y>>4;
                for(int x=cx-2;x<=cx+2;x++)
                for(int y=cy-2;y<=cy+2;y++)
                    if(t[x,y] is '%' or '#' && Vector2.Distance(Terrain.Point(x,y),b.Pos)<36)OpenTile(x,y);
            }
        }
        if(!(input.Hit(Input.X)||input.Hit(Input.K)) || Hero.Active is not ("hook" or "wind"))return;
        if(Hero.Cooldown!=Math.Max(10,(Hero.Active=="hook"?33:34)-4*Bag["coil"]))return;
        bool crossing=false;
        for(int d=6;d<=(Hero.Active=="hook"?104:69);d+=2)
        {
            Vector2 point=Hero.Pos+Hero.Face*d;
            char tile=t[(int)point.X>>4,(int)point.Y>>4];
            if(tile is '~' or '?')
            {
                if(Atlas.Regions[Room.Region].Biome=="lava" && Hero.Active!="wind")break;
                crossing=true;
            }
            else if(!t.Walk((int)point.X>>4,(int)point.Y>>4))break;
            else if(crossing && t.Fits(point))
            {
                for(int j=1;j<d;j+=3)Battle.Sparks.Add(new(Hero.Pos+Hero.Face*j,Vector2.Zero,15,0x88ebff));
                Hero.Pos=point;Hero.Dash=0;Hero.Invuln=Math.Max(Hero.Invuln,17);
                break;
            }
        }
    }
}
