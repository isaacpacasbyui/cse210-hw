using System;

public abstract class Activity
{
    private readonly DateOnly _date;
    private readonly int _durationMinutes;
    private readonly string _activityName;

    protected Activity(DateOnly date, int durationMinutes, string activityName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(durationMinutes);
        _date = date;
        _durationMinutes = durationMinutes;
        _activityName = activityName;
    }

    protected int GetDurationMinutes()
    {
        return _durationMinutes;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        return FormattableString.Invariant(
            $"{_date:dd MMM yyyy} {_activityName} ({_durationMinutes} min): Distance {GetDistance():F2} km, Speed {GetSpeed():F2} km/h, Pace {GetPace():F2} min/km");
    }
}
