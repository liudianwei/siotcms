namespace SYC.Tool.Redis.Abstractions;

public interface IRedisClient
{
    bool IsConnected { get; }
    Task Init();
    Task<bool> Exists(string key);
    Task<bool> Expire(string key, int seconds);
    Task<bool> Del(string key);
    Task<long> Del(IEnumerable<string> keys);
    Task<bool> FlushDB();
    Task<string?> Get(string key);
    Task<Dictionary<string, string?>> MGet(IEnumerable<string> keys);
    Task<bool> Set(string key, string value, TimeSpan? expiry = null);
    Task<bool> MSet(Dictionary<string, string> keyValues);
    Task<bool> HDel(string key, string field);
    Task<string?> HGet(string key, string field);
    Task<Dictionary<string, string>> HGetAll(string key);
    Task<bool> HSet(string key, string field, string value);
    Task HMSet(string key, Dictionary<string, string> fields);
    Task<string?> LPop(string key);
    Task<string?[]> LPop(string key, long count);
    Task<string?> RPop(string key);
    Task<string?[]> RPop(string key, long count);
    Task<long> LPush(string key, params string[] values);
    Task<long> RPush(string key, params string[] values);
    Task<long> LLen(string key);
    Task<string?> LIndex(string key, long index);
    Task<IEnumerable<string?>> LRange(string key, long start, long stop);
    Task Subscribe(string channel, Action<string, string> handler);
    Task UnSubscribeChannel(string channel);
    Task UnSubscribeHandler(string channel, Action<string, string> handler);
    Task UnSubscribeAllChannel();
    Task<long> Publish(string channel, string message);
    Task<object?> ExcuteCommand(string command);
}
