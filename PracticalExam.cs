public class PracticalExam : Exam
{
    public PracticalExam(int time, int count, Subject subject) : base(time, count, subject) { }

    public override void ShowExam()
    {
        Console.WriteLine($"\n===== Practical Exam - {Subject.SubjectName} ({TimeOfExam} min) =====");
        AskQuestions();

        Console.WriteLine("\n===== Right Answers =====");
        for (int i = 0; i < Questions.Count; i++)
            Console.WriteLine($"Q{i + 1}: {Questions[i].Body}\n   Right answer: {Questions[i].RightAnswer}");
    }
}