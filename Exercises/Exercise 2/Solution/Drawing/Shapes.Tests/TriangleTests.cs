using System.Drawing;
using Xunit;
using Moq;
using Shapes;

namespace Shapes.Tests
{
    public class TriangleTests
    {
        [Fact]
        public void Triangle_InheritsFromShape()
        {
            var triangle = new Triangle();

            Assert.IsAssignableFrom<Shape>(triangle);
        }

        [Fact]
        public void Triangle_DefaultValuesAreZero()
        {
            var triangle = new Triangle();

            Assert.Equal(0, triangle.Base);
            Assert.Equal(0, triangle.Heigth);
            Assert.Equal(0, triangle.Angle);
        }

        [Fact]
        public void Triangle_CanSetBase()
        {
            var triangle = new Triangle();

            triangle.Base = 100;

            Assert.Equal(100, triangle.Base);
        }

        [Fact]
        public void Triangle_CanSetHeight()
        {
            var triangle = new Triangle();

            triangle.Heigth = 75;

            Assert.Equal(75, triangle.Heigth);
        }

        [Fact]
        public void Triangle_CanSetAngle()
        {
            var triangle = new Triangle();

            triangle.Angle = 45;

            Assert.Equal(45, triangle.Angle);
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(10, 20, 30)]
        [InlineData(100, 150, 90)]
        [InlineData(int.MaxValue, int.MaxValue, 360)]
        public void Triangle_CanSetVariousValues(int baseValue, int height, int angle)
        {
            var triangle = new Triangle();

            triangle.Base = baseValue;
            triangle.Heigth = height;
            triangle.Angle = angle;

            Assert.Equal(baseValue, triangle.Base);
            Assert.Equal(height, triangle.Heigth);
            Assert.Equal(angle, triangle.Angle);
        }

        [Theory]
        [InlineData(-10, -20, -30)]
        [InlineData(int.MinValue, int.MinValue, -180)]
        public void Triangle_AcceptsNegativeValues(int baseValue, int height, int angle)
        {
            var triangle = new Triangle();

            triangle.Base = baseValue;
            triangle.Heigth = height;
            triangle.Angle = angle;

            Assert.Equal(baseValue, triangle.Base);
            Assert.Equal(height, triangle.Heigth);
            Assert.Equal(angle, triangle.Angle);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(90)]
        [InlineData(180)]
        [InlineData(270)]
        [InlineData(360)]
        [InlineData(720)]
        public void Triangle_CanSetVariousAngles(int angle)
        {
            var triangle = new Triangle();

            triangle.Angle = angle;

            Assert.Equal(angle, triangle.Angle);
        }

        [Fact]
        public void Triangle_Draw_CallsDeviceDrawTriangle()
        {
            var triangle = new Triangle { Base = 100, Heigth = 50, Angle = 45 };
            var mockDevice = new Mock<IDevice>();

            triangle.Draw(mockDevice.Object);

            mockDevice.Verify(d => d.DrawTriangle(triangle), Times.Once);
        }

        [Fact]
        public void Triangle_Draw_PassesCorrectTriangleToDevice()
        {
            var triangle = new Triangle
            {
                Base = 60,
                Heigth = 80,
                Angle = 90,
                Color = Color.Yellow,
                LineWidth = 4,
                Location = new Position { X = 30, Y = 40 }
            };
            var mockDevice = new Mock<IDevice>();
            Triangle passedTriangle = null;
            mockDevice.Setup(d => d.DrawTriangle(It.IsAny<Triangle>()))
                      .Callback<Triangle>(t => passedTriangle = t);

            triangle.Draw(mockDevice.Object);

            Assert.NotNull(passedTriangle);
            Assert.Same(triangle, passedTriangle);
            Assert.Equal(60, passedTriangle.Base);
            Assert.Equal(80, passedTriangle.Heigth);
            Assert.Equal(90, passedTriangle.Angle);
            Assert.Equal(Color.Yellow, passedTriangle.Color);
            Assert.Equal(4, passedTriangle.LineWidth);
        }

        [Fact]
        public void Triangle_EquilateralConfiguration()
        {
            var triangle = new Triangle
            {
                Base = 50,
                Heigth = 43,  // Approximately sqrt(3)/2 * base
                Angle = 60
            };

            Assert.Equal(50, triangle.Base);
            Assert.Equal(60, triangle.Angle);
        }
    }
}