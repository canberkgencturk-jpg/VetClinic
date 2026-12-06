namespace VetClinic.Animals.Birds;

public class Pigeon : Bird
{
    public string LegBandId { get; set; } = string.Empty;
    public bool ParamyxovirusVaccinated { get; set; }

    public override string GetCareRequirements() => "Loft housing, grit access, annual PMV vaccination.";
    public override double CalculateDosage(double baseDose) => baseDose * WeightKg * 1.1;
    public override string CheckFeatherHealth() => "Inspect primary flight feathers and crop area.";
}
