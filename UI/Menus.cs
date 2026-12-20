using static RandoQuest.Canvas;
namespace RandoQuest;

sealed partial class Game
{
    void Row(Canvas c,int x,int y,int w,string s,bool active,string value="")
    {
        if(active)
        {
            c.Box(x,y,w,15,0x274358);c.Box(x,y,2,15,Gold);
            c.Box(x+2,y,w-2,1,0x446877);c.Box(x+2,y+14,w-2,1,0x172b46);
            c.Text(">",x+6+Time/18%2,y+4,Gold);
        }
        c.Text(s,x+17,y+4,active?Gold:Paper);
        c.Right(value,x+w-9,y+4,active?Paper:Sea);
    }
    public string[] TitleLabels()=>new[]{Slots[Slot] switch
    {
        null=>"STANDARD CAMPAIGN",{Finished:true}=>"POSTGAME",_=>"CONTINUE"
    },"NEW SEED","HOW TO PLAY","SETTINGS","QUIT"};
    const int TitleX=29,TitleWidth=181,TitleRows=140,TitleStep=18;
    void Title(Canvas c)
    {
        c.TitleCoast(Time);c.TitleWordmark(Time);
        c.Card(TitleX,105,TitleWidth,127,0x997662,0x172234);
        var save=Slots[Slot];
        c.Center("<    SLOT "+(Slot+1)+"    >",114,Sea,1,TitleX+TitleWidth/2);
        c.Center(save==null?"EMPTY":Short(save.Config.Seed,14)+"  "+save.Time(),125,Paper,1,TitleX+TitleWidth/2);
        c.Line(TitleX+9,135,TitleX+TitleWidth-10,135,0x526576);
        var labels=TitleLabels();
        for(int k=0;k<labels.Length;k++)Row(c,TitleX+7,TitleRows+k*TitleStep,TitleWidth-14,labels[k],TitleOption==k);
        c.Text(Labels("{Roll}  CONFIRM     {Fullscreen}  FULLSCREEN"),TitleX,242,Paper,1,true);
        c.Text(Program.Build,413-Program.Build.Length*6,248,Paper,1,true);
    }
    void SettingsPage(Canvas c)
    {
        c.Card(35,12,362,246,Gold);
        c.Text("NEW RUN",52,26,Gold,2);c.Right("STANDARD  /  LOGIC ON",380,30,Sea);
        string[] values=SetupValues();
        for(int j=0;j<11;j++)Row(c,48,50+j*16,336,SetupNames[j],Choice==j,values[j]);
        c.Center(Editing?"TYPE SEED   CTRL+V   ENTER   ESC":Labels("{Roll}  SELECT    {Pause}  BACK"),236,Muted);
    }
    void PausePage(Canvas c,Session g)
    {
        c.Card(55,14,322,242,Sea);
        c.Text("PAUSED",73,28,Gold,2);c.Right(g.Data.Time(),357,32);
        c.Text("SEED   "+g.Data.Config.Seed,75,54,Sea);
        for(int j=0;j<10;j++)
            Row(c,68,71+j*16,296,PauseNames[j],Choice==j,j is 4 or 5?">":"");
        c.Center(Labels("{Roll}  CONFIRM     {Pause}  RESUME"),238,Muted);
    }
    void Guide(Canvas c)
    {
        c.Card(25,11,382,248,Sea);
        c.TitleBar(43,25,342,"KEEPER'S GUIDE",Time);
        string[] a={"{North} {West} {South} {East}","{Attack}","{Roll}","{Roll}","{Use}","{Previous} / {Next}","{Bag}","{Heal}","{Map}","{Hint}","{Pause} / {Save}"};
        string[] b={"MOVE   /   "+Key(Act.Walk)+"  WALK","HOLD TO SLASH","HOLD TO KEEP ROLLING","PRESS NEARBY TO INTERACT","USE EQUIPPED TOOL","SWITCH TOOL","OPEN INVENTORY","USE HERBAL SALVE","MAP AND FAST TRAVEL","HINT OR RESET PUZZLE","MENU / SAVE"};
        for(int j=0;j<a.Length;j++)
        {c.Text(Short(Labels(a[j]),28),44,53+j*13,Sea);c.Text(b[j],222,53+j*13);}
        c.Wrap(Labels("Aim with {AimUp} {AimLeft} {AimDown} {AimRight}. Use {Use} to ring the Dusk Bell at a beacon. Set slots in your bag."),44,201,57,Muted,10);
        c.Center(Labels("{Roll}  BACK"),240,Gold);
    }
    void End(Canvas c,Session g)
    {
        c.Card(33,38,366,196,Gold);
        c.Center("THE SEA FALLS",56,Gold,2);
        c.Wrap(Atlas.Vaults[10].Story,55,89,54,Sea);
        c.Wrap("Your father lets go. The sea falls as warm rain. Down at the docks, Ylva counts the boats. For the first time, there is a lantern for each one.",55,122,54);
        c.Center(g.Data.Time()+"   /   "+g.Data.Taken.Count+" FINDS   /   "+g.Data.Deaths+" FALLS",181,Gold);
        c.Center("SEED "+g.Data.Config.Seed,195,Muted);c.Center(Labels("{Roll}  TITLE SCREEN"),214,Paper);
    }
}
