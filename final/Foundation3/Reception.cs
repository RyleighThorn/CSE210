class Reception : Event
{
    private string _email;
    public Reception(string email, string title, string description, string time, string date, Address address, string eventType) 
    : base(title, description, time, date, address, eventType)
    {
        _email = email;
    }
    public string getAllDetailsReception()
    {
        return $"{getDetails()}\n Email information: {_email}\n";
    }
}