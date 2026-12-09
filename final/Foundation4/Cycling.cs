class Cycling : Activity
{
    private double _speed;
    public Cycling(string date, int min, string type, double speed)
    : base(date, min, type)
    {
        _speed = speed;
    }
    public override double getDistance()
    {
        double distance = (_speed/60) * getMin();
        return distance;
    }

    public override double getPace()
    {
        double pace = 60/_speed;
        return pace;
    }
    public override double getSpeed()
    {
        return _speed;
    }
}