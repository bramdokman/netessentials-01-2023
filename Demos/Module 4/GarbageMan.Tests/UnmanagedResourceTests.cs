using Xunit;
using FluentAssertions;
using System.IO;
using GarbageMan;

namespace GarbageMan.Tests;

public class UnmanagedResourceTests
{
    [Fact]
    public void Open_WhenNotOpen_ShouldOpenResource()
    {
        // Arrange
        using var resource = new UnmanagedResource();
        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        resource.Open();

        // Assert
        consoleOutput.ToString().Should().Contain("Resource is open");
    }

    [Fact]
    public void Open_WhenAlreadyOpen_ShouldShowAlreadyInUseMessage()
    {
        // Arrange
        using var resource1 = new UnmanagedResource();
        using var resource2 = new UnmanagedResource();

        resource1.Open();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        resource2.Open();

        // Assert
        consoleOutput.ToString().Should().Contain("Resource already in use");
    }

    [Fact]
    public void Close_ShouldCloseResource()
    {
        // Arrange
        using var resource = new UnmanagedResource();
        resource.Open();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        resource.Close();

        // Assert
        consoleOutput.ToString().Should().Contain("Closing Resource");
    }

    [Fact]
    public void Dispose_ShouldDisposeResource()
    {
        // Arrange
        var resource = new UnmanagedResource();
        resource.Open();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        resource.Dispose();

        // Assert
        consoleOutput.ToString().Should().Contain("Disposing Resource");
    }

    [Fact]
    public void MultipleInstances_ShouldShareStaticState()
    {
        // Arrange
        using var resource1 = new UnmanagedResource();
        using var resource2 = new UnmanagedResource();

        // Act
        resource1.Open(); // Should succeed

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        resource2.Open(); // Should fail due to static _isOpen

        // Assert
        consoleOutput.ToString().Should().Contain("Resource already in use");
    }

    [Fact]
    public void CloseAfterOpen_AllowsReopening()
    {
        // Arrange
        using var resource1 = new UnmanagedResource();
        using var resource2 = new UnmanagedResource();

        // Act
        resource1.Open();
        resource1.Close();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        resource2.Open(); // Should succeed after close

        // Assert
        consoleOutput.ToString().Should().Contain("Resource is open");
    }

    [Fact]
    public void DisposeAfterOpen_AllowsReopening()
    {
        // Arrange
        var resource1 = new UnmanagedResource();
        using var resource2 = new UnmanagedResource();

        // Act
        resource1.Open();
        resource1.Dispose();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        resource2.Open(); // Should succeed after dispose

        // Assert
        consoleOutput.ToString().Should().Contain("Resource is open");
    }
}

public class UnmanagedResourceIntegrationTests
{
    [Fact]
    public void ResourceLifecycle_ShouldWorkCorrectly()
    {
        // Arrange
        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act - Full lifecycle
        using (var resource = new UnmanagedResource())
        {
            resource.Open();
            // Use resource...
            resource.Close();
        } // Dispose called here

        var output = consoleOutput.ToString();

        // Assert
        output.Should().Contain("Resource is open");
        output.Should().Contain("Closing Resource");
        output.Should().Contain("Disposing Resource");
    }

    [Fact]
    public void MultipleResourcesSequential_ShouldWorkCorrectly()
    {
        // Arrange & Act
        using (var resource1 = new UnmanagedResource())
        {
            resource1.Open();
            resource1.Close();
        }

        using (var resource2 = new UnmanagedResource())
        {
            var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            resource2.Open(); // Should succeed

            // Assert
            consoleOutput.ToString().Should().Contain("Resource is open");
        }
    }

    [Fact]
    public void UsingStatement_ShouldCallDispose()
    {
        // Arrange
        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        using (var resource = new UnmanagedResource())
        {
            resource.Open();
        } // Dispose automatically called here

        // Assert
        consoleOutput.ToString().Should().Contain("Disposing Resource");
    }
}

public class UnmanagedResourceEdgeCaseTests
{
    [Fact]
    public void Dispose_CalledMultipleTimes_ShouldNotThrow()
    {
        // Arrange
        var resource = new UnmanagedResource();
        resource.Open();

        // Act & Assert
        resource.Invoking(r =>
        {
            r.Dispose();
            r.Dispose(); // Second call should not throw
            r.Dispose(); // Third call should not throw
        }).Should().NotThrow();
    }

    [Fact]
    public void Close_WithoutOpen_ShouldNotThrow()
    {
        // Arrange
        using var resource = new UnmanagedResource();

        // Act & Assert
        resource.Invoking(r => r.Close()).Should().NotThrow();
    }

    [Fact]
    public void Dispose_WithoutOpen_ShouldNotThrow()
    {
        // Arrange
        var resource = new UnmanagedResource();

        // Act & Assert
        resource.Invoking(r => r.Dispose()).Should().NotThrow();
    }

    [Fact]
    public void OpenCloseOpenSequence_ShouldWork()
    {
        // Arrange
        using var resource = new UnmanagedResource();
        var consoleOutput = new StringWriter();

        // Act
        resource.Open();
        resource.Close();

        Console.SetOut(consoleOutput);
        resource.Open(); // Should succeed

        // Assert
        consoleOutput.ToString().Should().Contain("Resource is open");
    }

    [Fact]
    public void StaticState_PersistsAcrossInstances()
    {
        // This test verifies the static field behavior
        // Arrange
        var resource1 = new UnmanagedResource();
        resource1.Open();

        // Act - Create new instance without closing first
        var resource2 = new UnmanagedResource();

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        resource2.Open(); // Should be blocked

        // Clean up
        resource1.Dispose();
        resource2.Dispose();

        // Assert
        consoleOutput.ToString().Should().Contain("Resource already in use");
    }

    [Fact]
    public void ConsoleOutput_ShouldBeConsistent()
    {
        // Test that all console messages are consistent
        // Arrange
        using var resource = new UnmanagedResource();
        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        resource.Open();
        resource.Close();
        resource.Dispose();

        var output = consoleOutput.ToString();

        // Assert - Check exact messages
        output.Should().Contain("Resource is open");
        output.Should().Contain("Closing Resource");
        output.Should().Contain("Disposing Resource");
    }
}