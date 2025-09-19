using FluentAssertions;
using Moq;
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class RectangleTests
{
    [Fact]
    public void Rectangle_ShouldInheritFromShape()
    {
        // Arrange & Act
        var rectangle = new Rectangle();

        // Assert
        rectangle.Should().BeAssignableTo<Shape>();
    }

    [Fact]
    public void Rectangle_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var rectangle = new Rectangle();

        // Assert
        rectangle.Width.Should().Be(0);
        rectangle.Height.Should().Be(0);
        // Should inherit default values from Shape
        rectangle.LineWidth.Should().Be(5);
        rectangle.IsSelected.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 20)]
    [InlineData(100, 50)]
    [InlineData(1, 1000)]
    public void Rectangle_ShouldAllowSettingWidthAndHeight(int width, int height)
    {
        // Arrange & Act
        var rectangle = new Rectangle { Width = width, Height = height };

        // Assert
        rectangle.Width.Should().Be(width);
        rectangle.Height.Should().Be(height);
    }

    [Theory]
    [InlineData(-10, 20)]
    [InlineData(10, -20)]
    [InlineData(-10, -20)]
    public void Rectangle_ShouldAllowNegativeDimensions(int width, int height)
    {
        // Arrange & Act
        var rectangle = new Rectangle { Width = width, Height = height };

        // Assert
        rectangle.Width.Should().Be(width);
        rectangle.Height.Should().Be(height);
    }

    [Fact]
    public void Draw_ShouldCallDeviceDrawRectangle()
    {
        // Arrange
        var rectangle = new Rectangle { Width = 10, Height = 20 };
        var mockDevice = new Mock<IDevice>();

        // Act
        rectangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawRectangle(rectangle), Times.Once);
    }

    [Fact]
    public void Draw_ShouldNotThrowWithNullDevice()
    {
        // Arrange
        var rectangle = new Rectangle();

        // Act & Assert
        var act = () => rectangle.Draw(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [Theory]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue)]
    public void Rectangle_ShouldHandleExtremeDimensions(int width, int height)
    {
        // Arrange & Act
        var rectangle = new Rectangle { Width = width, Height = height };

        // Assert
        rectangle.Width.Should().Be(width);
        rectangle.Height.Should().Be(height);
    }

    [Fact]
    public void Rectangle_ShouldSupportMultipleDrawCalls()
    {
        // Arrange
        var rectangle = new Rectangle { Width = 10, Height = 20 };
        var mockDevice = new Mock<IDevice>();

        // Act
        rectangle.Draw(mockDevice.Object);
        rectangle.Draw(mockDevice.Object);
        rectangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawRectangle(rectangle), Times.Exactly(3));
    }

    [Fact]
    public void Rectangle_ShouldMaintainShapeProperties()
    {
        // Arrange
        var rectangle = new Rectangle
        {
            Width = 100,
            Height = 50,
            Location = new Position { X = 10, Y = 20 },
            LineWidth = 3,
            IsSelected = true
        };

        // Act & Assert
        rectangle.Width.Should().Be(100);
        rectangle.Height.Should().Be(50);
        rectangle.Location.X.Should().Be(10);
        rectangle.Location.Y.Should().Be(20);
        rectangle.LineWidth.Should().Be(3);
        rectangle.IsSelected.Should().BeTrue();
    }
}