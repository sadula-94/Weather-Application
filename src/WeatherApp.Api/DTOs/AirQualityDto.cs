namespace WeatherApp.Api.DTOs;

public sealed record AirQualityDto(
    string City,
    string Country,
    double Co,
    double No2,
    double O3,
    double Pm25,
    double Pm10,
    int UsEpaIndex,
    string Category
);
