using System.Runtime.InteropServices;
namespace RandoQuest;

static unsafe class Sdl
{
    const string Lib = "RQ.SDL";
    static Sdl()
    {
        NativeLibrary.SetDllImportResolver(typeof(Sdl).Assembly, (name, assembly, path) =>
            name == Lib ? NativeLibrary.Load(OperatingSystem.IsWindows() ? Path.Combine(AppContext.BaseDirectory, "SDL2.dll") : "libSDL2-2.0.so.0") : 0);
    }
    [StructLayout(LayoutKind.Explicit, Size=64)]
    public struct Event
    {
        [FieldOffset(0)] public uint Type;
        [FieldOffset(12)] public byte WindowEvent;
        [FieldOffset(13)] public byte Repeat;
        [FieldOffset(16)] public int Key;
        [FieldOffset(16)] public byte Button;
        [FieldOffset(20)] public int X;
        [FieldOffset(24)] public int Y;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct AudioSpec
    {
        public int Frequency;
        public ushort Format;
        public byte Channels, Silence;
        public ushort Samples, Padding;
        public uint Size;
        public nint Callback, User;
    }
    [DllImport(Lib)] public static extern int SDL_Init(uint flags);
    [DllImport(Lib)] public static extern int SDL_InitSubSystem(uint flags);
    [DllImport(Lib)] public static extern void SDL_Quit();
    [DllImport(Lib)] public static extern nint SDL_GetError();
    [DllImport(Lib)] public static extern int SDL_GetDisplayUsableBounds(int display,int* rect);
    [DllImport(Lib)] public static extern void SDL_SetWindowMinimumSize(nint window,int w,int h);
    [DllImport(Lib)] public static extern nint SDL_CreateWindow(string title,int x,int y,int w,int h,uint flags);
    [DllImport(Lib)] public static extern int SDL_SetWindowFullscreen(nint window,uint flags);
    [DllImport(Lib)] public static extern nint SDL_CreateRGBSurfaceFrom(int* ptr,int w,int h,int depth,int pitch,uint r,uint g,uint b,uint a);
    [DllImport(Lib)] public static extern void SDL_SetWindowIcon(nint window,nint icon);
    [DllImport(Lib)] public static extern void SDL_FreeSurface(nint surface);
    [DllImport(Lib)] public static extern void SDL_DestroyWindow(nint window);
    [DllImport(Lib)] public static extern nint SDL_CreateRenderer(nint window,int index,uint flags);
    [DllImport(Lib)] public static extern int SDL_RenderSetLogicalSize(nint renderer,int w,int h);
    [DllImport(Lib)] public static extern int SDL_RenderSetIntegerScale(nint renderer, int enable);
    [DllImport(Lib)] public static extern void SDL_DestroyRenderer(nint renderer);
    [DllImport(Lib)] public static extern nint SDL_CreateTexture(nint renderer,uint format,int access,int w,int h);
    [DllImport(Lib)] public static extern int SDL_UpdateTexture(nint texture,nint rect,int* data,int pitch);
    [DllImport(Lib)] public static extern void SDL_DestroyTexture(nint texture);
    [DllImport(Lib)] public static extern int SDL_RenderClear(nint renderer);
    [DllImport(Lib)] public static extern int SDL_RenderCopy(nint renderer,nint texture,nint src,nint dst);
    [DllImport(Lib)] public static extern void SDL_RenderPresent(nint renderer);
    [DllImport(Lib)] public static extern int SDL_PollEvent(out Event e);
    [DllImport(Lib)] public static extern nint SDL_GetScancodeName(int code);
    [DllImport(Lib)] public static extern byte* SDL_GetKeyboardState(out int n);
    [DllImport(Lib)] public static extern int SDL_SetClipboardText([MarshalAs(UnmanagedType.LPUTF8Str)]string s);
    [DllImport(Lib)] public static extern nint SDL_GetClipboardText();
    [DllImport(Lib)] public static extern void SDL_free(nint p);
    [DllImport(Lib)] public static extern int SDL_NumJoysticks();
    [DllImport(Lib)] public static extern int SDL_JoystickAttachVirtual(int type,int axes,int buttons,int hats);
    [DllImport(Lib)] public static extern int SDL_JoystickDetachVirtual(int index);
    [DllImport(Lib)] public static extern nint SDL_JoystickOpen(int index);
    [DllImport(Lib)] public static extern void SDL_JoystickClose(nint stick);
    [DllImport(Lib)] public static extern int SDL_JoystickSetVirtualButton(nint stick,int button,byte value);
    [DllImport(Lib)] public static extern int SDL_JoystickSetVirtualAxis(nint stick,int axis,short value);
    [DllImport(Lib)] public static extern void SDL_PumpEvents();
    [DllImport(Lib)] public static extern nint SDL_GameControllerOpen(int index);
    [DllImport(Lib)] public static extern void SDL_GameControllerClose(nint pad);
    [DllImport(Lib)] public static extern int SDL_GameControllerGetAttached(nint pad);
    [DllImport(Lib)] public static extern byte SDL_GameControllerGetButton(nint pad,int key);
    [DllImport(Lib)] public static extern short SDL_GameControllerGetAxis(nint pad,int axis);
    [DllImport(Lib)] public static extern uint SDL_OpenAudioDevice(nint name,int capture,ref AudioSpec want,out AudioSpec got,int allowed);
    [DllImport(Lib)] public static extern void SDL_PauseAudioDevice(uint device,int pause);
    [DllImport(Lib)] public static extern void SDL_CloseAudioDevice(uint device);
    [DllImport(Lib)] public static extern uint SDL_GetQueuedAudioSize(uint device);
    [DllImport(Lib)] public static extern int SDL_QueueAudio(uint device,short* data,uint len);
    public static void Check(bool success)
    {
        if(!success) throw new InvalidOperationException(Marshal.PtrToStringUTF8(SDL_GetError()));
    }
}
