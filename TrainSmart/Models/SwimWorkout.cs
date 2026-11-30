namespace TrainSmart.Models;

public class SwimWorkout(int time, double distance) : Workout(time, distance)
{
    public override double Speed { get; }
}