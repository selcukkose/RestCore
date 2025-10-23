namespace Obiwan.Clients.Core.Utils;

public static class ProjectUtils
{
    public static bool IsNullOrEmpty<T>(T value)
    {
        return value == null || EqualityComparer<T>.Default.Equals(value, default);
    }
}