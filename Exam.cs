public abstract class Exam
{
    public int TimeOfExam { get; set; }          // بالدقايق
    public int NumberOfQuestions { get; set; }
    public Subject Subject { get; set; }
    public List<Question> Questions { get; set; } = new();

    protected Exam(int time, int numberOfQuestions, Subject subject)
    {
        TimeOfExam = time;
        NumberOfQuestions = numberOfQuestions;
        Subject = subject;
    }

    public abstract void ShowExam();

    // بتسأل الطالب وترجّع إجاباته
    protected int[] AskQuestions()
    {
        var userAnswers = new int[Questions.Count];
        for (int i = 0; i < Questions.Count; i++)
        {
            Console.WriteLine($"\nQ{i + 1}: {Questions[i]}");
            Console.Write("Your answer (id): ");
            userAnswers[i] = int.Parse(Console.ReadLine()!);
        }
        return userAnswers;
    }
}