namespace VetClinic.Animals.Fish;

public class AquariumFish : Fish
{
    public string SpeciesName { get; set; } = string.Empty;
    public string WaterSalinity { get; set; } = "Freshwater";

    public override string GetCareRequirements() => "Cycled filtration, routine water changes, quarantine for new fish.";
    public override double CalculateDosage(double baseDose) => baseDose * TankVolumeLiters;
    public override bool CheckTankParameters() => PhLevel is >= 6.0 and <= 8.2 && WaterTempCelsius is >= 20 and <= 28;
}
