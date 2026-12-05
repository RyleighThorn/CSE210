class Address
{
    private string _street;
    private string _city;
    private string _state;
    private string _country;
    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country= country;
        
    }
    public bool inUSA()
    {
        if (_country.ToUpper() == "USA")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public string fullAddress()
    {
        return $"Address - \ncountry: {_country} \nstate: {_state} \ncity: {_city} \nstreet: {_street}";
    }
}