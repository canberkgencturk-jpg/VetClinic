namespace VetClinic.Animals.Mammals;

public class Ferret : Mammal
{
    public bool IsDescented { get; set; }
    public bool DistemperVaccinated { get; set; }

    public override string GetCareRequirements() => "Carnivore diet, distemper/rabies vaccines, adrenal checks.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.15;
    public override string CheckDentalHealth() => "Check canines for fractures and tartar.";
}
