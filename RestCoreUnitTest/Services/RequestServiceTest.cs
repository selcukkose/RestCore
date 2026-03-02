using System.Net;
using System.Net.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using RestCore.Models;
using RestCore.Services.RequestService;
using RestCoreCache.Services;

namespace RestCoreUnitTest.Services;

public class RequestServiceTest
{
    private static HttpClient CreateHttpClient(string responseJson, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var handler = new Mock<HttpMessageHandler>();
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(statusCode) { Content = new StringContent(responseJson) });
        return new HttpClient(handler.Object) { BaseAddress = new Uri("https://api.example.com/") };
    }

    [Fact]
    public async Task Send_WithoutCache_ShouldReturnApiResponse()
    {
        var json = "{\"Id\":1}";
        using var client = CreateHttpClient(json);
        var logger = new Mock<ILogger>();
        var request = new ApiRequest { Resource = "test", Source = "UnitTest" };
        var service = new RequestService(client, logger.Object, null);

        var result = await service.Send<SampleResponse>(HttpMethod.Get, request);

        Assert.True(result.IsSuccessful);
        Assert.NotNull(result.Content);
        Assert.Equal(1, result.Content!.Id);
    }

    [Fact]
    public async Task SendBaseRequest_ShouldReturnHttpResponseMessage()
    {
        var json = "ok";
        using var client = CreateHttpClient(json);
        var request = new ApiRequest { Resource = "ping", Source = "Test" };
        var service = new RequestService(client);

        var result = await service.SendBaseRequest(HttpMethod.Get, request);

        Assert.True(result.IsSuccessStatusCode);
        var body = await result.Content.ReadAsStringAsync();
        Assert.Equal("ok", body);
    }

    [Fact]
    public async Task Send_WithCacheHit_ShouldReturnCachedValue()
    {
        var json = "{\"Id\":42}";
        using var client = CreateHttpClient(json);
        var logger = new Mock<ILogger>();
        var cache = new Mock<IHybridCacheService>();
        cache.Setup(c => c.GetAsync<SampleResponse>(It.IsAny<string>()))
            .ReturnsAsync(new SampleResponse { Id = 99 });
        var request = new ApiRequest
        {
            Resource = "test",
            Source = "Test",
            CacheSettings = new StorageItem { Key = "k", IsEnabled = true, ExpireTime = TimeSpan.FromMinutes(5) }
        };
        var service = new RequestService(client, logger.Object, cache.Object);

        var result = await service.Send<SampleResponse>(HttpMethod.Get, request);

        Assert.True(result.IsSuccessful);
        Assert.Equal(99, result.Content!.Id);
        cache.Verify(c => c.GetAsync<SampleResponse>("k"), Times.Once);
    }

    [Fact]
    public async Task Send_WithCacheMiss_ShouldCallApiAndAddToCache()
    {
        var json = "{\"Id\":10}";
        using var client = CreateHttpClient(json);
        var logger = new Mock<ILogger>();
        var inMemory = new RestCoreCache.Services.InMemoryCacheService();
        var distMock = new Mock<IDistributedCacheService>();
        distMock.Setup(d => d.GetAsync<SampleResponse>(It.IsAny<string>())).ReturnsAsync((SampleResponse?)null);
        distMock.Setup(d => d.AddAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<TimeSpan>()))
            .ReturnsAsync(true);
        var hybrid = new HybridCacheService(inMemory, distMock.Object);
        var request = new ApiRequest
        {
            Resource = "test",
            Source = "Test",
            CacheSettings = new StorageItem { Key = "cacheKey", IsEnabled = true, ExpireTime = TimeSpan.FromMinutes(5) }
        };
        var service = new RequestService(client, logger.Object, hybrid);

        var result = await service.Send<SampleResponse>(HttpMethod.Get, request);

        Assert.True(result.IsSuccessful);
        Assert.Equal(10, result.Content!.Id);
        distMock.Verify(d => d.AddAsync("cacheKey", It.IsAny<string>(), It.IsAny<TimeSpan>()), Times.Once);
    }

    [Fact]
    public void Constructor_WithOnlyHttpClient_ShouldNotThrow()
    {
        using var client = new HttpClient { BaseAddress = new Uri("https://localhost/") };
        var service = new RequestService(client);
        Assert.NotNull(service);
    }

    private class SampleResponse
    {
        public int Id { get; set; }
    }
}
