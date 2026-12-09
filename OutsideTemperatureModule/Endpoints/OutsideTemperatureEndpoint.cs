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

        return result.Status switch
        {
            ResultStatusHTTP.Created => Results.Created(
                "/api/measurements/outside/temperature",
                result.OutsideTemperatureModel),

            ResultStatusHTTP.Invalid => Results.BadRequest("Invalid temperature data."),

            _ => Results.StatusCode(500)
        };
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
