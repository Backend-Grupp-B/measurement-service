using InsideTemperatureModule.Models;
using InsideTemperatureModule.Repositories;

namespace InsideTemperatureModule.Services;

public class InsideTemperatureService : IInsideTemperatureService
{
    private readonly IInsideTemperatureRepository _repository;
    public InsideTemperatureService(IInsideTemperatureRepository repository)
    {  
        _repository = repository; 
    }

    public CreateTemperatureResult SaveTemperature(CreateInsideTemperatureDto temperatureDto)
    {
        if (string.IsNullOrWhiteSpace(temperatureDto.DeviceId))
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (temperatureDto.Type != "temperature")
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (temperatureDto.Location != "inside")
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (temperatureDto.Unit != "°C")
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (!temperatureDto.Timestamp.HasValue)
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (!temperatureDto.Value.HasValue)
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (temperatureDto.Value < 0)
        {
            return new CreateTemperatureResult(ResultStatusHTTP.NegativeTemperature);
        }

        var temperatureModel = new InsideTemperatureModel
        {
            DeviceId = temperatureDto.DeviceId,
            Type = temperatureDto.Type,
            Location = temperatureDto.Location,
            Value = temperatureDto.Value,
            Unit = temperatureDto.Unit,
            Timestamp = temperatureDto.Timestamp
        };

        _repository.AddTemperature(temperatureModel);

        return new CreateTemperatureResult(ResultStatusHTTP.Created, temperatureModel);
        
    }

    public InsideTemperatureModel? GetLatestTemperature()
    {
        return _repository.GetLatestTemperature();
    }

    public IReadOnlyCollection<InsideTemperatureModel> GetAllInsideTemperature()
    {
        return _repository.GetAllInsideTemperature();
    }
   
}
