namespace OutsideTemperatureModule.Models;

public class CreateOutsideTemperatureDto
{
    public string DeviceId { get; set; } = string.Empty;

    public string? Type { get; set; }

    public string? Location { get; set; }

    public decimal Value { get; set; }

    public string Unit { get; set; } = string.Empty;

    public DateTimeOffset Timestamp { get; set; }
}
