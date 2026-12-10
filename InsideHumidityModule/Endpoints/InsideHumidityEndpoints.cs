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
    // Extension method som gör att vi kan registrera alla våra endpoints från Program.cs.
    // this innebär att metoden utökar funktionaliteten hos IEndpointRouteBuilder.
    // Returnerar endpoints så att den ursprungliga route-buildern kan användas vidare.
    public static IEndpointRouteBuilder MapInsideHumidityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/humidity"); //Skapar en gemensam grundadress för alla endpoints i denna modul.

        group.MapPost("", PostHumidity); //Registrerar en POST-endpoint för att ta emot och spara luftfuktighetsmätningar
        group.MapGet("", GetHumidity); // Registreras en GET endpoint för att hämta samtliga sparade luftfuktighetsmätningar
        group.MapGet("/latest", GetLatestHumidity); // Registrera en GET endpoint för att hämta den senaste luftfuktighetsmätningen

        return endpoints; // Returnerar den ursprungliga route-buildern
    }
    // Hanterar POST-anrop och returnerar ett HTTP-svar.
    // Tar emot DTO:n från HTTP-anropets JSON-body.
    // IHumidityService tillhandahålls automatiskt av Dependency Injection.
    private static IResult PostHumidity(CreateInsideHumidityDto humidityDto, IHumidityService service)
    {
        var result = service.SaveHumidity(humidityDto); //Skickar dton till Service som omvandlar den till en Model och sparar den via Repositoryt.
                                                        //Resultatet innehåller statusinformation och den sparade mätningen

        // Returnerar HTTP 201 Created eftersom en ny mätning har skapats.
        // Första argumentet anger resursens adress.
        // Andra argumentet är den skapade mätningen som skickas tillbaka i svaret.
        return Results.Created 
            (
            "/api/measurements/inside/humidity",
            result.InsideHumidityModel
            );
        
    }
    // Hanterar GET-anrop för att hämta den senaste luftfuktighetsmätningen.
    // Tar emot IHumidityService via Dependency Injection.
    private static IResult GetLatestHumidity(IHumidityService service)
    {
        var result = service.GetLatestHumidity(); // Anropar Servicen som i sin tur hämtar den senaste mätningen från Repository

        if (result == null) // Kontrollerar om Repository saknar mätningar och därför returnerar null
        {
            return Results.NotFound(); // Returnerar HTTP 404 Not Found eftersom ingen mätning kunde hittas.
        }

        return Results.Ok(result); // Om en mätning finns returneras HTTP 200 Ok tillsammans med mätningen
    }

    // Hanterar GET-anrop för att hämta samtliga luftfuktighetsmätningar.
    // Tar emot IHumidityService via Dependency Injection.
    private static IResult GetHumidity(IHumidityService service)
    {
        var result = service.GetAllHumidity(); // Anropar servicen som hämtar samtliga mätningar från repositoryt
        return Results.Ok(result); // Returnerar HTTP 200 Ok tillsammans med samlingen av mätningar. Om samlingen är tom returneras en tom lista.

    }

}
