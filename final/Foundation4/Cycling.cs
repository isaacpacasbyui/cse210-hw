using System;

public class Cycling : Activity
{
    private readonly double _speedKph;

    public Cycling(DateOnly date, int durationMinutes, double speedKph)
        : base(date, durationMinutes, "Cycling")
    {
        if (!double.IsFinite(speedKph) || speedKph <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(speedKph));
        }

        _speedKph = speedKph;
    }

    public override double GetDistance()
    {
        return GetSpeed() * GetDurationMinutes() / 60;
    }

    public override double GetSpeed()
    {
        return _speedKph;
    }

    public override double GetPace()
    {
        return 60 / GetSpeed();
    }
}
