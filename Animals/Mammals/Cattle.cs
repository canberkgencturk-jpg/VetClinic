namespace VetClinic.Animals.Mammals;

public class Cattle : Mammal
{
    public string EarTagId { get; set; } = string.Empty;
    public bool BrucellosisTested { get; set; }

    public override string GetCareRequirements() => "Herd vaccination schedule, hoof & udder health checks.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckDentalHealth() => "Inspect lower incisors and jaw alignment.";
}
