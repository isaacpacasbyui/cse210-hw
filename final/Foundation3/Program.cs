using System;
using System.Collections.Generic;

public static class Program
{
    public static void Main()
    {
        Lecture lecture = new Lecture(
            "Introduction to Solar Energy", "A talk on how solar panels produce electricity.",
            new DateOnly(2026, 12, 10), new TimeOnly(14, 0),
            new Address("123 Campus Avenue", "Rexburg", "Idaho", "USA"),
            "Dr. Elena Morales", 80);

        Reception reception = new Reception(
            "Student Project Reception", "Meet the teams and see their final projects.",
            new DateOnly(2026, 12, 12), new TimeOnly(18, 30),
            new Address("45 University Road", "Quito", "Pichincha", "Ecuador"),
            "rsvp@example.com");

        OutdoorGathering gathering = new OutdoorGathering(
            "Community Park Cleanup", "Spend the morning cleaning trails with local volunteers.",
            new DateOnly(2026, 12, 14), new TimeOnly(9, 0),
            new Address("120 Park Lane", "Quito", "Pichincha", "Ecuador"),
            "Partly cloudy, 18 C");

        List<Event> events = new List<Event> { lecture, reception, gathering };

        foreach (Event plannedEvent in events)
        {
            Console.WriteLine("Standard details");
            Console.WriteLine(plannedEvent.GetStandardDetails());
            Console.WriteLine();

            Console.WriteLine("Full details");
            Console.WriteLine(plannedEvent.GetFullDetails());
            Console.WriteLine();

            Console.WriteLine("Short description");
            Console.WriteLine(plannedEvent.GetShortDescription());
            Console.WriteLine();
        }
    }
}
