using System.Drawing;
using Xunit;
using Moq;
using Shapes;

namespace Shapes.Tests
{
    public class CircleTests
    {
        [Fact]
        public void Circle_InheritsFromShape()
        {
            var circle = new Circle();

            Assert.IsAssignableFrom<Shape>(circle);
        }

        [Fact]
        public void Circle_DefaultRadiusIsZero()
        {
            var circle = new Circle();

            Assert.Equal(0, circle.Radius);
        }

        [Fact]
        public void Circle_CanSetRadius()
        {
            var circle = new Circle();

            circle.Radius = 50;

            Assert.Equal(50, circle.Radius);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(100)]
        [InlineData(int.MaxValue)]
        public void Circle_CanSetVariousRadii(int radius)
        {
            var circle = new Circle();

            circle.Radius = radius;

            Assert.Equal(radius, circle.Radius);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-100)]
        [InlineData(int.MinValue)]
        public void Circle_AcceptsNegativeRadii(int radius)
        {
            var circle = new Circle();

            circle.Radius = radius;

            Assert.Equal(radius, circle.Radius);
        }

        [Fact]
        public void Circle_Draw_CallsDeviceDrawCircle()
        {
            var circle = new Circle { Radius = 25 };
            var mockDevice = new Mock<IDevice>();

            circle.Draw(mockDevice.Object);

            mockDevice.Verify(d => d.DrawCircle(circle), Times.Once);
        }

        [Fact]
        public void Circle_Draw_PassesCorrectCircleToDevice()
        {
            var circle = new Circle
            {
                Radius = 30,
                Color = Color.Blue,
                LineWidth = 3,
                Location = new Position { X = 10, Y = 20 }
            };
            var mockDevice = new Mock<IDevice>();
            Circle passedCircle = null;
            mockDevice.Setup(d => d.DrawCircle(It.IsAny<Circle>()))
                      .Callback<Circle>(c => passedCircle = c);

            circle.Draw(mockDevice.Object);

            Assert.NotNull(passedCircle);
            Assert.Same(circle, passedCircle);
            Assert.Equal(30, passedCircle.Radius);
            Assert.Equal(Color.Blue, passedCircle.Color);
            Assert.Equal(3, passedCircle.LineWidth);
        }
    }
}