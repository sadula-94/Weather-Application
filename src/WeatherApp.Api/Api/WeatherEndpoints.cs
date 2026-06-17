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

        group.MapGet("/forecast", GetForecastAsync)
             .WithName("GetForecast")
             .WithSummary("Get weather forecast for a city")
             .WithDescription("Returns a multi-day weather forecast (1–10 days) for the specified city.")
             .Produces<WeatherApp.Api.DTOs.ForecastDto>(StatusCodes.Status200OK)
             .Produces<WeatherApp.Api.DTOs.ErrorResponseDto>(StatusCodes.Status400BadRequest)
             .Produces<WeatherApp.Api.DTOs.ErrorResponseDto>(StatusCodes.Status404NotFound)
             .Produces<WeatherApp.Api.DTOs.ErrorResponseDto>(StatusCodes.Status502BadGateway);

        group.MapGet("/air-quality", GetAirQualityAsync)
             .WithName("GetAirQuality")
             .WithSummary("Get air quality for a city")
             .WithDescription("Returns AQI, PM2.5, PM10, CO, NO2, and O3 for the specified city.")
             .Produces<WeatherApp.Api.DTOs.AirQualityDto>(StatusCodes.Status200OK)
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

    private static async Task<IResult> GetForecastAsync(
        [FromQuery] string? city,
        [FromQuery] int days,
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

        if (days < 1) days = 5;
        if (days > 10) days = 10;

        var result = await weatherService.GetForecastAsync(city, days, cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> GetAirQualityAsync(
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

        var result = await weatherService.GetAirQualityAsync(city, cancellationToken);
        return Results.Ok(result);
    }
}
