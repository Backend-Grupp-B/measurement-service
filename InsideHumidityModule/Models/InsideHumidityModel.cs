using System.ComponentModel.DataAnnotations;

namespace InsideHumidityModule.Models;
 /*
 * Egentligen borde en CreateInsideHumidity.Dto skapas för att hantera Required valideringen. 
 * Här blir det dock en fråga om good enough och MVP. 
 * Det är inget som krävs för uppgiften så är det då rätt eller fel att göra det?
 */
public class InsideHumidityModel
{
    public string DeviceId { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public decimal? Value { get; set; }

    public string Unit { get; set; } = string.Empty;

    public DateTimeOffset? Timestamp { get; set; }

}
