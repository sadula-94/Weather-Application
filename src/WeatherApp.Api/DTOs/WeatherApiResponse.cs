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

    [JsonPropertyName("air_quality")]
    public WeatherApiAirQuality? AirQuality { get; set; }
}

public sealed class WeatherApiCondition
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
}

// ── Air Quality ───────────────────────────────────────────────────────────────

public sealed class WeatherApiAirQuality
{
    [JsonPropertyName("co")]
    public double Co { get; set; }

    [JsonPropertyName("no2")]
    public double No2 { get; set; }

    [JsonPropertyName("o3")]
    public double O3 { get; set; }

    [JsonPropertyName("pm2_5")]
    public double Pm25 { get; set; }

    [JsonPropertyName("pm10")]
    public double Pm10 { get; set; }

    [JsonPropertyName("us-epa-index")]
    public int UsEpaIndex { get; set; }
}

// ── Forecast ──────────────────────────────────────────────────────────────────

public sealed class WeatherApiForecastResponse
{
    [JsonPropertyName("location")]
    public WeatherApiLocation Location { get; set; } = new();

    [JsonPropertyName("forecast")]
    public WeatherApiForecastWrapper Forecast { get; set; } = new();
}

public sealed class WeatherApiForecastWrapper
{
    [JsonPropertyName("forecastday")]
    public List<WeatherApiForecastDay> ForecastDay { get; set; } = [];
}

public sealed class WeatherApiForecastDay
{
    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("day")]
    public WeatherApiForecastDayDetail Day { get; set; } = new();
}

public sealed class WeatherApiForecastDayDetail
{
    [JsonPropertyName("maxtemp_c")]
    public double MaxTempC { get; set; }

    [JsonPropertyName("mintemp_c")]
    public double MinTempC { get; set; }

    [JsonPropertyName("avgtemp_c")]
    public double AvgTempC { get; set; }

    [JsonPropertyName("avghumidity")]
    public int AvgHumidity { get; set; }

    [JsonPropertyName("daily_chance_of_rain")]
    public int ChanceOfRain { get; set; }

    [JsonPropertyName("condition")]
    public WeatherApiCondition Condition { get; set; } = new();
}
