using InsideHumidityModule.Models;

namespace InsideHumidityModule.Repositories;

public interface IHumidityRepository
{
    bool AddHumidity(InsideHumidityModel humidityModel);
    IReadOnlyCollection<InsideHumidityModel> GetAll();
}