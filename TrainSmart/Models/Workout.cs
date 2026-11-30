namespace TrainSmart.Models;

public abstract class Workout
{
    protected Workout(int time, double distance)
    {
        if (distance <= 0)
            throw new ArgumentOutOfRangeException(nameof(distance), distance,
                $"{nameof(distance)} must be a positive number");
        if (time <= 0)
            throw new ArgumentOutOfRangeException(nameof(time), time, $"{nameof(time)} must be a positive number");

        Time = time;
        Distance = distance;
    }

    public int Time { get; } // seconds
    public double Distance { get; } // meters
    public virtual double Speed => Distance / Time; // meters per second
}