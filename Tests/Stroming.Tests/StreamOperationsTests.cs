using FluentAssertions;
using System.IO.Compression;
using System.Text;
using Xunit;

namespace Stroming.Tests;

public class StreamOperationsTests : IDisposable
{
    private readonly List<string> _testFiles = new();

    public void Dispose()
    {
        // Clean up test files
        foreach (var file in _testFiles)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }
        }
    }

    private string CreateTestFile(string fileName)
    {
        _testFiles.Add(fileName);
        return fileName;
    }

    [Fact]
    public void FileWriteAndRead_ShouldWorkWithByteArrays()
    {
        // Arrange
        var testFile = CreateTestFile("test_byte_data.txt");
        var testData = "Hello World Test Data";
        var expectedBytes = Encoding.UTF8.GetBytes(testData);

        // Act - Write
        using (var writeStream = File.Create(testFile))
        {
            writeStream.Write(expectedBytes, 0, expectedBytes.Length);
            writeStream.Flush();
        }

        // Act - Read
        var readBytes = new List<byte>();
        using (var readStream = File.OpenRead(testFile))
        {
            byte[] buffer = new byte[4];
            int bytesRead;
            while ((bytesRead = readStream.Read(buffer, 0, buffer.Length)) > 0)
            {
                for (int i = 0; i < bytesRead; i++)
                {
                    readBytes.Add(buffer[i]);
                }
                Array.Clear(buffer);
            }
        }

        // Assert
        var resultText = Encoding.UTF8.GetString(readBytes.ToArray());
        resultText.Should().Be(testData);
    }

    [Fact]
    public void StreamReaderWriter_ShouldHandleTextData()
    {
        // Arrange
        var testFile = CreateTestFile("test_text_data.txt");
        var testData = new List<string>();
        for (int i = 0; i < 10; i++)
        {
            testData.Add($"Hello World {i}");
        }

        // Act - Write
        using (var writeStream = File.Create(testFile))
        using (var writer = new StreamWriter(writeStream))
        {
            foreach (var line in testData)
            {
                writer.WriteLine(line);
            }
            writer.Flush();
        }

        // Act - Read
        var readData = new List<string>();
        using (var readStream = File.OpenRead(testFile))
        using (var reader = new StreamReader(readStream))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                readData.Add(line);
            }
        }

        // Assert
        readData.Should().BeEquivalentTo(testData);
        readData.Should().HaveCount(10);
    }

    [Fact]
    public void GZipCompression_ShouldCompressAndDecompressData()
    {
        // Arrange
        var testFile = CreateTestFile("test_compressed.gz");
        var testData = new List<string>();
        for (int i = 0; i < 100; i++)
        {
            testData.Add($"Hello World Compression Test {i}");
        }

        // Act - Write (Compress)
        using (var fileStream = File.Create(testFile))
        using (var gzipStream = new GZipStream(fileStream, CompressionMode.Compress))
        using (var writer = new StreamWriter(gzipStream))
        {
            foreach (var line in testData)
            {
                writer.WriteLine(line);
            }
            writer.Flush();
        }

        // Act - Read (Decompress)
        var readData = new List<string>();
        using (var fileStream = File.OpenRead(testFile))
        using (var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress))
        using (var reader = new StreamReader(gzipStream))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                readData.Add(line);
            }
        }

        // Assert
        readData.Should().BeEquivalentTo(testData);
        readData.Should().HaveCount(100);

        // Verify compression actually happened
        var originalSize = testData.Sum(s => Encoding.UTF8.GetByteCount(s + Environment.NewLine));
        var compressedSize = new FileInfo(testFile).Length;
        compressedSize.Should().BeLessThan(originalSize, "Compression should reduce file size");
    }

    [Fact]
    public void FileStream_ShouldHandleEmptyFile()
    {
        // Arrange
        var testFile = CreateTestFile("test_empty.txt");

        // Act - Create empty file
        using (var stream = File.Create(testFile))
        {
            // Create empty file
        }

        // Act - Read empty file
        var content = new List<byte>();
        using (var stream = File.OpenRead(testFile))
        {
            byte[] buffer = new byte[4];
            int bytesRead;
            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                for (int i = 0; i < bytesRead; i++)
                {
                    content.Add(buffer[i]);
                }
            }
        }

        // Assert
        content.Should().BeEmpty();
        File.Exists(testFile).Should().BeTrue();
        new FileInfo(testFile).Length.Should().Be(0);
    }

    [Fact]
    public void StreamWriter_ShouldHandleLargeData()
    {
        // Arrange
        var testFile = CreateTestFile("test_large_data.txt");
        const int lineCount = 1000;

        // Act - Write large amount of data
        using (var stream = File.Create(testFile))
        using (var writer = new StreamWriter(stream))
        {
            for (int i = 0; i < lineCount; i++)
            {
                writer.WriteLine($"Large data test line {i} with some additional content to make it longer");
            }
            writer.Flush();
        }

        // Act - Read and count lines
        var lineCount2 = 0;
        using (var stream = File.OpenRead(testFile))
        using (var reader = new StreamReader(stream))
        {
            while (reader.ReadLine() != null)
            {
                lineCount2++;
            }
        }

        // Assert
        lineCount2.Should().Be(lineCount);
        new FileInfo(testFile).Length.Should().BeGreaterThan(0);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Single line")]
    [InlineData("Line 1\nLine 2\nLine 3")]
    [InlineData("Unicode test: åäö αβγ 中文")]
    public void TextRoundTrip_ShouldPreserveContent(string content)
    {
        // Arrange
        var testFile = CreateTestFile($"test_roundtrip_{Guid.NewGuid()}.txt");

        // Act - Write
        using (var stream = File.Create(testFile))
        using (var writer = new StreamWriter(stream))
        {
            writer.Write(content);
            writer.Flush();
        }

        // Act - Read
        string readContent;
        using (var stream = File.OpenRead(testFile))
        using (var reader = new StreamReader(stream))
        {
            readContent = reader.ReadToEnd();
        }

        // Assert
        readContent.Should().Be(content);
    }

    [Fact]
    public void BufferOperations_ShouldHandlePartialReads()
    {
        // Arrange
        var testFile = CreateTestFile("test_buffer.txt");
        var testData = "This is a test string for buffer operations that is longer than the buffer size";
        var bytes = Encoding.UTF8.GetBytes(testData);

        // Act - Write
        using (var stream = File.Create(testFile))
        {
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush();
        }

        // Act - Read with small buffer
        var readBytes = new List<byte>();
        using (var stream = File.OpenRead(testFile))
        {
            byte[] buffer = new byte[4]; // Small buffer to force multiple reads
            int bytesRead;
            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                for (int i = 0; i < bytesRead; i++)
                {
                    readBytes.Add(buffer[i]);
                }
                Array.Clear(buffer); // Clear buffer like in original code
            }
        }

        // Assert
        var result = Encoding.UTF8.GetString(readBytes.ToArray());
        result.Should().Be(testData);
    }

    [Fact]
    public void StreamOperations_ShouldHandleExceptions()
    {
        // Arrange
        var nonExistentFile = "this_file_does_not_exist.txt";

        // Act & Assert
        var act = () => File.OpenRead(nonExistentFile);
        act.Should().Throw<FileNotFoundException>();
    }
}