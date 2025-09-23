using Xunit;
using FluentAssertions;
using Moq;
using Shapes;
using System.Drawing;

namespace Shapes.Tests;

public class ShapeTests
{
    public class TestShape : Shape
    {
        public override void Draw(IDevice device)
        {
            // Test implementation
        }
    }

    [Fact]
    public void Shape_DefaultProperties_ShouldBeCorrect()
    {
        // Arrange & Act
        var shape = new TestShape();

        // Assert
        shape.Color.Should().Be(default(Color));
        shape.Position.Should().NotBeNull();
        shape.Position.X.Should().Be(0);
        shape.Position.Y.Should().Be(0);
    }

    [Fact]
    public void Shape_SetColor_ShouldUpdateCorrectly()
    {
        // Arrange
        var shape = new TestShape();
        var expectedColor = Color.Red;

        // Act
        shape.Color = expectedColor;

        // Assert
        shape.Color.Should().Be(expectedColor);
    }

    [Fact]
    public void Shape_SetPosition_ShouldUpdateCorrectly()
    {
        // Arrange
        var shape = new TestShape();
        var expectedPosition = new Position { X = 100, Y = 200 };

        // Act
        shape.Position = expectedPosition;

        // Assert
        shape.Position.Should().BeEquivalentTo(expectedPosition);
    }
}

public class CircleTests
{
    [Fact]
    public void Circle_DefaultRadius_ShouldBeZero()
    {
        // Arrange & Act
        var circle = new Circle();

        // Assert
        circle.Radius.Should().Be(0);
    }

    [Fact]
    public void Circle_SetRadius_ShouldUpdateCorrectly()
    {
        // Arrange
        var circle = new Circle();

        // Act
        circle.Radius = 50;

        // Assert
        circle.Radius.Should().Be(50);
    }

    [Fact]
    public void Circle_Draw_ShouldCallDeviceDrawCircle()
    {
        // Arrange
        var circle = new Circle { Radius = 10 };
        var mockDevice = new Mock<IDevice>();

        // Act
        circle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawCircle(circle), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(int.MaxValue)]
    public void Circle_WithVariousRadii_ShouldHandleCorrectly(int radius)
    {
        // Arrange
        var circle = new Circle();

        // Act
        circle.Radius = radius;

        // Assert
        circle.Radius.Should().Be(radius);
    }
}

public class RectangleTests
{
    [Fact]
    public void Rectangle_DefaultDimensions_ShouldBeZero()
    {
        // Arrange & Act
        var rectangle = new Rectangle();

        // Assert
        rectangle.Width.Should().Be(0);
        rectangle.Height.Should().Be(0);
    }

    [Fact]
    public void Rectangle_SetDimensions_ShouldUpdateCorrectly()
    {
        // Arrange
        var rectangle = new Rectangle();

        // Act
        rectangle.Width = 100;
        rectangle.Height = 50;

        // Assert
        rectangle.Width.Should().Be(100);
        rectangle.Height.Should().Be(50);
    }

    [Fact]
    public void Rectangle_Draw_ShouldCallDeviceDrawRectangle()
    {
        // Arrange
        var rectangle = new Rectangle { Width = 100, Height = 50 };
        var mockDevice = new Mock<IDevice>();

        // Act
        rectangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawRectangle(rectangle), Times.Once);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 200)]
    [InlineData(int.MaxValue, int.MaxValue)]
    public void Rectangle_WithVariousDimensions_ShouldHandleCorrectly(int width, int height)
    {
        // Arrange & Act
        var rectangle = new Rectangle
        {
            Width = width,
            Height = height
        };

        // Assert
        rectangle.Width.Should().Be(width);
        rectangle.Height.Should().Be(height);
    }
}

public class TriangleTests
{
    [Fact]
    public void Triangle_DefaultPoints_ShouldNotBeNull()
    {
        // Arrange & Act
        var triangle = new Triangle();

        // Assert
        triangle.Point1.Should().NotBeNull();
        triangle.Point2.Should().NotBeNull();
        triangle.Point3.Should().NotBeNull();
    }

    [Fact]
    public void Triangle_SetPoints_ShouldUpdateCorrectly()
    {
        // Arrange
        var triangle = new Triangle();
        var p1 = new Position { X = 0, Y = 0 };
        var p2 = new Position { X = 100, Y = 0 };
        var p3 = new Position { X = 50, Y = 100 };

        // Act
        triangle.Point1 = p1;
        triangle.Point2 = p2;
        triangle.Point3 = p3;

        // Assert
        triangle.Point1.Should().BeEquivalentTo(p1);
        triangle.Point2.Should().BeEquivalentTo(p2);
        triangle.Point3.Should().BeEquivalentTo(p3);
    }

