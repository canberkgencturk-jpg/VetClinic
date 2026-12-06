namespace VetClinic.Animals.Mammals;

public class Donkey : Mammal
{
    public DateTime LastHoofTrimDate { get; set; }
    public DateTime LastDentalFloatDate { get; set; }

    public override string GetCareRequirements() => "Hoof trimming every 6-8 weeks, low-sugar forage.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.9;
    public override string CheckDentalHealth() => $"Last dental float: {LastDentalFloatDate:yyyy-MM-dd}.";
}
