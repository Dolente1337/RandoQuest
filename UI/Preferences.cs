using static RandoQuest.Canvas;
namespace RandoQuest;

sealed partial class Game
{
    public readonly Bindings Keys;
    public int Music {get=>Keys.Music;set=>Keys.Music=value;}
    public int Effects {get=>Keys.Effects;set=>Keys.Effects=value;}
    Screen preferenceBack;
    int preferenceChoice,option,bind,column,deadline,menuAge=6;
    bool padLabels,capturing,direct;
    (int Row,int Column) conflict=(-1,-1);
    const int Rows=12;
    int Top;
    bool PadTab=>column>=3;
    static readonly string[] preferences={"CONTROLS","MUSIC","SOUND EFFECTS","FULLSCREEN","PIXEL SCALE","CAMERA SHAKE","BACK"};
    public string Key(Act a)=>Bindings.Label(Keys.Keys[(int)a][padLabels?3:0]);
    public string Labels(string text)
    {
        if(text.Contains('{'))
            foreach(var a in Bindings.Actions)
                if(text.Contains("{"+a+"}"))text=text.Replace("{"+a+"}",Key(a));
        return text;
    }
    void QuickSlot(Input input,Item? assign)
    {
        var g=Live!;
        for(int j=0;j<3;j++)
        {
            if(!input.Hit(Act.Slot1+j))continue;
            if(assign!=null)
            {
                if(assign.Kind!="active"){Notify("CHOOSE AN ACTIVE TOOL",65);return;}
                g.Data.Quick[j]=assign.Id;g.SaveNow();
            }
            else
            {
                string tool=g.Data.Quick[j];
                if(!g.Bag.Has(tool)){Notify("ASSIGN A TOOL IN THE INVENTORY",65);return;}
                if(g.Hero.Carry){Notify("SET YOUR LOAD DOWN FIRST",65);return;}
                g.Hero.Active=tool;
            }
            Play(Sound.Select);
        }
    }
    void WriteOptions()
    {
        try{Keys.Write(Storage.Root);}
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){Notify("COULD NOT SAVE SETTINGS");}
    }
    void Preferences(Screen dest)
    {
        preferenceChoice=Choice;preferenceBack=Mode;direct=dest==Screen.Controls;
        Mode=dest;option=bind=Top=0;column=padLabels?3:0;
    }
    void CloseOptions(){Mode=preferenceBack;Choice=preferenceChoice;}
    void OptionInput(Input i)
    {
        if(i.Cancel){CloseOptions();return;}
        option=Wrap(option+i.Vertical,preferences.Length);
        bool click=i.At(61,62,310,154);
        if(click)option=(i.MouseY-62)/22;
        if(click && option is 1 or 2 && i.MouseX>=229 && i.MouseX<=288)
        {
            int volume=Math.Clamp((i.MouseX-230)/5,0,10);
            if(option==1)Music=volume;else Effects=volume;
            WriteOptions();Play(Sound.Select);return;
        }
        int d=click && i.MouseX<298?-1:i.Horizontal;
        if(!click && !i.Accept && d==0)return;
        if(d==0)d=1;
        switch(option)
        {
            case 0:Mode=Screen.Controls;column=padLabels?3:0;return;
            case 1:Music=Wrap(Music+d,11);break;
            case 2:Effects=Wrap(Effects+d,11);break;
            case 3:Keys.Fullscreen=!Keys.Fullscreen;break;
            case 4:Keys.IntegerScale=!Keys.IntegerScale;break;
            case 5:Keys.Shake=!Keys.Shake;break;
            case 6:CloseOptions();return;
        }
        WriteOptions();
    }
    void OptionPage(Canvas c)
    {
        c.Card(44,17,344,236,Sea);
        c.TitleBar(64,34,301,"SETTINGS",Time);
        static string On(bool on)=>on?"ON":"OFF";
        string[] values={">",Music+" / 10",Effects+" / 10",On(Keys.Fullscreen),Keys.IntegerScale?"INTEGER":"FIT",On(Keys.Shake),"<"};
        for(int j=0;j<preferences.Length;j++)Row(c,61,62+22*j,310,preferences[j],j==option,values[j]);
        c.Volume(235,88,Music);c.Volume(235,110,Effects);
        c.Center(Labels("{Interact}  SELECT    {Pause}  BACK"),229,Muted);
    }
    void Capture(Input i)
    {
        if(i.Click==3 || Time>=deadline || i.At(155,164,122,16)){capturing=false;return;}
        if(conflict.Row>=0)
        {
            if(i.Cancel){capturing=false;return;}
            if(!i.Accept && !i.At(155,144,122,17))return;
            var (row,col)=conflict;
            int old=Keys.Keys[bind][column];
            if(old==0 && col is 0 or 3){capturing=false;Notify("PRIMARY BINDINGS CANNOT BE EMPTY",90);return;}
            (Keys.Keys[row][col],Keys.Keys[bind][column])=(old,Keys.Keys[row][col]);
        }
        else
        {
            int k=i.Pressed.FirstOrDefault(b=>b>=4 && (b>=Bindings.Pad)==PadTab);
            if(k==0)return;
            if(k==Keys.Keys[bind][column]){capturing=false;return;}
            conflict=Keys.Find(k);
            if(conflict.Row>=0){deadline=Time+600;return;}
            Keys.Keys[bind][column]=k;
        }
        WriteOptions();capturing=false;Play(Sound.Select);
    }
    void BindingInput(Input i)
    {
        int count=Bindings.Actions.Length;
        if(i.Cancel || i.At(312,225,98,17)){if(direct)CloseOptions();else Mode=Screen.Options;return;}
        if(i.At(21,32,144,16))column=0;
        if(i.At(165,32,170,16))column=3;
        if(i.At(341,32,32,16))bind=Math.Max(0,bind-Rows);
        if(i.At(376,32,34,16))bind=Math.Min(count-1,bind+Rows);
        bind=Wrap(bind+i.Vertical,count+2);
        Top=Math.Clamp(Top,Math.Min(bind, count-1)-Rows+1,Math.Min(bind,count-Rows));
        column=Wrap(column+i.Horizontal,5);
        if(i.Hit(Act.Previous)||i.Hit(Act.Next))column=PadTab?0:3;
        bool click=i.At(21,52,389,Rows*14);
        if(click)
        {
            bind=Top+(i.MouseY-52)/14;
            if(i.MouseX>=147)column=PadTab?3+(i.MouseX-147)/132:(i.MouseX-147)/88;
        }
        if(i.Click==3 && i.MouseX>=147 && i.MouseX<410 && i.MouseY>=52 && i.MouseY<52+Rows*14)
        {
            int row=Top+(i.MouseY-52)/14;
            int cell=PadTab?3+(i.MouseX-147)/132:(i.MouseX-147)/88;
            if(cell is 1 or 2 or 4){Keys.Keys[row][cell]=0;WriteOptions();}
            return;
        }
        if(i.Hit(Act.Hint) && column is 1 or 2 or 4 && bind<count)
        {
            Keys.Keys[bind][column]=0;WriteOptions();return;
        }
        if(i.At(21,225,180,17) || bind==count && i.Accept)
        {
            Keys.Reset();WriteOptions();Notify("CONTROLS RESET",60);return;
        }
        if(!click && !i.Accept)return;
        if(bind>count){if(direct)CloseOptions();else Mode=Screen.Options;return;}
        capturing=true;conflict=(-1,-1);deadline=Time+600;
    }
    void BindingPage(Canvas c)
    {
        c.Card(10,5,412,260,Sea);
        c.Text("CONTROLS",23,16,Gold);c.Right((Math.Min(bind+1,Bindings.Actions.Length))+" / "+Bindings.Actions.Length,407,16,Muted);
        c.Text("KEYBOARD",24,36,PadTab?Muted:Gold);c.Text("CONTROLLER   LT + BUTTON",166,36,PadTab?Gold:Muted);
        c.Text("<<    >>",350,36,Sea);
        c.Box(PadTab?166:24,46,PadTab?143:48,1,Gold);
        int start=PadTab?3:0,w=PadTab?132:88;
        for(int n=0;n<Rows;n++)
        {
            int j=n+Top,y=52+14*n;
            if(j==bind)c.Box(21,y,389,13,Cloth);
            c.Text(Bindings.Names[j],25,y+3,j==bind?Gold:Paper);
            for(int k=start;k<(PadTab?5:3);k++)
            {
                int x=147+(k-start)*w;
                bool selected=j==bind && column==k;
                c.Box(x,y,w-2,13,selected?0x395873:Ink);
                if(selected)c.Frame(x,y,w-2,13,Gold);
                c.Center(Short(Bindings.Label(Keys.Keys[j][k]),w/6-1),y+3,selected?Gold:Sea,1,x+w/2);
            }
        }
        Row(c,21,225,180,"RESTORE DEFAULTS",bind==Bindings.Actions.Length);
        Row(c,312,225,98,"BACK",bind>Bindings.Actions.Length);
        string footer=column is 1 or 2 or 4?"{Interact} CHANGE   {Hint} CLEAR   {Pause} BACK":"{Interact} CHANGE   {Next} DEVICE   {Pause} BACK";
        c.Center(Labels(footer),247,Muted);
        if(!capturing)return;
        c.Shade(0,0,Width,Height,Deep,164);c.Card(42,87,348,104,Gold);
        c.Center(Bindings.Names[bind],99,Gold);
        bool swap=conflict.Row>=0;
        c.Center(swap?"ALREADY USED BY "+Bindings.Names[conflict.Row]:PadTab?"PRESS A BUTTON OR MOVE A STICK":"PRESS A KEY",118);
        if(swap)c.Center(Labels("{Interact}   SWAP"),148,Sea);
        else c.Center("WAITING   "+((deadline-Time+59)/60),148,Sea);
        c.Center(swap?Labels("{Pause}   CANCEL"):"CANCEL",168,Muted);
    }
}
