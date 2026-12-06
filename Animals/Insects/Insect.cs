namespace VetClinic.Animals.Insects;

public abstract class Insect : Animal
{
    public int LegCount { get; set; }
    public string ExoskeletonCondition { get; set; } = string.Empty;

    public abstract bool CheckEnclosureHumidity();
}
