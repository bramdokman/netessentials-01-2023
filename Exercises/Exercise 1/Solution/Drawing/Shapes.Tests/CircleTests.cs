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
    public void Circle_Radius_ShouldBeSettableAndGettable()
    {
        // Arrange
        var circle = new Circle();
        const int expectedRadius = 50;

        // Act
        circle.Radius = expectedRadius;

        // Assert
        circle.Radius.Should().Be(expectedRadius);
    }

    [Fact]
    public void Circle_Draw_ShouldCallDeviceDrawCircle()
    {
        // Arrange
        var circle = new Circle { Radius = 25 };
        var mockDevice = new Mock<IDevice>();

        // Act
        circle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawCircle(circle), Times.Once);
        mockDevice.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(int.MaxValue)]
    [InlineData(-10)]
    public void Circle_Radius_ShouldAcceptVariousValues(int radius)
    {
        // Arrange
        var circle = new Circle();

        // Act
        circle.Radius = radius;

        // Assert
        circle.Radius.Should().Be(radius);
    }

    [Fact]
    public void Circle_Draw_ShouldPassCorrectCircleInstanceToDevice()
    {
        // Arrange
        var circle = new Circle
        {
            Radius = 30,
            Location = new Position { X = 10, Y = 20 },
            Color = System.Drawing.Color.Blue,
            LineWidth = 3
        };
        Circle? capturedCircle = null;
        var mockDevice = new Mock<IDevice>();
        mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback<Circle>(c => capturedCircle = c);

        // Act
        circle.Draw(mockDevice.Object);

        // Assert
        capturedCircle.Should().NotBeNull();
        capturedCircle.Should().BeSameAs(circle);
        capturedCircle!.Radius.Should().Be(30);
        capturedCircle.Location.X.Should().Be(10);
        capturedCircle.Location.Y.Should().Be(20);
        capturedCircle.Color.Should().Be(System.Drawing.Color.Blue);
        capturedCircle.LineWidth.Should().Be(3);
    }
}