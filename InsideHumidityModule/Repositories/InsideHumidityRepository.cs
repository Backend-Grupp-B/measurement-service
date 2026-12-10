using InsideHumidityModule.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace InsideHumidityModule.Repositories;

public class InsideHumidityRepository : IHumidityRepository // Interface skapad efter att all funktionalitet är på plats genom ctrl + .
{
    private readonly List<InsideHumidityModel> _humidity = []; // Här skapas en lista av InsideHumidityModel som heter _humidity
    
    //själva metoden för att lägga till ett objekt i _humidity listan.
    //Byttes från bool till void, som var i videon pga att servicen hanterar om operationen lyckades eller inte.
    //En extra kontroll som inte tillför någon information. För att bool ska vara motiverat skulle det behövas en regel exempelvis
    //om det bara får finnas 1000 då kan vi få ett false. I den implementation som är just nu ska den bara lägga till objektet i listan vilket alltid kommer va true.
    public void AddHumidity(InsideHumidityModel humidityModel) 
    {
        if (_humidity.Count >0 && _humidity.Last().Value == humidityModel.Value) //Kontrollera om det redan finns en mätning att jämföra med.
        {
            return; //Avbryt om luftfuktigheten inte har förändrats
        }

        _humidity.Add(humidityModel); //Sparar mätningen om luftfuktigheten har förändrats

    }

    public InsideHumidityModel? GetLatestHumidity() // Hämtar senaste humidity mätningen
    {
        return _humidity.OrderByDescending(H => H.Timestamp).FirstOrDefault(); //Orderbydescending sorterar listan från senaste till den äldsta. FirstOrDefault hämtar den första mätningen. Om listan är tom returneras null pga ?
    }

    public IReadOnlyCollection<InsideHumidityModel> GetAllHumidity() // Metoden för att hämta listan InsideHumidityModel. Collection för att man bara behöver läsa av listan och inte hämta specifika positioner.
    {

        return _humidity.ToList(); // returnerar en kopia av listan. Samma sak som med.copy() i python

    }

}
