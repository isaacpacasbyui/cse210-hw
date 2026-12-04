using System;
using System.IO;

public static class Program
{
    public static void Main()
    {
        // Creativity: The player gains a level every 500 points. The menu shows
        // how many points remain, and the game celebrates reaching a new level.
        Console.WriteLine("Welcome to Eternal Quest!");

        try
        {
            new GoalManager().Start();
        }
        catch (EndOfStreamException)
        {
            // Console input ended.
        }

        Console.WriteLine("Goodbye!");
    }
}