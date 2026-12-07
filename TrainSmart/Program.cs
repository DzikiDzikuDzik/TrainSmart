
using TrainSmart;
using TrainSmart.Models;

var athlete = new Athlete("Igor Zalewski");

var workout = new Workout(3600, 10000);
var workout1 = new Workout(3842, 11354);
var workout2 = new Workout(5812, 19456);
var workout3 = new Workout(3600, 10000);

var trainingWeek = new TrainingWeek(athlete);

Console.WriteLine(trainingWeek.Athlete.Name);

trainingWeek.AddWorkout(workout);
trainingWeek.AddWorkout(workout1);
trainingWeek.AddWorkout(workout2);
trainingWeek.AddWorkout(workout3);


trainingWeek.PrintAllPlannedWorkouts();
trainingWeek.PrintWeeklySummary();

trainingWeek.RemoveWorkout(workout3);
trainingWeek.PrintAllPlannedWorkouts();
trainingWeek.PrintWeeklySummary();



