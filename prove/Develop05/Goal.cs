public abstract class Goal
{
    private readonly string _name;
    private readonly string _description;
    private readonly int _points;

    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _name;
    }

    protected int GetPoints()
    {
        return _points;
    }

    public abstract long RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string checkmark = IsComplete() ? "X" : " ";
        return $"[{checkmark}] {_name} ({_description})";
    }

    protected string FormatFields(string type)
    {
        return $"{type}\t{_name}\t{_description}\t{_points}";
    }
}
