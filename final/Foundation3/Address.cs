using System;

public class Address
{
    private readonly string _street;
    private readonly string _city;
    private readonly string _stateOrProvince;
    private readonly string _country;

    public Address(string street, string city, string stateOrProvince, string country)
    {
        _street = street;
        _city = city;
        _stateOrProvince = stateOrProvince;
        _country = country;
    }

    public string GetFormattedAddress()
    {
        return string.Join(Environment.NewLine, _street, $"{_city}, {_stateOrProvince}", _country);
    }
}
