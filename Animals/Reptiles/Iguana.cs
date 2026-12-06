namespace VetClinic.Animals.Reptiles;

public class Iguana : Reptile
{
    public bool CalciumSupplemented { get; set; }
    public DateTime UvbLampReplacedDate { get; set; }

    public override string GetCareRequirements() => "High humidity, strict herbivore diet, UVB lighting.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.7;
    public override bool CheckHabitatTemp() => BaskingTempCelsius is >= 32 and <= 38;
}
