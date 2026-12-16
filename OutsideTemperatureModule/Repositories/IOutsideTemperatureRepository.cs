using OutsideTemperatureModule.Models;

namespace OutsideTemperatureModule.Repositories;

public interface IOutsideTemperatureRepository
{
    void AddTemperature(OutsideTemperatureModel temperatureModel);

    OutsideTemperatureModel? GetLatestTemperature();

    IReadOnlyCollection<OutsideTemperatureModel> GetAllOutsideTemperature();

}
