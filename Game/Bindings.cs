using System.Text.Json;
using System.Runtime.InteropServices;
using static RandoQuest.Input;
namespace RandoQuest;

enum Act
{
    North,South,West,East,Attack,Roll,Use,Bag,Map,Pause,Previous,Next,
    Slot1,Slot2,Slot3,Heal,Hint,Save,Fullscreen,AimUp,AimDown,AimLeft,AimRight,Walk
}

sealed class Bindings
{
    public const int Pad=512,Chord=560;
    public static readonly string[] Names={
        "MOVE UP","MOVE DOWN","MOVE LEFT","MOVE RIGHT","ATTACK","ROLL / INTERACT",
        "USE ITEM","INVENTORY","MAP","PAUSE","PREVIOUS ITEM","NEXT ITEM",
        "QUICK SLOT 1","QUICK SLOT 2","QUICK SLOT 3","HERBAL SALVE","HINT / RESET","SAVE",
        "FULLSCREEN","AIM UP","AIM DOWN","AIM LEFT","AIM RIGHT","WALK"
    };
    public static readonly Act[] Actions=Enum.GetValues<Act>();
    public static readonly int[][] Defaults={
        new[]{W,0,0,Pad+11,Pad+23},new[]{S,0,0,Pad+12,Pad+24},
        new[]{A,0,0,Pad+13,Pad+21},new[]{D,0,0,Pad+14,Pad+22},
        new[]{Space,Z,J,Pad+2,0},new[]{E,Shift,Enter,Pad,0},
        new[]{X,K,0,Pad+3,0},new[]{Tab,I,0,Pad+7,0},new[]{M,0,0,Pad+4,0},
        new[]{Esc,0,0,Pad+6,Pad+1},new[]{Q,0,0,Pad+9,0},new[]{C,0,0,Pad+10,0},
        new[]{30,0,0,Chord+2,0},new[]{31,0,0,Chord+0,0},new[]{32,0,0,Chord+1,0},
        new[]{R,0,0,Pad+29,0},new[]{H,0,0,Pad+8,0},new[]{F5,0,0,Chord+3,0},
        new[]{F11,0,0,Chord+6,0},new[]{Up,0,0,Pad+27,0},new[]{Down,0,0,Pad+28,0},
        new[]{Left,0,0,Pad+25,0},new[]{Right,0,0,Pad+26,0},new[]{224,228,0,Chord+7,0}
    };
    public int[][] Keys {get;set;}=Defaults.Select(a=>a.ToArray()).ToArray();
    public bool IntegerScale {get;set;}
    public bool Fullscreen {get;set;}
    public bool Shake {get;set;}=true;
    public int Music {get;set;}=5;
    public int Effects {get;set;}=7;
    public bool Valid()
    {
        if(Keys==null || Keys.Length!=Actions.Length || Music is <0 or >10 || Effects is <0 or >10)return false;
        HashSet<int> seen=new();
        foreach(var row in Keys)
        {
            if(row==null || row.Length!=5 || row[0]==0 || row[3]==0)return false;
            for(int j=0;j<5;j++)
            {
                int k=row[j];
                if(k==0)continue;
                if(!seen.Add(k) || (j<3?k is <4 or >=Pad:k is <Pad or >=Chord+30 || k>=Pad+30 && k<Chord || k>=Chord+11 && k<=Chord+14 || k>=Chord+21 && k<=Chord+28))return false;
            }
        }
        return true;
    }
    bool Upgrade()
    {
        if(Keys?.Length==Actions.Length+1)
        {
            if(Keys.Any(k=>k==null || k.Length!=5))return false;
            var rows=Keys.ToList();
            var roll=rows[(int)Act.Roll];
            var action=rows[(int)Act.Roll+1];
            rows.RemoveAt((int)Act.Roll+1);
            var pause=rows[(int)Act.Pause];
            int[] primary={action[0],roll[0],action[1],roll[1],action[2],roll[2]};
            var merged=new int[5];
            primary.Where(k=>k!=0).Take(3).ToArray().CopyTo(merged,0);
            merged[3]=action[3];
            if(pause[4]==0 && roll[3]==Pad+1)pause[4]=roll[3];
            merged[4]=pause[4]==roll[3]?action[4]:roll[3];
            rows[(int)Act.Roll]=merged;
            Keys=rows.ToArray();
        }
        return Valid();
    }
    public static Bindings Load(string root)
    {
        try
        {
            string file=Path.Combine(root,"controls.json");
            if(File.Exists(file) && JsonSerializer.Deserialize<Bindings>(File.ReadAllText(file)) is { } config && config.Upgrade())return config;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException){}
        return new();
    }
    public void Write(string root)
    {
        string file=Path.Combine(root,"controls.json");
        File.WriteAllText(file+".tmp",JsonSerializer.Serialize(this));
        File.Move(file+".tmp",file,true);
    }
    public (int Row,int Column) Find(int code)
    {
        for(int i=0;i<Keys.Length;i++)
        {
            int k=Array.IndexOf(Keys[i],code);
            if(k>=0)return(i,k);
        }
        return(-1,-1);
    }
    public void Reset()=>Keys=Defaults.Select(a=>a.ToArray()).ToArray();
    public static string Label(int code)
    {
        if(code==0)return "-";
        if(code>=Chord)return "LT+"+Label(code-Chord+Pad);
        if(code>=Pad)return (code-Pad) switch
        {
            0=>"A",1=>"B",2=>"X",3=>"Y",4=>"VIEW",5=>"GUIDE",6=>"MENU",7=>"L3",8=>"R3",9=>"LB",10=>"RB",
            11=>"DP UP",12=>"DP DOWN",13=>"DP LEFT",14=>"DP RIGHT",15=>"SHARE",
            16 or 17 or 18 or 19=>"PADDLE "+(code-Pad-15),20=>"TOUCH",
            21=>"LS LEFT",22=>"LS RIGHT",23=>"LS UP",24=>"LS DOWN",25=>"RS LEFT",26=>"RS RIGHT",
            27=>"RS UP",28=>"RS DOWN",29=>"RT",_=>"PAD "+(code-Pad)
        };
        if(code is >=4 and <=39)return "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"[code-4].ToString();
        if(code is >=58 and <=69)return "F"+(code-57);
        return code switch
        {
            Enter=>"ENTER",Esc=>"ESC",Back=>"BACKSPACE",Tab=>"TAB",Space=>"SPACE",Shift=>"SHIFT",229=>"R SHIFT",
            224=>"CTRL",228=>"R CTRL",226=>"ALT",230=>"R ALT",Up=>"UP",Down=>"DOWN",Left=>"LEFT",Right=>"RIGHT",
            45=>"MINUS",46=>"EQUALS",47=>"L BRACKET",48=>"R BRACKET",49=>"BACKSLASH",51=>"SEMICOLON",
            52=>"QUOTE",53=>"GRAVE",54=>"COMMA",55=>"PERIOD",56=>"SLASH",57=>"CAPS LOCK",
            _=>KeyName(code)
        };
    }
    static string KeyName(int k)
    {
        string name=Marshal.PtrToStringUTF8(Sdl.SDL_GetScancodeName(k))?.ToUpperInvariant()??"";
        name=name.Replace("KEYPAD ","NUM ").Replace("LEFT ","L ").Replace("RIGHT ","R ");
        return name.Length is >0 and <=11 && name.All(c=>char.IsAsciiLetterOrDigit(c) || " +-/.".Contains(c))?name:"KEY "+k;
    }
}
