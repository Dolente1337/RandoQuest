namespace RandoQuest;

sealed partial class Canvas
{
    public const int Ink=0x14182b, Deep=0x0c1222,Panel=0x192338,Cloth=0x253651,Muted=0x92aabc,
        Paper=0xfff1cf,Gold=0xffc867,Sea=0x67e2c2,Rose=0xff7875,White=0xfffaf0;
    static readonly Dictionary<char,int[]> Letters=MakeFont();
    static Dictionary<char,int[]> MakeFont()
    {
        string keys="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!?+-,./:()<>[]='_%#";
        string[] lines={
            "0e11111f111111","1e11111e11111e","0f10101010100f","1e11111111111e","1f10101e10101f","1f10101e101010",
            "0f10101311110f","1111111f111111","0e04040404040e","0702020202120c","11121418141211","1010101010101f",
            "111b1515111111","11191513111111","0e11111111110e","1e11111e101010","0e11111115120d","1e11111e141211",
            "0f10100e01011e","1f040404040404","1111111111110e","11111111110a04","1111111515150a","11110a040a1111",
            "11110a04040404","1f01020408101f","0e11131519110e","040c040404040e","0e11010204081f","1e01010e01011e",
            "02060a121f0202","1f101e0101011e","0e10101e11110e","1f010204080808","0e11110e11110e","0e11110f01010e",
            "04040404040004","0e110102040004","0004041f040400",
            "0000001f000000","00000000040408","00000000000c0c","01010204081010","000c0c000c0c00","02040808080402",
            "08040202020408","01020408040201","10080402040810","0e08080808080e","0e02020202020e","00001f001f0000",
            "04040000000000","0000000000001f","18190204081303","0a0a1f0a1f0a0a"
        };
        return keys.Select((c,i)=>(c,i)).ToDictionary(x=>x.c,x=>Enumerable.Range(0,7).Select(k=>Convert.ToInt32(lines[x.i].Substring(k*2,2),16)).ToArray());
    }
    public void Text(string value,int x,int y,int c=Paper,int scale=1,bool shadow=false)
    {
        if(shadow) Text(value,x,y+scale,Deep,scale);
        foreach(char ch in value.ToUpperInvariant())
        {
            if(Letters.TryGetValue(ch,out var rows))
                for(int i=0;i<7;i++)
                for(int k=0;k<5;k++) if((rows[i]&(16>>k))!=0) Box(x+k*scale,y+i*scale,scale,scale,c);
            x+=6*scale;
        }
    }
    public void Center(string s,int y,int color=Paper,int scale=1,int x=216,bool shade=false)
        =>Text(s,x-(s.Length*6-1)*scale/2,y,color,scale,shade);
    public void Right(string s,int x,int y,int color=Paper)=>Text(s,x-s.Length*6+1,y,color);
    public int Wrap(string s,int x,int y,int cols,int color=Paper,int line=12,int visible=int.MaxValue)
    {
        void DrawRow(string row)
        {
            Text(row[..Math.Clamp(visible,0,row.Length)],x,y,color);
            visible=Math.Max(0,visible-row.Length-1);
        }
        string row="";
        foreach(string word in s.Split(' '))
        {
            if(word.Length+row.Length+1>cols){DrawRow(row);y+=line;row="";}
            row+=(row==""?"":" ")+word;
        }
        DrawRow(row);return y+line;
    }
    public void Card(int x,int y,int w,int h,int edge=0x607a8d,int fill=Panel)
    {
        Shade(x+2,y+4,w,h,Deep,112);
        Box(x+2,y,w-4,h,Deep);Box(x,y+2,w,h-4,Deep);
        Box(x+2,y+2,w-4,h-4,fill);
        Box(x+3,y+1,w-6,1,edge);Box(x+3,y+h-2,w-6,1,Mix(edge,Deep,100));
        Box(x+1,y+3,1,h-6,edge);Box(x+w-2,y+3,1,h-6,edge);
        foreach(int i in new[]{x+2,x+w-3})
        {
            Dot(i,y+2,Gold);Dot(i,y+h-3,Gold);
            if(h<45)continue;
            int sign=i==x+2?1:-1;
            for(int j=0;j<2;j++)
            {
                int v=j==0?y+3:y+h-4,k=1-2*j;
                Line(i+sign,v,i+sign*7,v,edge);
                Line(i+sign,v,i+sign,v+6*k,edge);
                Diamond(i+3*sign,v+2*k,2,Deep);Diamond(i+3*sign,v+2*k,1,Gold);
                Dot(i+9*sign,v,Sea);
            }
        }
    }
    public void Star(int x,int y,int r,int col)
    {
        Box(x-r,y,2*r+1,1,col);Box(x,y-r,1,2*r+1,col);
        if(r>=3)Box(x-1,y-1,3,3,col);
        Dot(x,y,White);
    }
    public void Diamond(int x,int y,int r,int col)
    {
        for(int i=-r;i<=r;i++)Box(x-(r-Math.Abs(i)),y+i,2*(r-Math.Abs(i))+1,1,col);
    }
    public void Light(int x,int y,int radius,int tint,int intensity)
    {
        int rr=radius*radius;
        x-=X; y-=Y;
        for(int j=Math.Max(0,y-radius);j<=Math.Min(y+radius,Height-1);j++)
        for(int i=Math.Max(0,x-radius);i<=Math.Min(x+radius,Width-1);i++)
        {
            int v=rr-(i-x)*(i-x)-(j-y)*(j-y);
            if(v<=0)continue;
            int k=j*Width+i;
            int a=v*intensity/rr;
            Pixels[k]=Mix(Pixels[k],tint,a*v/rr);
        }
    }
}
