using System.IO.Pipes;

class Swimming : Activity
{
    private int _laps;
    public Swimming(string date, int min, string type, int laps)
    : base (date, min, type)
    {
        _laps = laps;
    }

    public override double getDistance()
    {
        double distance = _laps * 50 / 1000.0;
        return distance;
    }

    public override double getPace()
    {
        double pace = getMin()/getDistance();
        return Math.Round(pace, 2);
    }
    public override double getSpeed()
    {
        double speed = 60 / getPace();
        return speed;
    }
}