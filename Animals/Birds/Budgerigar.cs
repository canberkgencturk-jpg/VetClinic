namespace VetClinic.Animals.Birds;

public class Budgerigar : Bird
{
    public bool IsWingClipped { get; set; }
    public bool PsittacosisTested { get; set; }

    public override string GetCareRequirements() => "Small aviary cage, seed/pellet diet, respiratory monitoring.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.2;
    public override string CheckFeatherHealth() => IsWingClipped ? "Clipped; check molt." : "Unclipped; normal.";
}
