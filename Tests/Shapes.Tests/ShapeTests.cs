using FluentAssertions;
using Moq;
using Shapes;
using System.Drawing;
using Xunit;

namespace Shapes.Tests;

public class ShapeTests
{
    [Fact]
    public void Shape_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var shape = new Shape();

        // Assert
        shape.Location.Should().Be(default(Position));
        shape.Color.Should().Be(Color.Black);
        shape.LineWidth.Should().Be(5);
        shape.IsSelected.Should().BeFalse();
    }

    [Fact]
    public void Shape_ShouldAllowSettingLocation()
    {
        // Arrange
        var shape = new Shape();
        var location = new Position { X = 10, Y = 20 };

        // Act
        shape.Location = location;

        // Assert
        shape.Location.Should().Be(location);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void Shape_ShouldAllowSettingLineWidth(int lineWidth)
    {
        // Arrange
        var shape = new Shape();

        // Act
        shape.LineWidth = lineWidth;

        // Assert
        shape.LineWidth.Should().Be(lineWidth);
    }

    [Fact]
    public void Shape_ShouldAllowSettingColor()
    {
        // Arrange
        var shape = new Shape();
        var color = Color.Red;

        // Act
        shape.Color = color;

        // Assert
        shape.Color.Should().Be(color);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Shape_ShouldAllowSettingIsSelected(bool isSelected)
    {
        // Arrange
        var shape = new Shape();

        // Act
        shape.IsSelected = isSelected;

        // Assert
        shape.IsSelected.Should().Be(isSelected);
    }

    [Fact]
    public void Draw_ShouldBeVirtualAndCallable()
    {
        // Arrange
        var shape = new Shape();
        var mockDevice = new Mock<IDevice>();

        // Act & Assert
        var act = () => shape.Draw(mockDevice.Object);
        act.Should().NotThrow();
    }

    [Fact]
    public void Shape_ShouldHandleNullColor()
    {
        // Arrange
        var shape = new Shape();

        // Act
        shape.Color = default(Color);

        // Assert
        // Should not throw exception
        shape.Color.Should().Be(default(Color));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Shape_ShouldAllowZeroOrNegativeLineWidth(int lineWidth)
    {
        // Arrange
        var shape = new Shape();

        // Act
        shape.LineWidth = lineWidth;

        // Assert
        shape.LineWidth.Should().Be(lineWidth);
    }

    [Fact]
    public void Shape_ShouldSupportComplexColorValues()
    {
        // Arrange
        var shape = new Shape();
        var colors = new[]
        {
            Color.Transparent,
            Color.FromArgb(128, 255, 0, 0), // Semi-transparent red
            Color.FromArgb(255, 255, 255, 255), // White
            Color.FromArgb(0, 0, 0, 0) // Transparent black
        };

        foreach (var color in colors)
        {
            // Act
            shape.Color = color;

            // Assert
            shape.Color.Should().Be(color);
        }
    }
}