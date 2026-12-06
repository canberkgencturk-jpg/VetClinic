using VetClinic.Animals;

namespace VetClinic.Domain;

public class Veterinarian
{
    public int VetId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;

    public void Diagnose(Animal animal, Disease disease)
    {
        animal.Diseases.Add(disease);
    }

    public void Prescribe(Disease disease, Treatment treatment)
    {
        disease.Treatments.Add(treatment);
    }
}
