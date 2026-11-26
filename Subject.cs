public class Subject
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public Exam? Exam { get; set; }

    public Subject(int id, string name)
    {
        SubjectId = id;
        SubjectName = name;
    }

    public void CreateExam()
    {
        Console.Write("Exam type (1-Final, 2-Practical): ");
        int type = int.Parse(Console.ReadLine()!);
        Console.Write("Time (minutes): ");
        int time = int.Parse(Console.ReadLine()!);
        Console.Write("Number of questions: ");
        int count = int.Parse(Console.ReadLine()!);

        Exam = type == 1 ? new FinalExam(time, count, this)
                         : new PracticalExam(time, count, this);

        for (int i = 1; i <= count; i++)
            Exam.Questions.Add(ReadQuestion(i, type == 1));
    }

    private Question ReadQuestion(int number, bool isFinal)
    {
        Console.WriteLine($"\n--- Question {number} ---");
        int qType = 2;                                   // Practical = MCQ فقط
        if (isFinal)
        {
            Console.Write("Type (1-True/False, 2-MCQ): ");
            qType = int.Parse(Console.ReadLine()!);
        }

        Console.Write("Header: ");  string header = Console.ReadLine()!;
        Console.Write("Body: ");    string body = Console.ReadLine()!;
        Console.Write("Mark: ");    int mark = int.Parse(Console.ReadLine()!);

        if (qType == 1)
        {
            Console.Write("Is the statement true? (y/n): ");
            bool isTrue = Console.ReadLine()!.Trim().ToLower() == "y";
            return new TrueFalseQuestion(header, body, mark, isTrue);
        }

        Console.Write("Number of choices: ");
        int n = int.Parse(Console.ReadLine()!);
        var answers = new Answer[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Choice {i + 1}: ");
            answers[i] = new Answer(i + 1, Console.ReadLine()!);
        }
        Console.Write("Right answer id: ");
        int right = int.Parse(Console.ReadLine()!);
        return new MCQQuestion(header, body, mark, answers, right);
    }
}