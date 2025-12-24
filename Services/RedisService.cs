using System;
using System.Text.Json;
using StackExchange.Redis;

namespace RedisLearning.Services;

public class RedisService : IRedisService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly IDatabase _db;

    public RedisService(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _db = _redis.GetDatabase();
    }

    public async Task<bool> DeleteKeyAsync(string key) => await _db.KeyDeleteAsync(key);

    public async Task<T?> GetObjectAsync<T>(string key)
    {
        var value = await _db.StringGetAsync(key);
        return !value.HasValue ? default : JsonSerializer.Deserialize<T>(value.ToString());
    }

    public async Task<string?> GetStringAsync(string key)
    {
        var value = await _db.StringGetAsync(key); // redis db den key göre value getiriyor
        return value.HasValue ? value.ToString() : null; // value bir değer ise string çeviriyor
    }

    public async Task<bool> KeyExistsAsync(string key) => await _db.KeyExistsAsync(key);

    public async Task<bool> SetObjectAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        var json = JsonSerializer.Serialize(value);


        return await _db.StringSetAsync(key, json, expiry, keepTtl:false);
    }

    public async Task<bool> SetStringAsync(string key, string value, TimeSpan? expiry = null) => await _db.StringSetAsync(key, value, expiry, keepTtl:false);
}
