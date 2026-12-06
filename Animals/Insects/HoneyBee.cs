namespace VetClinic.Animals.Insects;

public class HoneyBee : Insect
{
    public string HiveId { get; set; } = string.Empty;
    public bool VarroaMiteTreated { get; set; }

    public override string GetCareRequirements() => "Apiary management, Varroa mite and foulbrood screening.";
    public override double CalculateDosage(double baseDose) => baseDose;
    public override bool CheckEnclosureHumidity() => true;
}
