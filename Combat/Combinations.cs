using System.Numerics;
namespace RandoQuest;

sealed partial class Battle
{
    void CatchLight()
    {
        foreach(var shot in Shots)
        {
            if(!shot.Hostile || shot.Life<=0 || Vector2.DistanceSquared(P.Pos,shot.Pos)>52*52 || !map.Clear(P.Pos,shot.Pos))continue;
            shot.Life=0;P.Radiance=330;
            Burst(shot.Pos,0xffd074,7);
        }
        if(P.Radiance==330)Play?.Invoke(Sound.Bell);
    }

    void LaunchCharge(Vector2 aim)
    {
        foreach(var bomb in Shots)
        {
            if(bomb.Kind!="bomb" || bomb.Life<=0 || Vector2.DistanceSquared(bomb.Pos,P.Pos)>34*34 ||
                Vector2.Dot(bomb.Pos-P.Pos,aim)<0 || !map.Clear(P.Pos,bomb.Pos))continue;
            bomb.Velocity=aim*4.8f;
            Burst(bomb.Pos,0xffba57,5);
            Play?.Invoke(Sound.Stone);
        }
    }

    bool PrimeCharge(Bolt shot,Vector2 point)
    {
        if(shot.Hostile || shot.Kind is not ("bow" or "fire" or "prism"))return false;
        foreach(var bomb in Shots)
        {
            if(bomb.Kind!="bomb" || bomb.Life<=1 || Vector2.DistanceSquared(point,bomb.Pos)>49 ||
                !map.Clear(point,bomb.Pos))continue;
            bomb.Life=1;shot.Life=0;
            Burst(bomb.Pos,0xffb255,8);
            return true;
        }
        return false;
    }
}
