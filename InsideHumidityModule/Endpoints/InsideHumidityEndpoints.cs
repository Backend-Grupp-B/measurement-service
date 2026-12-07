using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace InsideHumidityModule.Endpoints;

public static class InsideHumidityEndpoints
{
    public static IEndpointRouteBuilder MapInsideHumidityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/humidity");

        group.MapGet("", GetHumidity);

        return endpoints;
    }

    private static IResult GetHumidity()
    {
        return Results.Ok("Humidity measurement retrived successfully");
        
        return Results.NoContent();
    }

}
