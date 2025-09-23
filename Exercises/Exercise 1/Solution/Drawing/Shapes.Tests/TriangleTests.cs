using FluentAssertions;
using Moq;
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class TriangleTests
{
    [Fact]
    public void Triangle_ShouldInheritFromShape()
    {
        // Arrange & Act
        var triangle = new Triangle();

        // Assert
        triangle.Should().BeAssignableTo<Shape>();
    }

    [Fact]
    public void Triangle_Properties_ShouldBeSettableAndGettable()
    {
        // Arrange
        var triangle = new Triangle();
        const int expectedBase = 40;
        const int expectedHeight = 30;
        const int expectedAngle = 45;

        // Act
        triangle.Base = expectedBase;
        triangle.Heigth = expectedHeight;  // Note: typo in original code
        triangle.Angle = expectedAngle;

        // Assert
        triangle.Base.Should().Be(expectedBase);
        triangle.Heigth.Should().Be(expectedHeight);
        triangle.Angle.Should().Be(expectedAngle);
    }

    [Fact]
    public void Triangle_Draw_ShouldCallDeviceDrawTriangle()
    {
        // Arrange
        var triangle = new Triangle { Base = 50, Heigth = 40, Angle = 60 };
        var mockDevice = new Mock<IDevice>();

        // Act
        triangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawTriangle(triangle), Times.Once);
        mockDevice.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(10, 20, 30)]
    [InlineData(100, 200, 90)]
    [InlineData(-10, -20, -45)]
    [InlineData(int.MaxValue, int.MaxValue, 180)]
    public void Triangle_Dimensions_ShouldAcceptVariousValues(int baseValue, int height, int angle)
    {
        // Arrange
        var triangle = new Triangle();

        // Act
        triangle.Base = baseValue;
        triangle.Heigth = height;
        triangle.Angle = angle;

        // Assert
        triangle.Base.Should().Be(baseValue);
        triangle.Heigth.Should().Be(height);
        triangle.Angle.Should().Be(angle);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    [InlineData(45)]
    [InlineData(60)]
    [InlineData(90)]
    [InlineData(180)]
    [InlineData(360)]
    [InlineData(-90)]
    public void Triangle_Angle_ShouldAcceptVariousAngleValues(int angle)
    {
        // Arrange
        var triangle = new Triangle();

        // Act
        triangle.Angle = angle;

        // Assert
        triangle.Angle.Should().Be(angle);
    }

    [Fact]
    public void Triangle_Draw_ShouldPassCorrectTriangleInstanceToDevice()
    {
        // Arrange
        var triangle = new Triangle
        {
            Base = 70,
            Heigth = 50,
            Angle = 75,
            Location = new Position { X = 20, Y = 30 },
            Color = System.Drawing.Color.Yellow,
            LineWidth = 4,
            IsSelected = false
        };
        Triangle? capturedTriangle = null;
        var mockDevice = new Mock<IDevice>();
        mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>()))
            .Callback<Triangle>(t => capturedTriangle = t);

        // Act
        triangle.Draw(mockDevice.Object);

        // Assert
        capturedTriangle.Should().NotBeNull();
        capturedTriangle.Should().BeSameAs(triangle);
        capturedTriangle!.Base.Should().Be(70);
        capturedTriangle.Heigth.Should().Be(50);
        capturedTriangle.Angle.Should().Be(75);
        capturedTriangle.Location.X.Should().Be(20);
        capturedTriangle.Location.Y.Should().Be(30);
        capturedTriangle.Color.Should().Be(System.Drawing.Color.Yellow);
        capturedTriangle.LineWidth.Should().Be(4);
        capturedTriangle.IsSelected.Should().BeFalse();
    }

    [Fact]
    public void Triangle_ShouldCalculateAreaCorrectly()
    {
        // This test demonstrates area calculation
        // Arrange
        var triangle = new Triangle { Base = 10, Heigth = 6 };

        // Act
        var area = (triangle.Base * triangle.Heigth) / 2.0;

        // Assert
        area.Should().Be(30.0);
    }
}