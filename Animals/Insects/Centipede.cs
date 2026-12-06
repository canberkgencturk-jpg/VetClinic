namespace VetClinic.Animals.Insects;

public class Centipede : Insect
{
    public bool IsVenomous { get; set; }
    public DateTime LastMoltDate { get; set; }

    public override string GetCareRequirements() => "Tall escape-proof enclosure, damp substrate, no bare-hand contact.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 0.2;
    public override bool CheckEnclosureHumidity() => true;
}
