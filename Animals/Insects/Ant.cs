namespace VetClinic.Animals.Insects;

public class Ant : Insect
{
    public string ColonyId { get; set; } = string.Empty;
    public int QueenCount { get; set; }

    public override string GetCareRequirements() => "Escape-proof formicarium, humidity gradient, protein/sugar diet.";
    public override double CalculateDosage(double baseDose) => baseDose;
    public override bool CheckEnclosureHumidity() => true;
}
