using OutsideTemperatureModule.Models;
using OutsideTemperatureModule.Repositories;

namespace OutsideTemperatureModule.Services;

public class OutsideTemperatureService : IOutsideTemperatureService
{
    private readonly IOutsideTemperatureRepository _repository;

    public OutsideTemperatureService(
        IOutsideTemperatureRepository repository)
    {
        _repository = repository;
    }

    public CreateTemperatureResult SaveTemperature(
        CreateOutsideTemperatureDto temperatureDto)
    {
        // Kontrollera att DeviceId finns
        if (string.IsNullOrWhiteSpace(temperatureDto.DeviceId))
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        // Kontrollera mätningens typ
        if (temperatureDto.Type != "temperature")
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        // Kontrollera att mätningen kommer utifrån
        if (temperatureDto.Location != "outside")
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        // Kontrollera att rätt mätenhet används
        if (temperatureDto.Unit != "°C")
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        // Kontrollera att tidpunkt finns
        if (!temperatureDto.Timestamp.HasValue)
        {
            return new CreateTemperatureResult(ResultStatusHTTP.Invalid);
        }

        // Omvandlar DTO till Model
        var temperatureModel = new OutsideTemperatureModel
        {
            DeviceId = temperatureDto.DeviceId,
            Type = temperatureDto.Type,
            Location = temperatureDto.Location,
            Value = temperatureDto.Value,
            Unit = temperatureDto.Unit,
            Timestamp = temperatureDto.Timestamp
        };

        // Skicka mätningen till repository
        _repository.AddTemperature(temperatureModel);

        return new CreateTemperatureResult(
            ResultStatusHTTP.Created,
            temperatureModel
        );
    }

    public OutsideTemperatureModel? GetLatestTemperature()
    {
        return _repository.GetLatestTemperature();
    }
}
