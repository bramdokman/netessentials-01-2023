using FluentAssertions;
using WebApp;
using Xunit;

namespace WebApp.Tests;

public class WeatherForecastTests
{
    [Fact]
    public void WeatherForecast_Properties_ShouldBeSettableAndGettable()
    {
        // Arrange
        var forecast = new WeatherForecast();
        var expectedDate = new DateOnly(2023, 1, 15);
        var expectedTemp = 25;
        var expectedSummary = "Warm";

        // Act
        forecast.Date = expectedDate;
        forecast.TemperatureC = expectedTemp;
        forecast.Summary = expectedSummary;

        // Assert
        forecast.Date.Should().Be(expectedDate);
        forecast.TemperatureC.Should().Be(expectedTemp);
        forecast.Summary.Should().Be(expectedSummary);
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    [InlineData(20, 68)]
    [InlineData(37, 98)] // Body temperature
    [InlineData(-273, -459)] // Near absolute zero
    public void TemperatureF_ShouldCalculateCorrectly(int tempC, int expectedTempF)
    {
        // Arrange
        var forecast = new WeatherForecast { TemperatureC = tempC };

        // Act
        var actualTempF = forecast.TemperatureF;

        // Assert
        actualTempF.Should().BeCloseTo(expectedTempF, 1); // Allow 1 degree tolerance due to integer rounding
    }

    [Fact]
    public void WeatherForecast_Summary_CanBeNull()
    {
        // Arrange
        var forecast = new WeatherForecast();

        // Act
        forecast.Summary = null;

        // Assert
        forecast.Summary.Should().BeNull();
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    [InlineData(-1000)]
    [InlineData(1000)]
    public void WeatherForecast_ShouldHandleExtremeTemperatures(int tempC)
    {
        // Arrange
        var forecast = new WeatherForecast();

        // Act
        forecast.TemperatureC = tempC;

        // Assert
        forecast.TemperatureC.Should().Be(tempC);
        var _ = forecast.TemperatureF; // Should not throw
    }

    [Fact]
    public void WeatherForecast_MultipleInstances_ShouldBeIndependent()
    {
        // Arrange
        var forecast1 = new WeatherForecast
        {
            Date = new DateOnly(2023, 1, 1),
            TemperatureC = 20,
            Summary = "Mild"
        };

        var forecast2 = new WeatherForecast
        {
            Date = new DateOnly(2023, 1, 2),
            TemperatureC = 30,
            Summary = "Hot"
        };

        // Assert
        forecast1.Date.Should().NotBe(forecast2.Date);
        forecast1.TemperatureC.Should().NotBe(forecast2.TemperatureC);
        forecast1.Summary.Should().NotBe(forecast2.Summary);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Freezing")]
    [InlineData("Very long weather summary that exceeds normal length expectations")]
    [InlineData("Special chars: !@#$%^&*()")]
    public void WeatherForecast_Summary_ShouldAcceptVariousStrings(string summary)
    {
        // Arrange
        var forecast = new WeatherForecast();

        // Act
        forecast.Summary = summary;

        // Assert
        forecast.Summary.Should().Be(summary);
    }

    [Fact]
    public void WeatherForecast_DateOnly_ShouldWorkWithVariousDates()
    {
        // Arrange
        var dates = new[]
        {
            DateOnly.MinValue,
            DateOnly.MaxValue,
            new DateOnly(2000, 1, 1),
            new DateOnly(2023, 12, 31),
            new DateOnly(2024, 2, 29) // Leap year
        };

        // Act & Assert
        foreach (var date in dates)
        {
            var forecast = new WeatherForecast { Date = date };
            forecast.Date.Should().Be(date);
        }
    }
}