class outdoorActivities : Event
{
    private string _weatherForcast;
    public outdoorActivities(string weatherForcast, string title, string description, string time, string date, Address address, string eventType) 
    : base(title, description, time, date, address, eventType)
    {
        _weatherForcast = weatherForcast;
    }
    public string getAllDetailsOutdoor()
    {
        return $"{getDetails()}\n Weather forcast: {_weatherForcast}\n";
    }
}