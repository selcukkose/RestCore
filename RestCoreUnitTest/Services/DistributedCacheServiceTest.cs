using Microsoft.Extensions.Options;
using Moq;
using RestCoreCache.Models;
using RestCoreCache.Services;
using StackExchange.Redis;

namespace RestCoreUnitTest.Services;

public class DistributedCacheServiceTest
{
    private const string TestKey = "key";
    private const string TestValue = "test value";
    private static readonly TimeSpan TestExpiration = TimeSpan.FromMinutes(5);
    private readonly ICacheService _cacheService;

    public DistributedCacheServiceTest()
    {
        var connectionMultiplexerMock = new Mock<IConnectionMultiplexer>();
        var optionsMock = new Mock<IOptions<DistributedCacheConfiguration>>();

        // db mocks begin
        var databaseMock = new Mock<IDatabase>();
        databaseMock
            .Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan>(),
                When.Always)).Returns(Task.FromResult(true));
        databaseMock.Setup(d => d.StringGetAsync(TestKey, CommandFlags.None)).ReturnsAsync(TestValue);
        databaseMock.Setup(d => d.KeyDeleteAsync(TestKey, CommandFlags.None)).ReturnsAsync(true);
        // db mocks end

        connectionMultiplexerMock.Setup(x => x.GetDatabase(It.IsAny<int>(), null))
            .Returns(databaseMock.Object);

        optionsMock.Setup(x => x.Value).Returns(new DistributedCacheConfiguration { DbIndexForHybridCache = 0 });

        _cacheService = new DistributedCacheService(connectionMultiplexerMock.Object, optionsMock.Object);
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

    [Fact]
    public void GetItemFromCache_ShouldReturnValue()
    {
        // Arrange
        _cacheService.Add(TestKey, TestValue, TestExpiration);

        // Act
        var result = _cacheService.Get<string>(TestKey);

        // Assert
        Assert.Equal(TestValue, result);
    }

    [Fact]
    public void RemoveItemFromCache_ShouldReturnTrue()
    {
        // Arrange
        _cacheService.Add(TestKey, TestValue, TestExpiration);

        // Act
        var result = _cacheService.Remove(TestKey);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void GetOrAddItem_ShouldReturnExistingValue()
    {
        // Arrange
        _cacheService.Add(TestKey, TestValue, TestExpiration);

        // Act
        var result = _cacheService.GetOrAdd(TestKey, "new value", TestExpiration);

        // Assert
        Assert.Equal(TestValue, result);
    }

    [Fact]
    public void GetOrAddItem_ShouldAddNewValue()
    {
        var result = _cacheService.GetOrAdd(TestKey, TestValue, TestExpiration);
        Assert.Equal(TestValue, result);
    }

    [Fact]
    public void Add_NullValue_ShouldReturnFalse()
    {
        var result = _cacheService.Add("nullKey", (string)null!, TestExpiration);
        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_NullValue_ShouldReturnFalse()
    {
        var service = (IDistributedCacheService)_cacheService;
        var result = await service.AddAsync("nullKey", (string)null!, TestExpiration);
        Assert.False(result);
    }

    [Fact]
    public async Task GetAsync_WhenKeyMissing_ShouldReturnDefault()
    {
        var service = (IDistributedCacheService)_cacheService;
        var result = await service.GetAsync<string>("missing");
        Assert.Null(result);
    }

    [Fact]
    public async Task RemoveAsync_ShouldReturnTrue()
    {
        _cacheService.Add(TestKey, TestValue, TestExpiration);
        var service = (IDistributedCacheService)_cacheService;
        var result = await service.RemoveAsync(TestKey);
        Assert.True(result);
    }
}