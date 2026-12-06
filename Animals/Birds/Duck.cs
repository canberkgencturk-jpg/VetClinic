namespace VetClinic.Animals.Birds;

public class Duck : Bird
{
    public string FlockId { get; set; } = string.Empty;
    public DateTime BumblefootCheckDate { get; set; }

    public override string GetCareRequirements() => "Water access for preening, niacin-supplemented diet.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckFeatherHealth() => "Verify waterproofing and uropygial gland health.";
}
