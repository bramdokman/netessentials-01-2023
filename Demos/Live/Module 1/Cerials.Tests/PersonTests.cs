using Xunit;
using FluentAssertions;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using Cerials;

namespace Cerials.Tests;

public class PersonTests
{
    [Fact]
    public void Person_Properties_ShouldBeSettableAndGettable()
    {
        // Arrange
        var person = new Person();

        // Act
        person.FirstName = "John";
        person.LastName = "Doe";
        person.Age = 30;

        // Assert
        person.FirstName.Should().Be("John");
        person.LastName.Should().Be("Doe");
        person.Age.Should().Be(30);
    }

    [Fact]
    public void Introduce_ShouldOutputCorrectFormat()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "Jane",
            LastName = "Smith",
            Age = 25
        };

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        person.Introduce();

        // Assert
        consoleOutput.ToString().Should().Contain("Hello I'm Jane Smith (25)");
    }

    [Theory]
    [InlineData("Alice", "Johnson", 35, "Hello I'm Alice Johnson (35)")]
    [InlineData("Bob", "Brown", 40, "Hello I'm Bob Brown (40)")]
    [InlineData("Charlie", "Wilson", 22, "Hello I'm Charlie Wilson (22)")]
    public void Introduce_WithDifferentData_ShouldOutputCorrectly(string firstName, string lastName, int age, string expected)
    {
        // Arrange
        var person = new Person
        {
            FirstName = firstName,
            LastName = lastName,
            Age = age
        };

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        person.Introduce();

        // Assert
        consoleOutput.ToString().Should().Contain(expected);
    }

    [Fact]
    public void XmlSerialization_ShouldSerializeCorrectly()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "Test",
            LastName = "User",
            Age = 30
        };

        var serializer = new XmlSerializer(typeof(Person));
        var sb = new StringBuilder();
        using var writer = new StringWriter(sb);

        // Act
        serializer.Serialize(writer, person);
        var xml = sb.ToString();

        // Assert
        xml.Should().Contain("<person");
        xml.Should().Contain("age=\"30\"");
        xml.Should().Contain("<first-name>Test</first-name>");
        xml.Should().Contain("<last-name>User</last-name>");
    }

    [Fact]
    public void XmlDeserialization_ShouldDeserializeCorrectly()
    {
        // Arrange
        var xml = @"<?xml version=""1.0"" encoding=""utf-16""?>
<person age=""25"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
  <first-name>John</first-name>
  <last-name>Doe</last-name>
</person>";

        var serializer = new XmlSerializer(typeof(Person));
        using var reader = new StringReader(xml);

        // Act
        var person = (Person)serializer.Deserialize(reader);

        // Assert
        person.Should().NotBeNull();
        person.FirstName.Should().Be("John");
        person.LastName.Should().Be("Doe");
        person.Age.Should().Be(25);
    }

    [Fact]
    public void Person_DefaultValues_ShouldBeCorrect()
    {
        // Arrange & Act
        var person = new Person();

        // Assert
        person.FirstName.Should().BeNull();
        person.LastName.Should().BeNull();
        person.Age.Should().Be(0);
    }
}

public class PersonIntegrationTests
{
    [Fact]
    public void SerializationRoundTrip_ShouldPreserveData()
    {
        // Arrange
        var originalPerson = new Person
        {
            FirstName = "Integration",
            LastName = "Test",
            Age = 99
        };

        var serializer = new XmlSerializer(typeof(Person));

        // Act - Serialize
        var sb = new StringBuilder();
        using (var writer = new StringWriter(sb))
        {
            serializer.Serialize(writer, originalPerson);
        }

        // Act - Deserialize
        Person deserializedPerson;
        using (var reader = new StringReader(sb.ToString()))
        {
            deserializedPerson = (Person)serializer.Deserialize(reader);
        }

        // Assert
        deserializedPerson.Should().NotBeNull();
        deserializedPerson.FirstName.Should().Be(originalPerson.FirstName);
        deserializedPerson.LastName.Should().Be(originalPerson.LastName);
        deserializedPerson.Age.Should().Be(originalPerson.Age);
    }

    [Fact]
    public void MultiplePeople_ShouldSerializeIndividually()
    {
        // Arrange
        var people = new List<Person>
        {
            new Person { FirstName = "Person1", LastName = "Last1", Age = 20 },
            new Person { FirstName = "Person2", LastName = "Last2", Age = 30 },
            new Person { FirstName = "Person3", LastName = "Last3", Age = 40 }
        };

        var serializer = new XmlSerializer(typeof(Person));

        // Act & Assert
        foreach (var person in people)
        {
            var sb = new StringBuilder();
            using var writer = new StringWriter(sb);
            serializer.Serialize(writer, person);

            var xml = sb.ToString();
            xml.Should().Contain($"<first-name>{person.FirstName}</first-name>");
            xml.Should().Contain($"age=\"{person.Age}\"");
        }
    }
}

public class PersonEdgeCaseTests
{
    [Fact]
    public void Introduce_WithNullNames_ShouldNotThrow()
    {
        // Arrange
        var person = new Person
        {
            FirstName = null,
            LastName = null,
            Age = 30
        };

        // Act & Assert
        person.Invoking(p => p.Introduce()).Should().NotThrow();
    }

    [Fact]
    public void Introduce_WithEmptyNames_ShouldOutputCorrectly()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "",
            LastName = "",
            Age = 25
        };

        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        // Act
        person.Introduce();

        // Assert
        consoleOutput.ToString().Should().Contain("Hello I'm  (25)");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(150)]
    [InlineData(int.MaxValue)]
    public void Person_WithEdgeAgeValues_ShouldHandle(int age)
    {
        // Arrange & Act
        var person = new Person
        {
            FirstName = "Test",
            LastName = "Person",
            Age = age
        };

        // Assert
        person.Age.Should().Be(age);
        person.Invoking(p => p.Introduce()).Should().NotThrow();
    }

    [Fact]
    public void Person_WithSpecialCharactersInName_ShouldHandle()
    {
        // Arrange
        var specialNames = new[]
        {
            "O'Brien",
            "Jean-Pierre",
            "María José",
            "李明",
            "Müller",
            "François"
        };

        // Act & Assert
        foreach (var name in specialNames)
        {
            var person = new Person
            {
                FirstName = name,
                LastName = "TestLast",
                Age = 30
            };

            person.FirstName.Should().Be(name);
            person.Invoking(p => p.Introduce()).Should().NotThrow();
        }
    }

    [Fact]
    public void XmlSerialization_WithSpecialCharacters_ShouldEscapeCorrectly()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "John & Jane",
            LastName = "O'Brien <Test>",
            Age = 30
        };

        var serializer = new XmlSerializer(typeof(Person));
        var sb = new StringBuilder();

        // Act
        using (var writer = new StringWriter(sb))
        {
            serializer.Serialize(writer, person);
        }

        // Assert
        var xml = sb.ToString();
        xml.Should().Contain("John &amp; Jane");
        xml.Should().Contain("O&apos;Brien &lt;Test&gt;");
    }

    [Fact]
    public void Person_LongNames_ShouldHandle()
    {
        // Arrange
        var longName = new string('A', 1000);
        var person = new Person
        {
            FirstName = longName,
            LastName = longName,
            Age = 30
        };

        // Act & Assert
        person.FirstName.Should().Be(longName);
        person.LastName.Should().Be(longName);
        person.Invoking(p => p.Introduce()).Should().NotThrow();
    }
}