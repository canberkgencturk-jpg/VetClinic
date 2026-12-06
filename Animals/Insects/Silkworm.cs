namespace VetClinic.Animals.Insects;

public class Silkworm : Insect
{
    public string ColonyId { get; set; } = string.Empty;
    public string DietSource { get; set; } = "Mulberry Leaves";

    public override string GetCareRequirements() => "Clean ventilated tray, fresh pesticide-free mulberry leaves.";
    public override double CalculateDosage(double baseDose) => baseDose * 0.01;
    public override bool CheckEnclosureHumidity() => true;
}
