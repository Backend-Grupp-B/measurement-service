using InsideTemperatureModule.Models;

namespace InsideTemperatureModule.Repositories;

public interface  IInsideTemperatureRepository
{
    void AddTemperature(InsideTemperatureModel temperaturemodel);
    InsideTemperatureModel? GetLatestTemperature();
    IReadOnlyCollection<InsideTemperatureModel> GetAllInsideTemperature();
}
