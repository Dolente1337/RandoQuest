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
    public string[] TitleLabels()=>new[]{Slots[Slot] switch
    {
        null=>"STANDARD CAMPAIGN",{Finished:true}=>"POSTGAME",_=>"CONTINUE"
    },"NEW SEED","HOW TO PLAY","SETTINGS","QUIT"};
    void Title(Canvas c)
    {
        c.Logo(Time);
        c.Center(Program.Build,103,Paper,1,216,true);
        c.Card(121,116,190,126,0xbe9272);
        var save=Slots[Slot];
        c.Center("<   SLOT "+(Slot+1)+"   >",129,Sea);
        c.Center(save==null?"EMPTY":Short(save.Config.Seed,14)+"  "+save.Time(),142,Muted);
        var labels=TitleLabels();
        for(int k=0;k<labels.Length;k++) Row(c,134,153+k*16,164,labels[k],TitleOption==k);
        c.Center(Labels("{Interact}  CONFIRM     {Fullscreen}  FULLSCREEN"),250,Paper,1,216,true);
    }
    void SettingsPage(Canvas c)
    {
        c.Card(35,12,362,246,Gold);
        c.Text("NEW RUN",52,26,Gold,2);c.Right("STANDARD  /  LOGIC ON",380,30,Sea);
        string[] values=SetupValues();
        for(int j=0;j<11;j++)Row(c,48,50+j*16,336,SetupNames[j],Choice==j,values[j]);
        c.Center(Editing?"TYPE SEED   CTRL+V   ENTER   ESC":Labels("{West} / {East}  CHANGE    {Interact}  SELECT    {Pause}  BACK"),236,Muted);
    }
    void PausePage(Canvas c,Session g)
    {
        c.Card(55,14,322,242,Sea);
        c.Text("PAUSED",73,28,Gold,2);c.Right(g.Data.Time(),357,32);
        c.Text("SEED   "+g.Data.Config.Seed,75,54,Sea);
        for(int j=0;j<10;j++)
            Row(c,68,71+j*16,296,PauseNames[j],Choice==j,j is 4 or 5?">":"");
        c.Center(Labels("{Interact}  CONFIRM     {Pause}  RESUME"),238,Muted);
    }
    void Guide(Canvas c)
    {
        c.Card(25,11,382,248,Sea);
        c.Text("KEEPER'S GUIDE",43,25,Gold,2);
        string[] a={"{North} {West} {South} {East}","{Attack}","{Roll}","{Interact}","{Use}","{Previous} / {Next}","{Bag}","{Heal}","{Map}","{Hint}","{Pause} / {Save}"};
        string[] b={"MOVE   /   "+Key(Act.Walk)+"  WALK","HOLD TO SLASH","ROLL THROUGH ATTACKS","TALK, OPEN, ACTIVATE","USE EQUIPPED TOOL","SWITCH TOOL","OPEN INVENTORY","USE HERBAL SALVE","MAP AND FAST TRAVEL","HINT OR RESET PUZZLE","MENU / SAVE"};
        for(int j=0;j<a.Length;j++)
        {c.Text(Short(Labels(a[j]),28),44,53+j*13,Sea);c.Text(b[j],222,53+j*13);}
        c.Wrap(Labels("Aim with {AimUp} {AimLeft} {AimDown} {AimRight}. Use {Use} to ring the Dusk Bell at a beacon. Assign quick slots in your inventory."),44,201,57,Muted,10);
        c.Center(Labels("{Interact}  BACK"),240,Gold);
    }
    void Pack(Canvas c,Session g)
    {
        c.Card(24,12,384,246,Sea);c.Text("INVENTORY",42,26,Gold,2);
        c.Right($"{g.Data.Taken.Count} / {g.World.Checks.Count} FINDS",390,30,Sea);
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
        c.Text(a.Name,43,182,Gold);c.Right(a.Kind=="active"?"ACTIVE":"EQUIPMENT",387,182,Sea);
        c.Wrap(Labels(a.Info),43,195,58);
        for(int j=0;j<3;j++)
        {
            int x=47+114*j;
            string tool=g.Data.Quick[j];
            c.Text(Key(Act.Slot1+j),x,222,Sea);
            if(g.Bag.Has(tool))c.Icon(tool,x+80,225);else c.Text("-",x+82,222,Muted);
        }
        c.Center(Labels("SLOT  ASSIGN     {Interact}  EQUIP     {Bag}  CLOSE"),240,Muted);
    }
    void End(Canvas c,Session g)
    {
        c.Card(33,38,366,196,Gold);
        c.Center("THE SEA FALLS",56,Gold,2);
        c.Wrap(Atlas.Vaults[10].Story,55,89,54,Sea);
        c.Wrap("Your father lets go. The sea falls as warm rain. Down at the docks, Ylva counts the boats. For the first time, there is a lantern for each one.",55,122,54);
        c.Center(g.Data.Time()+"   /   "+g.Data.Taken.Count+" FINDS   /   "+g.Data.Deaths+" FALLS",181,Gold);
        c.Center("SEED "+g.Data.Config.Seed,195,Muted);c.Center(Labels("{Interact}  TITLE SCREEN"),214,Paper);
    }
}
