using InsideHumidityModule.Endpoints;
using InsideHumidityModule.Repositories;
using InsideHumidityModule.Services;
using OutsideTemperatureModule.Repositories;
using OutsideTemperatureModule.Services;
using OutsideTemperatureModule.Endpoints;
using InsideTemperatureModule.Endpoints;
using InsideTemperatureModule.Repositories;
using InsideTemperatureModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHumidityRepository, InsideHumidityRepository>();
builder.Services.AddScoped<IHumidityService, InsideHumidityService>();
builder.Services.AddSingleton<IOutsideTemperatureRepository, OutsideTemperatureRepository>();
builder.Services.AddScoped<IOutsideTemperatureService, OutsideTemperatureService>();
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

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapInsideHumidityEndpoints();
app.MapOutsideTemperatureEndpoints();
app.MapInsideTemperatureEndpoints();
app.UseHttpsRedirection();
app.UseCors();
app.MapOpenApi();

app.Run();