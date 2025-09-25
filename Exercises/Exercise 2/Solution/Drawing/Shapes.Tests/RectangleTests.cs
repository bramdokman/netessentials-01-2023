using System.Drawing;
using Xunit;
using Moq;
using Shapes;

namespace Shapes.Tests
{
    public class RectangleTests
    {
        [Fact]
        public void Rectangle_InheritsFromShape()
        {
            var rectangle = new Rectangle();

            Assert.IsAssignableFrom<Shape>(rectangle);
        }

        [Fact]
        public void Rectangle_DefaultDimensionsAreZero()
        {
            var rectangle = new Rectangle();

            Assert.Equal(0, rectangle.Width);
            Assert.Equal(0, rectangle.Height);
        }

        [Fact]
        public void Rectangle_CanSetWidth()
        {
            var rectangle = new Rectangle();

            rectangle.Width = 100;

            Assert.Equal(100, rectangle.Width);
        }

        [Fact]
        public void Rectangle_CanSetHeight()
        {
            var rectangle = new Rectangle();

            rectangle.Height = 50;

            Assert.Equal(50, rectangle.Height);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(10, 20)]
        [InlineData(100, 200)]
        [InlineData(int.MaxValue, int.MaxValue)]
        public void Rectangle_CanSetVariousDimensions(int width, int height)
        {
            var rectangle = new Rectangle();

            rectangle.Width = width;
            rectangle.Height = height;

            Assert.Equal(width, rectangle.Width);
            Assert.Equal(height, rectangle.Height);
        }

        [Theory]
        [InlineData(-1, -1)]
        [InlineData(-100, -200)]
        [InlineData(int.MinValue, int.MinValue)]
        public void Rectangle_AcceptsNegativeDimensions(int width, int height)
        {
            var rectangle = new Rectangle();

            rectangle.Width = width;
            rectangle.Height = height;

            Assert.Equal(width, rectangle.Width);
            Assert.Equal(height, rectangle.Height);
        }

        [Fact]
        public void Rectangle_Draw_CallsDeviceDrawRectangle()
        {
            var rectangle = new Rectangle { Width = 100, Height = 50 };
            var mockDevice = new Mock<IDevice>();

            rectangle.Draw(mockDevice.Object);

            mockDevice.Verify(d => d.DrawRectangle(rectangle), Times.Once);
        }

        [Fact]
        public void Rectangle_Draw_PassesCorrectRectangleToDevice()
        {
            var rectangle = new Rectangle
            {
                Width = 80,
                Height = 40,
                Color = Color.Green,
                LineWidth = 2,
                Location = new Position { X = 15, Y = 25 }
            };
            var mockDevice = new Mock<IDevice>();
            Rectangle passedRectangle = null;
            mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
                      .Callback<Rectangle>(r => passedRectangle = r);

            rectangle.Draw(mockDevice.Object);

            Assert.NotNull(passedRectangle);
            Assert.Same(rectangle, passedRectangle);
            Assert.Equal(80, passedRectangle.Width);
            Assert.Equal(40, passedRectangle.Height);
            Assert.Equal(Color.Green, passedRectangle.Color);
            Assert.Equal(2, passedRectangle.LineWidth);
        }

        [Fact]
        public void Rectangle_SquareConfiguration()
        {
            var rectangle = new Rectangle
            {
                Width = 50,
                Height = 50
            };

            Assert.Equal(rectangle.Width, rectangle.Height);
        }
    }
}