namespace VetClinic.Animals.Birds;

public class Canary : Bird
{
    public string LegBandId { get; set; } = string.Empty;
    public bool AirSacMiteTreated { get; set; }

    public override string GetCareRequirements() => "Draft-free cage, songbird seed mix, respiratory checks.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.3;
    public override string CheckFeatherHealth() => "Check for smooth plumage and normal seasonal molt.";
}
