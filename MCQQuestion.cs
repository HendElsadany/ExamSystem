public class MCQQuestion : Question
{
    public MCQQuestion(string header, string body, int mark, Answer[] answers, int rightAnswerId)
        : base(header, body, mark, answers, rightAnswerId)
    { }
}