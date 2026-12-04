public class ChecklistGoal : Goal
{
    private readonly int _target;
    private readonly int _bonus;
    private int _timesCompleted;

    public ChecklistGoal(string name, string description, int points, int target,
                         int bonus, int timesCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _timesCompleted = timesCompleted;
    }

    public override long RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _timesCompleted++;
        return IsComplete() ? (long)GetPoints() + _bonus : GetPoints();
    }

    public override bool IsComplete()
    {
        return _timesCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed {_timesCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"{FormatFields("ChecklistGoal")}\t{_target}\t{_bonus}\t{_timesCompleted}";
    }
}
