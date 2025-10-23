namespace Obiwan.Cache.HybridCache;

public class DistributedCacheConfiguration
{
    public string Provider { get; set; }
    public int DbIndexForHybridCache { get; set; }
    public string CachePrefix { get; set; }
    public int ConnectionTimeout { get; set; } = 5000;
    public RedisSentinelSettings RedisSentinel { get; set; }
    public bool AllowAdmin { get; set; }
}

public class RedisSentinelSettings
{
    public string UserName { get; set; }
    public string MasterName { get; set; }
    public string Password { get; set; }
    public List<string> SentinelHosts { get; set; }
}