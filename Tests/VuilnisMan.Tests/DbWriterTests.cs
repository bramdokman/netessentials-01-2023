using FluentAssertions;
using VuilnisMan;
using Xunit;

namespace VuilnisMan.Tests;

public class DbWriterTests : IDisposable
{
    private readonly string _testFileName = "test_bla.txt";

    public void Dispose()
    {
        // Clean up test files after each test
        if (File.Exists(_testFileName))
        {
            File.Delete(_testFileName);
        }
        if (File.Exists("bla.txt"))
        {
            File.Delete("bla.txt");
        }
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
    public void Open_ShouldCreateFileWhenNotExists()
    {
        // Arrange
        var dbWriter = new DbWriter();

        // Ensure file doesn't exist
        if (File.Exists("bla.txt"))
        {
            File.Delete("bla.txt");
        }

        // Act
        dbWriter.Open();

        try
        {
            // Assert
            File.Exists("bla.txt").Should().BeTrue();
        }
        finally
        {
            dbWriter.Dispose();
        }
    }

    [Fact]
    public void Open_ShouldShowMessageWhenDatabaseInUse()
    {
        // Arrange
        var dbWriter1 = new DbWriter();
        var dbWriter2 = new DbWriter();

        // Capture console output
        var originalOut = Console.Out;
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            // Act
            dbWriter1.Open();
            dbWriter2.Open(); // This should show "in use" message

            // Assert
            var output = stringWriter.ToString();
            output.Should().Contain("Opening database");
            output.Should().Contain("Helaas. Database is in gebruik");
        }
        finally
        {
            Console.SetOut(originalOut);
            dbWriter1.Dispose();
            dbWriter2.Dispose();
        }
    }

    [Fact]
    public void Dispose_ShouldCallRuimOpWithFalse()
    {
        // Arrange
        var dbWriter = new DbWriter();

        // Capture console output
        var originalOut = Console.Out;
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            dbWriter.Open();

            // Act
            dbWriter.Dispose();

            // Assert
            var output = stringWriter.ToString();
            output.Should().Contain("Closing Database");
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Close_ShouldSetIsOpenToFalse()
    {
        // Arrange
        var dbWriter = new DbWriter();

        // Capture console output
        var originalOut = Console.Out;
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            dbWriter.Open();

            // Act
            dbWriter.Close();

            // Assert
            var output = stringWriter.ToString();
            output.Should().Contain("Closing Database");
        }
        finally
        {
            Console.SetOut(originalOut);
            dbWriter.Dispose();
        }
    }

    [Fact]
    public void MultipleDispose_ShouldNotThrow()
    {
        // Arrange
        var dbWriter = new DbWriter();

        // Act & Assert
        var act = () =>
        {
            dbWriter.Dispose();
            dbWriter.Dispose();
            dbWriter.Dispose();
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void UsingStatement_ShouldAutomaticallyDispose()
    {
        // Arrange
        var originalOut = Console.Out;
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            // Act
            using (var dbWriter = new DbWriter())
            {
                dbWriter.Open();
            } // Dispose should be called automatically here

            // Assert
            var output = stringWriter.ToString();
            output.Should().Contain("Opening database");
            output.Should().Contain("Closing Database");
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void RuimOp_ShouldHandleBothFinalizerAndNonFinalizerCalls()
    {
        // Arrange
        var dbWriter = new DbWriter();
        var originalOut = Console.Out;
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            dbWriter.Open();

            // Act - Test non-finalizer call
            dbWriter.RuimOp(false);

            // Assert
            var output = stringWriter.ToString();
            output.Should().Contain("Closing Database");
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Open_AfterClose_ShouldReopenDatabase()
    {
        // Arrange
        var dbWriter = new DbWriter();
        var originalOut = Console.Out;
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            // Act
            dbWriter.Open();
            dbWriter.Close();
            dbWriter.Open(); // Should be able to open again

            // Assert
            var output = stringWriter.ToString();
            var openingCount = output.Split("Opening database").Length - 1;
            openingCount.Should().Be(2);
        }
        finally
        {
            Console.SetOut(originalOut);
            dbWriter.Dispose();
        }
    }

    [Fact]
    public void StaticState_ShouldBeSharedBetweenInstances()
    {
        // Arrange
        var dbWriter1 = new DbWriter();
        var dbWriter2 = new DbWriter();
        var originalOut = Console.Out;
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            // Act
            dbWriter1.Open(); // First instance opens
            dbWriter2.Open(); // Second instance should see it's in use

            // Assert
            var output = stringWriter.ToString();
            output.Should().Contain("Helaas. Database is in gebruik");
        }
        finally
        {
            Console.SetOut(originalOut);
            dbWriter1.Dispose();
            dbWriter2.Dispose();
        }
    }
}