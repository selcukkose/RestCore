using RestCoreCache.Services;

namespace RestCoreUnitTest.Services;

public class InMemoryCacheServiceTest
{
    private const string TestKey = "key";
    private const string TestValue = "test value";
    private static readonly TimeSpan TestExpiration = TimeSpan.FromMinutes(5);
    private readonly ICacheService _cacheService = new InMemoryCacheService();
    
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
        // Arrange

        // Act
        var result = _cacheService.GetOrAdd(TestKey, TestValue, TestExpiration);

        // Assert
        Assert.Equal(TestValue, result);
    }
    
    [Fact]
    public void GetExpiredItem_ShouldReturnDefault()
    {
        // Arrange
        const string testKeyForExpire = "expireKey";
        _cacheService.Add(testKeyForExpire, TestValue, TimeSpan.FromSeconds(1));
        Thread.Sleep(2000); // Wait for expiration

        // Act
        var result = _cacheService.Get<string>(TestKey);

        // Assert
        Assert.Null(result);
    }
}