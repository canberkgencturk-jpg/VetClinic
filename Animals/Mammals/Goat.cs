namespace VetClinic.Animals.Mammals;

public class Goat : Mammal
{
    public string EarTagId { get; set; } = string.Empty;
    public bool IsDairyAnimal { get; set; }

    public override string GetCareRequirements() => "CDT vaccination, hoof care, copper/mineral balance.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.1;
    public override string CheckDentalHealth() => "Check incisors and dental pad.";
}
