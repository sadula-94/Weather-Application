namespace WeatherApp.Api.DTOs;

public sealed record ForecastDayDto(
    string Date,
    double MaxTempC,
    double MinTempC,
    double AvgTempC,
    int AvgHumidity,
    int ChanceOfRain,
    WeatherConditionDto Condition
);
