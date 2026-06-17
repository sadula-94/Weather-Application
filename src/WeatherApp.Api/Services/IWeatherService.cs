using WeatherApp.Api.DTOs;

namespace WeatherApp.Api.Services;

public interface IWeatherService
{
    Task<CurrentWeatherDto> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default);
}
