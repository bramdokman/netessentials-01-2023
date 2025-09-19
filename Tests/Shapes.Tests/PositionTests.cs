using FluentAssertions;
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class PositionTests
{
    [Fact]
    public void Position_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var position = new Position();

        // Assert
        position.X.Should().Be(0);
        position.Y.Should().Be(0);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 20)]
    [InlineData(-5, -10)]
    [InlineData(int.MaxValue, int.MinValue)]
    public void Position_ShouldAllowSettingXAndY(int x, int y)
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
        position1.X.Should().Be(10, "Position should be a value type");
        position2.X.Should().Be(30);
    }

    [Fact]
    public void Position_ShouldSupportEquality()
    {
        // Arrange
        var position1 = new Position { X = 10, Y = 20 };
        var position2 = new Position { X = 10, Y = 20 };
        var position3 = new Position { X = 15, Y = 25 };

        // Assert
        position1.Equals(position2).Should().BeTrue();
        position1.Equals(position3).Should().BeFalse();
    }

    [Theory]
    [InlineData(-1000, -1000)]
    [InlineData(1000, 1000)]
    [InlineData(0, 1000)]
    [InlineData(1000, 0)]
    public void Position_ShouldHandleExtremeValues(int x, int y)
    {
        // Act
        var position = new Position { X = x, Y = y };

        // Assert
        position.X.Should().Be(x);
        position.Y.Should().Be(y);
    }
}