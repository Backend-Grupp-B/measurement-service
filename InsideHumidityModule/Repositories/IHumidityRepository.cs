using InsideHumidityModule.Models;

namespace InsideHumidityModule.Repositories;

public interface IHumidityRepository
{
    bool Add(InsideHumidityModel humiditymodel);
    IReadOnlyCollection<InsideHumidityModel> GetAll();
}