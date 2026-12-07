namespace TrainSmart;

public readonly struct Pace
{
    internal const int Max = 6000;

    public Pace(double totalSeconds)
    {
        if (totalSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalSeconds), totalSeconds, "Pace can't be negative");
        }

        TotalSeconds = totalSeconds;
    }

    public int TotalSeconds { get; }

    private int Minutes => TotalSeconds / 60;

    private int Seconds => TotalSeconds % 60;

    private static bool TryParse(string input, out Pace result)
    {
        if (String.IsNullOrWhiteSpace(input))
        {
            result = default;
            return false;
        }

        var splitInput = input.Trim().Split(":");
        if (splitInput.Length != 2)
        {
            result = default;
            return false;
        }
        
        var isMinutesParsable = int.TryParse(splitInput[0], out var minutes);
        if (!isMinutesParsable || minutes < 0 || minutes > Max / 60)
        {
            result = default;
            return false;
        }

        var isSecondsParsable = int.TryParse(splitInput[1], out var seconds);
        if (!isSecondsParsable || seconds < 0 || seconds > 59)
        {
            result = default;
            return false;
        }


        result = new Pace(minutes * 60 + seconds);
        return true;
    }

    public static Pace Parse(string input)
    {
        return !TryParse(input, out var pace) ? throw new FormatException("Input should be in format \"mm:ss\"") : pace;
    }

    public override string ToString()
    {
        return TotalSeconds >= Max ? "INF" : $"{Minutes}:{Seconds:00}";
    }
}