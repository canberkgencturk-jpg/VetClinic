namespace VetClinic.Animals.Mammals;

public class Camel : Mammal
{
    public string HerdId { get; set; } = string.Empty;
    public DateTime LastDewormingDate { get; set; }

    public override string GetCareRequirements() => "Large paddock, parasite control, foot pad checks.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.85;
    public override string CheckDentalHealth() => "Inspect canine teeth and molar wear.";
}
