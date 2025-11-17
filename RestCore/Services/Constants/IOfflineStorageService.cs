namespace RestCore.Services.Constants;

public interface IOfflineStorageService
{
    string GetByKey(string key);
    void SaveChangesOnValue(string key, string value, TimeSpan expiration);
}