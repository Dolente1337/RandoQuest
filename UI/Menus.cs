using static RandoQuest.Canvas;
namespace RandoQuest;

sealed partial class Game
{
    void Row(Canvas c,int x,int y,int w,string s,bool active,string value="")
    {
        if(active)
        {
            c.Box(x,y,w,15,0x344961);c.Box(x,y,2,15,Gold);
            c.Text(">",x+6+Time/18%2,y+4,Gold);
        }
        c.Text(s,x+17,y+4,active?Gold:Paper);
        c.Right(value,x+w-9,y+4,active?Paper:Sea);
    }
    void Title(Canvas c)
    {
        c.Logo(Time);
        c.Card(121,118,190,115,0xbe9272);
        var save=Slots[Slot];
        c.Center("<   PLATS "+(Slot+1)+"   >",129,Sea);
        c.Center(save==null?"TOM":Short(save.Config.Seed,14)+"  "+save.Time(),142,Muted);
        string[] labels={save==null?"STANDARDKAMPANJ":save.Finished?"EFTERSPEL":"FORTSÄTT","NYTT SEED","SÅ SPELAR DU","AVSLUTA"};
        for(int k=0;k<4;k++) Row(c,134,157+k*17,164,labels[k],TitleOption==k);
        c.Center("PILAR  VÄLJ     ENTER  BEKRÄFTA     F11  HELSKÄRM",250,Paper,1,216,true);
    }
    void SettingsPage(Canvas c)
    {
        c.Card(35,12,362,246,Gold);
        c.Text("NY RESA",52,26,Gold,2);c.Right("STANDARD  /  LOGIK PÅ",380,30,Sea);
        string[] values=SetupValues();
        for(int j=0;j<11;j++)Row(c,48,50+j*16,336,SetupNames[j],Choice==j,values[j]);
        c.Center(Editing?"SKRIV SEED   CTRL+V   ENTER   ESC":"PILAR  ÄNDRA     ENTER  VÄLJ     ESC  TILLBAKA",236,Muted);
    }
    void PausePage(Canvas c,Session g)
    {
        c.Card(55,14,322,242,Sea);
        c.Text("PAUS",73,28,Gold,2);c.Right(g.Data.Time(),357,32);
        c.Text("SEED   "+g.Data.Config.Seed,75,54,Sea);
        for(int j=0;j<10;j++)
            Row(c,68,71+j*16,296,PauseNames[j],Choice==j,j switch{4=>Music+" / 10",5=>Effects+" / 10",_=>""});
        c.Center("PILAR  VÄLJ     ENTER  BEKRÄFTA     ESC  SPELA",238,Muted);
    }
    void Guide(Canvas c)
    {
        c.Card(25,11,382,248,Sea);
        c.Text("FYRVAKTARENS BOK",43,25,Gold,2);
        string[] a={"WASD / PILAR","MELLANSLAG / Z","SHIFT","E / ENTER","X / K","Q / C","TAB","R","M","H","ESC / F5"};
        string[] b={"GÅ I ÅTTA RIKTNINGAR","HÅLL FÖR ATT HUGGA","UNDVIK ETT ANFALL","PRATA, ÖPPNA, AKTIVERA","ANVÄND VALT VERKTYG","BYT VERKTYG","ÖPPNA VÄSKAN","ANVÄND VÄXTSALVA","KARTA OCH SNABBRESA","RÅD ELLER ÅTERSTÄLL PUSSEL","MENY / SPARA"};
        for(int j=0;j<a.Length;j++)
        {c.Text(a[j],44,56+j*13,Sea);c.Text(b[j],183,56+j*13);}
        c.Wrap("Vila vid en fyr med E. Klockan byter dag mot eko. Nycklar och verktyg används automatiskt vid portar.",44,205,57,Muted,10);
        c.Center("ENTER  TILLBAKA",240,Gold);
    }
    void Pack(Canvas c,Session g)
    {
        c.Card(24,12,384,246,Sea);c.Text("VÄSKA",42,26,Gold,2);
        c.Right($"{g.Data.Taken.Count} / {g.World.Checks.Count} FYND",390,30,Sea);
        Item[] items=Owned();
        for(int i=0;i<items.Length;i++)
        {
            int x=43+i%8*44,y=53+i/8*31;
            bool on=Choice==i,held=items[i].Id==g.Hero.Active;
            c.Box(x,y,38,27,on?Cloth:Ink);c.Frame(x,y,38,27,on?Gold:held?Sea:0x35455d);
            c.Icon(items[i].Id,x+17,y+13);
            if(held)c.Diamond(x+4,y+4,2,Sea);
            if(g.Bag[items[i].Id]>1)c.Right(g.Bag[items[i].Id].ToString(),x+35,y+18,Paper);
        }
        var a=items[Choice];
        c.Text(a.Name,43,182,Gold);c.Right(a.Kind=="active"?"AKTIV":"UTRUSTNING",387,182,Sea);
        c.Wrap(a.Info,43,197,58);
        c.Center("PILAR  VÄLJ     E  UTRUSTA     TAB  STÄNG",237,Muted);
    }
    void End(Canvas c,Session g)
    {
        c.Card(33,38,366,196,Gold);
        c.Center("HAVET FALLER",56,Gold,2);
        c.Wrap(Atlas.Vaults[10].Story,55,89,54,Sea);
        c.Wrap("När din far släpper repet faller havet som varmt regn. I hamnen står Ylva och räknar båtarna. För första gången räcker lyktorna till.",55,122,54);
        c.Center(g.Data.Time()+"   /   "+g.Data.Taken.Count+" FYND   /   "+g.Data.Deaths+" FALL",181,Gold);
        c.Center("SEED "+g.Data.Config.Seed,195,Muted);c.Center("ENTER  TITELSKÄRM",214,Paper);
    }
}
