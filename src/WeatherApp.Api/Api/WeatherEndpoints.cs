using Microsoft.AspNetCore.Mvc;
using WeatherApp.Api.Services;

namespace WeatherApp.Api.Api;

public static class WeatherEndpoints
{
    public static void MapWeatherEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/weather")
                       .WithTags("Weather")
                       .WithOpenApi();

        group.MapGet("/current", GetCurrentWeatherAsync)
             .WithName("GetCurrentWeather")
             .WithSummary("Get current weather for a city")
             .WithDescription("Returns the current weather conditions for the specified city using WeatherAPI.com.")
             .Produces<WeatherApp.Api.DTOs.CurrentWeatherDto>(StatusCodes.Status200OK)
             .Produces<WeatherApp.Api.DTOs.ErrorResponseDto>(StatusCodes.Status400BadRequest)
             .Produces<WeatherApp.Api.DTOs.ErrorResponseDto>(StatusCodes.Status404NotFound)
             .Produces<WeatherApp.Api.DTOs.ErrorResponseDto>(StatusCodes.Status502BadGateway);
    }

    private static async Task<IResult> GetCurrentWeatherAsync(
        [FromQuery] string? city,
        IWeatherService weatherService,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            city = configuration["WeatherApi:DefaultCity"] ?? "London";
        }

        if (city.Length > 100)
        {
            return Results.BadRequest(new WeatherApp.Api.DTOs.ErrorResponseDto(
                "City name must not exceed 100 characters.",
                StatusCodes.Status400BadRequest));
        }

        var result = await weatherService.GetCurrentWeatherAsync(city, cancellationToken);
        return Results.Ok(result);
    }
}
