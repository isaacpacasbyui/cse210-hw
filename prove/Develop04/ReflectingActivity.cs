using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times " +
            "when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience " +
            "that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    private List<string> _availableQuestions =
        new List<string>();

    private Random _random = new Random();

    public ReflectingActivity()
        : base(
            "Reflecting Activity",
            "This activity will help you reflect on times in your " +
            "life when you have shown strength and resilience. " +
            "This will help you recognize the power you have and " +
            "how you can use it in other aspects of your life."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        // Begin each session with all questions available.
        _availableQuestions = new List<string>(_questions);

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
        Console.WriteLine();

        Console.WriteLine(
            "When you have something in mind, press Enter to continue."
        );

        Console.ReadLine();

        Console.WriteLine();
        Console.WriteLine(
            "Now ponder the following questions about this experience."
        );

        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();
        Console.WriteLine();

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            Console.Write($"> {GetRandomQuestion()} ");

            double remaining =
                GetDuration() - timer.Elapsed.TotalSeconds;

            int seconds = (int)Math.Ceiling(
                Math.Min(8.0, Math.Max(0.0, remaining))
            );

            ShowSpinner(seconds);
            Console.WriteLine();
        }

        timer.Stop();

        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }

    private string GetRandomQuestion()
    {
        // Refill only after every question has been used.
        if (_availableQuestions.Count == 0)
        {
            _availableQuestions = new List<string>(_questions);
        }

        int index = _random.Next(_availableQuestions.Count);

        string question = _availableQuestions[index];

        // Removing the selected question prevents early repetition.
        _availableQuestions.RemoveAt(index);

        return question;
    }
}