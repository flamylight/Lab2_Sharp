namespace Console;

public class MyLine: IComparable<MyLine>
{
    public string Line { get; private set; }
    public int Length { get; private set; }

    
    public MyLine(string line)
    {
        Line = line;
        Length = line.Length;
    }

    public int CountChar(char ch)
    {
        int count = Line.Count(c => c == ch);
        return count;
    }

    public void Reverse()
    {
        Line = new string(Line.Reverse().ToArray());
    }

    public void AddLine(string newLine)
    {
        Line += newLine;
        Length = Line.Length;
    }

    public override string ToString()
    {
        return Line;
    }

    public int CompareTo(MyLine other)
    {
        return Length.CompareTo(other.Length);
    }
}