namespace RandoQuest;

record Sphere(List<string> Tasks,List<string> Finds);
record Proof(Bag Inventory,HashSet<string> Regions,List<Sphere> Spheres,HashSet<string> Found)
{
    public bool Won=>Inventory.Has("@"+Atlas.Final);
}

static class Solver
{
    public static HashSet<string> Reach(Atlas world,Bag bag)
    {
        var seen=new HashSet<string>{Atlas.Home};
        Queue<Room> queue=new();
        queue.Enqueue(world.Rooms[Atlas.Home]);
        while(queue.TryDequeue(out var room))
            foreach(var door in room.Doors)
                if(!seen.Contains(door.To) && door.Gate.Allows(bag))
                { seen.Add(door.To); queue.Enqueue(world.Rooms[door.To]); }
        return seen;
    }
    public static void Clear(Room room,Bag bag)
    {
        if(bag.Has(room.Flag)) return;
        bag.Add(room.Flag);
        if(room.Task=="boss" && room.Dungeon<10) bag.Add("boss");
    }
    public static Proof Verify(Atlas world,Bag start,HashSet<string>? claimed=null)
    {
        Bag b=start.Copy();
        HashSet<string> found=claimed==null?new():new(claimed);
        List<Sphere> history=new();
        while(true)
        {
            var reach=Reach(world,b);
            var step=new Sphere(new(),new());
            foreach(string id in reach)
            {
                Room node=world.Rooms[id];
                string tool=Trial.Requirement(node.Task);
                if(node.Task!="" && !b.Has(node.Flag) && (tool=="" || tool=="bow" || b.Has(tool)))step.Tasks.Add(id);
                foreach(var c in node.Checks)
                    if(c.Item!="" && !found.Contains(c.Id) && c.Gate.Allows(b)) step.Finds.Add(c.Id);
            }
            if(step.Tasks.Count+step.Finds.Count==0) return new(b,reach,history,found);
            foreach(string id in step.Tasks) Clear(world.Rooms[id],b);
            foreach(string id in step.Finds){found.Add(id);b.Add(world.Checks[id].Item);}
            history.Add(step);
        }
    }
}
