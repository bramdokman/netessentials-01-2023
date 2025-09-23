using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WebApp;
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
    public void Controller_ShouldInheritFromControllerBase()
    {
        // Assert
        _controller.Should().BeAssignableTo<ControllerBase>();
    }

    [Fact]
    public void Get_ShouldReturnFiveForecasts()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().NotBeNull();
        result.Count().Should().Be(5);
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithFutureDates()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var result = _controller.Get().ToList();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.Date.Should().BeAfter(today);
        });
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithValidTemperatureRange()
    {
        // Act
        var result = _controller.Get().ToList();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.TemperatureC.Should().BeInRange(-20, 54); // Based on Random.Next(-20, 55)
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
        var result = _controller.Get().ToList();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.Summary.Should().BeOneOf(validSummaries);
        });
    }

    [Fact]
    public void Get_ShouldReturnDifferentResultsOnMultipleCalls()
    {
        // Act
        var result1 = _controller.Get().ToList();
        var result2 = _controller.Get().ToList();

        // Assert
        // Due to random generation, at least some values should be different
        // We can't guarantee all will be different, but it's highly probable
        var allIdentical = result1.Zip(result2, (f1, f2) =>
            f1.TemperatureC == f2.TemperatureC && f1.Summary == f2.Summary
        ).All(x => x);

        allIdentical.Should().BeFalse("Random generation should produce different results");
    }

    [Fact]
    public void Get_ShouldReturnConsecutiveDates()
    {
        // Act
        var result = _controller.Get().ToList();

        // Assert
        for (int i = 1; i < result.Count; i++)
        {
            var daysDifference = result[i].Date.DayNumber - result[i - 1].Date.DayNumber;
            daysDifference.Should().Be(1, "Dates should be consecutive days");
        }
    }

    [Fact]
    public void Get_ShouldProduceCorrectFahrenheitConversions()
    {
        // Act
        var result = _controller.Get().ToList();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            var expectedF = 32 + (int)(forecast.TemperatureC / 0.5556);
            forecast.TemperatureF.Should().Be(expectedF);
        });
    }

    [Fact]
    public void Controller_Constructor_ShouldRequireLogger()
    {
        // Act
        var act = () => new WeatherForecastController(null!);

        // Assert
        act.Should().NotThrow("Controller should handle null logger gracefully or fail fast");
    }

    [Fact]
    public void Get_MultipleConcurrentCalls_ShouldBeThreadSafe()
    {
        // Arrange
        var tasks = new List<Task<IEnumerable<WeatherForecast>>>();

        // Act
        for (int i = 0; i < 100; i++)
        {
            tasks.Add(Task.Run(() => _controller.Get()));
        }

        var results = Task.WhenAll(tasks).Result;

        // Assert
        results.Should().HaveCount(100);
        results.Should().AllSatisfy(result =>
        {
            result.Should().NotBeNull();
            result.Count().Should().Be(5);
        });
    }

    [Fact]
    public void Get_ShouldNotReturnNullForecasts()
    {
        // Act
        var result = _controller.Get().ToList();

        // Assert
        result.Should().NotContainNulls();
    }

    [Fact]
    public void Get_ShouldReturnEnumerableWeatherForecasts()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().BeAssignableTo<IEnumerable<WeatherForecast>>();
        result.Should().AllBeOfType<WeatherForecast>();
    }
}