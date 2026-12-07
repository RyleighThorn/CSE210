using System.ComponentModel.Design.Serialization;

class Event
{
    private string _title;
    private string _description;
    private string _time;
    private string _date;
    private Address _address;
    private string _eventType;
    public Event(string title, string description, string time, string date, Address address, string eventType)
    {
        _title = title;
        _description = description;
        _time = time;
        _date = date;
        _address = address;
        _eventType = eventType;
    }

    public string getDetails()
    {
        return $"\nEvent details -\n Event: {_title}\n When: {_date} - {_time}\n Where: {_address.getAddress()}\n";
    }

    public string getDescription()
    {
        return $"{_title}: {_eventType} @ {_date}\n";
    } 
}