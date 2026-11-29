namespace TrainSmart;

public class TrainingWeek(Athlete athlete)
{
    public Athlete Athlete { get; } = athlete;
    private readonly List<Training> _plannedTrainings = [];

    private double TotalDistance => _plannedTrainings.Sum(plannedTraining => plannedTraining.Distance);

    private int TotalTime => _plannedTrainings.Sum(plannedTraining => plannedTraining.Time);

    public void AddTraining(Training training) => _plannedTrainings.Add(training);

    public bool RemoveTraining(Training training) => _plannedTrainings.Remove(training);

    public void PrintAllPlannedTrainings()
    {
        Console.WriteLine($"===== Trainings in this week: {_plannedTrainings.Count} =====\n");

        var trainingCounter = 0;
        foreach (var plannedTraining in _plannedTrainings)
        {
            var hours = plannedTraining.Time / 3600;
            var minutes = (plannedTraining.Time - hours * 3600) / 60;
            var seconds = plannedTraining.Time - hours * 3600 - minutes * 60;

            Console.WriteLine($"Training {++trainingCounter}\n" +
                              $"Distance: {plannedTraining.Distance / 1000:F2}K\n" +
                              $"Time: {hours}h{minutes:00}m{seconds:00}\n" +
                              $"Speed: {plannedTraining.Speed * 3.6:F2}km/h\n");
        }
    }

    public void PrintWeeklySummary()
    {
        // TODO ZROBIĆ KLASĘ STATYCZNĄ CONVERTER KTÓRA OBEJMIE WSZELKIE KONWERSJE NP. M/S => KM/H, S => HH.MM.SS ITD.
        var hours = TotalTime / 3600;
        var minutes = (TotalTime - hours * 3600) / 60;
        var seconds = TotalTime - hours * 3600 - minutes * 60;
        Console.WriteLine($"===== This week summary =====\n" +
                          $"Trainings: {_plannedTrainings.Count}\n" +
                          $"Distance: {TotalDistance / 1000:F2}K\n" +
                          $"Time: {hours:0}h{minutes:00}m{seconds:00}\n");
    }
}