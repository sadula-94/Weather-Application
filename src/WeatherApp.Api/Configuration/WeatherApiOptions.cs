namespace WeatherApp.Api.Configuration;

public sealed class WeatherApiOptions
{
    public const string SectionName = "WeatherApi";

    public string BaseUrl { get; init; } = "https://api.weatherapi.com/v1";
    public string ApiKey { get; init; } = string.Empty;
    public string DefaultCity { get; init; } = "London";
}
