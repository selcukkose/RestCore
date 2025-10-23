using Microsoft.AspNetCore.Http;

namespace RestCore.Models;

public struct ApiRequest
{
    public ApiRequest()
    {
    }

    public required string Resource { get; set; } = null;
    public required string Source { get; set; } = null;
    public object Payload { get; set; } = null;
    public IFormFile File { get; set; } = null;
    public IDictionary<string, object> Headers { get; set; } = null;
    public CancellationToken CancellationToken { get; set; } = new();
    public StorageItem CacheSettings { get; set; } = new ();
    public StorageItem SaveForOfflineSettings { get; set; } = new ();
    public bool IsLogEnabled { get; set; } = false;
}

public class StorageItem
{
    public string Key { get; set; }
    public bool IsEnabled { get; set; } = false;
    public TimeSpan ExpireTime { get; set; } = TimeSpan.FromHours(1);
}