using static RandoQuest.Canvas;
using static System.Math;
namespace RandoQuest;

sealed partial class Canvas
{
    public void Portrait(int x,int y,int t,int scale=1,bool side=false)
        =>Crown(x,y,-1,side,false,false,t,scale);

    public void Overlook(int t)
    {
        int x=363,y=214;
        for(int j=0;j<24;j++)
        {
            int w=21+j+Noise(j/3,23)%6;
            Box(x-w,y+j,2*w,4,0x151b37);
            Box(x-w,y+j,2,2,0x344563);
            if(j<5)Box(x-w,y+j,2*w,2,j==0?0xc58571:0x5e4864);
        }
        for(int j=0;j<13;j++)
        {
            int u=x-18+Noise(j,85)%48;
            Line(u,y-1,u+1,y-Noise(j,18)%7-1,0x408271);
        }
        for(int sign=-1;sign<=1;sign+=2)Pearl("boot",x+sign*5,y-12,sign,2);
        for(int j=27;j>5;j--)
        {
            int v=y-23+(int)(Sin(t*.061+j*.22)*4)+j/6;
            Box(x+j,v,2,8,Ink);Box(x+j,v+2,2,4,0x1765ac);Box(x+j,v+2,2,2,Sea);
        }
        Pearl("streamer",x+28,y-24+(int)(Sin(t*.061+6)*4),-1,2);
        Pearl("tunic",x,y-32,-1,2);
        Pearl("boot",x+3,y-23,-1,2);
        Portrait(x-1,y-54+(int)Round(Sin(t*.061)),t,2,true);
        Light(x-15,y-38,43,0xffb27b,45);
    }
    public void TitleBar(int x,int y,int width,string name,int t)
    {
        Text(name,x,y,Gold,2);
        int start=x+name.Length*12+10;
        Box(start,y+7,width+x-start,1,0x436176);
        for(int i=0;i<3;i++)
        {
            int u=x+width-i*8;
            Diamond(u,y+7,4,Panel);Diamond(u,y+7,2,i==t/26%3?Gold:Sea);
        }
    }
    public void Life(int x,int y,Hero p,int width)
    {
        int hp=p.Bag.MaxHp;
        for(int i=0;i<hp;i++)
        {
            int u=x+(2*i+1)*width/(2*hp);
            int size=width/hp>=6?2:1;
            bool on=i<p.Hp;
            int edge=on?0xaa3057:0x493450;
            Box(u-size,y+1,size*2+1,4,edge);
            Box(u-size+1,y+5,2*size-1,1,edge);Dot(u,y+6,edge);
            for(int j=-1;j<=1;j+=2)Box(u+(j>0?1:-size),y,size,3,on?0xff6970:0x6a506a);
            Box(u-size,y+2,2*size+1,2,on?Rose:0x573e56);
            Dot(u-1,y+1,on?0xffe6bc:0x816484);
        }
    }
    public void Inset(int x,int y,int w,int h,int color)
    {
        Box(x,y,w,h,Ink);Box(x+2,y+2,w-4,h-4,0x152037);
        Frame(x,y,w,h,color);
        for(int i=0;i<2;i++)
        for(int j=0;j<2;j++)
        {
            int u=x+i*(w-1),v=y+j*(h-1);
            Dot(u,v,Panel);
            Dot(u+1-2*i,v+1-2*j,Mix(color,Paper,74));
        }
    }
    public void Volume(int x,int y,int value)
    {
        for(int i=0;i<10;i++)
        {
            int h=i/2+4;
            Box(x+i*5,y+7-h,4,h,i<value?Sea:0x364459);
            if(i<value)Box(x+i*5,y+7-h,4,1,Paper);
        }
    }
}
sealed partial class Game
{
    void Pack(Canvas c,Session g)
    {
        var p=g.Hero;
        c.Card(12,7,408,256,Sea);
        c.TitleBar(28,21,236,"INVENTORY",Time);
        c.Right($"{g.Data.Taken.Count} / {g.World.Checks.Count} FINDS",403,25,Sea);
        c.Inset(28,46,87,117,0x3c6171);
        c.Light(71,76,45,0x2cc6d7,70);
        c.Portrait(70,62,Time,2);
        c.Center("NERELLE",96,Gold,1,71);
        c.Life(36,111,p,71);
        c.Center($"HP  {Max(0,p.Hp)} / {p.Bag.MaxHp}",122,Paper,1,71);
        c.Icon("blade",44,146);c.Icon(p.Active,70,146);
        if(p.Bag.Has("tide"))c.Icon("tide",97,146);
        else if(p.Bag.Has("mail"))c.Icon("mail",97,146);
        else c.Diamond(97,146,2,Muted);
        Item[] items=Owned();
        for(int i=0;i<items.Length;i++)
        {
            int x=126+i%8*35,y=46+i/8*30;
            bool on=Choice==i,held=items[i].Id==p.Active;
            c.Inset(x,y,32,27,on?Gold:held?Sea:0x364960);
            if(on)
            {
                c.Box(x+2,y+2,28,23,0x423853);c.Light(x+16,y+13,17,Gold,38);
                c.Star(x+3,y+3,Time%48<24?2:1,Gold);
            }
            c.Icon(items[i].Id,x+15,y+13-(on?Time/19%2:0));
            if(held)c.Diamond(x+27,y+4,2,Sea);
            if(g.Bag[items[i].Id]>1)c.Right(g.Bag[items[i].Id].ToString(),x+29,y+18,Paper);
        }
        var a=items[Choice];
        c.Text(a.Name,29,174,Gold);
        c.Right(a.Kind=="active"?"ACTIVE TOOL":"EQUIPMENT",401,174,Sea);
        c.Wrap(Labels(a.Info),29,187,62,Paper,10);
        c.Text("QUICK",29,218,Sea);c.Text("SLOTS",29,228,Sea);
        for(int j=0;j<3;j++)
        {
            int x=77+110*j;
            string tool=g.Data.Quick[j];
            c.Inset(x,215,104,23,tool==p.Active?Sea:0x364960);
            c.Text(Key(Act.Slot1+j),x+7,223,Gold);
            if(g.Bag.Has(tool))c.Icon(tool,x+89,226);else c.Text("-",x+87,223,Muted);
        }
        c.Center(Labels("SLOT TO ASSIGN    {Roll}  EQUIP    {Bag}  CLOSE"),245,Muted);
    }
    void HudBar(Canvas c,Session g)
    {
        Hero p=g.Hero;
        c.Box(0,0,432,30,Deep);c.Box(0,28,432,1,0x35526a);
        c.Light(17,14,16,0x387daf,73);c.Portrait(17,10,Time);
        c.Life(35,15,p,74);c.Text($"{Max(0,p.Hp)}/{p.Bag.MaxHp}",35,5,Paper);
        int rest=p.Bag.Has("wing")?35:48;
        c.Box(35,23,74,2,Cloth);
        c.Box(35,23,Max(0,74-p.Rest*74/rest),2,p.Rest>0?Muted:Sea);
        if(p.Opening>0)c.Text("RIPOSTE",66,5,Gold);
        c.Inset(118,3,23,23,0x426580);c.Icon(p.Active,129,14);
        c.Text(Short(Catalog.Name(p.Active),15),147,5,Paper);
        c.Text(Key(Act.Use),147,15,Gold);
        if(p.Radiance>0)c.Star(139,5,3,Gold);
        c.Box(147,23,76,2,Cloth);
        c.Box(147,23,Max(0,76-p.Cooldown*76/62),2,p.Cooldown>0?Muted:Sea);
        c.Star(243,9,4,Sea);c.Dot(243,8,White);c.Text(g.Bag["shard"]+"/"+g.Data.Config.Shards,252,6);
        c.Oval(243,22,4,1,Gold);c.Box(241,19,5,3,0xba6741);c.Diamond(243,18,3,Gold);c.Dot(242,17,Paper);c.Text(g.Bag["boss"]+"/10",252,17);
        string healing=Key(Act.Heal)+" "+p.Salves;
        c.Text(healing,healing.Length>13?286:292,6,Sea);
        c.Text(g.Room.Dungeon>=0?"K "+g.Bag["key"+g.Room.Dungeon]+"/2":"C "+g.Bag["copper"],292,17,Gold);
        c.Right(g.Data.Config.Timer?g.Data.Time():g.Room.Layer==0?"DAY":"ECHO",424,6,Paper);
        string binds=Labels("{Map} MAP  {Bag} BAG");
        if(binds.Length>16)binds=Labels(Time%240<120?"{Map} MAP":"{Bag} BAG");
        c.Right(binds,424,17,Muted);
    }
}
