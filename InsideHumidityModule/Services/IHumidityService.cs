using InsideHumidityModule.Models;

namespace InsideHumidityModule.Services
{
    public interface IHumidityService
    {
        CreateHumidityResult SaveHumidity(CreateInsideHumidityDto humidityDto);

        IReadOnlyCollection<InsideHumidityModel> GetAllHumidity();
    }
}