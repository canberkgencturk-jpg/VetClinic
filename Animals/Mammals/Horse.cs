namespace VetClinic.Animals.Mammals;

public class Horse : Mammal
{
    public string EquinePassportId { get; set; } = string.Empty;
    public DateTime LastHoofTrimDate { get; set; }

    public override string GetCareRequirements() => "Annual equine vaccines, farrier care, colic monitoring.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckDentalHealth() => "Annual dental floating for sharp enamel points.";
}
