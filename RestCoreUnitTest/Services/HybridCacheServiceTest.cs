using Microsoft.Extensions.Options;
using Moq;
using Obiwan.Cache.HybridCache;
using RestCoreCache.Services;
using StackExchange.Redis;

namespace RestCoreUnitTest.Services;

public class HybridCacheServiceTest
{
    private const string TestKey = "key";
    private const string TestValue = "test value";
    private static readonly TimeSpan TestExpiration = TimeSpan.FromMinutes(5);
    private readonly ICacheService _cacheService;

    public HybridCacheServiceTest()
    {
        var connectionMultiplexerMock = new Mock<IConnectionMultiplexer>();
        var optionsMock = new Mock<IOptions<DistributedCacheConfiguration>>();
        
        // db mocks begin
        var databaseMock = new Mock<IDatabase>();
        databaseMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan>(), When.Always)).Returns(Task.FromResult(true));
        databaseMock.Setup(d => d.StringGetAsync(TestKey, CommandFlags.None)).ReturnsAsync(TestValue);
        databaseMock.Setup(d => d.KeyDeleteAsync(TestKey, CommandFlags.None)).ReturnsAsync(true);
        // db mocks end
        
        connectionMultiplexerMock.Setup(x => x.GetDatabase(It.IsAny<int>(), null))
            .Returns((IDatabase)databaseMock.Object);
        
        optionsMock.Setup(x => x.Value).Returns(new DistributedCacheConfiguration { DbIndexForHybridCache = 0 });
        
        var distributedCacheService = new DistributedCacheService(connectionMultiplexerMock.Object, optionsMock.Object);
        var inMemoryCacheService = new InMemoryCacheService();
        
        _cacheService = new HybridCacheService(inMemoryCacheService, distributedCacheService);
    }
    
    [Fact]
    public void AddItemToCache_ShouldReturnTrue()
    {
        // Arrange

        // Act
        var result = _cacheService.Add(TestKey, TestValue, TestExpiration);

        // Assert
        Assert.True(result);
    }
}