namespace VetClinic.Animals.Fish;

public abstract class Fish : Animal
{
    public double TankVolumeLiters { get; set; }
    public double WaterTempCelsius { get; set; }
    public double PhLevel { get; set; }

    public abstract bool CheckTankParameters();
}
