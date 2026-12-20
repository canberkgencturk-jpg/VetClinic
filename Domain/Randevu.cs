using VetClinic.Animals;

namespace VetClinic.Domain;

public class Randevu
{
    public int Id { get; set; }
    public Animal Hayvan { get; set; } = null!;
    public Owner Sahip { get; set; } = null!;
    public DateTime TarihSaat { get; set; }   // randevu tarihi ve saati
}
