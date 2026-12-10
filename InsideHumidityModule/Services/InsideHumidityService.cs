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
        //Validering:

        //Kontrollerar att DeviceId inte är null, tom eller innehåller ebbart mellanslag.
        if (string.IsNullOrWhiteSpace(humidityDto.DeviceId))
        {
            return new CreateHumidityResult(ResultStatusHTTP.Invalid);
        }

        //Kontrollerar att mätningens typ är humidity
        if (humidityDto.Type != "humidity")
        {
            return new CreateHumidityResult(ResultStatusHTTP.Invalid);
        }

        //Kontrollerar att mätningen kommer från insidan
        if (humidityDto.Location != "Inside")
        {
            return new CreateHumidityResult(ResultStatusHTTP.Invalid);
        }

        //Kontrollerar att luftfuktigheten ligger inom giltigt intervall
        if (humidityDto.Value < 0 || humidityDto.Value > 100)
        {
            return new CreateHumidityResult(ResultStatusHTTP.Invalid);
        }

        //Kontrollerar att mätenheten är i procent
        if (humidityDto.Unit != "%")
        {
            return new CreateHumidityResult(ResultStatusHTTP.Invalid);
        }

        //Kontrollerar att mätningen har en tidsstämpel
        if (!humidityDto.Timestamp.HasValue) 
        {
            return new CreateHumidityResult(ResultStatusHTTP.Invalid);
        }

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
