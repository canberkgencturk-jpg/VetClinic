namespace VetClinic.Animals.Reptiles;

public class Lizard : Reptile
{
    public string SpeciesName { get; set; } = string.Empty;
    public bool CalciumSupplemented { get; set; }

    public override string GetCareRequirements() => "Thermal gradient, calcium dusting, UVB exposure.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.75;
    public override bool CheckHabitatTemp() => BaskingTempCelsius is >= 30 and <= 40;
}
