using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you " +
            "through breathing in and out slowly. Clear your mind " +
            "and focus on your breathing."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Stopwatch timer = Stopwatch.StartNew();
        bool breathingIn = true;

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            double remaining =
                GetDuration() - timer.Elapsed.TotalSeconds;

            int seconds = (int)Math.Ceiling(
                Math.Min(4.0, remaining)
            );

            if (breathingIn)
            {
                Console.Write("Breathe in... ");
            }
            else
            {
                Console.Write("Breathe out... ");
            }

            ShowCountDown(seconds);
            Console.WriteLine();

            breathingIn = !breathingIn;
        }

        timer.Stop();

        DisplayEndingMessage();
    }
}