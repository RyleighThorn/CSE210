using System.IO.Pipes;

class Running : Activity
{
    private double _distance;
    public Running(string date, int min, string type, double distance)
    : base (date, min, type)
    {
        _distance = distance;
    }

    public override double getDistance()
    {
        return _distance;
    }

    public override double getPace()
    {
        double pace = getMin()/_distance;
        return Math.Round(pace, 2);
    }
    public override double getSpeed()
    {
        double speed = (_distance/getMin()) * 60;
        return speed;
    }
}