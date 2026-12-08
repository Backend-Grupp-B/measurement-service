using InsideHumidityModule.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InsideHumidityModule.Repositories;

public class InsideHumidityRepository : IHumidityRepository
{
    private readonly List<InsideHumidityModel> _humidity = [];

    public bool Add(InsideHumidityModel humiditymodel)
    {
        _humidity.Add(humiditymodel);
        return true;

    }

    public IReadOnlyCollection<InsideHumidityModel> GetAll()
    {

        return _humidity;

    }
}
