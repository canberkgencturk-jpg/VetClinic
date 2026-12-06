namespace VetClinic.Animals.Mammals;

public class Rodent : Mammal
{
    public string SpeciesName { get; set; } = string.Empty;
    public DateTime DentalCheckDate { get; set; }

    public override string GetCareRequirements() => "Clean ventilated enclosure, respiratory monitoring.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.4;
    public override string CheckDentalHealth() => $"Incisor alignment checked on {DentalCheckDate:yyyy-MM-dd}.";
}
