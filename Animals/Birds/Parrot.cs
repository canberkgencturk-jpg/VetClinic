namespace VetClinic.Animals.Birds;

public class Parrot : Bird
{
    public DateTime BeakTrimDate { get; set; }
    public bool PsittacosisTested { get; set; }

    public override string GetCareRequirements() => "Large enrichment cage, formulated pellets, behavioral care.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.1;
    public override string CheckFeatherHealth() => "Screen for stress-induced feather plucking.";
}
