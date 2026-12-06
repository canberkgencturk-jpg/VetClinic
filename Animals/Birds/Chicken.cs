namespace VetClinic.Animals.Birds;

public class Chicken : Bird
{
    public string FlockId { get; set; } = string.Empty;
    public bool EggLayingActive { get; set; }

    public override string GetCareRequirements() => "Coop housing, calcium-rich layer feed, parasite control.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckFeatherHealth() => "Check for poultry mites and pecking damage.";
}
