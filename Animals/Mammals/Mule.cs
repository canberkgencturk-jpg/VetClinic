namespace VetClinic.Animals.Mammals;

public class Mule : Mammal
{
    public DateTime LastHoofTrimDate { get; set; }
    public DateTime LastDentalFloatDate { get; set; }

    public override string GetCareRequirements() => "Equine core vaccines, regular hoof and back checks.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.95;
    public override string CheckDentalHealth() => $"Last dental float: {LastDentalFloatDate:yyyy-MM-dd}.";
}
