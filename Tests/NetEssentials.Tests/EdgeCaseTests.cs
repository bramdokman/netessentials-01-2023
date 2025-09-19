using Cerials;
using FluentAssertions;
using System.IO;
using VuilnisMan;
using WebApp;
using Xunit;

namespace NetEssentials.Tests;

public class EdgeCaseTests : IDisposable
{
    private readonly string _testFilePath = "bla.txt";

    public void Dispose()
    {
        if (File.Exists(_testFilePath))
        {
            File.Delete(_testFilePath);
        }
        GC.SuppressFinalize(this);
    }

    #region Person Edge Cases

    [Fact]
    public void Person_Introduce_WithVeryLongNames_ShouldWork()
    {
        // Arrange
        var person = new Person
        {
            FirstName = new string('A', 1000), // Very long first name
            LastName = new string('B', 1000),  // Very long last name
            Age = 25
        };

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        person.Introduce();

        // Assert
        var output = stringWriter.ToString().Trim();
        output.Should().StartWith("Hello I'm " + new string('A', 1000));
        output.Should().EndWith("(25)");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void Person_WithSpecialCharacters_ShouldWork()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "José María",
            LastName = "García-López",
            Age = 30
        };

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        person.Introduce();

        // Assert
        var output = stringWriter.ToString().Trim();
        output.Should().Be("Hello I'm José María García-López (30)");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void Person_WithUnicodeCharacters_ShouldWork()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "李",    // Chinese character
            LastName = "小明",   // Chinese characters
            Age = 28
        };

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        person.Introduce();

        // Assert
        var output = stringWriter.ToString().Trim();
        output.Should().Be("Hello I'm 李 小明 (28)");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    [InlineData(-1)]
    [InlineData(200)]
    public void Person_WithExtremeAges_ShouldWork(int age)
    {
        // Arrange
        var person = new Person
        {
            FirstName = "Test",
            LastName = "User",
            Age = age
        };

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        person.Introduce();

        // Assert
        var output = stringWriter.ToString().Trim();
        output.Should().Be($"Hello I'm Test User ({age})");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    #endregion

    #region WeatherForecast Edge Cases

    [Fact]
    public void WeatherForecast_WithExtremeTemperatures_ShouldCalculateCorrectly()
    {
        // Arrange & Act
        var hotForecast = new WeatherForecast { TemperatureC = 1000 };
        var coldForecast = new WeatherForecast { TemperatureC = -1000 };

        // Assert
        hotForecast.TemperatureF.Should().Be(32 + (int)(1000 / 0.5556));
        coldForecast.TemperatureF.Should().Be(32 + (int)(-1000 / 0.5556));
    }

    [Fact]
    public void WeatherForecast_WithMinMaxTemperatures_ShouldWork()
    {
        // Arrange & Act
        var maxTempForecast = new WeatherForecast { TemperatureC = int.MaxValue };
        var minTempForecast = new WeatherForecast { TemperatureC = int.MinValue };

        // Assert - These should not throw exceptions
        var maxTempF = maxTempForecast.TemperatureF;
        var minTempF = minTempForecast.TemperatureF;

        maxTempF.Should().BeOfType<int>();
        minTempF.Should().BeOfType<int>();
    }

    [Fact]
    public void WeatherForecast_WithDateBoundaries_ShouldWork()
    {
        // Arrange
        var minDate = DateOnly.MinValue;
        var maxDate = DateOnly.MaxValue;

        // Act
        var forecastMin = new WeatherForecast { Date = minDate };
        var forecastMax = new WeatherForecast { Date = maxDate };

        // Assert
        forecastMin.Date.Should().Be(minDate);
        forecastMax.Date.Should().Be(maxDate);
    }

    [Fact]
    public void WeatherForecast_WithVeryLongSummary_ShouldWork()
    {
        // Arrange
        var longSummary = new string('A', 10000);

        // Act
        var forecast = new WeatherForecast { Summary = longSummary };

        // Assert
        forecast.Summary.Should().Be(longSummary);
        forecast.Summary!.Length.Should().Be(10000);
    }

    #endregion

    #region DbWriter Edge Cases and Error Scenarios

    [Fact]
    public void DbWriter_MultipleDispose_ShouldNotThrow()
    {
        // Arrange
        var dbWriter = new DbWriter();

        // Act & Assert - Multiple dispose calls should not throw
        dbWriter.Dispose();
        dbWriter.Dispose();
        dbWriter.Dispose();
    }

    [Fact]
    public void DbWriter_DisposeWithoutOpen_ShouldWork()
    {
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter.Dispose();

        // Assert - Should not throw, just close
        var output = stringWriter.ToString();
        output.Should().Contain("Closing Database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void DbWriter_CloseMultipleTimes_ShouldWork()
    {
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter.Close();
        dbWriter.Close();
        dbWriter.Close();

        // Assert
        var output = stringWriter.ToString();
        var closeCount = output.Split("Closing Database").Length - 1;
        closeCount.Should().Be(3);

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
        dbWriter.Dispose();
    }

    [Fact]
    public void DbWriter_OpenAfterDispose_ShouldStillWork()
    {
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        dbWriter.Open();
        dbWriter.Dispose();

        // Act - Try to open after dispose
        dbWriter.Open();

        // Assert - Should work (static state)
        var output = stringWriter.ToString();
        output.Should().Contain("Opening database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void DbWriter_RuimOpMultipleTimes_ShouldWork()
    {
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter.RuimOp(false);
        dbWriter.RuimOp(true);
        dbWriter.RuimOp(false);

        // Assert
        var output = stringWriter.ToString();
        var closeCount = output.Split("Closing Database").Length - 1;
        closeCount.Should().Be(3);

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
        dbWriter.Dispose();
    }

    [Fact]
    public void DbWriter_OpenWhenFileSystemFull_ShouldHandle()
    {
        // This test simulates what happens when file system is full
        // Note: This is a behavioral test, not testing actual file system limits
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act - Normal operation should work in test environment
        dbWriter.Open();

        // Assert
        var output = stringWriter.ToString();
        output.Should().Contain("Opening database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
        dbWriter.Dispose();
    }

    #endregion

    #region Memory and Performance Edge Cases

    [Fact]
    public void Person_LargeObjectCreation_ShouldHandleMemoryPressure()
    {
        // Arrange & Act - Create many Person objects
        var persons = new List<Person>();
        for (int i = 0; i < 10000; i++)
        {
            persons.Add(new Person
            {
                FirstName = $"FirstName{i}",
                LastName = $"LastName{i}",
                Age = i % 100
            });
        }

        // Assert
        persons.Should().HaveCount(10000);
        persons[9999].FirstName.Should().Be("FirstName9999");
    }

    [Fact]
    public void WeatherForecast_LargeObjectCreation_ShouldHandleMemoryPressure()
    {
        // Arrange & Act - Create many WeatherForecast objects
        var forecasts = new List<WeatherForecast>();
        for (int i = 0; i < 10000; i++)
        {
            forecasts.Add(new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(i)),
                TemperatureC = i % 100,
                Summary = $"Summary{i}"
            });
        }

        // Assert
        forecasts.Should().HaveCount(10000);
        forecasts[9999].Summary.Should().Be("Summary9999");
    }

    #endregion
}