namespace TrainSmart;

public static class Converter
{
    private const double KmInMile = 1.609344;
    private const double SecondsInHour = 3600.0;
    private const double PoundsInKg = 2.2046; 
    
    public static double KmToMiles(double km)
    {
        return km / KmInMile;
    }

    public static double KgToPounds(double kg)
    {
        return kg * PoundsInKg;
    }

    public static Pace MinPerKmToMinPerMile(Pace pace)
    {
        return new Pace((int)(pace.TotalSeconds * KmInMile));
    }

    public static Pace KphToPace(double kph)
    {
        return kph switch
        {
        < 0 => throw new ArgumentOutOfRangeException(nameof(kph), kph, "Speed can't be negative"),
        0 => new Pace(Pace.Max),
        _ => new Pace(SecondsInHour / kph)
        };
    }

    public static double PaceToKph(Pace pace)
    {
        if (pace.TotalSeconds == 0) return 0;
        return pace.TotalSeconds >= Pace.Max ? 0 : SecondsInHour / pace.TotalSeconds ;
    }
}