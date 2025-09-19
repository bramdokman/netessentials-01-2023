using FluentAssertions;
using WebApp;
using Xunit;

namespace NetEssentials.Tests;

public class WeatherForecastTests
{
    [Fact]
    public void WeatherForecast_ShouldHaveCorrectDefaultValues()
    {
        // Arrange & Act
        var forecast = new WeatherForecast();

        // Assert
        forecast.Date.Should().Be(default(DateOnly));
        forecast.TemperatureC.Should().Be(0);
        forecast.TemperatureF.Should().Be(32); // 0°C = 32°F
        forecast.Summary.Should().BeNull();
    }

    [Fact]
    public void WeatherForecast_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var expectedDate = new DateOnly(2023, 12, 25);
        const int expectedTempC = 20;
        const string expectedSummary = "Mild";

        // Act
        var forecast = new WeatherForecast
        {
            Date = expectedDate,
            TemperatureC = expectedTempC,
            Summary = expectedSummary
        };

        // Assert
        forecast.Date.Should().Be(expectedDate);
        forecast.TemperatureC.Should().Be(expectedTempC);
        forecast.Summary.Should().Be(expectedSummary);
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(20, 68)]
    [InlineData(-10, 14)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    public void TemperatureF_ShouldCalculateCorrectly(int tempC, int expectedTempF)
    {
        // Arrange
        var forecast = new WeatherForecast { TemperatureC = tempC };

        // Act
        var actualTempF = forecast.TemperatureF;

        // Assert
        actualTempF.Should().Be(expectedTempF);
    }

    [Theory]
    [InlineData(25, 77)]
    [InlineData(-5, 23)]
    [InlineData(37, 98)] // Body temperature
    [InlineData(15, 59)]
    public void TemperatureF_ShouldHandleVariousTemperatures(int tempC, int expectedTempF)
    {
        // Arrange
        var forecast = new WeatherForecast { TemperatureC = tempC };

        // Act
        var actualTempF = forecast.TemperatureF;

        // Assert
        actualTempF.Should().Be(expectedTempF);
    }

    [Fact]
    public void WeatherForecast_ShouldAllowNullSummary()
    {
        // Arrange & Act
        var forecast = new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now),
            TemperatureC = 25,
            Summary = null
        };

        // Assert
        forecast.Summary.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("Sunny")]
    [InlineData("Very long weather description with lots of details")]
    public void Summary_ShouldAcceptVariousStrings(string summary)
    {
        // Arrange & Act
        var forecast = new WeatherForecast { Summary = summary };

        // Assert
        forecast.Summary.Should().Be(summary);
    }

    [Fact]
    public void Date_ShouldAcceptValidDates()
    {
        // Arrange
        var testDates = new[]
        {
            new DateOnly(2023, 1, 1),
            new DateOnly(2024, 12, 31),
            new DateOnly(2000, 2, 29), // Leap year
            DateOnly.FromDateTime(DateTime.Now)
        };

        foreach (var testDate in testDates)
        {
            // Act
            var forecast = new WeatherForecast { Date = testDate };

            // Assert
            forecast.Date.Should().Be(testDate);
        }
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    [InlineData(-273)] // Below absolute zero
    [InlineData(1000)] // Very hot
    public void TemperatureC_ShouldAcceptExtremeValues(int temperature)
    {
        // Arrange & Act
        var forecast = new WeatherForecast { TemperatureC = temperature };

        // Assert
        forecast.TemperatureC.Should().Be(temperature);
    }
}