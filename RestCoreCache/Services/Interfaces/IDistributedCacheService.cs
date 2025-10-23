namespace RestCoreCache.Services;

public interface IDistributedCacheService : ICacheService
{
    Task<bool> AddAsync<T>(string key, T value, TimeSpan expiration);
    Task<T?> GetOrAddAsync<T>(string key, T? value, TimeSpan expiration);
    Task<T?> GetAsync<T>(string key);
    Task<bool> RemoveAsync(string key);
}