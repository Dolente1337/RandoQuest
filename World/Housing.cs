namespace RandoQuest;

record Furnishing(int X,int Y,string Art);
record HousePlan(int X,int Y,string Name,int Color,int Left,int Right,int Top,int Bottom,Furnishing[] Furnishings);

static class Housing
{
    static readonly HousePlan[] wickfield=
    {
        new(21,13,"Ylva's Tailor Shop",0xa94e62,5,21,3,11,new[]{new Furnishing(9,5,"loom"),new(17,5,"shelf"),new(18,9,"bed"),new(8,9,"chest")}),
        new(33,14,"Lamplighter's Home",0x9b713e,6,20,3,11,new[]{new Furnishing(9,5,"hearth"),new(17,5,"shelf"),new(16,8,"table"),new(8,8,"crate")}),
        new(18,26,"The Boathouse",0x45808a,4,22,4,11,new[]{new Furnishing(8,6,"boat"),new(18,6,"rack"),new(18,9,"crate"),new(6,9,"barrel")}),
        new(36,26,"The Net Mender's",0x538979,5,21,3,11,new[]{new Furnishing(8,5,"rack"),new(18,6,"loom"),new(17,9,"table"),new(7,9,"barrel")}),
        new(13,9,"The Keeper's Cottage",0x7d638b,6,20,3,11,new[]{new Furnishing(9,5,"desk"),new(17,5,"hearth"),new(17,9,"bed"),new(8,9,"chest")}),
        new(43,22,"The Apiary Kitchen",0xc48346,5,21,4,11,new[]{new Furnishing(8,6,"hearth"),new(18,6,"shelf"),new(18,9,"table"),new(8,9,"jar")})
    };
    static readonly HousePlan[] claymarket=
    {
        new(16,18,"The Kiln House",0xac6350,5,21,3,11,new[]{new Furnishing(8,5,"hearth"),new(18,5,"kiln"),new(8,9,"jar"),new(18,9,"rack")}),
        new(22,18,"The Dyer's House",0x79689b,6,20,3,11,new[]{new Furnishing(9,5,"loom"),new(17,5,"jar"),new(17,9,"bed"),new(8,9,"shelf")}),
        new(34,16,"The Clay Pantry",0x9e8654,5,21,4,11,new[]{new Furnishing(8,6,"shelf"),new(18,6,"shelf"),new(8,9,"jar"),new(18,9,"barrel")}),
        new(40,16,"Juni's Ledger Room",0x757b57,5,21,3,11,new[]{new Furnishing(10,5,"desk"),new(18,5,"shelf"),new(7,9,"chest"),new(18,9,"crate")}),
        new(28,26,"The Courier's Rest",0x596f9a,6,20,3,11,new[]{new Furnishing(9,5,"desk"),new(17,5,"hearth"),new(8,9,"bed"),new(18,9,"chest")}),
        new(36,24,"The Glazier's Workshop",0x4c8792,4,22,3,11,new[]{new Furnishing(8,5,"kiln"),new(18,5,"rack"),new(8,9,"table"),new(20,8,"jar")}),
        new(12,26,"The Potter's Cottage",0xa15861,5,21,3,11,new[]{new Furnishing(8,5,"bed"),new(18,5,"hearth"),new(8,9,"crate"),new(18,9,"jar")})
    };
    public static IEnumerable<HousePlan> Plots(Room room)
    {
        if(!room.Outside || Atlas.Regions[room.Region].Biome!="town")yield break;
        foreach(var plan in room.Region==5?wickfield:claymarket)
            if(!Builder.Sites(room).Any(site=>site is not Door {Kind:"house"} &&
                Math.Abs(site.X-plan.X)<4 && Math.Abs(site.Y-plan.Y)<5))
                yield return plan;
    }
    public static void Link(Atlas atlas)
    {
        foreach(var outside in atlas.Rooms.Values.Where(room=>room.Outside).ToArray())
        foreach(var plan in Plots(outside).ToArray())
        {
            string id=$"h{outside.Id}.{plan.X}.{plan.Y}";
            var room=new Room(id,plan.Name,outside.Region,outside.Layer){Interior=plan};
            atlas.Rooms.Add(id,room);
            outside.Doors.Add(new(plan.X,plan.Y+1,id,new(),"house"));
            room.Doors.Add(new(13,12,outside.Id,new(),"house-exit"));
        }
    }
    public static Terrain Floor(HousePlan plan)
    {
        Terrain terrain=new(27,15);
        Array.Fill(terrain.Cells,'_');
        for(int y=plan.Top;y<=plan.Bottom;y++)
        for(int x=plan.Left;x<=plan.Right;x++)
            terrain[x,y]=y==plan.Top || x==plan.Left || x==plan.Right || y==plan.Bottom && Math.Abs(x-13)>1?'#':'.';
        terrain[13,12]='+';
        foreach(var furnishing in plan.Furnishings)
            terrain.Props[furnishing.X+furnishing.Y*terrain.W]=(byte)(furnishing.Art is "loom" or "boat" or "bed"?11:8);
        return terrain;
    }
}
