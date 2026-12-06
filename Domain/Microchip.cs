namespace VetClinic.Domain;

public class Microchip
{
    public string ChipId { get; set; } = string.Empty;
    public DateTime ImplantDate { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public string LocationOnBody { get; set; } = string.Empty;
}
