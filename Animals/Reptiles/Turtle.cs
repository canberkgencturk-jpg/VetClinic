namespace VetClinic.Animals.Reptiles;

public class Turtle : Reptile
{
    public string ShellCondition { get; set; } = "Intact";
    public bool IsAquatic { get; set; }

    public override string GetCareRequirements() => "UVB basking area, shell rot prevention, clean water.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.65;
    public override bool CheckHabitatTemp() => BaskingTempCelsius is >= 28 and <= 35;
}
