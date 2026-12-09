abstract class Activity
{
    private string _date;
    private int _min;
    private string _type;
   
    public Activity(string date, int min, string type)
    {
        _date = date;
        _min = min;
        _type = type;
       
    }
    
    public double getMin()
    {
        return _min;
    }
    public string getType()
    {
        return _type;
    }
    public abstract double getDistance();//does it need to be virtual, whats the difference between abstract and virtual
    public abstract double getSpeed();
    public abstract double getPace();
    public string getSummary()
    {
        return $"{_date} {_type} ({_min} min) Distance: {getDistance()} km, Speed: {getSpeed()} kph, Pace: {getPace()} min per km";
    }
}
