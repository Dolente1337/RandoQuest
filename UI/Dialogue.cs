using static RandoQuest.Canvas;
namespace RandoQuest;

sealed partial class Game
{
    public string Speaker="",Speech="",Topic="";
    public int TalkShown {get;private set;}
    public double SpeechPitch {get;private set;}=350;
    int talkWait,voiceBase,talkPage;
    bool talkVoiced;
    string[][] talkPages={new[]{""}};
    bool TalkTreasure=>Live?.Prize?.Chest==true && Catalog.Get(Live.Prize.Item).Kind!="loot";

    public void Say(string who,string text,string topic="",bool voiced=false)
    {
        Mode=Screen.Talk;
        Speaker=who;Topic=topic;
        talkVoiced=voiced;
        voiceBase=235+who.Sum(c=>(int)c)%140;
        talkPages=DialogueRows(Labels(text),TalkTreasure?46:52).Chunk(3).ToArray();
        ShowTalkPage(0);
    }
    static IEnumerable<string> DialogueRows(string text,int columns)
    {
        string row="";
        foreach(string word in text.Split(' ',StringSplitOptions.RemoveEmptyEntries))
        {
            if(row.Length==0){row=word;continue;}
            if(row.Length+1+word.Length<=columns)row+=" "+word;
            else {yield return row;row=word;}
        }
        yield return row;
    }
    void ShowTalkPage(int page)
    {
        talkPage=page;
        Speech=string.Join(" ",talkPages[page]);
        TalkShown=talkWait=0;
    }
    void AdvanceTalk(Input input)
    {
        if(Live?.Prize!=null)Live.Age++;
        bool confirm=input.Accept || input.Hit(Act.Use);
        if(input.Cancel || confirm && TalkShown==Speech.Length && talkPage==talkPages.Length-1)
        {
            if(Live!=null)Live.Prize=null;
            Mode=Screen.Play;
            return;
        }
        if(confirm)
        {
            if(TalkShown<Speech.Length)TalkShown=Speech.Length;
            else ShowTalkPage(talkPage+1);
            return;
        }
        if(TalkShown>=Speech.Length || talkWait>0 && --talkWait>0)return;
        char glyph=Speech[TalkShown++];
        talkWait=glyph switch{'.' or '!' or '?'=>11,',' or ';'=>6,_=>3};
        if(!talkVoiced || !char.IsLetterOrDigit(glyph))return;
        SpeechPitch=voiceBase+(char.ToUpperInvariant(glyph)+TalkShown*7)%7*16;
        Play(Sound.Speech);
    }
    void DrawTalk(Canvas c)
    {
        const int x=48,width=336,bottom=260;
        var rows=talkPages[talkPage];
        bool prize=TalkTreasure;
        int height=35+rows.Length*10,y=bottom-height,edge=prize?Gold:Sea;
        int left=x+(prize?47:12);
        c.Card(x,y,width,height,edge,0x151f33);
        c.Text(Short(Speaker,prize?44:49),left,y+8,edge);
        if(prize)
        {
            int cy=y+height/2-2;
            c.Oval(x+25,cy,14,14,0x25445d);c.Light(x+25,cy,20,Sea,55);
            c.Icon(Live!.Prize!.Item,x+25,cy);
            c.Star(x+35,cy-9,1,Gold);
        }
        int visible=TalkShown;
        for(int i=0;i<rows.Length;i++)
        {
            string row=rows[i];
            c.Text(row[..Math.Clamp(visible,0,row.Length)],left,y+20+i*10,Paper);
            visible=Math.Max(0,visible-row.Length-1);
        }
        string advance=talkPage+1<talkPages.Length?$"{talkPage+1}/{talkPages.Length}  "+Key(Act.Roll)+" >":Key(Act.Roll)+" >";
        c.Text(Short(Labels(Topic),Math.Max(12,50-advance.Length)),x+12,bottom-12,Sea);
        c.Right(advance,x+width-12,bottom-12,Paper);
    }
}
