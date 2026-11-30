namespace TrainSmart;

public class Athlete(string name)
{
    public string Name { get; } = name;
    public string Description => $"Athlete: {Name}";
}
