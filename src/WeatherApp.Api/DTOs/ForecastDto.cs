namespace WeatherApp.Api.DTOs;

public sealed record ForecastDto(
    string City,
    string Country,
    IReadOnlyList<ForecastDayDto> Days
);
