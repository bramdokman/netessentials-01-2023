using Xunit;
using Shapes;

namespace Shapes.Tests
{
    public class PositionTests
    {
        [Fact]
        public void Position_DefaultValuesAreZero()
        {
            var position = new Position();

            Assert.Equal(0, position.X);
            Assert.Equal(0, position.Y);
        }

        [Fact]
        public void Position_CanSetX()
        {
            var position = new Position();

            position.X = 100;

            Assert.Equal(100, position.X);
            Assert.Equal(0, position.Y);
        }

        [Fact]
        public void Position_CanSetY()
        {
            var position = new Position();

            position.Y = 200;

            Assert.Equal(0, position.X);
            Assert.Equal(200, position.Y);
        }

        [Fact]
        public void Position_CanSetBothCoordinates()
        {
            var position = new Position
            {
                X = 50,
                Y = 75
            };

            Assert.Equal(50, position.X);
            Assert.Equal(75, position.Y);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(100, 200)]
        [InlineData(-100, -200)]
        [InlineData(int.MaxValue, int.MaxValue)]
        [InlineData(int.MinValue, int.MinValue)]
        public void Position_AcceptsVariousCoordinates(int x, int y)
        {
            var position = new Position
            {
                X = x,
                Y = y
            };

            Assert.Equal(x, position.X);
            Assert.Equal(y, position.Y);
        }

        [Fact]
        public void Position_IsValueType()
        {
            var position = new Position();

            Assert.IsType<Position>(position);
            Assert.True(position.GetType().IsValueType);
        }

        [Fact]
        public void Position_ValueSemantics()
        {
            var position1 = new Position { X = 10, Y = 20 };
            var position2 = position1;

            position2.X = 30;

            Assert.Equal(10, position1.X);
            Assert.Equal(30, position2.X);
            Assert.Equal(20, position1.Y);
            Assert.Equal(20, position2.Y);
        }

        [Fact]
        public void Position_Equality()
        {
            var position1 = new Position { X = 10, Y = 20 };
            var position2 = new Position { X = 10, Y = 20 };
            var position3 = new Position { X = 15, Y = 25 };

            Assert.Equal(position1, position2);
            Assert.NotEqual(position1, position3);
        }
    }
}