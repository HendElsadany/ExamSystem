public class FinalExam : Exam
{
    public FinalExam(int time, int count, Subject subject) : base(time, count, subject) { }

    public override void ShowExam()
    {
        Console.WriteLine($"\n===== Final Exam - {Subject.SubjectName} ({TimeOfExam} min) =====");
        int[] userAnswers = AskQuestions();

        int grade = 0, total = 0;
        Console.WriteLine("\n===== Result =====");
        for (int i = 0; i < Questions.Count; i++)
        {
            var q = Questions[i];
            total += q.Mark;
            var chosen = q.AnswerList.FirstOrDefault(a => a.AnswerId == userAnswers[i]);
            Console.WriteLine($"Q{i + 1}: {q.Body}\n   Your answer: {chosen?.AnswerText ?? "-"}");
            if (userAnswers[i] == q.RightAnswer.AnswerId) grade += q.Mark;
        }
        Console.WriteLine($"\nGrade: {grade} / {total}");
    }
}