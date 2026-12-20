namespace RandoQuest;

sealed partial class Game
{
    public string Speaker="",Speech="",Topic="";
    public int TalkShown {get;private set;}
    public double SpeechPitch {get;private set;}=350;
    int talkWait,voiceBase;
    bool talkVoiced;

    public void Say(string who,string text,string topic="",bool voiced=false)
    {
        Mode=Screen.Talk;
        Speaker=who;Speech=Labels(text);Topic=topic;
        TalkShown=talkWait=0;
        talkVoiced=voiced;
        voiceBase=235+who.Sum(c=>(int)c)%140;
    }

    void AdvanceTalk(Input input)
    {
        if(Live?.Prize!=null)Live.Age++;
        if(input.Cancel || (input.Accept || input.Hit(Act.Use)) && TalkShown==Speech.Length)
        {
            if(Live!=null)Live.Prize=null;
            Mode=Screen.Play;
            return;
        }
        if(input.Accept || input.Hit(Act.Use)){TalkShown=Speech.Length;return;}
        if(TalkShown>=Speech.Length || talkWait>0 && --talkWait>0)return;
        char glyph=Speech[TalkShown++];
        talkWait=glyph switch{'.' or '!' or '?'=>11,',' or ';'=>6,_=>3};
        if(!talkVoiced || !char.IsLetterOrDigit(glyph))return;
        SpeechPitch=voiceBase+(char.ToUpperInvariant(glyph)+TalkShown*7)%7*16;
        Play(Sound.Speech);
    }
}
