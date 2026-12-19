using System.Numerics;
using System.Runtime.InteropServices;
using static RandoQuest.Sdl;
using static RandoQuest.Bindings;
namespace RandoQuest;

sealed unsafe class Input
{
    public const int Enter=40, Esc=41, Back=42, Tab=43, Space=44, F5=62, F11=68,
        Right=79, Left=80, Down=81, Up=82, A=4, C=6, D=7, E=8, H=11, I=12, J=13, K=14, L=15, M=16, Q=20, R=21, S=22, V=25, W=26, X=27, Z=29, Shift=225;
    public HashSet<int> Pressed=new();
    public HashSet<int> Held=new();
    public Bindings Layout=standard;
    static readonly Bindings standard=new();
    public int MouseX,MouseY,Click;
    readonly HashSet<int> previousPad=new();
    readonly float[] axes=new float[8];
    nint pad;
    public bool ControllerAccept=>PadHit(Act.Interact);
    public bool ControllerCancel=>PadHit(Act.Roll) || PadHit(Act.Pause);
    bool PadHit(Act a)
    {
        var row=Layout.Keys[(int)a];
        return Hit(row[3]) || Hit(row[4]);
    }
    public bool Hit(int key)=>key!=0 && Pressed.Contains(key);
    public bool Is(int key)=>key!=0 && (Held.Contains(key)||Hit(key));
    public bool Hit(Act action)
    {
        foreach(int k in Layout.Keys[(int)action])if(Hit(k))return true;
        return false;
    }
    public bool Is(Act action)
    {
        foreach(int k in Layout.Keys[(int)action])if(Is(k))return true;
        return false;
    }
    public bool Accept=>Hit(Act.Interact)||Hit(Act.Attack);
    public bool Cancel=>Hit(Act.Pause)||Hit(Act.Roll);
    public int Vertical=>(Hit(Act.South)||Hit(Act.AimDown)?1:0)-(Hit(Act.North)||Hit(Act.AimUp)?1:0);
    public int Horizontal=>(Hit(Act.East)||Hit(Act.AimRight)?1:0)-(Hit(Act.West)||Hit(Act.AimLeft)?1:0);
    float Value(Act a,bool keysOnly=false)
    {
        float value=0;
        foreach(int k in Layout.Keys[(int)a])
        {
            if(k==0 || keysOnly && k>=Pad)continue;
            if(k is >=Pad+21 and <=Pad+28 && axes[k-Pad-21]>0)value=Math.Max(value,axes[k-Pad-21]);
            else if(Is(k))return 1;
        }
        return value;
    }
    Vector2 Direction=>new(Value(Act.East)-Value(Act.West),Value(Act.South)-Value(Act.North));
    Vector2 Sight(bool keysOnly)=>new(Value(Act.AimRight,keysOnly)-Value(Act.AimLeft,keysOnly),
        Value(Act.AimDown,keysOnly)-Value(Act.AimUp,keysOnly));
    public Vector2 Move=>Direction is var move && move!=Vector2.Zero?move:Sight(true);
    public Vector2 Aim=>Direction!=Vector2.Zero || Sight(true)==Vector2.Zero?Sight(false):Vector2.Zero;
    public bool At(int x,int y,int w,int h)=>Click==1 && MouseX>=x && MouseX<x+w && MouseY>=y && MouseY<y+h;
    public void ClearEdges(){Pressed.Clear();Click=0;}
    public bool EditSeed(ref string draft,out bool apply)
    {
        apply=Hit(Enter)||ControllerAccept;
        if(apply || Hit(Esc)||ControllerCancel)return true;
        if(Hit(Back) && draft.Length>0)draft=draft[..^1];
        if(Hit(V) && (Is(224)||Is(228)))
        {
            var clip=SDL_GetClipboardText();
            draft=Game.SeedText(Marshal.PtrToStringUTF8(clip)??"");SDL_free(clip);
            return false;
        }
        foreach(int k in Pressed)
            if(k>=4 && k<=39 && draft.Length<24)draft+="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"[k-4];
            else if(k==45 && draft.Length<24)draft+="-";
        return false;
    }
    public void Read(int? device=null)
    {
        Held.Clear();Array.Clear(axes);
        var state=SDL_GetKeyboardState(out int count);
        for(int i=4;i<count;i++)if(state[i]!=0)Held.Add(i);
        if(pad!=0 && SDL_GameControllerGetAttached(pad)==0){SDL_GameControllerClose(pad);pad=0;previousPad.Clear();}
        if(pad==0)
            for(int i=device??0;i<SDL_NumJoysticks() && pad==0;i++)pad=SDL_GameControllerOpen(i);
        if(pad==0)return;
        int bits=0;
        for(int b=0;b<=20;b++)if(SDL_GameControllerGetButton(pad,b)!=0)bits|=1<<b;
        ReadPad(bits,SDL_GameControllerGetAxis(pad,0),SDL_GameControllerGetAxis(pad,1),
            SDL_GameControllerGetAxis(pad,2),SDL_GameControllerGetAxis(pad,3),
            SDL_GameControllerGetAxis(pad,4)>16000,SDL_GameControllerGetAxis(pad,5)>16000);
    }
    public void ReadPad(int bits,int lx,int ly,int rx,int ry,bool lt,bool rt)
    {
        void Button(int id,bool on)
        {
            int code=Pad+id;
            if(!on){previousPad.Remove(code);return;}
            int mapped=lt && (id<11 || id is >=15 and <=20 || id==29)?Chord+id:code;
            Held.Add(mapped);
            if(previousPad.Add(code))Pressed.Add(mapped);
        }
        for(int b=0;b<=20;b++)Button(b,(bits&(1<<b))!=0);
        Button(29,rt);
        void Stick(int offset,int x,int y)
        {
            Vector2 v=new(x/32767f,y/32767f);
            float len=v.Length();
            v=len<.23f?Vector2.Zero:v/len*Math.Clamp((len-.23f)/.72f,0,1);
            for(int j=0;j<4;j++)
            {
                float value=(j switch{0=>-v.X,1=>v.X,2=>-v.Y,_=>v.Y});
                axes[offset+j]=Math.Max(0,value);
                Button(21+offset+j,value>(previousPad.Contains(Pad+21+offset+j)?.23f:.44f));
            }
        }
        Stick(0,lx,ly);Stick(4,rx,ry);
    }
}
