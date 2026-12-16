using InsideTemperatureModule.Endpoints;
using InsideTemperatureModule.Repositories;
using InsideTemperatureModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IInsideTemperatureRepository, InsideTemperatureRepository>();
builder.Services.AddScoped<IInsideTemperatureService, InsideTemperatureService>();
builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddCors(x =>
{
    x.AddDefaultPolicy(policy =>


    {

        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();

    });


});

var app = builder.Build();

app.MapInsideTemperatureEndpoints();
app.UseHttpsRedirection();
app.UseCors();
app.MapOpenApi();

app.Run();