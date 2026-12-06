namespace VetClinic.Animals.Mammals;

public class Rabbit : Mammal
{
    public DateTime DentalCheckDate { get; set; }
    public string DietType { get; set; } = "High-Fiber Hay";

    public override string GetCareRequirements() => "Unlimited timothy hay, GI stasis monitoring, RHDV2 vaccine.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.25;
    public override string CheckDentalHealth() => "Check for molar spurs and incisor malocclusion.";
}
