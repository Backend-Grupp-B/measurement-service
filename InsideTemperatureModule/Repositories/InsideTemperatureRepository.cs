using InsideTemperatureModule.Models;

namespace InsideTemperatureModule.Repositories;

public class InsideTemperatureRepository : IInsideTemperatureRepository
{
    private readonly List<InsideTemperatureModel> _temperatures = [];

    public void AddTemperature(InsideTemperatureModel temperaturemodel)
    {
        if (_temperatures.Count > 0 && _temperatures.Last().Value == temperaturemodel.Value)
        {
            return;
        }

        _temperatures.Add(temperaturemodel);
    }

    public InsideTemperatureModel? GetLatestTemperature()
    {
        return _temperatures.LastOrDefault();
    }

    public IReadOnlyCollection<InsideTemperatureModel>
GetAllInsideTemperature()
    {
        return _temperatures.ToList();
    }
         
}
