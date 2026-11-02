using System;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    protected int GetDuration()
    {
        return _duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();

        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        int duration;

        while (true)
        {
            Console.Write(
                "How long, in seconds, would you like for your session? "
            );

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out duration) && duration > 0)
            {
                _duration = duration;
                break;
            }

            Console.WriteLine(
                "Please enter a positive whole number."
            );
        }

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        ShowSpinner(3);

        Console.WriteLine();
        Console.WriteLine(
            $"You have completed another {_duration} seconds " +
            $"of the {_name}."
        );

        ShowSpinner(3);
        Console.WriteLine();
    }

    public void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };

        // Each animation frame lasts 250 milliseconds.
        // Four frames therefore represent one second.
        for (int second = 0; second < seconds; second++)
        {
            foreach (string frame in frames)
            {
                Console.Write(frame);
                Thread.Sleep(250);
                Console.Write("\b \b");
            }
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int number = seconds; number > 0; number--)
        {
            string text = number.ToString();

            Console.Write(text);
            Thread.Sleep(1000);

            // Erase every digit, including multi-digit numbers.
            Console.Write(new string('\b', text.Length));
            Console.Write(new string(' ', text.Length));
            Console.Write(new string('\b', text.Length));
        }
    }
}