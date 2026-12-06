namespace VetClinic.Animals.Mammals;

public class Sheep : Mammal
{
    public string EarTagId { get; set; } = string.Empty;
    public DateTime LastDewormingDate { get; set; }

    public override string GetCareRequirements() => "CDT vaccine, annual shearing, foot rot prevention.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckDentalHealth() => "Check incisor wear for grazing efficiency.";
}
