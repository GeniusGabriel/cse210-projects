public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by guiding your breathing. Clear your mind and focus on breathing slowly."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Breathe in...");
            ShowCountDown(4);

            if (DateTime.Now >= endTime)
                break;

            Console.WriteLine();
            Console.Write("Breathe out...");
            ShowCountDown(4);
        }

        DisplayEndingMessage();
    }
}