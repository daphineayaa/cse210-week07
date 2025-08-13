using System;

public class Cycling : Activity
{
    private double speedMph;

    public Cycling(DateTime date, double lengthMinutes, double speedMph)
        : base(date, lengthMinutes)
    {
        this.speedMph = speedMph;
    }

    public override double GetDistance()
    {
        return (speedMph * GetLengthMinutes()) / 60;
    }

    public override double GetSpeed()
    {
        return speedMph;
    }

    public override double GetPace()
    {
        return 60 / speedMph;
    }
}
