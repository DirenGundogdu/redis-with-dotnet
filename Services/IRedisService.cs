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

    //
    Task<TimeSpan?> GetTimeToLiveAsync(string key);

    // List Operations (Use Queue or Stack)
    Task<long> ListRightPushAsync(string key, string value);
    Task<long> ListLeftPushAsync(string key, string value);
    Task<string?> ListRightPopAsync(string key);
    Task<string?> ListLeftPopAsync(string key);
    Task<List<string>> ListRangeAsync(string key, long start = 0, long stop = -1);
    Task<long> ListLengthAsync(string key);

    //Hash Operations (Object Field)
    Task<bool> HashSetAsync(string key, string field, string value);
    Task<string?> HashGetAsync(string key, string field);
    Task<Dictionary<string, string>> HashGetAllAsync(string key);
    Task<bool> HashDeleteAsync(string key, string field);
    Task<bool> HashExistsAsync(string key, string field);

    //Set Operations (Unique value)
    Task<bool> SetAddAsync(string key, string value);
    Task<bool> SetRemoveAsync(string key, string value);
    Task<bool> SetContainsAsync(string key, string value);
    Task<List<string>> SetMemberAsync(string key);
    Task<long> SetLenghtAsync(string key);

    //Sorted Set Operations
    Task<bool> SortedSetAddAsync(string key, string member, double score);
    Task<List<(string member, double score)>> SortedSetRangeByRankAsync(string key, long start = 0, long stop = -1, bool descending = false);
    Task<double?> SortedSetScoreAsync(string key, string member);
    Task<long?> SortedSetRankAsync(string key, string member, bool descending = false);
    Task<long> SortedSetLengthAsync(string key);
}
