using Microsoft.VisualBasic.CompilerServices;
using Obiwan.Clients.Core.Utils;

namespace RestCoreCache.Services;

public class HybridCacheService(
    IInMemoryCacheService inMemoryCacheService,
    IDistributedCacheService distributedCacheService)
    : IHybridCacheService
{
    public bool Add<T>(string key, T value, TimeSpan expiration)
    {
        var inMemoryCacheResult = inMemoryCacheService.Add(key, value, expiration);
        var distributedCacheResult = distributedCacheService.Add(key, value, expiration);
        return inMemoryCacheResult && distributedCacheResult;
    }

    public T? GetOrAdd<T>(string key, T? value, TimeSpan expiration)
    {
        var cacheValue = Get<T>(key);
        if (!ProjectUtils.IsNullOrEmpty(cacheValue))
        {
            return cacheValue;
        }

        Add(key, value, expiration);
        return inMemoryCacheService.Get<T>(key);
    }

    public T? Get<T>(string key)
    {
        var cacheValue = inMemoryCacheService.Get<T>(key);
        return ProjectUtils.IsNullOrEmpty(cacheValue) ? distributedCacheService.Get<T>(key) : default;
    }

    public bool Remove(string key)
    {
        return inMemoryCacheService.Remove(key) && distributedCacheService.Remove(key);
    }

    public async Task<bool> AddAsync<T>(string key, T value, TimeSpan expiration)
    {
        var distributedCacheTask = distributedCacheService.AddAsync(key, value, expiration);
        var result = inMemoryCacheService.Add(key, value, expiration) && await distributedCacheTask;
        return result;
    }

    public Task<T?> GetOrAddAsync<T>(string key, T? value, TimeSpan expiration)
    {
        return Task.FromResult(GetOrAdd(key, value, expiration));
    }

    public Task<T?> GetAsync<T>(string key)
    {
        return Task.FromResult(Get<T>(key));
    }

    public Task<bool> RemoveAsync(string key)
    {
        return Task.FromResult(Remove(key));
    }
}