using OutsideTemperatureModule.Models;
using OutsideTemperatureModule.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace OutsideTemperatureModule.Endpoints;

public static class OutsideTemperatureEndpoints
{
    public static IEndpointRouteBuilder MapOutsideTemperatureEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/outside/temperature");

        group.MapPost("", PostTemperature);
        group.MapGet("", GetTemperature);

        return endpoints;
    }

    private static IResult PostTemperature(
        CreateOutsideTemperatureDto temperatureDto,
        IOutsideTemperatureService service)
    {
        var result = service.SaveTemperature(temperatureDto);

        return Results.Created(
            "/api/measurements/outside/temperature",
            result.OutsideTemperatureModel
        );
    }

    private static IResult GetTemperature(IOutsideTemperatureService service)
    {
        var result = service.GetLatestTemperature();

        if (result == null)
        {
            return Results.NotFound("No temperature measurements found.");
        }

        return Results.Ok(result);
    }
}
