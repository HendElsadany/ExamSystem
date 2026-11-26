public abstract class Question : ICloneable, IComparable<Question>
{
    public string Header { get; set; }
    public string Body { get; set; }
    public int Mark { get; set; }
    public Answer[] AnswerList { get; set; }
    public Answer RightAnswer { get; set; }

    protected Question(string header, string body, int mark, Answer[] answers, int rightAnswerId)
    {
        Header = header;
        Body = body;
        Mark = mark;
        AnswerList = answers;
        RightAnswer = answers.First(a => a.AnswerId == rightAnswerId);
    }

    public object Clone()
    {
        var copy = (Question)MemberwiseClone();
        copy.AnswerList = AnswerList.Select(a => (Answer)a.Clone()).ToArray();
        copy.RightAnswer = copy.AnswerList.First(a => a.AnswerId == RightAnswer.AnswerId);
        return copy;
    }

    public int CompareTo(Question? other) => other is null ? 1 : Mark.CompareTo(other.Mark);

    public override string ToString()
    {
        string s = $"{Header}\n{Body} (Mark: {Mark})\n";
        foreach (var a in AnswerList) s += $"   {a}\n";
        return s;
    }
}