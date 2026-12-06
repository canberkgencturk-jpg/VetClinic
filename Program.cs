using VetClinic.Animals;
using VetClinic.Animals.Mammals;
using VetClinic.Domain;
using VetClinic.Repositories;

var animalRepo = new Repository<Animal>(a => a.PatientId);

var dog = new Dog
{
    PatientId = 1,
    Name = "Max",
    Breed = "Golden Retriever",
    AgeMonths = 24,
    WeightKg = 30.5,
    Gender = "Male"
};

dog.RecordVaccination("Rabies", DateTime.Today);
dog.SetNeutered(DateTime.Today.AddMonths(-6));
animalRepo.Add(dog);

var vet = new Veterinarian { VetId = 1, FullName = "Dr. Ayse", Specialization = "Small Animals" };
var disease = new Disease { DiseaseId = 1, Name = "Ear Infection", DiagnosisDate = DateTime.Today, Severity = "Mild" };
vet.Diagnose(dog, disease);

Console.WriteLine($"Hasta: {dog.Name} ({dog.Breed})");
Console.WriteLine($"Asili: {dog.IsVaccinated} | Kisir: {dog.IsNeutered}");
Console.WriteLine($"Bakim: {dog.GetCareRequirements()}");
Console.WriteLine($"Hesaplanan Doz: {dog.CalculateDosage(0.5)} mg");