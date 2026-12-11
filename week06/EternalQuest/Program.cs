//SHOWING CREATIVITY AND EXCEEDING REQUIREMENTS: Negative Goals deduct points when users record unwanted habits.
// This encourages users to avoid bad habits while building positive ones.
class Program
{
    static void Main(string[] args)
    {
        List<Goal> goals = new List<Goal>();
        int score = 0;

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nEternal Quest Program");
            Console.WriteLine($"Your score: {score}");
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(goals);
                    break;

                case "2":
                    ListGoals(goals);
                    break;

                case "3":
                    SaveGoals(goals, score);
                    break;

                case "4":
                    score = LoadGoals(goals);
                    break;

                case "5":
                    RecordEvent(goals, ref score);
                    break;

                case "6":
                    running = false;
                    Console.WriteLine("Thank you for using Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    static void CreateGoal(List<Goal> goals)
    {
        Console.WriteLine("\nChoose the type of goal:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.WriteLine("4. Negative Goal");

        Console.Write("Your choice: ");
        string type = Console.ReadLine();

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter description: ");
        string description = Console.ReadLine();

        Console.Write("Enter points: ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            Console.Write("Enter target number of completions: ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("Enter bonus points: ");
            int bonus = int.Parse(Console.ReadLine());

            goals.Add(new ChecklistGoal(
                name, description, points, target, bonus));
        }
        else if (type == "4")
        {

            goals.Add(new NegativeGoal(name, description, points));
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.WriteLine("Goal created successfully!");
    }

    static void ListGoals(List<Goal> goals)
    {
        Console.WriteLine("\nYour Goals:");

        if (goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        for (int i = 0; i < goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {goals[i].GetDetailsString()}");
        }
    }

    static void RecordEvent(List<Goal> goals, ref int score)
    {
        if (goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        ListGoals(goals);

        Console.Write("\nWhich goal did you accomplish or record? ");

        int choice = int.Parse(Console.ReadLine());

        if (choice < 1 || choice > goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int earnedPoints = goals[choice - 1].RecordEvent();

        score += earnedPoints;

        if (earnedPoints > 0)
        {
            Console.WriteLine($"Congratulations! You earned {earnedPoints} points.");
        }
        else if (earnedPoints < 0)
        {
            Console.WriteLine($"You lost {Math.Abs(earnedPoints)} points.");
        }
        else
        {
            Console.WriteLine("No points awarded. This goal may already be complete.");
        }

        Console.WriteLine($"Your new score is {score}.");
    }

    static void SaveGoals(List<Goal> goals, int score)
    {
        Console.Write("Enter filename: ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(score);

            foreach (Goal goal in goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully!");
    }

    static int LoadGoals(List<Goal> goals)
    {
        Console.Write("Enter filename: ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return 0;
        }

        goals.Clear();

        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return 0;
        }

        int score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            switch (parts[0])
            {
                case "SimpleGoal":

                    SimpleGoal simple = new SimpleGoal(
                        parts[1],
                        "",
                        int.Parse(parts[2]));

                    if (bool.Parse(parts[3]))
                    {
                        simple.RecordEvent();
                    }

                    goals.Add(simple);
                    break;

                case "EternalGoal":

                    goals.Add(new EternalGoal(
                        parts[1],
                        "",
                        int.Parse(parts[2])));

                    break;

                case "ChecklistGoal":

                    ChecklistGoal checklist = new ChecklistGoal(
                        parts[1],
                        "",
                        int.Parse(parts[2]),
                        int.Parse(parts[3]),
                        int.Parse(parts[5]));

                    int completed = int.Parse(parts[4]);

                    for (int j = 0; j < completed; j++)
                    {
                        checklist.RecordEvent();
                    }

                    goals.Add(checklist);
                    break;

                case "NegativeGoal":

                    goals.Add(new NegativeGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])));

                    break;
            }
        }

        Console.WriteLine("Goals loaded successfully!");

        return score;
    }
}