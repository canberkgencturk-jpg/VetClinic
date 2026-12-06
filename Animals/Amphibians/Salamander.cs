namespace VetClinic.Animals.Amphibians;

public class Salamander : Amphibian
{
    public bool IsAquatic { get; set; }
    public double WaterTempCelsius { get; set; }

    public override string GetCareRequirements() => "Cool moist substrate or filtered aquatic tank.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.5;
    public override bool CheckWaterQuality() => WaterPhLevel is >= 6.5 and <= 7.5 && WaterTempCelsius <= 20;
}
