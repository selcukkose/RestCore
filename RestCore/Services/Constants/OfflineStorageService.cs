using Microsoft.Extensions.Logging;
using ProtoBuf;

namespace RestCore.Services.Constants;

public class OfflineStorageService(ILogger logger) : IOfflineStorageService
{
    private const string StorageFilePath = "OfflineStorage/Store.bin";
    private List<KeyValuePair> _keyValuePairs = new();

    public string GetByKey(string key)
    {
        var value = GetKeyValuePairList().Find(x => x.Key == key);
        if (value is null || string.IsNullOrWhiteSpace(value?.Value))
            return null;

        if (IsStorageExpired(value.ExpireAt))
        {
            RemoveKeyValuePair(key);
            return null;
        }

        logger?.LogInformation("Template Fetched By Constants Service, TemplateValue: {value}", value);
        return value?.Value;
    }

    public void SaveChangesOnValue(string key, string value, TimeSpan expiration)
    {
        var keyValuePairs = GetKeyValuePairList();
        var existingValue = keyValuePairs.Find(x => x.Key == key);

        if (existingValue != null)
        {
            if (existingValue.Value.Equals(value)) return;
            existingValue.Value = value;
            existingValue.ExpireAt = DateTime.UtcNow.Add(expiration);
        }
        else
        {
            var newKeyValuePair = CreateKeyValuePair(key, value, expiration);
            if (newKeyValuePair != null)
                keyValuePairs.Add(CreateKeyValuePair(key, value, expiration));
        }

        SaveSettingsToFile(new OfflineStorage { KeyValuePairs = keyValuePairs });
    }

    private KeyValuePair CreateKeyValuePair(string key, string value, TimeSpan expiration)
    {
        var isKeyExist = _keyValuePairs.Exists(x => x.Key == key);
        return isKeyExist
            ? null
            : new KeyValuePair { Key = key, Value = value, ExpireAt = DateTime.UtcNow.Add(expiration) };
    }

    private void RemoveKeyValuePair(string key)
    {
        var keyValuePairs = GetKeyValuePairList();
        var existingValue = keyValuePairs.Find(x => x.Key == key);

        if (existingValue != null)
        {
            keyValuePairs.Remove(existingValue);
            SaveSettingsToFile(new OfflineStorage { KeyValuePairs = keyValuePairs });
        }
    }

    private List<KeyValuePair> GetKeyValuePairList()
    {
        if (_keyValuePairs.Any()) return _keyValuePairs;

        var isFileExist = File.Exists(StorageFilePath);

        using var file = isFileExist ? File.OpenRead(StorageFilePath) : CreateFile(StorageFilePath);
        var settings = Serializer.Deserialize<OfflineStorage>(file);
        _keyValuePairs = settings.KeyValuePairs ?? [];
        return _keyValuePairs;
    }

    private FileStream CreateFile(string path)
    {
        var directory = path.Split('/')[0];

        var isDirectoryExist = Directory.Exists(directory);
        if (!isDirectoryExist) Directory.CreateDirectory(directory);
        return File.Create(path);
    }

    private static void SaveSettingsToFile(OfflineStorage offlineStorage)
    {
        using var file = File.Create(StorageFilePath);
        Serializer.Serialize(file, offlineStorage);
    }

    private static bool IsStorageExpired(DateTime expireAt)
    {
        var expirationUtc = new DateTime(expireAt.Ticks, DateTimeKind.Utc);
        var now = DateTime.UtcNow;
        return DateTime.Compare(expirationUtc, now) < 0;
    }
}