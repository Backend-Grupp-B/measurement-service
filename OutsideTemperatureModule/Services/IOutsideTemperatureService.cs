using OutsideTemperatureModule.Models;

namespace OutsideTemperatureModule.Services;

public interface IOutsideTemperatureService
{
    CreateTemperatureResult SaveTemperature(CreateOutsideTemperatureDto temperatureDto);

    OutsideTemperatureModel? GetLatestTemperature();

    IReadOnlyCollection<OutsideTemperatureModel> GetAllOutsideTemperature();
}


    