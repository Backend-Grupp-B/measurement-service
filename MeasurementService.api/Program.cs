using InsideHumidityModule.Endpoints;
using InsideHumidityModule.Repositories;
using InsideHumidityModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHumidityRepository, InsideHumidityRepository>();
builder.Services.AddScoped<IHumidityService, InsideHumidityService>();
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

app.MapInsideHumidityEndpoints();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapOpenApi();

app.Run();