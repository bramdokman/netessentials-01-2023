using Xunit;
using FluentAssertions;
using System.IO;
using VuilnisMan;

namespace VuilnisMan.Tests;

public class DbWriterTests : IDisposable
{
    private readonly string _testFile = "bla.txt";

    public void Dispose()
    {
        // Clean up test file after each test
        if (File.Exists(_testFile))
        {
            try
            {
                File.Delete(_testFile);
            }
            catch
            {
                // File might be locked, ignore
            }
        }
    }

    [Fact]
    public void Open_WhenNotOpen_ShouldOpenDatabase()
    {
        // Arrange
        using var dbWriter = new DbWriter();
        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        dbWriter.Open();

        // Assert
        consoleOutput.ToString().Should().Contain("Opening database");
        File.Exists(_testFile).Should().BeTrue();
    }

    [Fact]
    public void Open_WhenAlreadyOpen_ShouldShowErrorMessage()
    {
        // Arrange
        using var dbWriter1 = new DbWriter();
        using var dbWriter2 = new DbWriter();

        dbWriter1.Open();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        dbWriter2.Open();

        // Assert
        consoleOutput.ToString().Should().Contain("Helaas. Database is in gebruik");
    }

    [Fact]
    public void Close_ShouldCloseDatabase()
    {
        // Arrange
        using var dbWriter = new DbWriter();
        dbWriter.Open();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        dbWriter.Close();

        // Assert
        consoleOutput.ToString().Should().Contain("Closing Database");
    }

    [Fact]
    public void Dispose_ShouldCallRuimOpCorrectly()
    {
        // Arrange
        var dbWriter = new DbWriter();
        dbWriter.Open();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        dbWriter.Dispose();

        // Assert
        consoleOutput.ToString().Should().Contain("Closing Database");
    }

    [Fact]
    public void RuimOp_WithFromFinalizerFalse_ShouldDisposeFileStream()
    {
        // Arrange
        var dbWriter = new DbWriter();
        dbWriter.Open();

        // Act & Assert
        dbWriter.Invoking(db => db.RuimOp(false)).Should().NotThrow();
    }

    [Fact]
    public void RuimOp_WithFromFinalizerTrue_ShouldNotDisposeFileStream()
    {
        // Arrange
        var dbWriter = new DbWriter();
        dbWriter.Open();

        // Act & Assert
        dbWriter.Invoking(db => db.RuimOp(true)).Should().NotThrow();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RuimOp_ShouldAlwaysCallClose(bool fromFinalizer)
    {
        // Arrange
        var dbWriter = new DbWriter();
        dbWriter.Open();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        dbWriter.RuimOp(fromFinalizer);

        // Assert
        consoleOutput.ToString().Should().Contain("Closing Database");
    }

    [Fact]
    public void MultipleInstances_ShouldShareStaticState()
    {
        // Arrange
        using var dbWriter1 = new DbWriter();
        using var dbWriter2 = new DbWriter();

        // Act
        dbWriter1.Open(); // Should succeed

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        dbWriter2.Open(); // Should fail due to static _isOpen

        // Assert
        consoleOutput.ToString().Should().Contain("Helaas. Database is in gebruik");
    }
}

public class DbWriterIntegrationTests : IDisposable
{
    private readonly string _testFile = "bla.txt";

    public void Dispose()
    {
        if (File.Exists(_testFile))
        {
            try
            {
                File.Delete(_testFile);
            }
            catch
            {
                // File might be locked, ignore
            }
        }
    }

    [Fact]
    public void OpenCloseLifecycle_ShouldWorkCorrectly()
    {
        // Arrange & Act
        using (var dbWriter = new DbWriter())
        {
            dbWriter.Open();
            File.Exists(_testFile).Should().BeTrue();
            dbWriter.Close();
        }

        // Assert - file should still exist after close
        File.Exists(_testFile).Should().BeTrue();
    }

    [Fact]
    public void DisposePattern_ShouldPreventResourceLeaks()
    {
        // Arrange
        DbWriter dbWriter = null;

        // Act
        try
        {
            dbWriter = new DbWriter();
            dbWriter.Open();
            File.Exists(_testFile).Should().BeTrue();
        }
        finally
        {
            dbWriter?.Dispose();
        }

        // Assert - file should still exist after dispose
        File.Exists(_testFile).Should().BeTrue();
    }
}

public class DbWriterEdgeCaseTests : IDisposable
{
    private readonly string _testFile = "bla.txt";

    public void Dispose()
    {
        if (File.Exists(_testFile))
        {
            try
            {
                File.Delete(_testFile);
            }
            catch
            {
                // Ignore
            }
        }
    }

    [Fact]
    public void Dispose_CalledMultipleTimes_ShouldNotThrow()
    {
        // Arrange
        var dbWriter = new DbWriter();
        dbWriter.Open();

        // Act & Assert
        dbWriter.Invoking(db =>
        {
            db.Dispose();
            db.Dispose(); // Second call should not throw
        }).Should().NotThrow();
    }

    [Fact]
    public void Close_WithoutOpen_ShouldNotThrow()
    {
        // Arrange
        using var dbWriter = new DbWriter();

        // Act & Assert
        dbWriter.Invoking(db => db.Close()).Should().NotThrow();
    }

    [Fact]
    public void RuimOp_WithoutOpen_ShouldNotThrow()
    {
        // Arrange
        var dbWriter = new DbWriter();

        // Act & Assert
        dbWriter.Invoking(db => db.RuimOp(false)).Should().NotThrow();
    }
}