namespace VetClinic.Animals.Reptiles;

public abstract class Reptile : Animal
{
    public bool UvbRequired { get; set; }
    public double BaskingTempCelsius { get; set; }
    public DateTime LastShedDate { get; set; }

    public abstract bool CheckHabitatTemp();
}
