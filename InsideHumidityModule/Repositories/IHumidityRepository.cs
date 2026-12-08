using InsideHumidityModule.Models;

namespace InsideHumidityModule.Repositories;

public interface IHumidityRepository
{
    void AddHumidity(InsideHumidityModel humidityModel);
    IReadOnlyCollection<InsideHumidityModel> GetAllHumidity();
}