namespace VetClinic.Animals.Reptiles;

public class Chameleon : Reptile
{
    public double HumidityPercent { get; set; }
    public bool CalciumSupplemented { get; set; }

    public override string GetCareRequirements() => "Screen enclosure, dripper hydration, strict UVB/calcium.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.7;
    public override bool CheckHabitatTemp() => BaskingTempCelsius is >= 27 and <= 32;
}
