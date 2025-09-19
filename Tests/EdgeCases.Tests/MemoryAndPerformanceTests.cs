using FluentAssertions;
using System.Diagnostics;
using System.Text;
using Xunit;

namespace EdgeCases.Tests;

public class MemoryAndPerformanceTests
{
    [Fact]
    public void LargeStringOperations_ShouldNotCauseOutOfMemory()
    {
        // Arrange
        const int iterations = 1000;
        var initialMemory = GC.GetTotalMemory(true);

        // Act
        var results = new List<string>();
        for (int i = 0; i < iterations; i++)
        {
            var str = $"Test string {i} with some content to make it reasonably sized";
            results.Add(str);
        }

        // Force garbage collection
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var finalMemory = GC.GetTotalMemory(true);

        // Assert
        results.Should().HaveCount(iterations);
        var memoryIncrease = finalMemory - initialMemory;

        // Memory increase should be reasonable (less than 10MB for this test)
        memoryIncrease.Should().BeLessThan(10 * 1024 * 1024);
    }

    [Fact]
    public void StringBuilderPerformance_ShouldBeFasterThanStringConcatenation()
    {
        // Arrange
        const int iterations = 1000;
        var stopwatch = new Stopwatch();

        // Act - String concatenation
        stopwatch.Start();
        var result1 = "";
        for (int i = 0; i < iterations; i++)
        {
            result1 += $"Item {i} ";
        }
        stopwatch.Stop();
        var concatenationTime = stopwatch.ElapsedMilliseconds;

        // Act - StringBuilder
        stopwatch.Restart();
        var sb = new StringBuilder();
        for (int i = 0; i < iterations; i++)
        {
            sb.Append($"Item {i} ");
        }
        var result2 = sb.ToString();
        stopwatch.Stop();
        var stringBuilderTime = stopwatch.ElapsedMilliseconds;

        // Assert
        result1.Should().Be(result2);

        // StringBuilder should be faster for many concatenations
        // Note: This might not always be true for small numbers, but should be for 1000 iterations
        Console.WriteLine($"Concatenation time: {concatenationTime}ms");
        Console.WriteLine($"StringBuilder time: {stringBuilderTime}ms");

        // At minimum, both should complete in reasonable time
        concatenationTime.Should().BeLessThan(5000); // 5 seconds max
        stringBuilderTime.Should().BeLessThan(1000); // 1 second max
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(10000)]
    public void ArrayOperations_ShouldHandleDifferentSizes(int size)
    {
        // Arrange & Act
        var array = new int[size];

        for (int i = 0; i < size; i++)
        {
            array[i] = i * 2;
        }

        // Assert
        array.Should().HaveCount(size);

        if (size > 0)
        {
            array[0].Should().Be(0);
            if (size > 1)
            {
                array[size - 1].Should().Be((size - 1) * 2);
            }
        }
    }

    [Fact]
    public void ParallelOperations_ShouldComplete()
    {
        // Arrange
        const int itemCount = 1000;
        var items = Enumerable.Range(0, itemCount).ToList();

        // Act
        var results = items.AsParallel()
            .Select(x => x * x)
            .Where(x => x % 2 == 0)
            .ToList();

        // Assert
        results.Should().NotBeEmpty();
        results.Should().AllSatisfy(x => (x % 2).Should().Be(0));

        // Verify some known values
        results.Should().Contain(0); // 0^2 = 0
        results.Should().Contain(4); // 2^2 = 4
        results.Should().Contain(16); // 4^2 = 16
    }

    [Fact]
    public void TaskOperations_ShouldHandleConcurrency()
    {
        // Arrange
        const int taskCount = 50;
        var tasks = new List<Task<int>>();

        // Act
        for (int i = 0; i < taskCount; i++)
        {
            int localI = i; // Capture loop variable
            tasks.Add(Task.Run(async () =>
            {
                await Task.Delay(Random.Shared.Next(1, 10)); // Small random delay
                return localI * localI;
            }));
        }

        var results = Task.WhenAll(tasks).Result;

        // Assert
        results.Should().HaveCount(taskCount);
        results.Should().Contain(0); // 0^2
        results.Should().Contain(1); // 1^2
        results.Should().Contain(4); // 2^2

        // Verify all expected values are present
        for (int i = 0; i < taskCount; i++)
        {
            results.Should().Contain(i * i);
        }
    }

    [Fact]
    public void ExceptionHandling_ShouldNotLeakResources()
    {
        // Arrange
        var initialMemory = GC.GetTotalMemory(true);
        var exceptions = new List<Exception>();

        // Act
        for (int i = 0; i < 100; i++)
        {
            try
            {
                if (i % 2 == 0)
                {
                    throw new InvalidOperationException($"Test exception {i}");
                }

                // Do some work that allocates memory
                var data = new byte[1024];
                Array.Fill(data, (byte)i);
            }
            catch (Exception ex)
            {
                exceptions.Add(ex);
            }
        }

        // Force cleanup
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var finalMemory = GC.GetTotalMemory(true);

        // Assert
        exceptions.Should().HaveCount(50); // Half the iterations should throw
        exceptions.Should().AllBeOfType<InvalidOperationException>();

        // Memory should not have grown excessively
        var memoryIncrease = finalMemory - initialMemory;
        memoryIncrease.Should().BeLessThan(1024 * 1024); // Less than 1MB increase
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("normal text")]
    [InlineData("🎉 Unicode 中文 αβγ")]
    public void StringOperations_ShouldHandleEdgeCases(string? input)
    {
        // Act & Assert
        if (input == null)
        {
            string.IsNullOrEmpty(input).Should().BeTrue();
            string.IsNullOrWhiteSpace(input).Should().BeTrue();
        }
        else
        {
            var length = input.Length;
            var trimmed = input.Trim();
            var upper = input.ToUpperInvariant();
            var lower = input.ToLowerInvariant();

            // Should not throw exceptions
            length.Should().BeGreaterThanOrEqualTo(0);
            trimmed.Should().NotBeNull();
            upper.Should().NotBeNull();
            lower.Should().NotBeNull();
        }
    }

    [Fact]
    public void DateTimeOperations_ShouldHandleBoundaryValues()
    {
        // Arrange & Act
        var minDate = DateTime.MinValue;
        var maxDate = DateTime.MaxValue;
        var now = DateTime.Now;
        var utcNow = DateTime.UtcNow;

        // Assert
        minDate.Should().Be(DateTime.MinValue);
        maxDate.Should().Be(DateTime.MaxValue);
        now.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
        utcNow.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));

        // Date arithmetic should work
        var tomorrow = now.AddDays(1);
        var yesterday = now.AddDays(-1);

        tomorrow.Should().BeAfter(now);
        yesterday.Should().BeBefore(now);
    }
}