namespace RedisLearning.Services;

public interface IRedisService
{
    // String Operations
    Task<bool> SetStringAsync(string key, string value, TimeSpan? expiry = null);
    Task<string?> GetStringAsync(string key);

    // Object Operations
    Task<bool> SetObjectAsync<T>(string key, T value, TimeSpan? expiry = null);
    Task<T?> GetObjectAsync<T>(string key);

    // Delete
    Task<bool> DeleteKeyAsync(string key);

    // Key Exists
    Task<bool> KeyExistsAsync(string key);
}
