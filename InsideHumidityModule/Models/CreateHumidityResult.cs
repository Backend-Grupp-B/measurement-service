using System;
using System.Collections.Generic;
using System.Text;

namespace InsideHumidityModule.Models;

public record CreateHumidityResult
(
    ResultStatusHTTP Status,
    InsideHumidityModel? InsideHumidityModel = null
);
