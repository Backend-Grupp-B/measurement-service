using InsideHumidityModule.Models;

namespace InsideHumidityModule.Services
{
    public interface IHumidityService // Skapad från ctrl + . i InsideHumidityService. deklarerar interfacet
    {
        CreateHumidityResult SaveHumidity(CreateInsideHumidityDto humidityDto); // Servicen tar emot en dto innehållande luftfuktighestmätning, hanterar den och returnerar ett resultat
        IReadOnlyCollection<InsideHumidityModel> GetAllHumidity(); //Metdo för att hämta samliga mätningar
        InsideHumidityModel? GetLatestHumidity(); // Metod för att hämta den senaste mätningen
    }
}