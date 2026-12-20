using static RandoQuest.Canvas;
using static System.Math;
namespace RandoQuest;

sealed partial class Game
{
    Room? previousRoom;
    int[]? outgoing;
    int slideX,slideY;
    void BeginPan(Canvas c)
    {
        if(Mode!=Screen.Play || Live==null || Fade<=0)slideX=slideY=0;
        else if(previousRoom!=null && previousRoom!=Live.Room)
        {
            slideX=slideY=0;
            var door=previousRoom.Doors.Find(d=>d.To==Live.Room.Id);
            if(door?.Kind is "road" or "door" or "secret")
            {
                if(door.X==1)slideX=-1;
                else if(door.X>=25 && door.Y>1 && door.Y<13)slideX=1;
                else if(door.Kind=="road" && door.X==53)slideX=1;
                else if(door.Y==1)slideY=-1;
                else slideY=1;
                outgoing??=new int[Width*Height];
                c.Pixels.CopyTo(outgoing,0);
            }
        }
        previousRoom=Mode==Screen.Play?Live?.Room:null;
    }

    bool Pan(Canvas c)
    {
        if(outgoing==null || slideX==0 && slideY==0)return false;
        double u=Clamp(Fade/13d,0,1);
        u=u*u*(3-2*u);
        int start=Hud*Width;
        if(slideX!=0)
        {
            int old=(int)Round(Width*u),fresh=Width-old;
            for(int y=Hud;y<Height;y++)
            {
                int row=y*Width;
                Array.Copy(c.Pixels,row+(slideX<0?old:0),c.Pixels,row+(slideX>0?old:0),fresh);
                Array.Copy(outgoing,row+(slideX>0?fresh:0),c.Pixels,row+(slideX<0?fresh:0),old);
            }
        }
        else
        {
            int old=Width*(int)Round((Height-Hud)*u),fresh=Width*(Height-Hud)-old;
            Array.Copy(c.Pixels,start+(slideY<0?old:0),c.Pixels,start+(slideY>0?old:0),fresh);
            Array.Copy(outgoing,start+(slideY>0?fresh:0),c.Pixels,start+(slideY<0?fresh:0),old);
        }
        return true;
    }
}
