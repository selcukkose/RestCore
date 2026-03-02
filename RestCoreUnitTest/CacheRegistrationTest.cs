using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestCoreCache;
using RestCoreCache.Services;

namespace RestCoreUnitTest;

public class CacheRegistrationTest
{
    [Fact]
    public void RegisterInMemoryCache_ShouldRegisterIInMemoryCacheService()
    {
        var services = new ServiceCollection();
        services.RegisterInMemoryCache();
        var provider = services.BuildServiceProvider();

        var service = provider.GetService<IInMemoryCacheService>();
        Assert.NotNull(service);
        Assert.IsType<InMemoryCacheService>(service);
    }

    [Fact]
    public void RegisterInMemoryCache_ShouldRegisterAsSingleton()
    {
        var services = new ServiceCollection();
        services.RegisterInMemoryCache();
        var provider = services.BuildServiceProvider();

        var first = provider.GetService<IInMemoryCacheService>();
        var second = provider.GetService<IInMemoryCacheService>();
        Assert.Same(first, second);
    }

    [Fact]
    public void RegisterHybridCache_WhenConfigurationMissing_ShouldThrow()
    {
        var services = new ServiceCollection();
        var configData = new Dictionary<string, string?>();
        var config = new ConfigurationBuilder().AddInMemoryCollection(configData!).Build();

        var ex = Assert.Throws<Exception>(() => services.RegisterHybridCache(config));
        Assert.Contains("DistributedCacheConfiguration", ex.Message);
    }
}
