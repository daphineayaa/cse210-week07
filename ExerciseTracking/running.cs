using System;

public class Running : Activity
{
    private double distanceMiles;

    public Running(DateTime date, double lengthMinutes, double distanceMiles)
        : base(date, lengthMinutes)
    {
        this.distanceMiles = distanceMiles;
    }

    public override double GetDistance()
    {
        return distanceMiles;
    }

    public override double GetSpeed()
    {
        return (distanceMiles / GetLengthMinutes()) * 60;
    }

    public override double GetPace()
    {
        return GetLengthMinutes() / distanceMiles;
    }
}
