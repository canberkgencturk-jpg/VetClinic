namespace VetClinic.Domain;

public class Disease
{
    public int DiseaseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DiagnosisDate { get; set; }
    public string Severity { get; set; } = string.Empty;
    public bool IsContagious { get; set; }
    public List<Treatment> Treatments { get; set; } = new();
}
