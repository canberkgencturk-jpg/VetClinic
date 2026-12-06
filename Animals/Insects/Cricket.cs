namespace VetClinic.Animals.Insects;

public class Cricket : Insect
{
    public string ColonyId { get; set; } = string.Empty;
    public double EnclosureTempCelsius { get; set; }

    public override string GetCareRequirements() => "Dry ventilated bin, gut-loading diet, water gel.";
    public override double CalculateDosage(double baseDose) => baseDose * 0.01;
    public override bool CheckEnclosureHumidity() => EnclosureTempCelsius is >= 24 and <= 30;
}
