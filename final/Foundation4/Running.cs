using System;

public class Running : Activity
{
    private readonly double _distanceKm;

    public Running(DateOnly date, int durationMinutes, double distanceKm)
        : base(date, durationMinutes, "Running")
    {
        if (!double.IsFinite(distanceKm) || distanceKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distanceKm));
        }

        _distanceKm = distanceKm;
    }

    public override double GetDistance()
    {
        return _distanceKm;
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
