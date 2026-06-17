using System.Text.Json.Serialization;

namespace WeatherApp.Api.DTOs;

// Internal models that mirror the WeatherAPI.com JSON response schema.
// These are NOT exposed to API consumers; only CurrentWeatherDto is.

public sealed class WeatherApiResponse
{
    [JsonPropertyName("location")]
    public WeatherApiLocation Location { get; set; } = new();

    [JsonPropertyName("current")]
    public WeatherApiCurrent Current { get; set; } = new();
}

public sealed class WeatherApiLocation
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;
}

public sealed class WeatherApiCurrent
{
    [JsonPropertyName("temp_c")]
    public double TempC { get; set; }

    [JsonPropertyName("temp_f")]
    public double TempF { get; set; }

    [JsonPropertyName("feelslike_c")]
    public double FeelsLikeC { get; set; }

    [JsonPropertyName("humidity")]
    public int Humidity { get; set; }

    [JsonPropertyName("wind_kph")]
    public double WindKph { get; set; }

    [JsonPropertyName("condition")]
    public WeatherApiCondition Condition { get; set; } = new();

    [JsonPropertyName("last_updated")]
    public string LastUpdated { get; set; } = string.Empty;
}

public sealed class WeatherApiCondition
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
}
