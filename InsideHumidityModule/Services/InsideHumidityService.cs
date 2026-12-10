using InsideHumidityModule.Models;
using InsideHumidityModule.Repositories;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace InsideHumidityModule.Services;

public class InsideHumidityService : IHumidityService // Interface skapad efter att all funktionalitet är på plats med ctrl + .
{
    private readonly IHumidityRepository _humidity; // Skapar ett fält som håller referensen till repositoryt.

    public InsideHumidityService(IHumidityRepository repository) // När service skapas får den Repositoryt skickat till sig.
    {
        _humidity = repository;
    }

    public CreateHumidityResult SaveHumidity(CreateInsideHumidityDto humidityDto) // Servicen tar emot DTOn, returnerar CreateHumidityResult.
    {
        var humidityModel = new InsideHumidityModel // Omvandlar Dton till Model. Dto -> inkommande data. Model -> mätningen.
        {
            DeviceId = humidityDto.DeviceId,
            Type = humidityDto.Type,
            Location = humidityDto.Location,
            Value = humidityDto.Value,
            Unit = humidityDto.Unit,
            Timestamp = humidityDto.Timestamp
        };

        _humidity.AddHumidity(humidityModel); // anropar Repositoryt som tar över ansvaret för lagringen.

        return new CreateHumidityResult // returnerar resultatet. Service meddelar att mätningen registrerats.
            (
            ResultStatusHTTP.Created, humidityModel // använder ResultatStatusHTTP och koden för created om humidityModel lagts till.

            );
    }

    public InsideHumidityModel? GetLatestHumidity() //Metoden för att hämta den senaste mätningen.
    {
        return _humidity.GetLatestHumidity(); //Metoden för att hämta den senaste mätningen ifrån repositoryt _humidity.
    }

    public IReadOnlyCollection<InsideHumidityModel> GetAllHumidity() //Metoden GetAllHumidity hämtar Ireadonlykollektionen (listan) InsideHumidityModel.
    {
        return _humidity.GetAllHumidity(); // returnerar _humidity listan.
    }

}
