using InsideTemperatureModule.Modules;
using InsideTemperatureModule.Services;


namespace InsideTemperatureModule.Endpoints;

public static class InsideTemperatureEndpoints
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints) 
    {
        var group = endpoints.MapGroup("/api/measurements/inside/Temperature");

        group.MapPost("", PostMeasurement);

        return endpoints;
    
    }

    private static IResult PostMeasurement(InsideTemperature measurement)
    {
        return Results.ok();
    }

}
