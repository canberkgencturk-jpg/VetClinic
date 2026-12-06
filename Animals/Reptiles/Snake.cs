namespace VetClinic.Animals.Reptiles;

public class Snake : Reptile
{
    public bool IsVenomous { get; set; }
    public DateTime LastFeedingDate { get; set; }

    public override string GetCareRequirements() => "Escape-proof terrarium, appropriate prey sizing, humidity.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.6;
    public override bool CheckHabitatTemp() => BaskingTempCelsius is >= 28 and <= 34;
}
