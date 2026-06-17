namespace WeatherApp.Api.DTOs;

public sealed record WeatherConditionDto(
    string Text,
    string IconUrl
);
