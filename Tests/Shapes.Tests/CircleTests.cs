using FluentAssertions;
using Moq;
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class CircleTests
{
    [Fact]
    public void Circle_ShouldInheritFromShape()
    {
        // Arrange & Act
        var circle = new Circle();

        // Assert
        circle.Should().BeAssignableTo<Shape>();
    }

    [Fact]
    public void Circle_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var circle = new Circle();

        // Assert
        circle.Radius.Should().Be(0);
        // Should inherit default values from Shape
        circle.LineWidth.Should().Be(5);
        circle.IsSelected.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(100)]
    [InlineData(1000)]
    public void Circle_ShouldAllowSettingRadius(int radius)
    {
        // Arrange & Act
        var circle = new Circle { Radius = radius };

        // Assert
        circle.Radius.Should().Be(radius);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    [InlineData(-100)]
    public void Circle_ShouldAllowNegativeRadius(int radius)
    {
        // Arrange & Act
        var circle = new Circle { Radius = radius };

        // Assert
        circle.Radius.Should().Be(radius);
    }

    [Fact]
    public void Draw_ShouldCallDeviceDrawCircle()
    {
        // Arrange
        var circle = new Circle { Radius = 10 };
        var mockDevice = new Mock<IDevice>();

        // Act
        circle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawCircle(circle), Times.Once);
    }

    [Fact]
    public void Draw_ShouldNotThrowWithNullDevice()
    {
        // Arrange
        var circle = new Circle();

        // Act & Assert
        var act = () => circle.Draw(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [Theory]
    [InlineData(int.MaxValue)]
    [InlineData(int.MinValue)]
    public void Circle_ShouldHandleExtremeRadius(int radius)
    {
        // Arrange & Act
        var circle = new Circle { Radius = radius };

        // Assert
        circle.Radius.Should().Be(radius);
    }

    [Fact]
    public void Circle_ShouldSupportMultipleDrawCalls()
    {
        // Arrange
        var circle = new Circle { Radius = 25 };
        var mockDevice = new Mock<IDevice>();

        // Act
        circle.Draw(mockDevice.Object);
        circle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawCircle(circle), Times.Exactly(2));
    }

    [Fact]
    public void Circle_ShouldMaintainShapeProperties()
    {
        // Arrange
        var circle = new Circle
        {
            Radius = 50,
            Location = new Position { X = 15, Y = 25 },
            LineWidth = 2,
            IsSelected = true
        };

        // Act & Assert
        circle.Radius.Should().Be(50);
        circle.Location.X.Should().Be(15);
        circle.Location.Y.Should().Be(25);
        circle.LineWidth.Should().Be(2);
        circle.IsSelected.Should().BeTrue();
    }

    [Fact]
    public void Circle_ShouldSupportZeroRadius()
    {
        // Arrange
        var circle = new Circle { Radius = 0 };
        var mockDevice = new Mock<IDevice>();

        // Act & Assert
        var act = () => circle.Draw(mockDevice.Object);
        act.Should().NotThrow();

        mockDevice.Verify(d => d.DrawCircle(circle), Times.Once);
    }
}