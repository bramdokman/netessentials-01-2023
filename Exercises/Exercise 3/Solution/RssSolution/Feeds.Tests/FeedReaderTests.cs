using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Moq.Protected;
using Feeds;

namespace Feeds.Tests
{
    public class FeedReaderTests
    {
        [Fact]
        public void FeedReader_ConstructorSetsProperties()
        {
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockStrategy = new Mock<IProcessStreamStrategy>();

            var feedReader = new FeedReader(mockHttpClientFactory.Object, mockStrategy.Object);

            Assert.NotNull(feedReader);
        }

        [Fact]
        public void FeedReader_Read_CallsHttpClientFactory()
        {
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockStrategy = new Mock<IProcessStreamStrategy>();
            var mockHttpClient = new Mock<HttpClient>();

            mockHttpClientFactory.Setup(f => f.CreateClient("nu"))
                                .Returns(mockHttpClient.Object);

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("<rss></rss>")
            };
            mockHttpClient.Setup(c => c.GetAsync("rss"))
                         .ReturnsAsync(response);

            mockStrategy.Setup(s => s.Process(It.IsAny<Stream>()))
                       .Returns(new List<Item>());

            var feedReader = new FeedReader(mockHttpClientFactory.Object, mockStrategy.Object);

            var result = feedReader.Read();

            mockHttpClientFactory.Verify(f => f.CreateClient("nu"), Times.Once);
        }

        [Fact]
        public void FeedReader_Read_WithSuccessfulResponse_CallsStrategy()
        {
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockStrategy = new Mock<IProcessStreamStrategy>();

            var handlerMock = new Mock<HttpMessageHandler>();
            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("<rss></rss>")
            };

            handlerMock.Protected()
                      .Setup<Task<HttpResponseMessage>>(
                          "SendAsync",
                          ItExpr.IsAny<HttpRequestMessage>(),
                          ItExpr.IsAny<CancellationToken>())
                      .ReturnsAsync(response);

            var httpClient = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri("http://test.com/")
            };

            mockHttpClientFactory.Setup(f => f.CreateClient("nu"))
                                .Returns(httpClient);

            var expectedItems = new List<Item>
            {
                new Item { Title = "Test Item", Description = "Test Description" }
            };

            mockStrategy.Setup(s => s.Process(It.IsAny<Stream>()))
                       .Returns(expectedItems);

            var feedReader = new FeedReader(mockHttpClientFactory.Object, mockStrategy.Object);

            var result = feedReader.Read();

            Assert.NotNull(result);
            mockStrategy.Verify(s => s.Process(It.IsAny<Stream>()), Times.Once);
        }

        [Fact]
        public void FeedReader_Read_WithFailedResponse_ReturnsNull()
        {
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockStrategy = new Mock<IProcessStreamStrategy>();

            var handlerMock = new Mock<HttpMessageHandler>();
            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound
            };

            handlerMock.Protected()
                      .Setup<Task<HttpResponseMessage>>(
                          "SendAsync",
                          ItExpr.IsAny<HttpRequestMessage>(),
                          ItExpr.IsAny<CancellationToken>())
                      .ReturnsAsync(response);

            var httpClient = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri("http://test.com/")
            };

            mockHttpClientFactory.Setup(f => f.CreateClient("nu"))
                                .Returns(httpClient);

            var feedReader = new FeedReader(mockHttpClientFactory.Object, mockStrategy.Object);

            var result = feedReader.Read();

            Assert.Null(result);
            mockStrategy.Verify(s => s.Process(It.IsAny<Stream>()), Times.Never);
        }

        [Fact]
        public void FeedReader_Read_ReturnsStrategyResult()
        {
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockStrategy = new Mock<IProcessStreamStrategy>();

            var handlerMock = new Mock<HttpMessageHandler>();
            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("<rss></rss>")
            };

            handlerMock.Protected()
                      .Setup<Task<HttpResponseMessage>>(
                          "SendAsync",
                          ItExpr.IsAny<HttpRequestMessage>(),
                          ItExpr.IsAny<CancellationToken>())
                      .ReturnsAsync(response);

            var httpClient = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri("http://test.com/")
            };

            mockHttpClientFactory.Setup(f => f.CreateClient("nu"))
                                .Returns(httpClient);

            var expectedItems = new List<Item>
            {
                new Item { Title = "Item 1", Description = "Desc 1", Category = "Cat 1" },
                new Item { Title = "Item 2", Description = "Desc 2", Category = "Cat 2" }
            };

            mockStrategy.Setup(s => s.Process(It.IsAny<Stream>()))
                       .Returns(expectedItems);

            var feedReader = new FeedReader(mockHttpClientFactory.Object, mockStrategy.Object);

            var result = feedReader.Read();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("Item 1", result.First().Title);
            Assert.Equal("Item 2", result.Last().Title);
        }

        [Fact]
        public void FeedReader_ImplementsIFeedReader()
        {
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockStrategy = new Mock<IProcessStreamStrategy>();

            var feedReader = new FeedReader(mockHttpClientFactory.Object, mockStrategy.Object);

            Assert.IsAssignableFrom<IFeedReader>(feedReader);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.InternalServerError)]
        [InlineData(HttpStatusCode.ServiceUnavailable)]
        public void FeedReader_Read_WithVariousErrorCodes_ReturnsNull(HttpStatusCode statusCode)
        {
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockStrategy = new Mock<IProcessStreamStrategy>();

            var handlerMock = new Mock<HttpMessageHandler>();
            var response = new HttpResponseMessage
            {
                StatusCode = statusCode
            };

            handlerMock.Protected()
                      .Setup<Task<HttpResponseMessage>>(
                          "SendAsync",
                          ItExpr.IsAny<HttpRequestMessage>(),
                          ItExpr.IsAny<CancellationToken>())
                      .ReturnsAsync(response);

            var httpClient = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri("http://test.com/")
            };

            mockHttpClientFactory.Setup(f => f.CreateClient("nu"))
                                .Returns(httpClient);

            var feedReader = new FeedReader(mockHttpClientFactory.Object, mockStrategy.Object);

            var result = feedReader.Read();

            Assert.Null(result);
        }
    }
}