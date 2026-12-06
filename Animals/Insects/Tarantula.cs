namespace VetClinic.Animals.Insects;

public class Tarantula : Insect
{
    public bool IsVenomous { get; set; }
    public DateTime LastMoltDate { get; set; }

    public override string GetCareRequirements() => "Species-specific substrate depth, low fall height, premolt care.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.2;
    public override bool CheckEnclosureHumidity() => true;
}
