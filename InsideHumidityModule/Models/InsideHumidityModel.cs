using System.ComponentModel.DataAnnotations;

namespace InsideHumidityModule.Models;
 /*
 * Egentligen borde en CreateInsideHumidity.Dto skapas för att hantera Required valideringen. 
 * Här blir det dock en fråga om good enough och MVP. 
 * Det är inget som krävs för uppgiften så är det då rätt eller fel att göra det?
 */
public class InsideHumidityModel
{
    [Required(ErrorMessage = "DeviceId is required")]
    public string DeviceId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Type is required")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Value is required")]
    /*Luftfuktighet som kan vara mellan 0 och 100 därför används range, första värdet är det minsta, andra är max*/
    [Range(typeof(decimal), "0", "100", ErrorMessage = "Humidity must be between 0 and 100 percent.")]
    public decimal? Value { get; set; }

    [Required(ErrorMessage = "Unit is required")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timestamp is required")]
    public DateTimeOffset? Timestamp { get; set; }

}
