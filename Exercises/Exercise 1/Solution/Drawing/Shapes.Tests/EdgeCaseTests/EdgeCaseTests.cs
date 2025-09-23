using System.Drawing;
using FluentAssertions;
using Moq;
using Shapes;
using Xunit;

namespace Shapes.Tests.EdgeCaseTests;

public class EdgeCaseTests
{
    private readonly Mock<IDevice> _mockDevice;

    public EdgeCaseTests()
    {
        _mockDevice = new Mock<IDevice>();
    }

    [Fact]
    public void Shape_WithNullDevice_ShouldThrowException()
    {
        // Arrange
        var circle = new Circle { Radius = 10 };

        // Act & Assert
        var act = () => circle.Draw(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [Theory]
    [InlineData(int.MaxValue)]
    [InlineData(int.MinValue)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Circle_WithExtremeRadius_ShouldNotThrow(int radius)
    {
        // Arrange
        var circle = new Circle { Radius = radius };

        // Act
        var act = () => circle.Draw(_mockDevice.Object);

        // Assert
        act.Should().NotThrow();
        _mockDevice.Verify(d => d.DrawCircle(It.Is<Circle>(c => c.Radius == radius)), Times.Once);
    }

    [Theory]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue)]
    [InlineData(0, 0)]
    [InlineData(-1, -1)]
    [InlineData(int.MaxValue, int.MinValue)]
    public void Rectangle_WithExtremeDimensions_ShouldNotThrow(int width, int height)
    {
        // Arrange
        var rectangle = new Rectangle { Width = width, Height = height };

        // Act
        var act = () => rectangle.Draw(_mockDevice.Object);

        // Assert
        act.Should().NotThrow();
        _mockDevice.Verify(d => d.DrawRectangle(It.Is<Rectangle>(r => r.Width == width && r.Height == height)), Times.Once);
    }

    [Theory]
    [InlineData(int.MaxValue, int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue, int.MinValue)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, -1, -1)]
    public void Triangle_WithExtremeValues_ShouldNotThrow(int baseValue, int height, int angle)
    {
        // Arrange
        var triangle = new Triangle { Base = baseValue, Heigth = height, Angle = angle };

        // Act
        var act = () => triangle.Draw(_mockDevice.Object);

        // Assert
        act.Should().NotThrow();
        _mockDevice.Verify(d => d.DrawTriangle(It.Is<Triangle>(t =>
            t.Base == baseValue && t.Heigth == height && t.Angle == angle)), Times.Once);
    }

    [Fact]
    public void Position_WithExtremeCoordinates_ShouldBeHandled()
    {
        // Arrange
        var extremePositions = new[]
        {
            new Position { X = int.MaxValue, Y = int.MaxValue },
            new Position { X = int.MinValue, Y = int.MinValue },
            new Position { X = int.MaxValue, Y = int.MinValue },
            new Position { X = int.MinValue, Y = int.MaxValue }
        };

        // Act & Assert
        foreach (var position in extremePositions)
        {
            var shape = new Circle { Radius = 10, Location = position };
            var act = () => shape.Draw(_mockDevice.Object);

            act.Should().NotThrow();
            shape.Location.Should().Be(position);
        }
    }

    [Fact]
    public void Shape_WithDefaultColor_ShouldUseBlack()
    {
        // Arrange
        var shape = new Circle { Radius = 10 };
        Circle? capturedCircle = null;
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback<Circle>(c => capturedCircle = c);

        // Act
        shape.Draw(_mockDevice.Object);

        // Assert
        capturedCircle.Should().NotBeNull();
        capturedCircle!.Color.Should().Be(Color.Black);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Shape_WithUnusualLineWidth_ShouldNotThrow(int lineWidth)
    {
        // Arrange
        var shape = new Circle { Radius = 10, LineWidth = lineWidth };

        // Act
        var act = () => shape.Draw(_mockDevice.Object);

        // Assert
        act.Should().NotThrow();
        _mockDevice.Verify(d => d.DrawCircle(It.Is<Circle>(c => c.LineWidth == lineWidth)), Times.Once);
    }

    [Fact]
    public void LargeCollectionOfShapes_ShouldBeHandled()
    {
        // Arrange
        const int shapeCount = 10000;
        var shapes = new List<Shape>();

        for (int i = 0; i < shapeCount; i++)
        {
            shapes.Add(i % 3 switch
            {
                0 => new Circle { Radius = i % 100 },
                1 => new Rectangle { Width = i % 100, Height = i % 50 },
                _ => new Triangle { Base = i % 100, Height = i % 75, Angle = i % 360 }
            });
        }

        var drawCount = 0;
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>())).Callback(() => drawCount++);
        _mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>())).Callback(() => drawCount++);
        _mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>())).Callback(() => drawCount++);

        // Act
        foreach (var shape in shapes)
        {
            shape.Draw(_mockDevice.Object);
        }

        // Assert
        drawCount.Should().Be(shapeCount);
    }

    [Fact]
    public void Shape_WithTransparentColor_ShouldBeHandled()
    {
        // Arrange
        var transparentColor = Color.FromArgb(0, 255, 255, 255); // Fully transparent white
        var shape = new Circle
        {
            Radius = 10,
            Color = transparentColor
        };

        Circle? capturedCircle = null;
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback<Circle>(c => capturedCircle = c);

        // Act
        shape.Draw(_mockDevice.Object);

        // Assert
        capturedCircle.Should().NotBeNull();
        capturedCircle!.Color.A.Should().Be(0, "Alpha channel should be 0 for transparency");
    }

    [Fact]
    public void MultipleCallsToSameShape_ShouldWorkCorrectly()
    {
        // Arrange
        var shape = new Rectangle { Width = 50, Height = 30 };
        var callCount = 0;
        _mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
            .Callback(() => callCount++);

        // Act - Simulate multiple redraws
        for (int i = 0; i < 100; i++)
        {
            shape.Draw(_mockDevice.Object);
        }

        // Assert
        callCount.Should().Be(100);
    }

    [Fact]
    public void Shape_ModificationDuringDrawing_ShouldReflectLatestState()
    {
        // Arrange
        var circle = new Circle { Radius = 10 };
        Circle? firstCapture = null;
        Circle? secondCapture = null;

        var captureCount = 0;
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback<Circle>(c =>
            {
                if (captureCount == 0) firstCapture = new Circle { Radius = c.Radius };
                else secondCapture = new Circle { Radius = c.Radius };
                captureCount++;
            });

        // Act
        circle.Draw(_mockDevice.Object);
        circle.Radius = 20;
        circle.Draw(_mockDevice.Object);

        // Assert
        firstCapture.Should().NotBeNull();
        firstCapture!.Radius.Should().Be(10);
        secondCapture.Should().NotBeNull();
        secondCapture!.Radius.Should().Be(20);
    }

    [Theory]
    [InlineData(361)]
    [InlineData(-361)]
    [InlineData(720)]
    [InlineData(-720)]
    public void Triangle_WithAnglesOutsideNormalRange_ShouldBeHandled(int angle)
    {
        // Arrange
        var triangle = new Triangle { Base = 10, Height = 10, Angle = angle };

        // Act
        var act = () => triangle.Draw(_mockDevice.Object);

        // Assert
        act.Should().NotThrow();
        _mockDevice.Verify(d => d.DrawTriangle(It.Is<Triangle>(t => t.Angle == angle)), Times.Once);
    }
}