namespace VetClinic.Domain;

public class Treatment
{
    public int TreatmentId { get; set; }
    public string Medication { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public double Cost { get; set; }
}
