namespace VetClinic.Interfaces;

public interface INeutered
{
    bool IsNeutered { get; }
    DateTime? NeuteredDate { get; }
    void SetNeutered(DateTime date);
}
