using InsideHumidityModule.Models;

namespace InsideHumidityModule.Services
{
    public interface IHumidityService // Skapad från ctrl + . i InsideHumidityService.
    {
        CreateHumidityResult SaveHumidity(CreateInsideHumidityDto humidityDto); //
        IReadOnlyCollection<InsideHumidityModel> GetAllHumidity(); //
        InsideHumidityModel? GetLatestHumidity(); //
    }
}