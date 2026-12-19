using System.Numerics;
namespace RandoQuest;

static partial class Checks
{
    static void Portraits(string? path=null)
    {
        Canvas c=new();
        c.Clear(Canvas.Panel);
        var poses=Enum.GetValues<Pose>();
        foreach(var pose in poses)
        {
            HashSet<int> frames=new();
            int left=8+(int)pose%3*140,top=3+(int)pose/3*53;
            c.Text(pose.ToString(),left+4,top+3,Canvas.Sea);
            for(int j=0;j<3;j++)
            {
                int x=left+22+j*46,y=top+44;
                var p=new Hero{Pos=new(x,y),Hp=10,Face=Vector2.UnitX,SlashDir=Vector2.UnitX,Step=4+j*10,RollDir=Vector2.UnitX};
                int t=20+j*21;
                switch(pose)
                {
                    case Pose.Idle:p.Face=Vector2.UnitY;break;
                    case Pose.Walk:p.Stride=1;p.Velocity=Vector2.UnitX;break;
                    case Pose.Run:p.Stride=1;p.Velocity=Vector2.UnitX*2;break;
                    case Pose.Roll:p.Roll=21-7*j;break;
                    case Pose.Slash:p.Swing=14-5*j;break;
                    case Pose.Shoot:p.Cast=9-3*j;break;
                    case Pose.Hurt:p.Hurt=9-3*j;break;
                    case Pose.Cast:p.Active="bell";p.Cast=9-3*j;break;
                    case Pose.Swim:p.Stride=2;break;
                    case Pose.Climb:p.Anchor=new(x+16,y-16);p.Pull=14-4*j;break;
                    case Pose.Lift:p.Face=Vector2.UnitY;break;
                    case Pose.Defeat:p.Hp=0;p.Fall=8+j*15;break;
                    case Pose.Glide:p.Glide=23-7*j;break;
                }
                bool water=pose==Pose.Swim,lift=pose==Pose.Lift;
                Expect(Canvas.Action(p,water,lift)==pose,"Wrong animation "+pose);
                c.Player(p,t,water,lift);
                HashCode sample=new();
                for(int v=y-29;v<y+5;v++)
                for(int u=x-15;u<=x+15;u++)sample.Add(c.Pixels[u+v*Canvas.Width]);
                frames.Add(sample.ToHashCode());
            }
            Expect(frames.Count>=2,"Frozen pose "+pose);
        }
        if(path!=null)c.Dump(Path.Combine(path,"nerelle.ppm"));
        Console.WriteLine(poses.Length+" animated poses rendered OK.");
    }
}
