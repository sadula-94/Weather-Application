using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using WeatherApp.Api.Configuration;
using WeatherApp.Api.DTOs;
using WeatherApp.Api.Entities;
using WeatherApp.Api.Exceptions;
using WeatherApp.Api.Repositories;
using WeatherApp.Api.Services;

namespace WeatherApp.UnitTests.Services;

public sealed class WeatherServiceTests
{
    private const string ValidCityName = "London";

    private static WeatherApiOptions DefaultOptions => new()
    {
        BaseUrl = "https://api.weatherapi.com/v1",
        ApiKey = "test-api-key",
        DefaultCity = "London"
    };

    private static WeatherApiResponse ValidApiResponse => new()
    {
        Location = new WeatherApiLocation
        {
            Name = "London",
            Country = "United Kingdom"
        },
        Current = new WeatherApiCurrent
        {
            TempC = 18.5,
            TempF = 65.3,
            FeelsLikeC = 17.1,
            Humidity = 72,
            WindKph = 14.4,
            Condition = new WeatherApiCondition
            {
                Text = "Partly cloudy",
                Icon = "//cdn.weatherapi.com/weather/64x64/day/116.png"
            },
            LastUpdated = "2026-06-17 12:00"
        }
    };

    private static (WeatherService service, Mock<HttpMessageHandler> handlerMock) CreateService(
        HttpResponseMessage httpResponse,
        ISearchHistoryRepository? searchRepo = null)
    {
        var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);

        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(httpResponse);

        var httpClient = new HttpClient(handlerMock.Object);

        var options = Options.Create(DefaultOptions);
        var repoMock = searchRepo ?? new Mock<ISearchHistoryRepository>().Object;
        var logger = NullLogger<WeatherService>.Instance;

        var service = new WeatherService(httpClient, repoMock, options, logger);

        return (service, handlerMock);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WhenApiReturnsSuccess_ReturnsMappedDto()
    {
        // Arrange
        var json = JsonSerializer.Serialize(ValidApiResponse);
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var (service, _) = CreateService(httpResponse);

        // Act
        var result = await service.GetCurrentWeatherAsync(ValidCityName);

        // Assert
        result.Should().NotBeNull();
        result.City.Should().Be("London");
        result.Country.Should().Be("United Kingdom");
        result.TempC.Should().Be(18.5);
        result.TempF.Should().Be(65.3);
        result.FeelsLikeC.Should().Be(17.1);
        result.Humidity.Should().Be(72);
        result.WindKph.Should().Be(14.4);
        result.Condition.Text.Should().Be("Partly cloudy");
        result.Condition.IconUrl.Should().StartWith("https://");
        result.LastUpdated.Should().Be("2026-06-17 12:00");
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WhenApiReturnsSuccess_IconUrlStartsWithHttps()
    {
        // Arrange — icon has protocol-relative URL prefix "//"
        var json = JsonSerializer.Serialize(ValidApiResponse);
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var (service, _) = CreateService(httpResponse);

        // Act
        var result = await service.GetCurrentWeatherAsync(ValidCityName);

        // Assert
        result.Condition.IconUrl.Should().StartWith("https://cdn.weatherapi.com");
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WhenApiReturns404_ThrowsCityNotFoundException()
    {
        // Arrange
        var httpResponse = new HttpResponseMessage(HttpStatusCode.NotFound);
        var (service, _) = CreateService(httpResponse);

        // Act
        Func<Task> act = async () => await service.GetCurrentWeatherAsync("NonExistentCity");

        // Assert
        await act.Should().ThrowAsync<CityNotFoundException>()
            .WithMessage("*NonExistentCity*");
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WhenApiReturns400_ThrowsCityNotFoundException()
    {
        // Arrange
        var httpResponse = new HttpResponseMessage(HttpStatusCode.BadRequest);
        var (service, _) = CreateService(httpResponse);

        // Act
        Func<Task> act = async () => await service.GetCurrentWeatherAsync("???");

        // Assert
        await act.Should().ThrowAsync<CityNotFoundException>();
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WhenApiReturns500_ThrowsWeatherApiException()
    {
        // Arrange
        var httpResponse = new HttpResponseMessage(HttpStatusCode.InternalServerError);
        var (service, _) = CreateService(httpResponse);

        // Act
        Func<Task> act = async () => await service.GetCurrentWeatherAsync(ValidCityName);

        // Assert
        await act.Should().ThrowAsync<WeatherApiException>()
            .WithMessage("*500*");
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WhenApiReturnsSuccess_PersistsSearchHistory()
    {
        // Arrange
        var json = JsonSerializer.Serialize(ValidApiResponse);
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var repoMock = new Mock<ISearchHistoryRepository>();
        repoMock.Setup(r => r.AddAsync(It.IsAny<SearchHistory>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

        var (service, _) = CreateService(httpResponse, repoMock.Object);

        // Act
        await service.GetCurrentWeatherAsync(ValidCityName);

        // Assert
        repoMock.Verify(r => r.AddAsync(
            It.Is<SearchHistory>(s => s.City == ValidCityName && s.IsSuccessful),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_WhenSearchHistoryFails_DoesNotPropagateException()
    {
        // Arrange
        var json = JsonSerializer.Serialize(ValidApiResponse);
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var repoMock = new Mock<ISearchHistoryRepository>();
        repoMock.Setup(r => r.AddAsync(It.IsAny<SearchHistory>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("DB failure"));

        var (service, _) = CreateService(httpResponse, repoMock.Object);

        // Act — should NOT throw despite the repo failing
        Func<Task> act = async () => await service.GetCurrentWeatherAsync(ValidCityName);

        // Assert
        await act.Should().NotThrowAsync();
    }
}