    [Fact]
    public void Triangle_Draw_ShouldCallDeviceDrawTriangle()
    {
        // Arrange
        var triangle = new Triangle
        {
            Point1 = new Position { X = 0, Y = 0 },
            Point2 = new Position { X = 100, Y = 0 },
            Point3 = new Position { X = 50, Y = 100 }
        };
        var mockDevice = new Mock<IDevice>();

        // Act
        triangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawTriangle(triangle), Times.Once);
    }
}

public class PositionTests
{
    [Fact]
    public void Position_DefaultValues_ShouldBeZero()
    {
        // Arrange & Act
        var position = new Position();

        // Assert
        position.X.Should().Be(0);
        position.Y.Should().Be(0);
    }

    [Fact]
    public void Position_SetValues_ShouldUpdateCorrectly()
    {
        // Arrange & Act
        var position = new Position { X = 150, Y = 250 };

        // Assert
        position.X.Should().Be(150);
        position.Y.Should().Be(250);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-100, -200)]
    [InlineData(100, 200)]
    [InlineData(int.MinValue, int.MinValue)]
    [InlineData(int.MaxValue, int.MaxValue)]
    public void Position_WithVariousValues_ShouldHandleCorrectly(int x, int y)
    {
        // Arrange & Act
        var position = new Position { X = x, Y = y };

        // Assert
        position.X.Should().Be(x);
        position.Y.Should().Be(y);
    }

    [Fact]
    public void Position_Equality_ShouldWorkCorrectly()
    {
        // Arrange
        var position1 = new Position { X = 100, Y = 200 };
        var position2 = new Position { X = 100, Y = 200 };
        var position3 = new Position { X = 150, Y = 250 };

        // Assert
        position1.Should().BeEquivalentTo(position2);
        position1.Should().NotBeEquivalentTo(position3);
    }
}

public class IntegrationTests
{
    [Fact]
    public void MultipleShapes_ShouldDrawCorrectly()
    {
        // Arrange
        var mockDevice = new Mock<IDevice>();
        var shapes = new Shape[]
        {
            new Circle { Radius = 50, Color = Color.Red, Position = new Position { X = 100, Y = 100 } },
            new Rectangle { Width = 100, Height = 50, Color = Color.Blue, Position = new Position { X = 200, Y = 200 } },
            new Triangle
            {
                Point1 = new Position { X = 0, Y = 0 },
                Point2 = new Position { X = 100, Y = 0 },
                Point3 = new Position { X = 50, Y = 100 },
                Color = Color.Green
            }
        };

        // Act
        foreach (var shape in shapes)
        {
            shape.Draw(mockDevice.Object);
        }

        // Assert
        mockDevice.Verify(d => d.DrawCircle(It.IsAny<Circle>()), Times.Once);
        mockDevice.Verify(d => d.DrawRectangle(It.IsAny<Rectangle>()), Times.Once);
        mockDevice.Verify(d => d.DrawTriangle(It.IsAny<Triangle>()), Times.Once);
    }

    [Fact]
    public void ShapeCollection_WithMixedTypes_ShouldHandlePolymorphically()
    {
        // Arrange
        var mockDevice = new Mock<IDevice>();
        var shapes = new List<Shape>
        {
            new Circle { Radius = 25 },
            new Rectangle { Width = 50, Height = 75 },
            new Triangle { Point1 = new Position(), Point2 = new Position(), Point3 = new Position() }
        };

        // Act & Assert
        shapes.ForEach(shape =>
        {
            shape.Should().BeAssignableTo<Shape>();
            shape.Draw(mockDevice.Object);
        });

        mockDevice.Invocations.Count.Should().Be(3);
    }
}

public class EdgeCaseTests
{
    [Fact]
    public void Circle_NegativeRadius_ShouldBeAllowed()
    {
        // Arrange & Act
        var circle = new Circle { Radius = -10 };

        // Assert
        circle.Radius.Should().Be(-10);
    }

    [Fact]
    public void Rectangle_NegativeDimensions_ShouldBeAllowed()
    {
        // Arrange & Act
        var rectangle = new Rectangle { Width = -100, Height = -50 };

        // Assert
        rectangle.Width.Should().Be(-100);
        rectangle.Height.Should().Be(-50);
    }

    [Fact]
    public void Shape_NullDevice_ShouldThrow()
    {
        // Arrange
        var circle = new Circle { Radius = 10 };

        // Act & Assert
        circle.Invoking(c => c.Draw(null))
            .Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void LargeNumberOfShapes_ShouldHandleEfficiently()
    {
        // Arrange
        var mockDevice = new Mock<IDevice>();
        var shapes = new List<Shape>();

        for (int i = 0; i < 10000; i++)
        {
            shapes.Add(new Circle { Radius = i });
        }

        // Act & Assert
        shapes.Invoking(s =>
        {
            foreach (var shape in s)
            {
                shape.Draw(mockDevice.Object);
            }
        }).Should().NotThrow();

        mockDevice.Invocations.Count.Should().Be(10000);
    }
}