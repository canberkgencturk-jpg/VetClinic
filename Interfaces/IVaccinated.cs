namespace VetClinic.Interfaces;

public interface IVaccinated
{
    bool IsVaccinated { get; }
    DateTime? LastVaccineDate { get; }
    void RecordVaccination(string vaccineName, DateTime date);
}
