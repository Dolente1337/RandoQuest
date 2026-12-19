using static RandoQuest.Sdl;
namespace RandoQuest;

sealed partial class Canvas
{
    static int[] Emblem()
    {
        Canvas c=new();
        c.Clear(Deep);
        c.Diamond(16,16,15,0x366280);
        c.Diamond(16,16,14,Gold);
        c.Diamond(16,16,12,Ink);
        c.Diamond(16,16,10,0x329d9d);
        c.Diamond(16,14,8,Sea);
        c.Diamond(16,14,6,0x1d5367);
        c.Star(16,14,5,White);
        c.Box(15,21,3,7,Gold);
        c.Box(16,21,1,7,White);
        c.Box(18,24,3,2,Gold);
        var data=new int[32*32];
        for(int y=0;y<32;y++)
        for(int x=0;x<32;x++)data[x+y*32]=(c.Pixels[x+y*Width]|unchecked((int)0xff000000));
        return data;
    }
    public static unsafe void SetIcon(nint window)
    {
        int[] pixels=Emblem();
        fixed(int* data=pixels)
        {
            nint icon=SDL_CreateRGBSurfaceFrom(data,32,32,32,128,0xff0000,0xff00,0xff,0xff000000);
            if(icon!=0){SDL_SetWindowIcon(window,icon);SDL_FreeSurface(icon);}
        }
    }
    public static void WriteIcon(string file)
    {
        int[] pixels=Emblem();
        using BinaryWriter output=new(File.Create(file));
        output.Write(new byte[]{0,0,1,0,1,0,32,32,0,0,1,0,32,0});
        output.Write(40+4096+128);output.Write(22);
        output.Write(40);output.Write(32);output.Write(64);
        output.Write((ushort)1);output.Write((ushort)32);
        output.Write(0);output.Write(4096);
        output.Write(new byte[16]);
        for(int y=31;y>=0;y--)
        for(int x=0;x<32;x++)output.Write(pixels[x+32*y]);
        output.Write(new byte[128]);
    }
}
