namespace WeatherApp.Api.DTOs;

public sealed record ErrorResponseDto(
    string Message,
    int StatusCode,
    string? Detail = null
);
