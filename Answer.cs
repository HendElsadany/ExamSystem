public class Answer : ICloneable
{
    public int AnswerId { get; set; }
    public string AnswerText { get; set; }

    public Answer() : this(0, string.Empty) { }   // constructor chaining
    public Answer(int id, string text)
    {
        AnswerId = id;
        AnswerText = text;
    }

    public object Clone() => new Answer(AnswerId, AnswerText);
    public override string ToString() => $"{AnswerId}. {AnswerText}";
}