namespace VetClinic.Animals.Amphibians;

public class Frog : Amphibian
{
    public bool IsPoisonous { get; set; }
    public bool ChytridTested { get; set; }

    public override string GetCareRequirements() => "Dechlorinated water, humid terrarium, gloved handling.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.5;
    public override bool CheckWaterQuality() => WaterPhLevel is >= 6.5 and <= 7.5;
}
