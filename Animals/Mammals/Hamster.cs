namespace VetClinic.Animals.Mammals;

public class Hamster : Mammal
{
    public DateTime DentalCheckDate { get; set; }
    public string DietType { get; set; } = string.Empty;

    public override string GetCareRequirements() => "Deep bedding, exercise wheel, cheek pouch inspection.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.5;
    public override string CheckDentalHealth() => $"Check continuously growing incisors (last: {DentalCheckDate:yyyy-MM-dd}).";
}
