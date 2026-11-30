namespace TrainSmart;

public class RideWorkout(int time, double distance) : Workout(time, distance)
{
    public override double Speed { get; }
}