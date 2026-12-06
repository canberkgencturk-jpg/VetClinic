namespace VetClinic.Animals.Mammals;

public class Reindeer : Mammal
{
    public string HerdId { get; set; } = string.Empty;
    public string AntlerHealthStatus { get; set; } = "Healthy";

    public override string GetCareRequirements() => "Cool climate shelter, lichen/forage diet, parasite control.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckDentalHealth() => "Check molar wear and oral mucosa.";
}
