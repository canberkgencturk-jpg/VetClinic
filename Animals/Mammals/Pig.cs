namespace VetClinic.Animals.Mammals;

public class Pig : Mammal
{
    public string EarTagId { get; set; } = string.Empty;
    public DateTime TuskTrimDate { get; set; }

    public override string GetCareRequirements() => "Hoof/tusk trimming, temperature regulation, deworming.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckDentalHealth() => $"Last tusk trim: {TuskTrimDate:yyyy-MM-dd}.";
}
