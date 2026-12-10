using System;

public class Swimming : Activity
{
    private const int MetersPerLap = 50;
    private readonly int _laps;

    public Swimming(DateOnly date, int durationMinutes, int laps)
        : base(date, durationMinutes, "Swimming")
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(laps);
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * (MetersPerLap / 1000.0);
    }

    public override double GetSpeed()
    {
        return GetDistance() / GetDurationMinutes() * 60;
    }

    public override double GetPace()
    {
        return GetDurationMinutes() / GetDistance();
    }
}
