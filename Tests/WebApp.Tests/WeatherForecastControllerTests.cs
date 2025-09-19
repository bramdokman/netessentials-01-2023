using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using WebApp.Controllers;
using Xunit;

namespace WebApp.Tests;

public class WeatherForecastControllerTests
{
    private readonly Mock<ILogger<WeatherForecastController>> _mockLogger;
    private readonly WeatherForecastController _controller;

    public WeatherForecastControllerTests()
    {
        _mockLogger = new Mock<ILogger<WeatherForecastController>>();
        _controller = new WeatherForecastController(_mockLogger.Object);
    }

    [Fact]
    public void Get_ShouldReturnFiveWeatherForecasts()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(5);
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithValidDates()
    {
        // Act
        var result = _controller.Get();

        // Assert
        var forecasts = result.ToArray();

        for (int i = 0; i < forecasts.Length; i++)
        {
            var expectedDate = DateOnly.FromDateTime(DateTime.Now.AddDays(i + 1));
            forecasts[i].Date.Should().Be(expectedDate);
        }
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithTemperaturesInValidRange()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.TemperatureC.Should().BeInRange(-20, 54);
        });
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithValidSummaries()
    {
        // Arrange
        var validSummaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild",
            "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        // Act
        var result = _controller.Get();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.Summary.Should().NotBeNullOrEmpty();
            validSummaries.Should().Contain(forecast.Summary);
        });
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithConsistentTemperatureConversion()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            var expectedFahrenheit = 32 + (int)(forecast.TemperatureC / 0.5556);
            forecast.TemperatureF.Should().Be(expectedFahrenheit);
        });
    }

    [Fact]
    public void Get_ShouldReturnDifferentResultsOnMultipleCalls()
    {
        // Act
        var result1 = _controller.Get().ToArray();
        var result2 = _controller.Get().ToArray();

        // Assert
        // Due to random nature, at least some values should be different
        // We'll check that not all temperatures are identical
        var allTemperaturesIdentical = true;
        for (int i = 0; i < result1.Length; i++)
        {
            if (result1[i].TemperatureC != result2[i].TemperatureC ||
                result1[i].Summary != result2[i].Summary)
            {
                allTemperaturesIdentical = false;
                break;
            }
        }

        allTemperaturesIdentical.Should().BeFalse("Random values should produce different results");
    }

    [Fact]
    public void Constructor_ShouldAcceptLogger()
    {
        // Arrange
        var logger = new Mock<ILogger<WeatherForecastController>>();

        // Act
        var controller = new WeatherForecastController(logger.Object);

        // Assert
        controller.Should().NotBeNull();
    }

    [Fact]
    public void Get_ShouldNotThrowException()
    {
        // Act & Assert
        var act = () => _controller.Get();
        act.Should().NotThrow();
    }
}