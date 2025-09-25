using System;
using System.Drawing;
using Xunit;
using Moq;
using Shapes;

namespace Shapes.Tests
{
    public class EdgeCaseTests
    {
        [Fact]
        public void Shape_WithNullDevice_ShouldNotThrow()
        {
            var shape = new Shape();

            var exception = Record.Exception(() => shape.Draw(null));

            Assert.Null(exception);
        }

        [Fact]
        public void Circle_WithNullDevice_ShouldThrowNullReferenceException()
        {
            var circle = new Circle { Radius = 50 };

            Assert.Throws<NullReferenceException>(() => circle.Draw(null));
        }

        [Fact]
        public void Rectangle_WithNullDevice_ShouldThrowNullReferenceException()
        {
            var rectangle = new Rectangle { Width = 100, Height = 50 };

            Assert.Throws<NullReferenceException>(() => rectangle.Draw(null));
        }

        [Fact]
        public void Triangle_WithNullDevice_ShouldThrowNullReferenceException()
        {
            var triangle = new Triangle { Base = 60, Heigth = 40, Angle = 45 };

            Assert.Throws<NullReferenceException>(() => triangle.Draw(null));
        }

        [Theory]
        [InlineData(int.MaxValue)]
        [InlineData(int.MinValue)]
        public void Circle_WithExtremeRadius_DrawsCorrectly(int radius)
        {
            var circle = new Circle { Radius = radius };
            var mockDevice = new Mock<IDevice>();

            circle.Draw(mockDevice.Object);

            mockDevice.Verify(d => d.DrawCircle(It.Is<Circle>(c => c.Radius == radius)), Times.Once);
        }

        [Theory]
        [InlineData(int.MaxValue, int.MaxValue)]
        [InlineData(int.MinValue, int.MinValue)]
        [InlineData(int.MaxValue, int.MinValue)]
        public void Rectangle_WithExtremeDimensions_DrawsCorrectly(int width, int height)
        {
            var rectangle = new Rectangle { Width = width, Height = height };
            var mockDevice = new Mock<IDevice>();

            rectangle.Draw(mockDevice.Object);

            mockDevice.Verify(d => d.DrawRectangle(It.Is<Rectangle>(r =>
                r.Width == width && r.Height == height)), Times.Once);
        }

        [Theory]
        [InlineData(int.MaxValue, int.MaxValue, int.MaxValue)]
        [InlineData(int.MinValue, int.MinValue, int.MinValue)]
        public void Triangle_WithExtremeValues_DrawsCorrectly(int baseValue, int height, int angle)
        {
            var triangle = new Triangle { Base = baseValue, Heigth = height, Angle = angle };
            var mockDevice = new Mock<IDevice>();

            triangle.Draw(mockDevice.Object);

            mockDevice.Verify(d => d.DrawTriangle(It.Is<Triangle>(t =>
                t.Base == baseValue && t.Heigth == height && t.Angle == angle)), Times.Once);
        }

        [Fact]
        public void Position_WithExtremeCoordinates()
        {
            var positions = new[]
            {
                new Position { X = int.MaxValue, Y = int.MaxValue },
                new Position { X = int.MinValue, Y = int.MinValue },
                new Position { X = int.MaxValue, Y = int.MinValue },
                new Position { X = int.MinValue, Y = int.MaxValue }
            };

            foreach (var position in positions)
            {
                var shape = new Circle
                {
                    Location = position,
                    Radius = 50
                };

                Assert.Equal(position.X, shape.Location.X);
                Assert.Equal(position.Y, shape.Location.Y);
            }
        }

        [Fact]
        public void Shape_WithZeroDimensions()
        {
            var mockDevice = new Mock<IDevice>();
            var circle = new Circle { Radius = 0 };
            var rectangle = new Rectangle { Width = 0, Height = 0 };
            var triangle = new Triangle { Base = 0, Heigth = 0, Angle = 0 };

            circle.Draw(mockDevice.Object);
            rectangle.Draw(mockDevice.Object);
            triangle.Draw(mockDevice.Object);

            mockDevice.Verify(d => d.DrawCircle(It.Is<Circle>(c => c.Radius == 0)), Times.Once);
            mockDevice.Verify(d => d.DrawRectangle(It.Is<Rectangle>(r => r.Width == 0 && r.Height == 0)), Times.Once);
            mockDevice.Verify(d => d.DrawTriangle(It.Is<Triangle>(t => t.Base == 0 && t.Heigth == 0)), Times.Once);
        }

        [Fact]
        public void Shape_WithNegativeLineWidth()
        {
            var shapes = new Shape[]
            {
                new Circle { Radius = 50, LineWidth = -5 },
                new Rectangle { Width = 100, Height = 50, LineWidth = -10 },
                new Triangle { Base = 60, Heigth = 40, LineWidth = -1 }
            };

            foreach (var shape in shapes)
            {
                Assert.True(shape.LineWidth < 0);
            }
        }

        [Fact]
        public void DeviceThrowsException_DuringDraw()
        {
            var mockDevice = new Mock<IDevice>();
            mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
                      .Throws(new InvalidOperationException("Device error"));

            var circle = new Circle { Radius = 50 };

            Assert.Throws<InvalidOperationException>(() => circle.Draw(mockDevice.Object));
        }

        [Fact]
        public void MultipleShapes_SameLocation()
        {
            var location = new Position { X = 100, Y = 100 };
            var shapes = new Shape[]
            {
                new Circle { Radius = 50, Location = location },
                new Rectangle { Width = 100, Height = 50, Location = location },
                new Triangle { Base = 60, Heigth = 40, Location = location }
            };

            foreach (var shape in shapes)
            {
                Assert.Equal(location.X, shape.Location.X);
                Assert.Equal(location.Y, shape.Location.Y);
            }
        }

        [Fact]
        public void Shape_RapidPropertyChanges()
        {
            var circle = new Circle();
            var random = new Random(42);

            for (int i = 0; i < 1000; i++)
            {
                var newRadius = random.Next(int.MinValue, int.MaxValue);
                circle.Radius = newRadius;
                Assert.Equal(newRadius, circle.Radius);
            }
        }
    }
}