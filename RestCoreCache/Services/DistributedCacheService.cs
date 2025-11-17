using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestCoreCache.Models;
using RestCoreCache.Utils;
using StackExchange.Redis;

namespace RestCoreCache.Services;

public class DistributedCacheService(
    IConnectionMultiplexer connectionMultiplexer,
    IOptions<DistributedCacheConfiguration> distributedCacheConfiguration)
    : IDistributedCacheService
{
    private readonly IDatabaseAsync _database =
        connectionMultiplexer.GetDatabase(distributedCacheConfiguration.Value.DbIndexForHybridCache);

    public bool Add<T>(string key, T value, TimeSpan expiration)
    {
        return AddAsync(key, value, expiration).Result;
    }

    public T? GetOrAdd<T>(string key, T? value, TimeSpan expiration)
    {
        return GetOrAddAsync(key, value, expiration).Result;
    }

    public T? Get<T>(string key)
    {
        return GetAsync<T>(key).Result;
    }

    public bool Remove(string key)
    {
        return RemoveAsync(key).Result;
    }

    public async Task<bool> AddAsync<T>(string key, T value, TimeSpan expiration)
    {
        try
        {
            if (value == null)
                return false;

            string stringValue;
            if (value is string s)
                stringValue = s;
            else
                stringValue = JsonConvert.SerializeObject(value);

            return await _database.StringSetAsync(key, stringValue, expiration, When.Always);
        }
        catch
        {
            return false;
        }
    }

    public async Task<T?> GetOrAddAsync<T>(string key, T? value, TimeSpan expiration)
    {
        try
        {
            var cacheValue = await GetAsync<T>(key);
            if (!ProjectUtils.IsNullOrEmpty(cacheValue))
                return cacheValue;

            return await AddAsync(key, value, expiration) ? value : default;
        }
        catch
        {
            return default;
        }
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var cacheValue = await _database.StringGetAsync(key);
        try
        {
            var deserializedValue = string.IsNullOrEmpty(cacheValue)
                ? default
                : JsonConvert.DeserializeObject<T>(cacheValue);
            return deserializedValue;
        }
        catch
        {
            if (!ProjectUtils.IsNullOrEmpty(cacheValue))
                return (T?)(object)cacheValue.ToString();
            return default;
        }
    }

    public async Task<bool> RemoveAsync(string key)
    {
        try
        {
            return await _database.KeyDeleteAsync(new RedisKey(key));
        }
        catch
        {
            return false;
        }
    }
}