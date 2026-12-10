using System;

public class Reception : Event
{
    private readonly string _rsvpEmail;

    public Reception(string title, string description, DateOnly date, TimeOnly time,
                     Address address, string rsvpEmail)
        : base(title, description, date, time, address, "Reception")
    {
        _rsvpEmail = rsvpEmail;
    }

    public override string GetFullDetails()
    {
        return string.Join(Environment.NewLine, base.GetFullDetails(), $"RSVP email: {_rsvpEmail}");
    }
}
