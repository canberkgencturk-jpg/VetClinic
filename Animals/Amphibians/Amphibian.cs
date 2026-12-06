namespace VetClinic.Animals.Amphibians;

public abstract class Amphibian : Animal
{
    public string SkinMoistureLevel { get; set; } = string.Empty;
    public double WaterPhLevel { get; set; }

    public abstract bool CheckWaterQuality();
}
