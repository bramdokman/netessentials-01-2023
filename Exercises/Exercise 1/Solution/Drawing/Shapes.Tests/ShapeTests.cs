using System.Drawing;
using FluentAssertions;
using Moq;
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class ShapeTests
{
    [Fact]
    public void Shape_Constructor_ShouldSetDefaultValues()
    {
        // Arrange & Act
        var shape = new Shape();

        // Assert
        shape.Color.Should().Be(Color.Black);
        shape.LineWidth.Should().Be(5);
        shape.IsSelected.Should().BeFalse();
        shape.Location.Should().Be(default(Position));
    }

    [Fact]
    public void Shape_Properties_ShouldBeSettable()
    {
        // Arrange
        var shape = new Shape();
        var expectedPosition = new Position { X = 10, Y = 20 };
        var expectedColor = Color.Red;

        // Act
        shape.Location = expectedPosition;
        shape.Color = expectedColor;
        shape.LineWidth = 10;
        shape.IsSelected = true;

        // Assert
        shape.Location.Should().Be(expectedPosition);
        shape.Color.Should().Be(expectedColor);
        shape.LineWidth.Should().Be(10);
        shape.IsSelected.Should().BeTrue();
    }

    [Fact]
    public void Shape_Draw_BaseImplementation_ShouldDoNothing()
    {
        // Arrange
        var shape = new Shape();
        var mockDevice = new Mock<IDevice>();

        // Act
        shape.Draw(mockDevice.Object);

        // Assert
        mockDevice.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-10, -20)]
    [InlineData(100, 200)]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue)]
    public void Shape_Location_ShouldAcceptVariousCoordinates(int x, int y)
    {
        // Arrange
        var shape = new Shape();
        var position = new Position { X = x, Y = y };

        // Act
        shape.Location = position;

        // Assert
        shape.Location.X.Should().Be(x);
        shape.Location.Y.Should().Be(y);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Shape_LineWidth_ShouldAcceptVariousValues(int width)
    {
        // Arrange
        var shape = new Shape();

        // Act
        shape.LineWidth = width;

        // Assert
        shape.LineWidth.Should().Be(width);
    }
}