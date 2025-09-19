using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using System.Net;
using WebApp;
using Xunit;

namespace NetEssentials.IntegrationTests;

public class WeatherForecastControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public WeatherForecastControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnValidJson()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().NotBeNullOrWhiteSpace();

        var forecasts = JsonConvert.DeserializeObject<WeatherForecast[]>(content);
        forecasts.Should().NotBeNull();
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnExpectedNumberOfItems()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecasts = JsonConvert.DeserializeObject<WeatherForecast[]>(content);
        forecasts.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnValidWeatherForecastData()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecasts = JsonConvert.DeserializeObject<WeatherForecast[]>(content);
        forecasts.Should().NotBeNull();
        forecasts.Should().HaveCount(5);

        foreach (var forecast in forecasts!)
        {
            // Verify all properties are set correctly
            forecast.Date.Should().NotBe(default(DateOnly));
            forecast.TemperatureC.Should().BeInRange(-20, 55);
            forecast.Summary.Should().NotBeNullOrWhiteSpace();

            // Verify temperature conversion is working
            forecast.TemperatureF.Should().Be(32 + (int)(forecast.TemperatureC / 0.5556));
        }
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnValidSummaries()
    {
        // Arrange
        var validSummaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild",
            "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecasts = JsonConvert.DeserializeObject<WeatherForecast[]>(content);
        forecasts.Should().NotBeNull();

        foreach (var forecast in forecasts!)
        {
            validSummaries.Should().Contain(forecast.Summary);
        }
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnFutureDates()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecasts = JsonConvert.DeserializeObject<WeatherForecast[]>(content);
        forecasts.Should().NotBeNull();

        var today = DateOnly.FromDateTime(DateTime.Now);

        foreach (var forecast in forecasts!)
        {
            forecast.Date.Should().BeAfter(today);
        }
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnConsistentResponseStructure()
    {
        // Act - Make multiple requests
        var response1 = await _client.GetAsync("/WeatherForecast");
        var response2 = await _client.GetAsync("/WeatherForecast");

        // Assert
        response1.StatusCode.Should().Be(HttpStatusCode.OK);
        response2.StatusCode.Should().Be(HttpStatusCode.OK);

        var content1 = await response1.Content.ReadAsStringAsync();
        var content2 = await response2.Content.ReadAsStringAsync();

        var forecasts1 = JsonConvert.DeserializeObject<WeatherForecast[]>(content1);
        var forecasts2 = JsonConvert.DeserializeObject<WeatherForecast[]>(content2);

        // Both responses should have the same structure (count, property types)
        forecasts1.Should().HaveCount(5);
        forecasts2.Should().HaveCount(5);

        // Each forecast should have the same property structure
        for (int i = 0; i < 5; i++)
        {
            forecasts1![i].Date.Should().NotBe(default(DateOnly));
            forecasts2![i].Date.Should().NotBe(default(DateOnly));

            forecasts1[i].Summary.Should().NotBeNullOrWhiteSpace();
            forecasts2[i].Summary.Should().NotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldHaveCorrectContentType()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }
}