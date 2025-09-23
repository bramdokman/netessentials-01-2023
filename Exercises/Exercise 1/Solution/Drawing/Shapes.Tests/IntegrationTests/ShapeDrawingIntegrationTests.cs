using System.Drawing;
using FluentAssertions;
using Moq;
using Shapes;
using Xunit;

namespace Shapes.Tests.IntegrationTests;

public class ShapeDrawingIntegrationTests
{
    private readonly Mock<IDevice> _mockDevice;

    public ShapeDrawingIntegrationTests()
    {
        _mockDevice = new Mock<IDevice>();
    }

    [Fact]
    public void MultipleShapes_ShouldBeDrawnInSequence()
    {
        // Arrange
        var shapes = new List<Shape>
        {
            new Circle { Radius = 10, Location = new Position { X = 0, Y = 0 } },
            new Rectangle { Width = 20, Height = 30, Location = new Position { X = 10, Y = 10 } },
            new Triangle { Base = 15, Heigth = 25, Angle = 45, Location = new Position { X = 20, Y = 20 } }
        };

        var callOrder = new List<string>();
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback(() => callOrder.Add("Circle"));
        _mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
            .Callback(() => callOrder.Add("Rectangle"));
        _mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>()))
            .Callback(() => callOrder.Add("Triangle"));

        // Act
        foreach (var shape in shapes)
        {
            shape.Draw(_mockDevice.Object);
        }

        // Assert
        callOrder.Should().ContainInOrder("Circle", "Rectangle", "Triangle");
        _mockDevice.Verify(d => d.DrawCircle(It.IsAny<Circle>()), Times.Once);
        _mockDevice.Verify(d => d.DrawRectangle(It.IsAny<Rectangle>()), Times.Once);
        _mockDevice.Verify(d => d.DrawTriangle(It.IsAny<Triangle>()), Times.Once);
    }

    [Fact]
    public void ShapeCollection_WithMixedProperties_ShouldDrawCorrectly()
    {
        // Arrange
        var shapes = new List<Shape>
        {
            new Circle
            {
                Radius = 50,
                Color = Color.Red,
                LineWidth = 3,
                IsSelected = true,
                Location = new Position { X = 100, Y = 100 }
            },
            new Rectangle
            {
                Width = 100,
                Height = 75,
                Color = Color.Blue,
                LineWidth = 2,
                IsSelected = false,
                Location = new Position { X = 200, Y = 150 }
            }
        };

        var drawnShapes = new List<Shape>();
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback<Circle>(c => drawnShapes.Add(c));
        _mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
            .Callback<Rectangle>(r => drawnShapes.Add(r));

        // Act
        foreach (var shape in shapes)
        {
            shape.Draw(_mockDevice.Object);
        }

        // Assert
        drawnShapes.Should().HaveCount(2);

        var drawnCircle = drawnShapes[0] as Circle;
        drawnCircle.Should().NotBeNull();
        drawnCircle!.Radius.Should().Be(50);
        drawnCircle.Color.Should().Be(Color.Red);
        drawnCircle.IsSelected.Should().BeTrue();

        var drawnRectangle = drawnShapes[1] as Rectangle;
        drawnRectangle.Should().NotBeNull();
        drawnRectangle!.Width.Should().Be(100);
        drawnRectangle.Height.Should().Be(75);
        drawnRectangle.Color.Should().Be(Color.Blue);
        drawnRectangle.IsSelected.Should().BeFalse();
    }

    [Fact]
    public void SelectedShapes_ShouldBeDrawnWithCorrectSelectionState()
    {
        // Arrange
        var shapes = new List<Shape>
        {
            new Circle { Radius = 20, IsSelected = true },
            new Rectangle { Width = 30, Height = 40, IsSelected = false },
            new Triangle { Base = 25, Heigth = 35, Angle = 60, IsSelected = true }
        };

        var selectedCount = 0;
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback<Circle>(c => { if (c.IsSelected) selectedCount++; });
        _mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
            .Callback<Rectangle>(r => { if (r.IsSelected) selectedCount++; });
        _mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>()))
            .Callback<Triangle>(t => { if (t.IsSelected) selectedCount++; });

        // Act
        foreach (var shape in shapes)
        {
            shape.Draw(_mockDevice.Object);
        }

        // Assert
        selectedCount.Should().Be(2, "Two shapes were marked as selected");
    }

    [Fact]
    public void ShapeHierarchy_ShouldSupportPolymorphism()
    {
        // Arrange
        Shape circle = new Circle { Radius = 15 };
        Shape rectangle = new Rectangle { Width = 25, Height = 35 };
        Shape triangle = new Triangle { Base = 20, Heigth = 30, Angle = 45 };

        var shapeTypes = new List<Type>();
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
            .Callback<Circle>(c => shapeTypes.Add(c.GetType()));
        _mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
            .Callback<Rectangle>(r => shapeTypes.Add(r.GetType()));
        _mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>()))
            .Callback<Triangle>(t => shapeTypes.Add(t.GetType()));

        // Act
        circle.Draw(_mockDevice.Object);
        rectangle.Draw(_mockDevice.Object);
        triangle.Draw(_mockDevice.Object);

        // Assert
        shapeTypes.Should().HaveCount(3);
        shapeTypes[0].Should().Be(typeof(Circle));
        shapeTypes[1].Should().Be(typeof(Rectangle));
        shapeTypes[2].Should().Be(typeof(Triangle));
    }

    [Fact]
    public void ComplexDrawingScenario_ShouldHandleMultipleOperations()
    {
        // Arrange
        var canvas = new List<Shape>();

        // Simulate adding shapes to canvas
        canvas.Add(new Circle { Radius = 10, Location = new Position { X = 50, Y = 50 } });
        canvas.Add(new Rectangle { Width = 100, Height = 50, Location = new Position { X = 0, Y = 0 } });

        // Simulate selection
        canvas[0].IsSelected = true;

        // Change properties
        canvas[0].Color = Color.Green;
        canvas[1].LineWidth = 10;

        // Add more shapes
        canvas.Add(new Triangle { Base = 30, Height = 40, Angle = 90, Location = new Position { X = 75, Y = 75 } });

        var drawCalls = 0;
        _mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>())).Callback(() => drawCalls++);
        _mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>())).Callback(() => drawCalls++);
        _mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>())).Callback(() => drawCalls++);

        // Act - Simulate redraw
        foreach (var shape in canvas)
        {
            shape.Draw(_mockDevice.Object);
        }

        // Assert
        drawCalls.Should().Be(3);
        canvas.Should().HaveCount(3);
        canvas[0].IsSelected.Should().BeTrue();
        canvas[0].Color.Should().Be(Color.Green);
        canvas[1].LineWidth.Should().Be(10);
    }
}