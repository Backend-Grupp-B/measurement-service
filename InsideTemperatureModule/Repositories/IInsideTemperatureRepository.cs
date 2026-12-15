using InsideTemperatureModule.Models;

namespace InsideTemperatureModule.Repositories;

public internal IInsideTemperatureRepository
{
    void AddTemperature(InsideTemperatureModel temperaturemodel);
    InsideTemperatureModel? GetLatestTemperature();
    IReadOnlyCollection<InsideTemperatureModel> GetAllInsideTemperature();
}
