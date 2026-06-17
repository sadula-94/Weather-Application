namespace WeatherApp.Api.DTOs;

public sealed record CurrentWeatherDto(
    string City,
    string Country,
    double TempC,
    double TempF,
    double FeelsLikeC,
    int Humidity,
    double WindKph,
    WeatherConditionDto Condition,
    string LastUpdated
);
