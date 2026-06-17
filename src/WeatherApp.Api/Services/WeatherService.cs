using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using WeatherApp.Api.Configuration;
using WeatherApp.Api.DTOs;
using WeatherApp.Api.Entities;
using WeatherApp.Api.Exceptions;
using WeatherApp.Api.Repositories;

namespace WeatherApp.Api.Services;

public sealed class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly ISearchHistoryRepository _searchHistoryRepository;
    private readonly WeatherApiOptions _options;
    private readonly ILogger<WeatherService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public WeatherService(
        HttpClient httpClient,
        ISearchHistoryRepository searchHistoryRepository,
        IOptions<WeatherApiOptions> options,
        ILogger<WeatherService> logger)
    {
        _httpClient = httpClient;
        _searchHistoryRepository = searchHistoryRepository;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<CurrentWeatherDto> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching current weather for city: {City}", city);

        var requestUrl = $"{_options.BaseUrl}/current.json?key={_options.ApiKey}&q={Uri.EscapeDataString(city)}&aqi=yes";

        HttpResponseMessage response;
        bool isSuccessful = false;

        try
        {
            response = await _httpClient.GetAsync(requestUrl, cancellationToken);

            if (response.StatusCode == HttpStatusCode.BadRequest ||
                response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning("City not found in WeatherAPI: {City}. Status: {StatusCode}", city, response.StatusCode);
                throw new CityNotFoundException($"City '{city}' was not found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("WeatherAPI returned unexpected status {StatusCode} for city: {City}", response.StatusCode, city);
                throw new WeatherApiException($"Weather service returned an unexpected error. Status: {(int)response.StatusCode}");
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var apiResponse = JsonSerializer.Deserialize<WeatherApiResponse>(content, JsonOptions)
                              ?? throw new WeatherApiException("Received an empty or invalid response from the weather service.");

            isSuccessful = true;

            _logger.LogInformation("Successfully retrieved weather for city: {City}", city);

            return MapToDto(apiResponse);
        }
        finally
        {
            await LogSearchAsync(city, isSuccessful, cancellationToken);
        }
    }

    private static CurrentWeatherDto MapToDto(WeatherApiResponse apiResponse)
    {
        // Ensure the icon URL uses HTTPS
        var iconUrl = apiResponse.Current.Condition.Icon;
        if (iconUrl.StartsWith("//"))
        {
            iconUrl = "https:" + iconUrl;
        }

        return new CurrentWeatherDto(
            City: apiResponse.Location.Name,
            Country: apiResponse.Location.Country,
            TempC: apiResponse.Current.TempC,
            TempF: apiResponse.Current.TempF,
            FeelsLikeC: apiResponse.Current.FeelsLikeC,
            Humidity: apiResponse.Current.Humidity,
            WindKph: apiResponse.Current.WindKph,
            Condition: new WeatherConditionDto(
                Text: apiResponse.Current.Condition.Text,
                IconUrl: iconUrl
            ),
            LastUpdated: apiResponse.Current.LastUpdated
        );
    }

    private async Task LogSearchAsync(string city, bool isSuccessful, CancellationToken cancellationToken)
    {
        try
        {
            var entry = new SearchHistory
            {
                City = city,
                IsSuccessful = isSuccessful
            };
            await _searchHistoryRepository.AddAsync(entry, cancellationToken);
        }
        catch (Exception ex)
        {
            // Search history logging must never break the primary flow.
            _logger.LogWarning(ex, "Failed to persist search history for city: {City}", city);
        }
    }
}
