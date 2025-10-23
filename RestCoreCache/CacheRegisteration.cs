using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Obiwan.Cache.HybridCache;
using RestCoreCache.Services;
using StackExchange.Redis;

namespace RestCoreCache;

public static class CacheRegistration
{
    public static IServiceCollection RegisterInMemoryCache(this IServiceCollection services)
    {
        services.AddSingleton<IInMemoryCacheService, InMemoryCacheService>();
        return services;
    }

    private static IServiceCollection RegisterDistributedCache(this IServiceCollection services,
        IConfiguration configuration)
    {
        var distributedCacheConfiguration =  configuration
            .GetSection("CacheSettings")
            .Get<DistributedCacheConfiguration>();
        
        if (distributedCacheConfiguration == null)
            throw new Exception("DistributedCacheConfiguration is not configured properly in appsettings.json");
        
        ConfigureRedis(services, distributedCacheConfiguration);
        services.AddSingleton<IDistributedCacheService, DistributedCacheService>();
        return services;
    }

    public static IServiceCollection RegisterHybridCache(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IInMemoryCacheService, InMemoryCacheService>();
        RegisterDistributedCache(services, configuration);
        services.AddSingleton<IHybridCacheService, HybridCacheService>();
        return services;
    }

    private static void ConfigureRedis(IServiceCollection services, DistributedCacheConfiguration options)
    {
        services
            .AddSingleton<IConnectionMultiplexer>(provider =>
            {
                var configurationOptions = new ConfigurationOptions
                {
                    ConnectTimeout = options.ConnectionTimeout,
                    Password = options.RedisSentinel.Password,
                    ServiceName = options.RedisSentinel.MasterName,
                    Ssl = false,
                    AllowAdmin = options.AllowAdmin,
                    DefaultDatabase = options.DbIndexForHybridCache,
                    AbortOnConnectFail = false,
                    SyncTimeout = options.ConnectionTimeout,
                    AsyncTimeout = options.ConnectionTimeout,
                    ResolveDns = true,
                };

                foreach (var endpoint in options.RedisSentinel.SentinelHosts)
                    configurationOptions.EndPoints.Add(endpoint);

                return ConnectionMultiplexer.Connect(configurationOptions.ToString());
            });
    }
}