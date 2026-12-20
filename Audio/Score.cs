using static System.Math;
namespace RandoQuest;

enum Instrument { Flute, Harp, Strings, Cello, Glass, Bell, Reed, Horn, Lute, Organ, Bass, Drum, Rim, Shaker }
record struct ScoreNote(int Sample,int Hold,Instrument Instrument,int Key,float Volume,bool Combat=false);
sealed record Score(string Id,string Title,int Length,ScoreNote[] Notes)
{
    public const int Rate=44100;
}
static class ScoreBook
{
    static readonly Dictionary<string,int[]> modes=new()
    {
        ["major"]=new[]{0,2,4,5,7,9,11},["minor"]=new[]{0,2,3,5,7,8,10},
        ["dorian"]=new[]{0,2,3,5,7,9,10},["lydian"]=new[]{0,2,4,6,7,9,11},
        ["mixolydian"]=new[]{0,2,4,5,7,9,10},["harmonic"]=new[]{0,2,3,5,7,8,11},
        ["phrygian"]=new[]{0,1,3,5,7,8,10}
    };
    public static readonly Score[] All=Catalog.Rows("music").SelectMany(row=>row[0].StartsWith("day.")
        ? new[]{Compose(row,false),Compose(row,true)} : new[]{Compose(row,false)}).ToArray();
    public static readonly Dictionary<string,int> ById=All.Select((score,index)=>(score.Id,index)).ToDictionary(x=>x.Id,x=>x.index);
    public static string Cue(Game game)
    {
        if(game.Mode==Screen.End)return "ending";
        if(game.Mode==Screen.Opening)return "opening";
        if(game.Mode==Screen.Title || game.Live is not Session session)return "title";
        var boss=session.Battle.Mobs.Find(m=>m.Boss && m.Hp>0);
        if(boss!=null)return "boss."+(boss.Id-17);
        var room=session.Room;
        if(room.Cave)return "cave";
        if(!room.Outside && room.Interior==null)return "dungeon."+room.Dungeon;
        return (room.Layer==1?"echo.":"day.")+room.Region;
    }

