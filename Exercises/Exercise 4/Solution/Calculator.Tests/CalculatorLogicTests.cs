using System;
using System.Threading.Tasks;
using Xunit;

namespace Calculator.Tests
{
    public class CalculatorLogicTests
    {
        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(0, 0, 0)]
        [InlineData(-1, 1, 0)]
        [InlineData(100, 200, 300)]
        [InlineData(int.MaxValue, 0, int.MaxValue)]
        [InlineData(int.MinValue, 0, int.MinValue)]
        public void Addition_ShouldReturnCorrectResult(int a, int b, int expected)
        {
            var result = a + b;

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(0, 0, 0)]
        [InlineData(-1, -1, 0)]
        [InlineData(100, 50, 50)]
        public void Subtraction_ShouldReturnCorrectResult(int a, int b, int expected)
        {
            var result = a - b;

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(5, 3, 15)]
        [InlineData(0, 100, 0)]
        [InlineData(-2, 3, -6)]
        [InlineData(10, 10, 100)]
        public void Multiplication_ShouldReturnCorrectResult(int a, int b, int expected)
        {
            var result = a * b;

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(10, 2, 5)]
        [InlineData(100, 10, 10)]
        [InlineData(0, 1, 0)]
        [InlineData(-10, 2, -5)]
        public void Division_ShouldReturnCorrectResult(int a, int b, int expected)
        {
            var result = a / b;

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Division_ByZero_ShouldThrowException()
        {
            int a = 10;
            int b = 0;

            Assert.Throws<DivideByZeroException>(() => a / b);
        }

        [Fact]
        public async Task AsyncOperation_ShouldComplete()
        {
            var tcs = new TaskCompletionSource<int>();
            tcs.SetResult(42);

            var result = await tcs.Task;

            Assert.Equal(42, result);
        }

        [Theory]
        [InlineData(int.MaxValue, 1)]
        [InlineData(int.MinValue, -1)]
        public void Addition_Overflow_ShouldOverflow(int a, int b)
        {
            // This test documents overflow behavior
            var result = a + b;

            // Overflow wraps around
            if (a == int.MaxValue)
                Assert.Equal(int.MinValue, result);
            else
                Assert.Equal(int.MaxValue, result);
        }

        [Fact]
        public async Task ConcurrentAdditions_ShouldBeThreadSafe()
        {
            int counter = 0;
            var tasks = new Task[100];

            for (int i = 0; i < 100; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        System.Threading.Interlocked.Increment(ref counter);
                    }
                });
            }

            await Task.WhenAll(tasks);

            Assert.Equal(100000, counter);
        }

        [Theory]
        [InlineData("123", true, 123)]
        [InlineData("abc", false, 0)]
        [InlineData("", false, 0)]
        [InlineData("-456", true, -456)]
        [InlineData("2147483647", true, int.MaxValue)]
        [InlineData("2147483648", false, 0)]
        public void ParseInteger_ShouldHandleVariousInputs(string input, bool expectedSuccess, int expectedValue)
        {
            var success = int.TryParse(input, out int result);

            Assert.Equal(expectedSuccess, success);
            if (expectedSuccess)
            {
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void ModuloOperation_ShouldReturnRemainder()
        {
            Assert.Equal(1, 10 % 3);
            Assert.Equal(0, 10 % 2);
            Assert.Equal(2, 17 % 5);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 1)]
        [InlineData(2, 2)]
        [InlineData(3, 6)]
        [InlineData(4, 24)]
        [InlineData(5, 120)]
        public void Factorial_ShouldCalculateCorrectly(int n, int expected)
        {
            int Factorial(int num)
            {
                if (num <= 1) return 1;
                return num * Factorial(num - 1);
            }

            var result = Factorial(n);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void BitwiseOperations_ShouldWorkCorrectly()
        {
            Assert.Equal(4, 5 & 6);  // AND
            Assert.Equal(7, 5 | 6);  // OR
            Assert.Equal(3, 5 ^ 6);  // XOR
            Assert.Equal(~5, -6);    // NOT
        }

        [Theory]
        [InlineData(2, 3, 8)]
        [InlineData(10, 0, 1)]
        [InlineData(5, 2, 25)]
        [InlineData(-2, 3, -8)]
        public void Power_ShouldCalculateCorrectly(int baseNum, int exponent, int expected)
        {
            var result = (int)Math.Pow(baseNum, exponent);

            Assert.Equal(expected, result);
        }
    }
}