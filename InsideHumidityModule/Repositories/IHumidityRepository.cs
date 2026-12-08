using InsideHumidityModule.Models;

namespace InsideHumidityModule.Repositories;

public interface IHumidityRepository // skapad från ctrl + . i InsideHumidityRepository
{
    void AddHumidity(InsideHumidityModel humidityModel);
    IReadOnlyCollection<InsideHumidityModel> GetAllHumidity();
}