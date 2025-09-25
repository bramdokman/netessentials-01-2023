using System.Drawing;
using Xunit;
using Shapes;

namespace Shapes.Tests
{
    public class ShapeTests
    {
        [Fact]
        public void Shape_DefaultValues_AreCorrect()
        {
            var shape = new Shape();

            Assert.Equal(Color.Black, shape.Color);
            Assert.Equal(5, shape.LineWidth);
            Assert.False(shape.IsSelected);
            Assert.Null(shape.Location);
        }

        [Fact]
        public void Shape_CanSetLocation()
        {
            var shape = new Shape();
            var position = new Position { X = 10, Y = 20 };

            shape.Location = position;

            Assert.Equal(position, shape.Location);
            Assert.Equal(10, shape.Location.X);
            Assert.Equal(20, shape.Location.Y);
        }

        [Fact]
        public void Shape_CanSetColor()
        {
            var shape = new Shape();

            shape.Color = Color.Red;

            Assert.Equal(Color.Red, shape.Color);
        }

        [Fact]
        public void Shape_CanSetLineWidth()
        {
            var shape = new Shape();

            shape.LineWidth = 10;

            Assert.Equal(10, shape.LineWidth);
        }

        [Fact]
        public void Shape_CanSetIsSelected()
        {
            var shape = new Shape();

            shape.IsSelected = true;

            Assert.True(shape.IsSelected);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(100)]
        [InlineData(int.MaxValue)]
        public void Shape_CanSetVariousLineWidths(int width)
        {
            var shape = new Shape();

            shape.LineWidth = width;

            Assert.Equal(width, shape.LineWidth);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-100)]
        [InlineData(int.MinValue)]
        public void Shape_AcceptsNegativeLineWidths(int width)
        {
            var shape = new Shape();

            shape.LineWidth = width;

            Assert.Equal(width, shape.LineWidth);
        }
    }
}