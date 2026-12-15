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
       var group = endpoints.MapGroup("/api/measurements/inside/Temperature");

       group.MapPost("", PostMeasurement);

       return endpoints;
    
    }

    private static IResult PostMeasurement(InsideTemperatureModel measurement)
    {
       return Results.ok();
    }
}
