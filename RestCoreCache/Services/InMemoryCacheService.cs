using Newtonsoft.Json;

namespace RestCoreCache.Services;

public class InMemoryCacheService : IInMemoryCacheService
{
    private static readonly Dictionary<string, string> InMemoryCache = [];
    private static readonly Dictionary<string, TimeSpan> InMemoryCacheExpiration = [];

    public bool Add<T>(string key, T value, TimeSpan expiration)
    {
        try
        {
            if (value == null)
                return false;
            
            if (IsCacheExpired(key))
                Remove(key);

            if (IsKeyExists(key))
                return true;

            InMemoryCache.Add(key, JsonConvert.SerializeObject(value));
            return true;
        }
        catch
        {
            return false;
        }
    }

    public T? GetOrAdd<T>(string key, T? value, TimeSpan expiration)
    {
        try
        {
            if (IsKeyExists(key))
                return Get<T>(key);

            Add(key, value, expiration);
            return IsKeyExists(key) ? value : default;
        }
        catch
        {
            return default;
        }
    }

    public T? Get<T>(string key)
    {
        try
        {
            if (IsCacheExpired(key))
                Remove(key);

            var value = InMemoryCache[key];
            
            return IsKeyExists(key) ? JsonConvert.DeserializeObject<T>(InMemoryCache[key]) : default;
        }
        catch
        {
           return default;
        }
    }

    public bool Remove(string key)
    {
        try
        {
            return InMemoryCache.Remove(key);
        }
        catch (Exception e)
        {
            return false;
        }
    }
    private static bool IsKeyExists(string key)
    {
        return InMemoryCache.ContainsKey(key);
    }
    
    private static bool IsCacheExpired(string key)
    {
        if (!InMemoryCacheExpiration.TryGetValue(key, out var expiration))
            return false;
        var expirationUtc = new DateTime(expiration.Ticks, DateTimeKind.Utc);
        var now = DateTime.UtcNow;
        return DateTime.Compare(expirationUtc, now) < 0;
    }
}