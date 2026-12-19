using System.Numerics;
namespace RandoQuest;

sealed partial class Session
{
    public bool Molten=>Room.Outside?Atlas.Regions[Room.Region].Biome=="lava":Room.Dungeon is 1 or 4;
    string FieldKey(int i)=>Room.Id+"/"+i;

    void ApplyTerrain()
    {
        var t=Land.Tiles;
        bool lava=Molten;
        for(int i=0;i<t.Cells.Length;i++)
        {
            char cell=t.Cells[i];
            if(cell=='~' && !lava && Bag.Has("tide"))t.Cells[i]='*';
            if((cell is 'T' or 'i' or '%' or ':' or '~' or '?') && Data.Paths.Contains(FieldKey(i)))
                t.Cells[i]=cell=='?'?'^':cell=='~'?'o':'.';
        }
        foreach(var path in Land.Paths)
        foreach(var span in path.Spans)
        {
            if(Data.Paths.Contains(span.Key(Room.Id)))SetSpan(span,span.Result);
            else if(span.Shape.Accepts("tide") && Bag.Has("tide"))SetSpan(span,'w');
        }
    }
    void SetSpan(Crossing span,char tile)
    {
        foreach(var p in span.Tiles)Land.Tiles[(int)p.X>>4,(int)p.Y>>4]=tile;
    }
    void Cross(Crossing span)
    {
        if(!Data.Paths.Add(span.Key(Room.Id)))return;
        SetSpan(span,span.Result);
        foreach(var p in span.Tiles)Battle.Burst(p,span.Result switch{'^'=>0xb997ff,'o'=>0x83eaff,'='=>0xbbd575,_=>0xffb466},5,.68f);
        Sfx(span.Result=='='?Sound.Stone:Sound.Open);
    }
    void OpenTile(int x,int y)
    {
        var t=Land.Tiles;
        if(x<=1 || y<=1 || x>=t.W-2 || y>=t.H-2)return;
        int index=x+y*t.W;
        char cell=t[x,y];
        t[x,y]=cell switch{'?'=>'^','~'=>'o',_=>'.'};
        if(cell!=':')Data.Paths.Add(FieldKey(index));
        Battle.Burst(Terrain.Point(x,y),cell is 'T' or ':'?0xb5e072:0xffcf72,cell==':'?4:12);
        Sfx(cell is 'T' or ':'?Sound.Leaves:Sound.Stone);
    }
    public bool Accessible(Site s)
    {
        var gate=s is Door d?d.Gate:((Check)s).Gate;
        if(s is Door {Kind:"mirror"})return Bag.Has("bell");
        return gate.Ready(Bag) && Land.Route(s)?.Next(Land.Tiles)==null;
    }
    public Crossing? Obstruction()
    {
        Crossing? best=null;
        float reach=48;
        foreach(var path in Land.Paths)
        {
            var span=path.Next(Land.Tiles);
            if(span==null)continue;
            float distance=Vector2.Distance(Hero.Pos,span.Start);
            if(distance<reach){best=span;reach=distance;}
        }
        return best;
    }
    bool UseField(string tool,Vector2 point)
    {
        var t=Land.Tiles;
        if(tool=="fist" && Puzzle is {Task:"stone"} stone && (stone.Carried || Vector2.Distance(Hero.Pos,stone.Block)<27))
            return stone.Grip(Battle);
        if(tool=="fist" && Hero.Carry)
        {
            Hero.Carry=false;
            Battle.Shots.Add(new(Hero.Pos,Hero.Face*3.2f,25,8,"fist",false));
            Sfx(Sound.Stone);return true;
        }
        bool pulse=tool is "lens" or "bell" or "vine" or "lantern" or "fist" or "bomb";
        float radius=tool switch{"fist"=>27,"bomb"=>42,"lantern"=>48,"bell"=>75,_=>98};
        bool impact=false;
        foreach(var path in Land.Paths)
        {
            var span=path.Next(t);
            if(span==null || !span.Shape.Accepts(tool))continue;
            bool hit=pulse?Vector2.Distance(point,span.Start)<radius && t.Clear(point,span.Start)
                && (tool!="fist" || Vector2.Dot(Hero.Face,span.Direction)>.48f && Vector2.Distance(Hero.Pos,span.Tiles[0])<27):
                span.Contains(point);
            if(!hit)continue;
            Cross(span);impact=true;
            if(tool=="fist"){Hero.Carry=true;return true;}
            if(!pulse)return true;
        }
        if(Room.Outside==false && tool=="fist" && Puzzle?.Push==true)return impact;
        if(tool=="fist")
        {
            Vector2 rock=point+Hero.Face*16;
            if(t.At(rock)!='%' || rock.X<32 || rock.Y<32 || rock.X>=(t.W-2)*16 || rock.Y>=(t.H-2)*16)return false;
            OpenTile((int)rock.X>>4,(int)rock.Y>>4);Hero.Carry=true;return true;
        }
        int cx=(int)point.X>>4,cy=(int)point.Y>>4;
        if(tool is "lens" or "bomb")
        {
            int range=tool=="lens"?6:3;
            for(int y=cy-range;y<=cy+range;y++)
            for(int x=cx-range;x<=cx+range;x++)
            {
                if(t[x,y]!=(tool=="lens"?'?':'%'))continue;
                Vector2 v=Terrain.Point(x,y);
                if(Vector2.Distance(v,point)<=radius && (tool=="lens" || t.Clear(point,v-Battle.Dir(v-point)*11)))OpenTile(x,y);
            }
        }
        else if(tool=="fire" && t[cx,cy] is 'T' or 'i' or ':' ||
            tool=="frost" && t[cx,cy]=='~' && Molten)
        {
            OpenTile(cx,cy);return true;
        }
        return impact;
    }
    void Fieldcraft()
    {
        var t=Land.Tiles;
        if(Hero.Landed)
        {
            foreach(var path in Land.Paths)
            foreach(var span in path.Spans)
                if(!span.Open(t) && (span.Shape.Accepts("hook") || span.Shape.Accepts("wind")) && Vector2.Distance(Hero.Pos,span.End)<8)Cross(span);
        }
        if(!Hero.Slashing)return;
        for(int i=7;i<=28;i+=5)
        {
            Vector2 point=Hero.Pos+Battle.Angle(Hero.BladeAngle)*i;
            int x=(int)point.X>>4,y=(int)point.Y>>4;
            if(!t.Walk(x,y))break;
            if(t[x,y]==':')OpenTile(x,y);
        }
    }
}
