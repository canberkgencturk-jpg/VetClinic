namespace VetClinic.Animals.Mammals;

public class Dog : Mammal
{
    public string Breed { get; set; } = string.Empty;
    public DateTime HeartwormPreventativeDate { get; set; }

    public override string GetCareRequirements() => "Core DHPP/Rabies vaccines, monthly heartworm prevention.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg;
    public override string CheckDentalHealth() => "Check for tartar buildup and periodontal disease.";
}
