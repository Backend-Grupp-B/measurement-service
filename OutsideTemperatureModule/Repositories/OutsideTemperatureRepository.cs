using OutsideTemperatureModule.Models;

namespace OutsideTemperatureModule.Repositories;

public class OutsideTemperatureRepository : IOutsideTemperatureRepository
{
    private readonly List<OutsideTemperatureModel> _temperatures = [];
    
    public void AddTemperature(OutsideTemperatureModel temperatureModel)
    {
        var latestTemperature = _temperatures.LastOrDefault();

        // Om temperaturen inte har förändrats, spara inte mätningen
        if (latestTemperature != null &&
            latestTemperature.Value == temperatureModel.Value)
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