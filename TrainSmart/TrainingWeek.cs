namespace TrainSmart;

public class TrainingWeek(Athlete athlete)
{
    public Athlete Athlete { get; } = athlete;
    private readonly List<Workout> _plannedWorkouts = [];

    private double TotalDistance => _plannedWorkouts.Sum(workout => workout.Distance);

    private int TotalTime => _plannedWorkouts.Sum(workout => workout.Time);

    public void AddWorkout(Workout workout) => _plannedWorkouts.Add(workout);

    public bool RemoveWorkout(Workout workout) => _plannedWorkouts.Remove(workout);

    public void PrintAllPlannedWorkouts()
    {
        Console.WriteLine($"===== Workouts in this week: {_plannedWorkouts.Count} =====\n");

        var workoutCounter = 0;
        foreach (var workout in _plannedWorkouts)
        {
            var hours = workout.Time / 3600;
            var minutes = (workout.Time - hours * 3600) / 60;
            var seconds = workout.Time - hours * 3600 - minutes * 60;

            Console.WriteLine($"Workout {++workoutCounter}\n" +
                              $"Distance: {workout.Distance / 1000:F2}K\n" +
                              $"Time: {hours}h{minutes:00}m{seconds:00}\n" +
                              $"Speed: {workout.Speed * 3.6:F2}km/h\n");
        }
    }

    public void PrintWeeklySummary()
    {
        // TODO ZROBIĆ KLASĘ STATYCZNĄ CONVERTER KTÓRA OBEJMIE WSZELKIE KONWERSJE NP. M/S => KM/H, S => HH.MM.SS ITD.
        var hours = TotalTime / 3600;
        var minutes = (TotalTime - hours * 3600) / 60;
        var seconds = TotalTime - hours * 3600 - minutes * 60;
        Console.WriteLine($"===== This week summary =====\n" +
                          $"Workouts: {_plannedWorkouts.Count}\n" +
                          $"Distance: {TotalDistance / 1000:F2}K\n" +
                          $"Time: {hours:0}h{minutes:00}m{seconds:00}\n");
    }
}