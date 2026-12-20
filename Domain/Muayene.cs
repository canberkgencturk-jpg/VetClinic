namespace VetClinic.Domain;

// Randevu ile aynı alanlara (Id, Hayvan, Sahip, TarihSaat) sahiptir, ek olarak hastalık ve tedavi tutar.
public class Muayene : Randevu
{
    public string Hastalik { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
}
