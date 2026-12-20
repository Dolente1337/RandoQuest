using static System.Math;
namespace RandoQuest;

sealed class MusicPlayer
{
    const int FadeSamples=Score.Rate*5/4;
    readonly Dictionary<int,Track> tracks=new();
    readonly List<Track> audible=new();
    int selected=-1;
    public void Select(int index)
    {
        if(index==selected)return;
        foreach(var track in audible)track.FadeTo(0);
        if(!tracks.TryGetValue(index,out var next))
            tracks.Add(index,next=new Track(ScoreBook.All[index]));
        if(!audible.Contains(next))audible.Add(next);
        next.FadeTo(1);
        selected=index;
    }
    public double Next(double combat)
    {
        double mix=0;
        for(int i=audible.Count-1;i>=0;i--)
        {
            var track=audible[i];
            if(track.Silent){audible.RemoveAt(i);continue;}
            mix+=track.Next(combat);
        }
        return mix;
    }

    sealed class Track(Score score)
    {
        readonly List<NoteVoice> notes=new(20);
        int sample,index,fade=FadeSamples;
        double gain,start,target;
        public bool Silent=>target==0 && fade>=FadeSamples;
        public void FadeTo(double value)
        {
            if(value==target)return;
            start=gain;target=value;fade=0;
        }
        public double Next(double combat)
        {
            if(fade<FadeSamples)
            {
                double t=(double)++fade/FadeSamples;
                gain=start+(target-start)*t*t*(3-2*t);
            }
            while(index<score.Notes.Length && score.Notes[index].Sample==sample)
                notes.Add(new(score.Notes[index++]));
            double value=0;
            for(int i=notes.Count-1;i>=0;i--)
            {
                var note=notes[i];
                value+=note.Next(combat);
                if(note.Finished)
                {
                    notes[i]=notes[^1];
                    notes.RemoveAt(notes.Count-1);
                }
                else notes[i]=note;
            }
            if(++sample==score.Length){sample=index=0;}
            return value*gain;
        }
    }

    readonly record struct Tone(float[] Wave,int Attack,int Decay,int Release,double Sustain,double Volume,int Vibrato);
    const int Size=2048;
    static float[] Wave(params double[] partials)
    {
        var wave=new float[Size+1];
        double gain=partials.Sum(Abs);
        for(int i=0;i<Size;i++)
            for(int j=0;j<partials.Length;j++)
                wave[i]+=(float)(Sin(Tau*i*(j+1)/Size)*partials[j]/gain);
        return wave;
    }
    static Tone Timbre(int a,int d,int r,double sustain,double volume,int vibrato,params double[] partials)
        =>new(Wave(partials),Ms(a),Ms(d),Ms(r),sustain,volume,vibrato);
    static int Ms(int milliseconds)=>milliseconds*Score.Rate/1000;
    static Tone Drum(int duration,int variant,double volume)
    {
        var wave=new float[Ms(duration)+1];
        uint noise=73481;
        double filter=0,phase=0;
        for(int i=0;i<wave.Length-1;i++)
        {
            noise=unchecked(noise*1664525+1013904223);
            double white=noise/2147483648d-1;
            filter+=(white-filter)*.12;
            double t=i/(double)Score.Rate;
            phase+=Tau*(variant==0?57+126*Exp(-t*47):177+65*Exp(-t*60))/Score.Rate;
            double value=variant switch
            {
                0=>.85*Sin(phase)+.2*filter*Exp(-t*55),
                1=>.36*Sin(phase)+.64*(white-filter)*Exp(-t*16),
                _=>.8*(white-filter)+.17*Sin(phase*7.1)
            };
            wave[i]=(float)(value*Min(1,i/96d)*Exp(-6d*i/wave.Length)*(1-i/(double)wave.Length));
        }
        return new(wave,1,1,1,1,volume,0);
    }
    static readonly Tone[] tones=
    {
        Timbre(53,110,110,.78,.26,7,1,.25,.13,.025,.02),
        Timbre(7,430,185,.09,.28,0,1,.54,.30,.15,.075,.035),
        Timbre(112,250,276,.81,.21,5,1,.47,.29,.26,.15,.096,.065,.037),
        Timbre(69,330,190,.73,.28,3,1,.55,.42,.23,.09,.035),
        Timbre(8,610,245,.13,.25,0,1,.14,.54,.10,.045,.02),
        Timbre(4,720,315,.08,.23,0,1,.04,.27,.68,.03,.20,.045),
        Timbre(28,230,106,.65,.25,5,1,.09,.59,.09,.29,.06,.12),
        Timbre(31,225,129,.69,.27,4,1,.68,.48,.31,.16,.07,.06),
        Timbre(5,220,110,.11,.26,0,1,.35,.54,.19,.25,.08,.045),
        Timbre(65,420,290,.80,.20,0,1,.32,.50,.13,.16,.02),
        Timbre(11,240,94,.47,.30,0,1,.30,.23,.075,.04),
        Drum(310,0,.26),Drum(172,1,.19),Drum(107,2,.14)
    };
    static readonly double[] steps=Enumerable.Range(0,128)
        .Select(key=>Size*440*Pow(2,(key-69)/12d)/Score.Rate).ToArray();
    struct NoteVoice
    {
        readonly Tone tone;
        readonly double step,volume;
        readonly int hold,end;
        readonly bool drum,combat;
        double phase;
        int age;
        public NoteVoice(ScoreNote note)
        {
            tone=tones[(int)note.Instrument];
            step=steps[note.Key];volume=note.Volume*tone.Volume;
            drum=note.Instrument>=Instrument.Drum;combat=note.Combat;
            hold=note.Hold;end=drum?tone.Wave.Length-1:hold+tone.Release;
            phase=0;age=0;
        }
        public bool Finished=>age>=end;
        double Level(int t)
        {
            if(t<tone.Attack)return t/(double)tone.Attack;
            double decay=Max(0,1-(t-tone.Attack)/(double)tone.Decay);
            return tone.Sustain+(1-tone.Sustain)*decay*decay;
        }
        public double Next(double intensity)
        {
            double level=combat?intensity:1;
            if(drum)return tone.Wave[age++]*volume*level;
            int p=(int)phase;
            double wave=tone.Wave[p]+(tone.Wave[p+1]-tone.Wave[p])*(phase-p);
            double env=age<hold?Level(age):Level(hold)*(end-age)/tone.Release;
            double bend=tone.Vibrato==0?0:Sin(age*.00074)*tone.Vibrato*.001*Min(1,age/5500d);
            phase+=step*(1+bend);
            if(phase>=Size)phase-=Size;
            age++;
            return wave*volume*level*env;
        }
    }
}
