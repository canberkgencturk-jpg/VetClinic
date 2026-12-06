using VetClinic.Interfaces;

namespace VetClinic.Animals.Birds;

public abstract class Bird : Animal, IVaccinated
{
    public double WingspanCm { get; set; }
    public string BeakCondition { get; set; } = string.Empty;

    public bool IsVaccinated { get; protected set; }
    public DateTime? LastVaccineDate { get; protected set; }
    public List<string> VaccineHistory { get; } = new();

    public void RecordVaccination(string vaccineName, DateTime date)
    {
        IsVaccinated = true;
        LastVaccineDate = date;
        VaccineHistory.Add($"{vaccineName} ({date:yyyy-MM-dd})");
    }

    public abstract string CheckFeatherHealth();
}
