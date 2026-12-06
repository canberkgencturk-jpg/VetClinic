using VetClinic.Interfaces;

namespace VetClinic.Animals.Mammals;

public abstract class Mammal : Animal, IVaccinated, INeutered
{
    public string FurType { get; set; } = string.Empty;
    public double BodyTempCelsius { get; set; }

    public bool IsVaccinated { get; protected set; }
    public DateTime? LastVaccineDate { get; protected set; }
    public List<string> VaccineHistory { get; } = new();

    public bool IsNeutered { get; protected set; }
    public DateTime? NeuteredDate { get; protected set; }

    public void RecordVaccination(string vaccineName, DateTime date)
    {
        IsVaccinated = true;
        LastVaccineDate = date;
        VaccineHistory.Add($"{vaccineName} ({date:yyyy-MM-dd})");
    }

    public void SetNeutered(DateTime date)
    {
        IsNeutered = true;
        NeuteredDate = date;
    }

    public abstract string CheckDentalHealth();
}
