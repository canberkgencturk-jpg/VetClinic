namespace VetClinic.Animals.Mammals;

public class Cat : Mammal
{
    public bool IsIndoor { get; set; }
    public string FelvFivStatus { get; set; } = "Unknown";

    public override string GetCareRequirements() => "Core FVRCP/Rabies vaccines, renal & urinary monitoring.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckDentalHealth() => "Inspect for gingivitis and feline resorptive lesions.";
}
