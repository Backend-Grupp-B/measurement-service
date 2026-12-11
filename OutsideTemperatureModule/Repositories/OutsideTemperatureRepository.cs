using OutsideTemperatureModule.Models;

namespace OutsideTemperatureModule.Repositories;

public class OutsideTemperatureRepository : IOutsideTemperatureRepository
{
    private readonly List<OutsideTemperatureModel> _temperatures = [];

    public void AddTemperature(OutsideTemperatureModel temperatureModel) // Sparar bara en ny mätning om temperaturen har förändrats
    {
        if (_temperatures.Count > 0 && _temperatures.Last().Value == temperatureModel.Value)
        {
            return;
        }

        _temperatures.Add(temperatureModel);
    }


    public OutsideTemperatureModel? GetLatestTemperature()
    {
        return _temperatures.LastOrDefault();
    }

    public IReadOnlyCollection<OutsideTemperatureModel> GetAllOutsideTemperature()
    {

        return _temperatures.ToList();
    }

}