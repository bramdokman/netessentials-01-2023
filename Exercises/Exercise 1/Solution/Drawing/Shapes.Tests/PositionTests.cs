using FluentAssertions;
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class PositionTests
{
    [Fact]
    public void Position_DefaultConstructor_ShouldInitializeToZero()
    {
        // Arrange & Act
        var position = new Position();

        // Assert
        position.X.Should().Be(0);
        position.Y.Should().Be(0);
    }

    [Fact]
    public void Position_Properties_ShouldBeSettableAndGettable()
    {
        // Arrange
        var position = new Position();

        // Act
        position.X = 100;
        position.Y = 200;

        // Assert
        position.X.Should().Be(100);
        position.Y.Should().Be(200);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 20)]
    [InlineData(-10, -20)]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue)]
    public void Position_ShouldAcceptVariousCoordinateValues(int x, int y)
    {
        // Arrange & Act
        var position = new Position { X = x, Y = y };

        // Assert
        position.X.Should().Be(x);
        position.Y.Should().Be(y);
    }

    [Fact]
    public void Position_ShouldBeValueType()
    {
        // Arrange
        var position1 = new Position { X = 10, Y = 20 };
        var position2 = position1;

        // Act
        position2.X = 30;

        // Assert
        position1.X.Should().Be(10, "structs are value types and should be copied by value");
        position2.X.Should().Be(30);
    }

    [Fact]
    public void Position_Equality_ShouldWorkCorrectly()
    {
        // Arrange
        var position1 = new Position { X = 10, Y = 20 };
        var position2 = new Position { X = 10, Y = 20 };
        var position3 = new Position { X = 15, Y = 25 };

        // Assert
        position1.Should().Be(position2, "positions with same coordinates should be equal");
        position1.Should().NotBe(position3, "positions with different coordinates should not be equal");
    }

    [Fact]
    public void Position_ShouldBeUsableAsStruct()
    {
        // This test verifies that Position behaves correctly as a struct
        // Arrange
        Position position;

        // Act
        position.X = 50;
        position.Y = 75;

        // Assert
        position.X.Should().Be(50);
        position.Y.Should().Be(75);
    }
}