namespace InsideTemperatureModule.Models;

public class InsideTemperatureModel
{
    public string DeviceId { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal? Value { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTimeOffset? Timestamp { get; set; }
} 
