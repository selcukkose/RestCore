namespace RestCoreCache.Services;

public interface IHybridCacheService : ICacheService
{
    Task<bool> AddAsync<T>(string key, T value, TimeSpan expireation);
    Task<T?> GetOrAddAsync<T>(string key, T? value, TimeSpan expireation);
    Task<T?> GetAsync<T>(string key);
    Task<bool> RemoveAsync(string key);
}