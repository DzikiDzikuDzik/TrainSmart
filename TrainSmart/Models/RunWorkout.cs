namespace TrainSmart.Models
{
    public class RunWorkout(int time, double distance) : Workout(time, distance)
    {
        public override double Speed { get; }
    }
}