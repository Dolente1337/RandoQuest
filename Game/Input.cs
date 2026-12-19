using System.Numerics;
using static RandoQuest.Sdl;
namespace RandoQuest;

sealed unsafe class Input
{
    public const int Enter=40, Esc=41, Back=42, Tab=43, Space=44, F5=62, F11=68,
        Right=79, Left=80, Down=81, Up=82, A=4, C=6, D=7, E=8, H=11, I=12, J=13, K=14, L=15, M=16, Q=20, R=21, S=22, V=25, W=26, X=27, Z=29, Shift=225;
    public HashSet<int> Pressed=new();
    public HashSet<int> Held=new();
    readonly HashSet<int> previousPad=new();
    nint pad;
    public bool ControllerAccept=>previousPad.Contains(E) && Hit(E);
    public bool ControllerCancel=>previousPad.Contains(Shift) && Hit(Shift);
    public bool Hit(int key) => Pressed.Contains(key);
    public bool Is(int key) => Held.Contains(key) || Hit(key);
    public bool Accept => Hit(Enter)||Hit(E)||Hit(Space)||Hit(Z);
    public int Vertical => (Hit(Down)||Hit(S)?1:0) - (Hit(Up)||Hit(W)?1:0);
    public int Horizontal => (Hit(Right)||Hit(D)?1:0) - (Hit(Left)||Hit(A)?1:0);
    public Vector2 Move => new((Is(Right)||Is(D)?1:0)-(Is(Left)||Is(A)?1:0),
                               (Is(Down)||Is(S)?1:0)-(Is(Up)||Is(W)?1:0));
    public void Read()
    {
        Held.Clear();
        var state=SDL_GetKeyboardState(out int count);
        for(int i=0;i<count;i++) if(state[i]!=0) Held.Add(i);
        if(pad!=0 && SDL_GameControllerGetAttached(pad)==0) { SDL_GameControllerClose(pad); pad=0; previousPad.Clear(); }
        if(pad==0)
            for(int i=0;i<SDL_NumJoysticks() && pad==0;i++) pad=SDL_GameControllerOpen(i);
        if(pad==0) return;
        int x=SDL_GameControllerGetAxis(pad,0), y=SDL_GameControllerGetAxis(pad,1);
        void Key(int button,int key,bool axis=false)
        {
            if(axis || (button>=0 && SDL_GameControllerGetButton(pad,button)!=0))
            {
                Held.Add(key);
                if(previousPad.Add(key)) Pressed.Add(key);
            }
            else previousPad.Remove(key);
        }
        Key(0,E); Key(1,Shift); Key(2,Space); Key(3,X); Key(4,M); Key(6,Esc);
        Key(-1,R,SDL_GameControllerGetAxis(pad,5)>16000); Key(-1,F5,SDL_GameControllerGetAxis(pad,4)>16000);
        Key(7,Tab); Key(8,H); Key(9,Q); Key(10,C);
        Key(11,Up,y< -13000); Key(12,Down,y>13000); Key(13,Left,x< -13000); Key(14,Right,x>13000);
    }
}
