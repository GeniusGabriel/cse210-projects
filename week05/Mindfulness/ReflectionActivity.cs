public class ReflectionActivity : Activity
{
    private string[] _prompts =
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you accomplished something meaningful.",
        "Think of a time when you showed kindness to another person."
    };

    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "How did you feel during this experience?",
        "What did you learn about yourself?",
        "How did this experience help you grow?",
        "What can you do to have a similar experience again?",
        "Who helped you during this experience?",
        "What made this experience challenging?",
        "How did you overcome the challenge?"
    };

    private Random _random = new Random();

    
    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognise the power you have and how you can use it in other aspects of your life."
        )
    {
    }

    
    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();

    
        string prompt = _prompts[_random.Next(_prompts.Length)];

        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");

        Console.ReadLine();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        
        List<string> availableQuestions = new List<string>(_questions);

        while (DateTime.Now < endTime && availableQuestions.Count > 0)
        {
            int index = _random.Next(availableQuestions.Count);

            string question = availableQuestions[index];

          
            availableQuestions.RemoveAt(index);

            Console.WriteLine();
            Console.WriteLine(question);

            ShowSpinner(5);
        }
        DisplayEndingMessage();
    }
}