using InsideTemperatureModule.Models;
using InsideTemperatureModule.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
 

namespace InsideTemperatureModule.Endpoints;
public static class InsideTemperatureEndpoint
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
       var group = endpoints.MapGroup("/api/measurements/inside/temperature");

       group.MapPost("", PostTemperature);
       group.MapGet("/latest", GetTemperature);
       group.MapGet("", GetAllTemperature);
           
       return endpoints;
    
    }

    private static IResult PostTemperature(CreateInsideTemperatureDto temperatureDto, IInsideTemperatureService service)
    {
        var result = service.SaveTemperature(temperatureDto);

        return result.Status == ResultStatusHTTP.Created
            ? Results.Created("/api/measurements/inside/temperature", result.InsideTemperatureModel)
            : Results.BadRequest();
    }

    private static IResult GetTemperature(IInsideTemperatureService service)
    {
        var result = service.GetLatestTemperature();
        return Results.Ok(result);
    }

    private static IResult GetAllTemperature(IInsideTemperatureService service)
    {
        var result = service.GetAllInsideTemperature();
        return Results.Ok(result);
    }


}
