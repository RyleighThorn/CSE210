using System.ComponentModel;
using System.Diagnostics;

class Lecture : Event
{
    private string _speaker;
    private int _capacity;
    public Lecture(string speaker, int capacity, string title, string description, string time, string date, Address address, string eventType) 
    : base(title, description, time, date, address, eventType)
    {
        _speaker = speaker;
        _capacity = capacity;
        
    }

    public string getAllDetailsLecture()
    {
        return $"{getDetails()}\n Speaker: {_speaker}\n Room capacity: {_capacity}\n";
    }
}