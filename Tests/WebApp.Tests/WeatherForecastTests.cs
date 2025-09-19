using FluentAssertions;
using WebApp;
using Xunit;

namespace WebApp.Tests;

public class WeatherForecastTests
{
    [Fact]
    public void WeatherForecast_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var forecast = new WeatherForecast();

        // Assert
        forecast.Date.Should().Be(default(DateOnly));
        forecast.TemperatureC.Should().Be(0);
        forecast.TemperatureF.Should().Be(32); // 0°C = 32°F
        forecast.Summary.Should().BeNull();
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    [InlineData(37, 98)]
    [InlineData(-17, 1)]
    public void TemperatureF_ShouldConvertCelsiusToFahrenheitCorrectly(int celsius, int expectedFahrenheit)
    {
        // Arrange
        var forecast = new WeatherForecast { TemperatureC = celsius };

        // Act
        var fahrenheit = forecast.TemperatureF;

        // Assert
        fahrenheit.Should().Be(expectedFahrenheit);
    }

    [Fact]
    public void WeatherForecast_ShouldAllowSettingAllProperties()
    {
        // Arrange
        var date = DateOnly.FromDateTime(DateTime.Today);
        var temperatureC = 25;
        var summary = "Sunny";

        // Act
        var forecast = new WeatherForecast
        {
            Date = date,
            TemperatureC = temperatureC,
            Summary = summary
        };

        // Assert
        forecast.Date.Should().Be(date);
        forecast.TemperatureC.Should().Be(temperatureC);
        forecast.TemperatureF.Should().Be(77); // 25°C ≈ 77°F
        forecast.Summary.Should().Be(summary);
    }

    [Theory]
    [InlineData(-273, -459)] // Absolute zero in Celsius
    [InlineData(1000, 1832)] // Very high temperature
    [InlineData(-100, -148)] // Very cold temperature
    public void TemperatureF_ShouldHandleExtremeTemperatures(int celsius, int expectedFahrenheit)
    {
        // Arrange
        var forecast = new WeatherForecast { TemperatureC = celsius };

        // Act
        var fahrenheit = forecast.TemperatureF;

        // Assert
        fahrenheit.Should().Be(expectedFahrenheit);
    }

    [Fact]
    public void WeatherForecast_ShouldHandleNullSummary()
    {
        // Arrange & Act
        var forecast = new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Today),
            TemperatureC = 20,
            Summary = null
        };

        // Assert
        forecast.Summary.Should().BeNull();
    }

    [Fact]
    public void WeatherForecast_ShouldHandleEmptySummary()
    {
        // Arrange & Act
        var forecast = new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Today),
            TemperatureC = 20,
            Summary = ""
        };

        // Assert
        forecast.Summary.Should().BeEmpty();
    }

    [Fact]
    public void WeatherForecast_ShouldHandleLongSummary()
    {
        // Arrange
        var longSummary = new string('A', 1000);

        // Act
        var forecast = new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Today),
            TemperatureC = 20,
            Summary = longSummary
        };

        // Assert
        forecast.Summary.Should().Be(longSummary);
        forecast.Summary!.Length.Should().Be(1000);
    }
}