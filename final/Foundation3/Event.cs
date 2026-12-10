using System;
using System.Globalization;

public abstract class Event
{
    private readonly string _title;
    private readonly string _description;
    private readonly DateOnly _date;
    private readonly TimeOnly _time;
    private readonly Address _address;
    private readonly string _eventType;

    protected Event(string title, string description, DateOnly date, TimeOnly time,
                    Address address, string eventType)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
        _eventType = eventType;
    }

    public string GetStandardDetails()
    {
        string date = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        string time = _time.ToString("h:mm tt", CultureInfo.InvariantCulture);

        return string.Join(Environment.NewLine,
            $"Title: {_title}",
            $"Description: {_description}",
            $"Date: {date}",
            $"Time: {time}",
            "Address:",
            _address.GetFormattedAddress());
    }

    public virtual string GetFullDetails()
    {
        return string.Join(Environment.NewLine, GetStandardDetails(), $"Event type: {_eventType}");
    }

    public string GetShortDescription()
    {
        string date = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        return $"{_eventType}: {_title} ({date})";
    }
}
