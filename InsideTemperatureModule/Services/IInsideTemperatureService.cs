using InsideTemperatureModule.Models;

namespace InsideTemperatureModule.Services;

public interface IInsideTemperatureService
{
    CreateTemperatureResult SaveTemperature(CreateInsideTemperatureDto temperatureDto);
    InsideTemperatureModel? GetLatestTemperatur();
    IReadOnlyCollection<InsideTemperatureModel> GetAllInsideTemperature();
}
