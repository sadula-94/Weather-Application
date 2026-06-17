using WeatherApp.Api.DTOs;

namespace WeatherApp.Api.Services;

public interface IWeatherService
{
    /// <summary>
    /// Retrieves the current weather conditions for the specified city.
    /// </summary>
    /// <param name="city">The city name to look up (e.g. "London").</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous operation.</param>
    /// <returns>
    /// A <see cref="CurrentWeatherDto"/> containing temperature, humidity,
    /// wind speed, and condition data for the requested city.
    /// </returns>
    /// <exception cref="Exceptions.CityNotFoundException">
    /// Thrown when the city cannot be resolved by the weather API.
    /// </exception>
    /// <exception cref="Exceptions.WeatherApiException">
    /// Thrown when the upstream API returns an unexpected error or empty response.
    /// </exception>
    Task<CurrentWeatherDto> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a multi-day weather forecast for the specified city.
    /// </summary>
    /// <param name="city">The city name to look up (e.g. "London").</param>
    /// <param name="days">Number of forecast days to return. Defaults to 5.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous operation.</param>
    /// <returns>
    /// A <see cref="ForecastDto"/> containing daily high/low temperatures,
    /// humidity, and conditions for the requested number of days.
    /// </returns>
    /// <exception cref="Exceptions.CityNotFoundException">
    /// Thrown when the city cannot be resolved by the weather API.
    /// </exception>
    /// <exception cref="Exceptions.WeatherApiException">
    /// Thrown when the upstream API returns an unexpected error or empty response.
    /// </exception>
    Task<ForecastDto> GetForecastAsync(string city, int days = 5, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the current air quality index and pollutant data for the specified city.
    /// </summary>
    /// <param name="city">The city name to look up (e.g. "London").</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous operation.</param>
    /// <returns>
    /// An <see cref="AirQualityDto"/> containing the US EPA and UK DEFRA indices
    /// along with key pollutant concentrations.
    /// </returns>
    /// <exception cref="Exceptions.CityNotFoundException">
    /// Thrown when the city cannot be resolved by the weather API.
    /// </exception>
    /// <exception cref="Exceptions.WeatherApiException">
    /// Thrown when the upstream API returns an unexpected error, an empty response,
    /// or does not include air quality data.
    /// </exception>
    Task<AirQualityDto> GetAirQualityAsync(string city, CancellationToken cancellationToken = default);
}
