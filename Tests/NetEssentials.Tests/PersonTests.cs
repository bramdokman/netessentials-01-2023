using Cerials;
using FluentAssertions;
using System.IO;
using System.Text;
using Xunit;

namespace NetEssentials.Tests;

public class PersonTests
{
    [Fact]
    public void Person_ShouldHaveCorrectDefaultValues()
    {
        // Arrange & Act
        var person = new Person();

        // Assert
        person.FirstName.Should().BeNull();
        person.LastName.Should().BeNull();
        person.Age.Should().Be(0);
    }

    [Fact]
    public void Person_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var person = new Person();
        const string expectedFirstName = "John";
        const string expectedLastName = "Doe";
        const int expectedAge = 30;

        // Act
        person.FirstName = expectedFirstName;
        person.LastName = expectedLastName;
        person.Age = expectedAge;

        // Assert
        person.FirstName.Should().Be(expectedFirstName);
        person.LastName.Should().Be(expectedLastName);
        person.Age.Should().Be(expectedAge);
    }

    [Theory]
    [InlineData("Alice", "Smith", 25)]
    [InlineData("Bob", "Johnson", 35)]
    [InlineData("", "", 0)]
    [InlineData(null, null, 100)]
    public void Person_ShouldAcceptVariousValues(string? firstName, string? lastName, int age)
    {
        // Arrange
        var person = new Person
        {
            FirstName = firstName,
            LastName = lastName,
            Age = age
        };

        // Act & Assert
        person.FirstName.Should().Be(firstName);
        person.LastName.Should().Be(lastName);
        person.Age.Should().Be(age);
    }

    [Fact]
    public void Introduce_ShouldPrintCorrectMessage()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "Jane",
            LastName = "Doe",
            Age = 28
        };

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        person.Introduce();

        // Assert
        var output = stringWriter.ToString().Trim();
        output.Should().Be("Hello I'm Jane Doe (28)");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void Introduce_ShouldHandleNullNames()
    {
        // Arrange
        var person = new Person
        {
            FirstName = null,
            LastName = null,
            Age = 30
        };

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        person.Introduce();

        // Assert
        var output = stringWriter.ToString().Trim();
        output.Should().Be("Hello I'm   (30)");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Fact]
    public void Introduce_ShouldHandleEmptyNames()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "",
            LastName = "",
            Age = 25
        };

        var originalConsoleOut = Console.Out;
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        // Act
        person.Introduce();

        // Assert
        var output = stringWriter.ToString().Trim();
        output.Should().Be("Hello I'm   (25)");

        // Cleanup
        Console.SetOut(originalConsoleOut);
        stringWriter.Dispose();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(150)]
    public void Person_ShouldAcceptVariousAges(int age)
    {
        // Arrange & Act
        var person = new Person { Age = age };

        // Assert
        person.Age.Should().Be(age);
    }
}