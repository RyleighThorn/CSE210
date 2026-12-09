using System.IO.Pipes;

class Rowing : Activity
{
    private int _stroke;
    private double _meters;
    public Rowing(string date, int min, string type, int stroke, double meters)
    : base (date, min, type)
    {
        _stroke = stroke;
        _meters = meters;
    }

    public override double getDistance()
    {
        double distance = _stroke * _meters / 1000.0;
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
        return Math.Round(speed, 2);
    }
}