namespace VetClinic.Animals.Birds;

public class Goose : Bird
{
    public string FlockId { get; set; } = string.Empty;
    public string WingCondition { get; set; } = string.Empty;

    public override string GetCareRequirements() => "Pasture grazing, fresh water, angel-wing monitoring.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckFeatherHealth() => $"Wing status: {WingCondition}.";
}
