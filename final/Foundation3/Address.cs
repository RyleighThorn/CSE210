class Address
{
    private string _street;
    private string _city;
    private string _country;
    private string _state;
    public Address(string street, string city, string country, string state)
    {
        _street = street;
        _city = city;
        _country = country;
        _state = state;
    }
    public string getAddress()
    {
        return $" - \n Country: {_country}\n State: {_state}\n City: {_city}\n Street: {_street}";
    }
}