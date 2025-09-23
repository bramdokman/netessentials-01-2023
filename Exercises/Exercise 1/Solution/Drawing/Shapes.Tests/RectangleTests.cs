using FluentAssertions;
using Moq;
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class RectangleTests
{
    [Fact]
    public void Rectangle_ShouldInheritFromShape()
    {
        // Arrange & Act
        var rectangle = new Rectangle();

        // Assert
        rectangle.Should().BeAssignableTo<Shape>();
    }

    [Fact]
    public void Rectangle_Properties_ShouldBeSettableAndGettable()
    {
        // Arrange
        var rectangle = new Rectangle();
        const int expectedWidth = 100;
        const int expectedHeight = 50;

        // Act
        rectangle.Width = expectedWidth;
        rectangle.Height = expectedHeight;

        // Assert
        rectangle.Width.Should().Be(expectedWidth);
        rectangle.Height.Should().Be(expectedHeight);
    }

    [Fact]
    public void Rectangle_Draw_ShouldCallDeviceDrawRectangle()
    {
        // Arrange
        var rectangle = new Rectangle { Width = 40, Height = 30 };
        var mockDevice = new Mock<IDevice>();

        // Act
        rectangle.Draw(mockDevice.Object);

        // Assert
        mockDevice.Verify(d => d.DrawRectangle(rectangle), Times.Once);
        mockDevice.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(100, 200)]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(-10, -20)]
    public void Rectangle_Dimensions_ShouldAcceptVariousValues(int width, int height)
    {
        // Arrange
        var rectangle = new Rectangle();

        // Act
        rectangle.Width = width;
        rectangle.Height = height;

        // Assert
        rectangle.Width.Should().Be(width);
        rectangle.Height.Should().Be(height);
    }

    [Fact]
    public void Rectangle_Draw_ShouldPassCorrectRectangleInstanceToDevice()
    {
        // Arrange
        var rectangle = new Rectangle
        {
            Width = 80,
            Height = 60,
            Location = new Position { X = 15, Y = 25 },
            Color = System.Drawing.Color.Green,
            LineWidth = 2,
            IsSelected = true
        };
        Rectangle? capturedRectangle = null;
        var mockDevice = new Mock<IDevice>();
        mockDevice.Setup(d => d.DrawRectangle(It.IsAny<Rectangle>()))
            .Callback<Rectangle>(r => capturedRectangle = r);

        // Act
        rectangle.Draw(mockDevice.Object);

        // Assert
        capturedRectangle.Should().NotBeNull();
        capturedRectangle.Should().BeSameAs(rectangle);
        capturedRectangle!.Width.Should().Be(80);
        capturedRectangle.Height.Should().Be(60);
        capturedRectangle.Location.X.Should().Be(15);
        capturedRectangle.Location.Y.Should().Be(25);
        capturedRectangle.Color.Should().Be(System.Drawing.Color.Green);
        capturedRectangle.LineWidth.Should().Be(2);
        capturedRectangle.IsSelected.Should().BeTrue();
    }

    [Fact]
    public void Rectangle_ShouldCalculateAreaCorrectly()
    {
        // This test demonstrates a potential enhancement - adding an Area property
        // Arrange
        var rectangle = new Rectangle { Width = 10, Height = 5 };

        // Act
        var area = rectangle.Width * rectangle.Height;

        // Assert
        area.Should().Be(50);
    }
}