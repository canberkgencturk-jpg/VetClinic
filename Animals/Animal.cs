using VetClinic.Domain;

namespace VetClinic.Animals;

public abstract class Animal
{
    public int PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AgeMonths { get; set; }
    public double WeightKg { get; set; }
    public string Gender { get; set; } = string.Empty;
    public DateTime LastCheckupDate { get; set; }
    public Microchip? Microchip { get; set; }
    public List<Disease> Diseases { get; set; } = new();

    public abstract string GetCareRequirements();
    public abstract double CalculateDosage(double baseDose);
}
