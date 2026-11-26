public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion(string header, string body, int mark, bool correctIsTrue)
        : base(header, body, mark,
               new[] { new Answer(1, "True"), new Answer(2, "False") },
               correctIsTrue ? 1 : 2)
    { }
}