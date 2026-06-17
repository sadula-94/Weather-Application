using WeatherApp.Api.DTOs;

namespace WeatherApp.Api.Services;

public interface IWeatherService
{
    Task<CurrentWeatherDto> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default);
    Task<ForecastDto> GetForecastAsync(string city, int days = 5, CancellationToken cancellationToken = default);
    Task<AirQualityDto> GetAirQualityAsync(string city, CancellationToken cancellationToken = default);
}
