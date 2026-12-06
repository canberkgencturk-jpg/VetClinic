namespace VetClinic.Animals.Amphibians;

public class RedEaredSlider : Amphibian
{
    public string ShellCondition { get; set; } = "Intact";
    public double WaterTempCelsius { get; set; }

    public override string GetCareRequirements() => "Filtered aquatic tank, dry basking dock, UVB lamp.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.65;
    public override bool CheckWaterQuality() => WaterPhLevel is >= 6.5 and <= 8.0 && WaterTempCelsius is >= 22 and <= 26;
}
