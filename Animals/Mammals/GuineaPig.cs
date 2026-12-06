namespace VetClinic.Animals.Mammals;

public class GuineaPig : Mammal
{
    public bool VitaminCSupplemented { get; set; }
    public DateTime DentalCheckDate { get; set; }

    public override string GetCareRequirements() => "Daily Vitamin C, timothy hay, spacious flat enclosure.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.3;
    public override string CheckDentalHealth() => "Check premolars and molars for overgrowth.";
}
