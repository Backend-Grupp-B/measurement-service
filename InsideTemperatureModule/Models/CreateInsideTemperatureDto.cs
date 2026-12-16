using System.ComponentModel.DataAnnotations;

namespace InsideTemperatureModule.Models;

 public class CreateInsideTemperatureDto
{
    [Required(ErrorMessage = "DeviceId is required.")]
    public string DeviceId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Type is required.")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Value is required.")]
    [Range(0, 100, ErrorMessage = "Temperature must be between 0 and 100.")]
    public decimal? Value { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timestamp is required.")]
    public DateTimeOffset? Timestamp { get; set; }
}
