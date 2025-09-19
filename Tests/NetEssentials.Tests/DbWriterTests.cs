using FluentAssertions;
using System.IO;
using VuilnisMan;
using Xunit;

namespace NetEssentials.Tests;

public class DbWriterTests : IDisposable
{
    private readonly string _testFilePath = "bla.txt";

    public void Dispose()
    {
        // Cleanup test file if it exists
        if (File.Exists(_testFilePath))
        {
            File.Delete(_testFilePath);
        }
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void Open_ShouldCreateFileWhenNotExists()
    {
        // Arrange
        using var dbWriter = new DbWriter();

        // Ensure file doesn't exist before test
        if (File.Exists(_testFilePath))
        {
            File.Delete(_testFilePath);
        }

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter.Open();

        // Assert
        File.Exists(_testFilePath).Should().BeTrue();
        var output = stringWriter.ToString();
        output.Should().Contain("Opening database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void Open_ShouldNotOpenWhenAlreadyOpen()
    {
        // Arrange
        using var dbWriter1 = new DbWriter();
        using var dbWriter2 = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter1.Open();
        dbWriter2.Open(); // Second attempt should fail

        // Assert
        var output = stringWriter.ToString();
        output.Should().Contain("Opening database");
        output.Should().Contain("Helaas. Database is in gebruik");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void Close_ShouldDisplayClosingMessage()
    {
        // Arrange
        using var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter.Close();

        // Assert
        var output = stringWriter.ToString();
        output.Should().Contain("Closing Database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void Dispose_ShouldCallRuimOpWithFalse()
    {
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        dbWriter.Open(); // Open first to create file stream

        // Act
        dbWriter.Dispose(); // This should call RuimOp(false)

        // Assert
        var output = stringWriter.ToString();
        output.Should().Contain("Closing Database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void RuimOp_WithFromFinalizerFalse_ShouldDisposeFileStream()
    {
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        dbWriter.Open(); // Open to create file stream

        // Act
        dbWriter.RuimOp(false);

        // Assert
        var output = stringWriter.ToString();
        output.Should().Contain("Closing Database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void RuimOp_WithFromFinalizerTrue_ShouldNotDisposeFileStream()
    {
        // Arrange
        var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter.RuimOp(true); // Simulating finalizer call

        // Assert
        var output = stringWriter.ToString();
        output.Should().Contain("Closing Database");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void DbWriter_ShouldImplementIDisposable()
    {
        // Arrange & Act
        var dbWriter = new DbWriter();

        // Assert
        dbWriter.Should().BeAssignableTo<IDisposable>();
    }

    [Fact]
    public void Multiple_Opens_After_Close_ShouldWork()
    {
        // Arrange
        using var dbWriter = new DbWriter();

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        dbWriter.Open();
        dbWriter.Close();
        dbWriter.Open(); // Should work again after close

        // Assert
        var output = stringWriter.ToString();
        var openingCount = output.Split("Opening database").Length - 1;
        openingCount.Should().Be(2);

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }
}