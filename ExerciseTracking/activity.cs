using System;

public abstract class Activity
{
    private DateTime date;
    private double lengthMinutes;

    public Activity(DateTime date, double lengthMinutes)
    {
        this.date = date;
        this.lengthMinutes = lengthMinutes;
    }

    public double GetLengthMinutes()
    {
        return lengthMinutes;
    }

    public DateTime GetDate()
    {
        return date;
    }

    public abstract double GetDistance(); // in miles
    public abstract double GetSpeed();    // mph
    public abstract double GetPace();     // min per mile

    public virtual string GetSummary()
    {
        return $"{date:dd MMM yyyy} {GetType().Name} ({lengthMinutes} min): " +
               $"Distance {GetDistance():0.0} miles, " +
               $"Speed {GetSpeed():0.0} mph, " +
               $"Pace {GetPace():0.0} min per mile";
    }
}
