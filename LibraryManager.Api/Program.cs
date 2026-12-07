using LibraryManager.Api.Endpoints;
using Scalar.AspNetCore;

// ------------------------------------------------------------------------------------------------
// Application Entry Point
// ------------------------------------------------------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------------------------------------------
// Services Container
// ------------------------------------------------------------------------------------------------

builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

// ------------------------------------------------------------------------------------------------
// Http Request Pipeline
// ------------------------------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// ------------------------------------------------------------------------------------------------
// Fake Data
// ------------------------------------------------------------------------------------------------

// var summaries = new[]
// {
//    "Freezing", "Bracing", "Chilly", "Cool", "Mild", 
//    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };

// ------------------------------------------------------------------------------------------------
// Minimal API Endpoints
// ------------------------------------------------------------------------------------------------

// Sample

// app.MapGet("/weatherforecast", () =>
// {
//    var forecast = Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
// })
// .WithName("GetWeatherForecast");

app.MapControllers();
app.MapCategoryEndpoints();

app.Run();

// ------------------------------------------------------------------------------------------------
// Fake Data Model
// ------------------------------------------------------------------------------------------------

// internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }

// ------------------------------------------------------------------------------------------------