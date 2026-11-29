
using TrainSmart;

var athlete = new Athlete("Igor Zalewski");

var training1 = new Training(3600, 10000);
var training2 = new Training(3842, 11354);
var training3 = new Training(5812, 19456);
var training4 = new Training(3600, 10000);

var trainingWeek = new TrainingWeek(athlete);

Console.WriteLine(trainingWeek.Athlete.Name);

trainingWeek.AddTraining(training1);
trainingWeek.AddTraining(training2);
trainingWeek.AddTraining(training3);
trainingWeek.AddTraining(training4);


trainingWeek.PrintAllPlannedTrainings();
trainingWeek.PrintWeeklySummary();

trainingWeek.RemoveTraining(training4);
trainingWeek.PrintAllPlannedTrainings();
trainingWeek.PrintWeeklySummary();



