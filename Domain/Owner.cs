using VetClinic.Animals;

namespace VetClinic.Domain;

public class Owner
{
    public int OwnerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<Animal> Pets { get; set; } = new();
}
