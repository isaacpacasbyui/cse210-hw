using System;
using System.Collections.Generic;

public static class Program
{
    public static void Main()
    {
        List<Activity> activities = new List<Activity>
        {
            new Running(new DateOnly(2026, 12, 1), 30, 4.8),
            new Cycling(new DateOnly(2026, 12, 2), 45, 24),
            new Swimming(new DateOnly(2026, 12, 3), 25, 20)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
