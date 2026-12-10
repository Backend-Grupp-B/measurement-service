using InsideHumidityModule.Models;
using InsideHumidityModule.Repositories;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace InsideHumidityModule.Services;

public class InsideHumidityService : IHumidityService // Interface skapad efter att all funktionalitet är på plats med ctrl + .
{
    private readonly IHumidityRepository _repository; // Skapar ett fält som håller referensen till repositoryt.

    public InsideHumidityService(IHumidityRepository repository) // När service skapas får den Repositoryt skickat till sig.
    {
        _repository = repository;
    }

    public CreateHumidityResult SaveHumidity(CreateInsideHumidityDto humidityDto) // Servicen tar emot DTOn, returnerar CreateHumidityResult.
    {
        var humidityModel = new InsideHumidityModel // Omvandlar Dton till Model. Dto -> inkommande data. Model -> mätningen
        {
            DeviceId = humidityDto.DeviceId,
            Type = humidityDto.Type,
            Location = humidityDto.Location,
            Value = humidityDto.Value,
            Unit = humidityDto.Unit,
            Timestamp = humidityDto.Timestamp
        };

        _repository.AddHumidity(humidityModel); // anropar Repositoryt som tar över ansvaret för lagringen.

        return new CreateHumidityResult // returnerar resultatet. Service meddelar att mätningen registrerats.
            (
            ResultStatusHTTP.Created, humidityModel

            );
    }
    public IReadOnlyCollection<InsideHumidityModel> GetAllHumidity() //Metoden GetAllHumidity hämtar Ireadonlykollektionen (listan) InsideHumidityModel
    {
        return _repository.GetAllHumidity(); // returnerar _repository listan
    }

}
