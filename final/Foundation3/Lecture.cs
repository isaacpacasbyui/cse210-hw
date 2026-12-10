using System;

public class Lecture : Event
{
    private readonly string _speakerName;
    private readonly int _capacity;

    public Lecture(string title, string description, DateOnly date, TimeOnly time,
                   Address address, string speakerName, int capacity)
        : base(title, description, date, time, address, "Lecture")
    {
        _speakerName = speakerName;
        _capacity = capacity;
    }

    public override string GetFullDetails()
    {
        return string.Join(Environment.NewLine,
            base.GetFullDetails(),
            $"Speaker: {_speakerName}",
            $"Capacity: {_capacity} people");
    }
}
