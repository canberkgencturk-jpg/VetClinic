namespace VetClinic.Animals.Insects;

public class Scorpion : Insect
{
    public bool IsVenomous { get; set; }
    public DateTime LastMoltDate { get; set; }

    public override string GetCareRequirements() => "Secure terrarium, appropriate substrate, forceps handling.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.2;
    public override bool CheckEnclosureHumidity() => true;
}
