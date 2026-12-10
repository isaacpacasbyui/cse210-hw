using System;

public class OutdoorGathering : Event
{
    private readonly string _weatherForecast;

    public OutdoorGathering(string title, string description, DateOnly date, TimeOnly time,
                            Address address, string weatherForecast)
        : base(title, description, date, time, address, "Outdoor Gathering")
    {
        _weatherForecast = weatherForecast;
    }

    public override string GetFullDetails()
    {
        return string.Join(Environment.NewLine,
            base.GetFullDetails(),
            $"Weather forecast: {_weatherForecast}");
    }
}
