using System;
using System.Collections.Generic;
using System.Text;
// Frågan är om den här egentligen är helt onödig då jag i Endpointen Anropar Results.
// Visst, den används i servicen men om servicen alltid lyckas spara mätningen så är den överflödig.
// Finns det ens möjligheter att servicen inte skulle lyckas spara en mätning?
// Tanken från början var att ha den för att anropa HTTP koder. Men det gör vi genom using Microsoft.AspNetCore.Http; i exempelvis endpointen.

// Uppdatering. Den används för valideringen i Service.
namespace InsideHumidityModule.Models;

public enum ResultStatusHTTP
{
    Ok = 200,
    Created = 201,
    Invalid = 400,
    Not_Found = 404,
    Already_Exist = 409,
    Failed = 500,
}
