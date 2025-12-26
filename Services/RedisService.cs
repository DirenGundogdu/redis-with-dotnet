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
        var value = await _db.StringGetAsync(key);
        return value.HasValue ? value.ToString() : null;
    }

    public async Task<bool> KeyExistsAsync(string key) => await _db.KeyExistsAsync(key);

    public async Task<bool> SetObjectAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        var json = JsonSerializer.Serialize(value);
        return await _db.StringSetAsync(key, json, expiry, keepTtl: false);
    }

    public async Task<bool> SetStringAsync(string key, string value, TimeSpan? expiry = null)
        => await _db.StringSetAsync(key, value, expiry, keepTtl: false);

    public async Task<TimeSpan?> GetTimeToLiveAsync(string key)
    {
        return await _db.KeyTimeToLiveAsync(key);
    }

    public async Task<long> ListRightPushAsync(string key, string value)
        => await _db.ListRightPushAsync(key, value);

    public async Task<long> ListLeftPushAsync(string key, string value)
        => await _db.ListLeftPushAsync(key, value);

    public async Task<string?> ListRightPopAsync(string key)
    {
        var value = await _db.ListRightPopAsync(key);
        return value.HasValue ? value.ToString() : null;
    }

    public async Task<string?> ListLeftPopAsync(string key)
    {
        var value = await _db.ListLeftPopAsync(key);
        return value.HasValue ? value.ToString() : null;
    }

    public async Task<List<string>> ListRangeAsync(string key, long start = 0, long stop = -1)
    {
        var values = await _db.ListRangeAsync(key, start, stop);
        return values.Select(v => v.ToString()).ToList();
    }

    public async Task<long> ListLengthAsync(string key)
        => await _db.ListLengthAsync(key);


    public async Task<bool> HashSetAsync(string key, string field, string value)
        => await _db.HashSetAsync(key, field, value);

    public async Task<string?> HashGetAsync(string key, string field)
    {
        var value = await _db.HashGetAsync(key, field);
        return value.HasValue ? value.ToString() : null;
    }

    public async Task<Dictionary<string, string>> HashGetAllAsync(string key)
    {
        var entries = await _db.HashGetAllAsync(key);
        return entries.ToDictionary(
            e => e.Name.ToString(),
            e => e.Value.ToString()
        );
    }

    public async Task<bool> HashDeleteAsync(string key, string field)
        => await _db.HashDeleteAsync(key, field);

    public async Task<bool> HashExistsAsync(string key, string field)
        => await _db.HashExistsAsync(key, field);


    public async Task<bool> SetAddAsync(string key, string value)
        => await _db.SetAddAsync(key, value);

    public async Task<bool> SetRemoveAsync(string key, string value)
        => await _db.SetRemoveAsync(key, value);

    public async Task<bool> SetContainsAsync(string key, string value)
        => await _db.SetContainsAsync(key, value);

    public async Task<List<string>> SetMembersAsync(string key)
    {
        var values = await _db.SetMembersAsync(key);
        return values.Select(v => v.ToString()).ToList();
    }

    public async Task<long> SetLengthAsync(string key)
        => await _db.SetLengthAsync(key);


    public async Task<bool> SortedSetAddAsync(string key, string member, double score)
        => await _db.SortedSetAddAsync(key, member, score);

    public async Task<List<(string member, double score)>> SortedSetRangeByRankAsync(
        string key, long start = 0, long stop = -1, bool descending = false)
    {
        var order = descending ? Order.Descending : Order.Ascending;
        var values = await _db.SortedSetRangeByRankWithScoresAsync(key, start, stop, order);
        return values.Select(v => (v.Element.ToString(), v.Score)).ToList();
    }

    public async Task<double?> SortedSetScoreAsync(string key, string member)
    {
        return await _db.SortedSetScoreAsync(key, member);
    }

    public async Task<long?> SortedSetRankAsync(string key, string member, bool descending = false)
    {
        var order = descending ? Order.Descending : Order.Ascending;
        return await _db.SortedSetRankAsync(key, member, order);
    }

    public async Task<long> SortedSetLengthAsync(string key)
        => await _db.SortedSetLengthAsync(key);

    public Task<List<string>> SetMemberAsync(string key)
    {
        throw new NotImplementedException();
    }

    public Task<long> SetLenghtAsync(string key)
    {
        throw new NotImplementedException();
    }
}
