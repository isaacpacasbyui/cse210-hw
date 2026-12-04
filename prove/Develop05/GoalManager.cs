using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private long _score;
    private const int PointsPerLevel = 500;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        while (true)
        {
            DisplayPlayerInfo();
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            switch (ReadNumber("Select an option: ", 1, 6))
            {
                case 1: CreateGoal(); break;
                case 2: ListGoalDetails(); break;
                case 3: SaveGoals(); break;
                case 4: LoadGoals(); break;
                case 5: RecordEvent(); break;
                case 6: return;
            }
        }
    }

    private long GetLevel()
    {
        return _score / PointsPerLevel + 1;
    }

    private void DisplayPlayerInfo()
    {
        long pointsToNextLevel = PointsPerLevel - _score % PointsPerLevel;
        Console.WriteLine($"\nScore: {_score} | Level: {GetLevel()} | Next level in {pointsToNextLevel} points");
    }

    private void CreateGoal()
    {
        Console.WriteLine("1. Simple Goal\n2. Eternal Goal\n3. Checklist Goal");
        int type = ReadNumber("Goal type: ", 1, 3);
        string name = ReadText("Goal name: ");
        string description = ReadText("Description: ");
        int points = ReadNumber("Points per event: ", 1);

        Goal goal;
        switch (type)
        {
            case 1:
                goal = new SimpleGoal(name, description, points);
                break;
            case 2:
                goal = new EternalGoal(name, description, points);
                break;
            default:
                int target = ReadNumber("Required completions: ", 1);
                int bonus = ReadNumber("Completion bonus: ", 1);
                goal = new ChecklistGoal(name, description, points, target, bonus);
                break;
        }

        _goals.Add(goal);
        Console.WriteLine("Goal created.");
    }

    private void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create or load a goal first.");
            return;
        }

        ListGoalDetails();
        int choice = ReadNumber("Which goal did you accomplish? ", 1, _goals.Count);
        Goal goal = _goals[choice - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        long previousLevel = GetLevel();
        long earned = goal.RecordEvent();
        _score += earned;
        Console.WriteLine($"You earned {earned} points for {goal.GetName()}!");

        if (GetLevel() > previousLevel)
        {
            Console.WriteLine($"Level up! You reached level {GetLevel()}.");
        }
    }

    private void SaveGoals()
    {
        string fileName = ReadText("Save file name: ");
        var lines = new List<string> { _score.ToString() };

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }

        try
        {
            File.WriteAllLines(fileName, lines);
            Console.WriteLine("Goals and score saved.");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
                                      or ArgumentException or NotSupportedException)
        {
            Console.WriteLine($"Could not save: {error.Message}");
        }
    }

    private void LoadGoals()
    {
        string fileName = ReadText("Load file name: ");

        try
        {
            string[] lines = File.ReadAllLines(fileName);
            if (lines.Length == 0 || !long.TryParse(lines[0], out long score) || score < 0)
            {
                throw new FormatException("The file has no valid score.");
            }

            var loadedGoals = new List<Goal>();
            for (int i = 1; i < lines.Length; i++)
            {
                loadedGoals.Add(ParseGoal(lines[i]));
            }

            _goals = loadedGoals;
            _score = score;
            Console.WriteLine("Goals and score loaded.");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
                                      or ArgumentException or NotSupportedException
                                      or FormatException)
        {
            Console.WriteLine($"Could not load: {error.Message}");
        }
    }

    private static Goal ParseGoal(string line)
    {
        string[] fields = line.Split('\t');
        if (fields.Length < 4 || string.IsNullOrWhiteSpace(fields[1])
            || string.IsNullOrWhiteSpace(fields[2])
            || !int.TryParse(fields[3], out int points) || points <= 0)
        {
            throw new FormatException("Invalid goal data.");
        }

        string name = fields[1];
        string description = fields[2];

        switch (fields[0])
        {
            case "SimpleGoal" when fields.Length == 5
                && bool.TryParse(fields[4], out bool isComplete):
                return new SimpleGoal(name, description, points, isComplete);

            case "EternalGoal" when fields.Length == 4:
                return new EternalGoal(name, description, points);

            case "ChecklistGoal" when fields.Length == 7
                && int.TryParse(fields[4], out int target) && target > 0
                && int.TryParse(fields[5], out int bonus) && bonus > 0
                && int.TryParse(fields[6], out int count) && count >= 0 && count <= target:
                return new ChecklistGoal(name, description, points, target, bonus, count);

            default:
                throw new FormatException("Unknown goal type or invalid goal progress.");
        }
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
            if (value.Length > 0 && !value.Contains('\t'))
            {
                return value;
            }

            Console.WriteLine("Enter a value without tab characters.");
        }
    }

    private static int ReadNumber(string prompt, int min, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? throw new EndOfStreamException();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            string range = max == int.MaxValue ? $"at least {min}" : $"from {min} to {max}";
            Console.WriteLine($"Enter a whole number {range}.");
        }
    }
}
