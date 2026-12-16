using InsideHumidityModule.Models;

namespace InsideHumidityModule.Repositories;

public interface IHumidityRepository // skapad från ctrl + . i InsideHumidityRepository.
{
    void AddHumidity(InsideHumidityModel humidityModel); // Metoden att lägga till objektet humidityModel till listan AddHumidity.
    IReadOnlyCollection<InsideHumidityModel> GetAllHumidity(); // Metoden att hämta listan GetAllHumidity.
    InsideHumidityModel? GetLatestHumidity(); // Metdoden att hämta den senaste mätningen GetLatestHumidity.
}