using InsideHumidityModule.Models;
using InsideHumidityModule.Services;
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

        group.MapPost("", PostHumidity);
        group.MapGet("", GetHumidity);
        group.MapGet("/latest", GetLatestHumidity);

        return endpoints;
    }

    private static IResult PostHumidity(CreateInsideHumidityDto humidityDto, IHumidityService service)
    {
        var result = service.SaveHumidity(humidityDto);
        return Results.Created
            (
            "/api/measurements/inside/humidity",
            result.InsideHumidityModel
            );
        
    }
    private static IResult GetLatestHumidity(IHumidityService service)
    {
        var result = service.GetLatestHumidity();

        if (result == null)
        {
            return Results.NotFound();
        }

        return Results.Ok(result);
    }

    private static IResult GetHumidity(IHumidityService service)
    {
        var result = service.GetAllHumidity();
        return Results.Ok(result);

    }

}
