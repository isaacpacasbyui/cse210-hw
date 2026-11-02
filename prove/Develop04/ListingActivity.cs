using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    private List<string> _items = new List<string>();

    private Random _random = new Random();

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good " +
            "things in your life by having you list as many " +
            "things as you can in a certain area."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        _items.Clear();

        Console.WriteLine(
            "List as many responses as you can to the following prompt:"
        );

        Console.WriteLine();
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
        Console.WriteLine();

        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine(
            "Type one item per line and press Enter to save it."
        );

        Console.WriteLine(
            "The activity will finish automatically when time is up."
        );

        Console.WriteLine();

        GetListFromUser();

        Console.WriteLine();
        Console.WriteLine("Time is up!");
        Console.WriteLine($"You listed {_items.Count} items.");

        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }

    private void GetListFromUser()
    {
        StringBuilder currentItem = new StringBuilder();

        Stopwatch timer = Stopwatch.StartNew();

        Console.Write("> ");

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            if (!Console.KeyAvailable)
            {
                // Briefly yield while waiting for keyboard input.
                // This is input polling, not an activity pause.
                Thread.Sleep(20);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            // Do not accept a key if the session has just ended.
            if (timer.Elapsed.TotalSeconds >= GetDuration())
            {
                break;
            }

            if (key.Key == ConsoleKey.Enter)
            {
                string item = currentItem.ToString().Trim();

                if (item.Length > 0)
                {
                    _items.Add(item);
                }

                currentItem.Clear();

                Console.WriteLine();
                Console.Write("> ");
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (currentItem.Length > 0)
                {
                    currentItem.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentItem.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        timer.Stop();
        Console.WriteLine();

        // Only entries submitted with Enter are counted.
    }
}