    static Score Compose(string[] row,bool echo)
    {
        string id=echo?"echo."+row[0][4..]:row[0];
        int tempo=int.Parse(row[2]),meter=int.Parse(row[3]),tonic=int.Parse(row[4]);
        var scale=modes[row[5]];
        var lead=Enum.Parse<Instrument>(row[6]);
        var backing=Enum.Parse<Instrument>(row[7]);
        string rhythm=row[8];
        if(echo)
        {
            tempo=(int)(tempo*.83);
            tonic-=2;
            scale=scale==modes["minor"] || scale==modes["harmonic"]?modes["dorian"]:modes["minor"];
            lead=lead is Instrument.Bell or Instrument.Glass?Instrument.Flute:Instrument.Glass;
            backing=Instrument.Organ;
            rhythm="drift";
        }
        // The score uses sixteenth notes and zero-based scale degrees. A root suffix
        // raises the chord's third when a phrase calls for a major dominant.
        var sections=new[]{row[9].Split('/'),row[10].Split('/'),row[11].Split('/')};
        if(sections.Any(section=>section.Length!=4))throw new InvalidDataException(id+" needs three four-bar phrases.");
        int[] form=rhythm switch
        {
            "drift"=>new[]{0,0,1,2,1,2,1,0},
            "waltz"=>new[]{0,0,1,0,2,2,1,0},
            "march" or "forge" or "gallop"=>new[]{0,1,0,1,2,2,1,0},
            _=>new[]{0,0,1,1,2,2,1,0}
        };
        var notes=new List<ScoreNote>();
        int beats=meter/4;
        double samplesPerStep=Score.Rate*15d/tempo;
        int Sample(int step)=>(int)Round(step*samplesPerStep);
        int Tone(int degree)
        {
            int octave=(int)Floor(degree/7d);
            return tonic+12*octave+scale[degree-octave*7];
        }
        for(int bar=0;bar<form.Length*4;bar++)
        {
            int section=bar/4,barStart=bar*meter;
            var measure=sections[form[section]][bar%4].Split(':');
            int root=int.Parse(measure[0].TrimEnd('+'));
            bool majorChord=measure[0].EndsWith('+');
            int Chord(int voice)=>voice==2 && majorChord?Tone(root)+4:Tone(root+voice);
            void Add(Instrument instrument,int step,int length,int key,float strength,bool combat=false)
            {
                if(step>=meter || length<=0 || key is <24 or >104)
                    throw new InvalidDataException($"Invalid note in {id}, bar {bar+1}: {step}, {length}, {key}.");
                int at=Sample(barStart+step);
                notes.Add(new(at,Sample(barStart+step+length)-at,instrument,key,strength,combat));
            }

            // Alternate plucked figures with held voicings. Inversions keep the inner
            // voices in one register as the bass moves between chord roots.
            bool suspension=section is 2 or 5 or 7;
            bool full=section is 3 or 5 or 6;
            bool fast=rhythm is "march" or "forge" or "gallop";
            int voicing=root<=3?0:-12;
            int[] shape=rhythm switch
            {
                "waltz"=>new[]{0,4,8}, "sway"=>new[]{0,3,6,10,12},
                "forge"=>new[]{0,3,7,10,14,17}, "gallop"=>new[]{0,2,5,8,10,13,16,18},
                "march"=>new[]{0,2,4,7,8,10,12,15},_=>new[]{0,3,7,10,14,17}
            };
            for(int j=0;j<shape.Length;j++)
            {
                int step=shape[j];
                if(step>=meter || (suspension && j%2==1))continue;
                int interval=(j%4) switch{0=>0,1=>4,2=>2,_=>6};
                int key=Chord(interval)+voicing;
                Add(backing,step,suspension?Max(2,meter-step-1):2,key,j==0?.42f:.28f);
            }
            if(suspension || full)
            {
                Add(Instrument.Strings,0,meter+1,Chord(2)+voicing,.29f);
                Add(echo?Instrument.Organ:Instrument.Strings,1,meter,Chord(4)+voicing,.22f);
            }
            int low=Tone(root)-12;
            if(low>55)low-=12;
            Add(fast?Instrument.Bass:Instrument.Cello,0,fast?3:meter/2,low,fast?.75f:.55f);
            Add(fast?Instrument.Bass:Instrument.Cello,meter/2,fast?3:meter/2,
                section%2==0?low:Chord(4)-(Tone(root)-low),.42f);
            if(fast && full)Add(Instrument.Bass,meter-3,2,low,.43f);

            int position=0;
            var phrase=measure[1].Split(' ',StringSplitOptions.RemoveEmptyEntries);
            for(int i=0;i<phrase.Length;i++)
            {
                var cell=phrase[i].Split('~');
                int length=cell.Length==2?int.Parse(cell[1]):2;
                if(length<=0 || position+length>meter)throw new InvalidDataException($"Measure overflow in {id}: {sections[form[section]][bar%4]}.");
                if(cell[0]!="_")
                {
                    int d=int.Parse(cell[0]);
                    int key=Tone(d);
                    if(majorChord && (d-root+28)%7==2)key=Tone(root)+4+12*(int)Floor((d-root)/7d);
                    var voice=section==4 && !fast?backing:lead;
                    float stress=i==0?.91f:i==phrase.Length-1?.74f:.69f;
                    int hold=fast && length>2?length-1:length;
                    Add(voice,position,hold,key,stress);
                    if(full && i%3==0)
                        Add(Instrument.Strings,position,hold,key-12,.34f);
                    if(section is 1 or 5 && i==phrase.Length-1 && length>=4)
                        Add(echo?Instrument.Glass:Instrument.Harp,position+length/2,length/2,
                            Chord(4)+12,.36f);
                }
                position+=length;
            }
            if(section==7 && bar%4==3)
                Add(Instrument.Strings,meter-4,5,Tone(0),.3f);

            if(fast || rhythm=="sway" && full)
            {
                Add(Instrument.Drum,0,1,43,.66f);
                Add(rhythm=="forge"?Instrument.Rim:Instrument.Drum,meter/2,1,43,.49f);
            }
            if(fast)
                for(int beat=1;beat<beats;beat++)
                    Add(beat%2==0?Instrument.Rim:Instrument.Shaker,4*beat,1,48,.46f);
            if(rhythm!="drift")
            {
                Add(Instrument.Drum,0,1,43,.40f,true);
                Add(Instrument.Shaker,meter-2,1,48,.45f,true);
            }
        }
        return new(id,echo?row[1]+" (Echo)":row[1],Sample(form.Length*4*meter),
            notes.OrderBy(n=>n.Sample).ToArray());
    }
}
