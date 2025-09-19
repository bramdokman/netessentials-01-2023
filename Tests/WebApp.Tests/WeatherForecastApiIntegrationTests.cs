using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using WebApp;
using Xunit;

namespace WebApp.Tests;

public class WeatherForecastApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public WeatherForecastApiIntegrationTests(WebApplicationFactory<Program> factory)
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
    public async Task GetWeatherForecast_ShouldReturnJsonContent()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");

        // Assert
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnFiveItems()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecasts = JsonSerializer.Deserialize<WeatherForecast[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        forecasts.Should().NotBeNull();
        forecasts!.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnValidWeatherData()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var forecasts = JsonSerializer.Deserialize<WeatherForecast[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        forecasts.Should().NotBeNull();
        forecasts!.Should().AllSatisfy(forecast =>
        {
            forecast.Date.Should().NotBe(default(DateOnly));
            forecast.TemperatureC.Should().BeInRange(-20, 55);
            forecast.TemperatureF.Should().BeInRange(-4, 131); // Corresponding F range
            forecast.Summary.Should().NotBeNullOrEmpty();
        });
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
        var forecasts = JsonSerializer.Deserialize<WeatherForecast[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        forecasts.Should().NotBeNull();
        forecasts!.Should().AllSatisfy(forecast =>
        {
            validSummaries.Should().Contain(forecast.Summary);
        });
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnConsistentTemperatureConversion()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        var forecasts = JsonSerializer.Deserialize<WeatherForecast[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        forecasts.Should().NotBeNull();
        forecasts!.Should().AllSatisfy(forecast =>
        {
            var expectedFahrenheit = 32 + (int)(forecast.TemperatureC / 0.5556);
            forecast.TemperatureF.Should().Be(expectedFahrenheit);
        });
    }

    [Fact]
    public async Task GetWeatherForecast_MultipleCalls_ShouldReturnDifferentData()
    {
        // Act
        var response1 = await _client.GetAsync("/WeatherForecast");
        var content1 = await response1.Content.ReadAsStringAsync();

        var response2 = await _client.GetAsync("/WeatherForecast");
        var content2 = await response2.Content.ReadAsStringAsync();

        // Assert
        var forecasts1 = JsonSerializer.Deserialize<WeatherForecast[]>(content1, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        var forecasts2 = JsonSerializer.Deserialize<WeatherForecast[]>(content2, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Due to randomization, the data should likely be different
        var allIdentical = true;
        for (int i = 0; i < forecasts1!.Length; i++)
        {
            if (forecasts1[i].TemperatureC != forecasts2![i].TemperatureC ||
                forecasts1[i].Summary != forecasts2[i].Summary)
            {
                allIdentical = false;
                break;
            }
        }

        allIdentical.Should().BeFalse("Random data should produce different results");
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldReturnProgressiveDates()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        var forecasts = JsonSerializer.Deserialize<WeatherForecast[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        forecasts.Should().NotBeNull();
        var forecastArray = forecasts!.ToArray();

        for (int i = 0; i < forecastArray.Length; i++)
        {
            var expectedDate = DateOnly.FromDateTime(DateTime.Now.AddDays(i + 1));
            forecastArray[i].Date.Should().Be(expectedDate);
        }
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldHandleConcurrentRequests()
    {
        // Arrange
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(_client.GetAsync("/WeatherForecast"));
        }

        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.Should().AllSatisfy(response =>
        {
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        });
    }

    [Fact]
    public async Task GetWeatherForecast_ShouldIncludeCorrectHeaders()
    {
        // Act
        var response = await _client.GetAsync("/WeatherForecast");

        // Assert
        response.Headers.Should().NotBeNull();
        response.Content.Headers.ContentType.Should().NotBeNull();
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
    }
}