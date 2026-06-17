namespace WeatherApp.Api.Exceptions;

public sealed class CityNotFoundException : Exception
{
    public CityNotFoundException(string message) : base(message) { }
}

public sealed class WeatherApiException : Exception
{
    public WeatherApiException(string message) : base(message) { }
    public WeatherApiException(string message, Exception innerException) : base(message, innerException) { }
}
