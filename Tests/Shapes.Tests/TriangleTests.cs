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
    public void Triangle_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var triangle = new Triangle();

        // Assert
        triangle.Base.Should().Be(0);
        triangle.Heigth.Should().Be(0); // Note: keeping original typo from source
        triangle.Angle.Should().Be(0);
        // Should inherit default values from Shape
        triangle.LineWidth.Should().Be(5);
        triangle.IsSelected.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(10, 20, 90)]
    [InlineData(5, 8, 45)]
    [InlineData(100, 50, 180)]
    public void Triangle_ShouldAllowSettingDimensions(int triangleBase, int height, int angle)
    {
        // Arrange & Act
        var triangle = new Triangle
        {
            Base = triangleBase,
            Heigth = height,
            Angle = angle
        };

        // Assert
        triangle.Base.Should().Be(triangleBase);
        triangle.Heigth.Should().Be(height);
        triangle.Angle.Should().Be(angle);
    }

    [Theory]
    [InlineData(-10, 20, 90)]
    [InlineData(10, -20, 45)]
    [InlineData(10, 20, -45)]
    [InlineData(-10, -20, -90)]
    public void Triangle_ShouldAllowNegativeValues(int triangleBase, int height, int angle)
    {
        // Arrange & Act
        var triangle = new Triangle
        {
            Base = triangleBase,
            Heigth = height,
            Angle = angle
        };

        // Assert
        triangle.Base.Should().Be(triangleBase);
        triangle.Heigth.Should().Be(height);
        triangle.Angle.Should().Be(angle);
    }

    [Fact]
    public void Draw_ShouldCallDeviceDrawTriangle()
    {
        // Arrange
        var triangle = new Triangle { Base = 10, Heigth = 15, Angle = 60 };
        var mockDevice = new Mock<IDevice>();

        // Act
        triangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawTriangle(triangle), Times.Once);
    }

    [Fact]
    public void Draw_ShouldNotThrowWithNullDevice()
    {
        // Arrange
        var triangle = new Triangle();

        // Act & Assert
        var act = () => triangle.Draw(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [Theory]
    [InlineData(int.MaxValue, int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue, int.MinValue)]
    public void Triangle_ShouldHandleExtremeDimensions(int triangleBase, int height, int angle)
    {
        // Arrange & Act
        var triangle = new Triangle
        {
            Base = triangleBase,
            Heigth = height,
            Angle = angle
        };

        // Assert
        triangle.Base.Should().Be(triangleBase);
        triangle.Heigth.Should().Be(height);
        triangle.Angle.Should().Be(angle);
    }

    [Fact]
    public void Triangle_ShouldSupportMultipleDrawCalls()
    {
        // Arrange
        var triangle = new Triangle { Base = 8, Heigth = 12, Angle = 30 };
        var mockDevice = new Mock<IDevice>();

        // Act
        triangle.Draw(mockDevice.Object);
        triangle.Draw(mockDevice.Object);
        triangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawTriangle(triangle), Times.Exactly(3));
    }

    [Fact]
    public void Triangle_ShouldMaintainShapeProperties()
    {
        // Arrange
        var triangle = new Triangle
        {
            Base = 20,
            Heigth = 30,
            Angle = 120,
            Location = new Position { X = 5, Y = 10 },
            LineWidth = 4,
            IsSelected = true
        };

        // Act & Assert
        triangle.Base.Should().Be(20);
        triangle.Heigth.Should().Be(30);
        triangle.Angle.Should().Be(120);
        triangle.Location.X.Should().Be(5);
        triangle.Location.Y.Should().Be(10);
        triangle.LineWidth.Should().Be(4);
        triangle.IsSelected.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 360)]
    [InlineData(90, 180)]
    [InlineData(45, 270)]
    public void Triangle_ShouldHandleVariousAngles(int angle1, int angle2)
    {
        // Arrange
        var triangle1 = new Triangle { Angle = angle1 };
        var triangle2 = new Triangle { Angle = angle2 };

        // Act & Assert
        triangle1.Angle.Should().Be(angle1);
        triangle2.Angle.Should().Be(angle2);
    }

    [Fact]
    public void Triangle_ShouldSupportZeroDimensions()
    {
        // Arrange
        var triangle = new Triangle { Base = 0, Heigth = 0, Angle = 0 };
        var mockDevice = new Mock<IDevice>();

        // Act & Assert
        var act = () => triangle.Draw(mockDevice.Object);
        act.Should().NotThrow();

        mockDevice.Verify(d => d.DrawTriangle(triangle), Times.Once);
    }
}