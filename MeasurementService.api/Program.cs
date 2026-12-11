using OutsideTemperatureModule.Repositories;
using OutsideTemperatureModule.Services;
using OutsideTemperatureModule.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IOutsideTemperatureRepository, OutsideTemperatureRepository>();
builder.Services.AddScoped<IOutsideTemperatureService, OutsideTemperatureService>();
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

app.MapOutsideTemperatureEndpoints();
app.UseHttpsRedirection();
app.UseCors();
app.MapOpenApi();

app.Run();