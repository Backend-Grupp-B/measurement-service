namespace OutsideTemperatureModule.Models;

public record CreateTemperatureResult
(
    ResultStatusHTTP Status,

    OutsideTemperatureModel? OutsideTemperatureModel = null
);

