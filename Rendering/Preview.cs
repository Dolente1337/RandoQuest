namespace RandoQuest;
sealed partial class Game
{
    public void Draw(Canvas c)
    {
        c.Clear(0x12182c);
        if(Live==null)return;
        var t=Live.Land.Tiles;
        t.Camera(c,Live.Hero.Pos);
        for(int y=0;y<t.H;y++)
        for(int x=0;x<t.W;x++)
            c.Box(x*16,y*16,16,16,t.Walk(x,y)?0x6daa60:0x295a58);
        foreach(var m in Live.Battle.Mobs)c.Box((int)m.Pos.X-6,(int)m.Pos.Y-12,12,16,m.Type.Color);
        foreach(var s in Builder.Sites(Live.Room))c.Box(s.X*16,s.Y*16,16,16,s is Door?0x66ccdd:0xf9cd7a);
        c.Box((int)Live.Hero.Pos.X-6,(int)Live.Hero.Pos.Y-13,12,16,0xff8844);
    }
}
