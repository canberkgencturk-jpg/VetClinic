namespace VetClinic.Animals.Birds;

public class Peacock : Bird
{
    public string FlockId { get; set; } = string.Empty;
    public DateTime LastDewormingDate { get; set; }

    public override string GetCareRequirements() => "Large outdoor aviary, routine deworming.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckFeatherHealth() => "Inspect train feathers for parasites or breakage.";
}
