using System.Drawing;
using System.Collections.Generic;
using Xunit;
using Moq;
using Shapes;

namespace Shapes.Tests
{
    public class IntegrationTests
    {
        [Fact]
        public void DrawMultipleShapes_CallsCorrectDeviceMethods()
        {
            var mockDevice = new Mock<IDevice>();
            var shapes = new List<Shape>
            {
                new Circle { Radius = 50, Location = new Position { X = 10, Y = 10 } },
                new Rectangle { Width = 100, Height = 50, Location = new Position { X = 50, Y = 50 } },
                new Triangle { Base = 80, Heigth = 60, Angle = 45, Location = new Position { X = 100, Y = 100 } }
            };

            foreach (var shape in shapes)
            {
                shape.Draw(mockDevice.Object);
            }

            mockDevice.Verify(d => d.DrawCircle(It.IsAny<Circle>()), Times.Once);
            mockDevice.Verify(d => d.DrawRectangle(It.IsAny<Rectangle>()), Times.Once);
            mockDevice.Verify(d => d.DrawTriangle(It.IsAny<Triangle>()), Times.Once);
        }

        [Fact]
        public void ComplexShapeScenario_WithSelection()
        {
            var mockDevice = new Mock<IDevice>();
            var shapes = new List<Shape>
            {
                new Circle
                {
                    Radius = 25,
                    Location = new Position { X = 0, Y = 0 },
                    Color = Color.Red,
                    IsSelected = true,
                    LineWidth = 3
                },
                new Rectangle
                {
                    Width = 50,
                    Height = 30,
                    Location = new Position { X = 100, Y = 100 },
                    Color = Color.Blue,
                    IsSelected = false,
                    LineWidth = 2
                }
            };

            int selectedCount = 0;
            foreach (var shape in shapes)
            {
                if (shape.IsSelected) selectedCount++;
                shape.Draw(mockDevice.Object);
            }

            Assert.Equal(1, selectedCount);
            mockDevice.Verify(d => d.DrawCircle(It.Is<Circle>(c => c.IsSelected)), Times.Once);
            mockDevice.Verify(d => d.DrawRectangle(It.Is<Rectangle>(r => !r.IsSelected)), Times.Once);
        }

        [Fact]
        public void ShapeCollection_WithDifferentColors()
        {
            var mockDevice = new Mock<IDevice>();
            var shapes = new List<Shape>
            {
                new Circle { Radius = 10, Color = Color.Red },
                new Circle { Radius = 20, Color = Color.Blue },
                new Rectangle { Width = 30, Height = 40, Color = Color.Green },
                new Triangle { Base = 50, Heigth = 60, Color = Color.Yellow }
            };

            var colors = new HashSet<Color>();
            mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
                     .Callback<Circle>(c => colors.Add(c.Color));
            mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
                     .Callback<Rectangle>(r => colors.Add(r.Color));
            mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>()))
                     .Callback<Triangle>(t => colors.Add(t.Color));

            foreach (var shape in shapes)
            {
                shape.Draw(mockDevice.Object);
            }

            Assert.Equal(4, colors.Count);
            Assert.Contains(Color.Red, colors);
            Assert.Contains(Color.Blue, colors);
            Assert.Contains(Color.Green, colors);
            Assert.Contains(Color.Yellow, colors);
        }

        [Fact]
        public void ShapeTransformationScenario()
        {
            var circle = new Circle
            {
                Radius = 50,
                Location = new Position { X = 100, Y = 100 },
                Color = Color.Black,
                LineWidth = 5
            };

            // Simulate transformation
            circle.Location = new Position { X = 200, Y = 200 };
            circle.Radius = 75;
            circle.Color = Color.Purple;

            Assert.Equal(200, circle.Location.X);
            Assert.Equal(200, circle.Location.Y);
            Assert.Equal(75, circle.Radius);
            Assert.Equal(Color.Purple, circle.Color);
        }

        [Fact]
        public void BatchDrawing_Performance()
        {
            var mockDevice = new Mock<IDevice>();
            var shapes = new List<Shape>();

            // Create many shapes
            for (int i = 0; i < 1000; i++)
            {
                shapes.Add(new Circle { Radius = i % 100 });
                shapes.Add(new Rectangle { Width = i % 50, Height = i % 75 });
                shapes.Add(new Triangle { Base = i % 60, Heigth = i % 80, Angle = i % 360 });
            }

            // Draw all shapes
            foreach (var shape in shapes)
            {
                shape.Draw(mockDevice.Object);
            }

            // Verify correct number of calls
            mockDevice.Verify(d => d.DrawCircle(It.IsAny<Circle>()), Times.Exactly(1000));
            mockDevice.Verify(d => d.DrawRectangle(It.IsAny<Rectangle>()), Times.Exactly(1000));
            mockDevice.Verify(d => d.DrawTriangle(It.IsAny<Triangle>()), Times.Exactly(1000));
        }
    }
}