using OutsideTemperatureModule.Models;
using OutsideTemperatureModule.Repositories;

namespace OutsideTemperatureModule.Services;

public class OutsideTemperatureService : IOutsideTemperatureService
{
    private readonly IOutsideTemperatureRepository _repository;

    public OutsideTemperatureService(IOutsideTemperatureRepository repository)
    {
        _repository = repository;
    }

    public CreateTemperatureResult SaveTemperature(CreateOutsideTemperatureDto temperatureDto)
    {
        if (string.IsNullOrWhiteSpace(temperatureDto.DeviceId))
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (temperatureDto.Type != "temperature")
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        if (temperatureDto.Location != "outside")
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

        var temperatureModel = new OutsideTemperatureModel
        {
            DeviceId = temperatureDto.DeviceId,
            Type = temperatureDto.Type,
            Location = temperatureDto.Location,
            Value = temperatureDto.Value,
            Unit = temperatureDto.Unit,
            Timestamp = temperatureDto.Timestamp
        };

        _repository.AddTemperature(temperatureModel);

        return new CreateTemperatureResult(ResultStatusHTTP.Created,temperatureModel);
    }

    public OutsideTemperatureModel? GetLatestTemperature()
    {
        return _repository.GetLatestTemperature();
    }

    public IReadOnlyCollection<OutsideTemperatureModel> GetAllOutsideTemperature()
    {
        return _repository.GetAllOutsideTemperature();
    }
}
