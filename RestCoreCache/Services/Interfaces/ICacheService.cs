namespace RestCoreCache.Services;

public interface ICacheService
{
    bool Add<T>(string key, T value, TimeSpan expiration);
    T? GetOrAdd<T>(string key, T? value, TimeSpan expiration);
    T? Get<T>(string key);
    bool Remove(string key);
}