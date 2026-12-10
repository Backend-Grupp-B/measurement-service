using System.ComponentModel.DataAnnotations;

namespace InsideHumidityModule.Models;
// Required använd för vaildering. Fungerar pga builder.services.AddValidation(); i program.cs
// DTO ska innehålla validering, Inte modellen. 
public class CreateInsideHumidityDto
{
    [Required(ErrorMessage = "DeviceId is required.")]
    public string DeviceId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Type is required.")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Value is required")]  // <- Används för att decimal kan vara null. Hade inte behövts om decimal inte kunde varit null. kom ihåg ?
    /*Luftfuktighet som kan vara mellan 0 och 100 därför används range, första värdet är det minsta, andra är max*/
    [Range(typeof(decimal), "0", "100", ErrorMessage = "Humidity must be between 0 and 100 percent.")]
    public decimal Value { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timestamp is required.")]
    public DateTimeOffset? Timestamp { get; set; }
}