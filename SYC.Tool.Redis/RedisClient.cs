using System.Collections.Concurrent;
using StackExchange.Redis;
using SYC.Tool.Redis.Abstractions;

namespace SYC.Tool.Redis;

public class RedisClient : IRedisClient, IDisposable
{
    private ConnectionMultiplexer? _innerClient;
    private IDatabase? _db;
    private ISubscriber? _subscriber;
    private readonly ConcurrentDictionary<string, List<Action<string, string>>> _channelHandlerDic = new();
    private readonly string _connectStr;

    public ConnectionMultiplexer? Client => _innerClient;
    public bool IsConnected => _innerClient?.IsConnected ?? false;

    public RedisClient() : this("127.0.0.1:6379")
    {
    }

    public RedisClient(string connectStr)
    {
        _connectStr = connectStr;
    }

    public async Task Init()
    {
        _innerClient = await ConnectionMultiplexer.ConnectAsync(_connectStr);
        _db = _innerClient.GetDatabase();
        _subscriber = _innerClient.GetSubscriber();
    }

    private IDatabase Db => _db ?? throw new InvalidOperationException("RedisClient is not initialized.");
    private ISubscriber Sub => _subscriber ?? throw new InvalidOperationException("RedisClient is not initialized.");

    public Task<bool> Exists(string key) => Db.KeyExistsAsync(key);
    public Task<bool> Expire(string key, int seconds) => Db.KeyExpireAsync(key, TimeSpan.FromSeconds(seconds));
    public Task<bool> Del(string key) => Db.KeyDeleteAsync(key);
    public Task<long> Del(IEnumerable<string> keys) => Db.KeyDeleteAsync(keys.Select(k => (RedisKey)k).ToArray());

    public async Task<bool> FlushDB()
    {
        if (_innerClient is null) return false;
        foreach (var ep in _innerClient.GetEndPoints())
        {
            await _innerClient.GetServer(ep).FlushDatabaseAsync();
        }
        return true;
    }

    public async Task<string?> Get(string key)
    {
        var val = await Db.StringGetAsync(key);
        return val.HasValue ? val.ToString() : null;
    }

    public async Task<Dictionary<string, string?>> MGet(IEnumerable<string> keys)
    {
        var keyArr = keys.ToArray();
        var values = await Db.StringGetAsync(keyArr.Select(k => (RedisKey)k).ToArray());
        var dict = new Dictionary<string, string?>(keyArr.Length);
        for (int i = 0; i < keyArr.Length; i++)
        {
            dict[keyArr[i]] = values[i].HasValue ? values[i].ToString() : null;
        }
        return dict;
    }

    public Task<bool> Set(string key, string value, TimeSpan? expiry = null) => Db.StringSetAsync(key, value, expiry);

    public Task<bool> MSet(Dictionary<string, string> keyValues)
    {
        var pairs = keyValues.Select(kv => new KeyValuePair<RedisKey, RedisValue>(kv.Key, kv.Value)).ToArray();
        return Db.StringSetAsync(pairs);
    }

    public Task<bool> HDel(string key, string field) => Db.HashDeleteAsync(key, field);

    public async Task<string?> HGet(string key, string field)
    {
        var val = await Db.HashGetAsync(key, field);
        return val.HasValue ? val.ToString() : null;
    }

    public async Task<Dictionary<string, string>> HGetAll(string key)
    {
        var entries = await Db.HashGetAllAsync(key);
        return entries.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());
    }

    public Task<bool> HSet(string key, string field, string value) => Db.HashSetAsync(key, field, value);

    public Task HMSet(string key, Dictionary<string, string> fields)
    {
        var entries = fields.Select(kv => new HashEntry(kv.Key, kv.Value)).ToArray();
        return Db.HashSetAsync(key, entries);
    }

    public async Task<string?> LPop(string key)
    {
        var val = await Db.ListLeftPopAsync(key);
        return val.HasValue ? val.ToString() : null;
    }

    public async Task<string?[]> LPop(string key, long count)
    {
        var vals = await Db.ListLeftPopAsync(key, count);
        return ToArray(vals);
    }

    public async Task<string?> RPop(string key)
    {
        var val = await Db.ListRightPopAsync(key);
        return val.HasValue ? val.ToString() : null;
    }

    public async Task<string?[]> RPop(string key, long count)
    {
        var vals = await Db.ListRightPopAsync(key, count);
        return ToArray(vals);
    }

    private static string?[] ToArray(RedisValue[] values)
        => values.Select(v => v.HasValue ? v.ToString() : null).ToArray();

    public Task<long> LPush(string key, params string[] values)
        => Db.ListLeftPushAsync(key, values.Select(v => (RedisValue)v).ToArray());

    public Task<long> RPush(string key, params string[] values)
        => Db.ListRightPushAsync(key, values.Select(v => (RedisValue)v).ToArray());

    public Task<long> LLen(string key) => Db.ListLengthAsync(key);

    public async Task<string?> LIndex(string key, long index)
    {
        var val = await Db.ListGetByIndexAsync(key, index);
        return val.HasValue ? val.ToString() : null;
    }

    public async Task<IEnumerable<string?>> LRange(string key, long start, long stop)
    {
        var vals = await Db.ListRangeAsync(key, start, stop);
        return ToArray(vals);
    }

    public async Task Subscribe(string channel, Action<string, string> handler)
    {
        var list = _channelHandlerDic.GetOrAdd(channel, _ => new List<Action<string, string>>());
        bool first;
        lock (list)
        {
            first = list.Count == 0;
            list.Add(handler);
        }

        if (first)
        {
            await Sub.SubscribeAsync(RedisChannel.Literal(channel), (ch, msg) =>
            {
                if (_channelHandlerDic.TryGetValue(ch.ToString(), out var handlers))
                {
                    Action<string, string>[] snapshot;
                    lock (handlers) snapshot = handlers.ToArray();
                    foreach (var h in snapshot)
                    {
                        h(ch.ToString(), msg.ToString());
                    }
                }
            });
        }
    }

    public async Task UnSubscribeChannel(string channel)
    {
        _channelHandlerDic.TryRemove(channel, out _);
        await Sub.UnsubscribeAsync(RedisChannel.Literal(channel));
    }

    public async Task UnSubscribeHandler(string channel, Action<string, string> handler)
    {
        if (_channelHandlerDic.TryGetValue(channel, out var list))
        {
            bool empty;
            lock (list)
            {
                list.Remove(handler);
                empty = list.Count == 0;
            }
            if (empty)
            {
                await UnSubscribeChannel(channel);
            }
        }
    }

    public async Task UnSubscribeAllChannel()
    {
        _channelHandlerDic.Clear();
        await Sub.UnsubscribeAllAsync();
    }

    public Task<long> Publish(string channel, string message)
        => Sub.PublishAsync(RedisChannel.Literal(channel), message);

    public async Task<object?> ExcuteCommand(string command)
    {
        var parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return null;
        var res = await Db.ExecuteAsync(parts[0], parts.Skip(1).Cast<object>().ToArray());
        return res.ToString();
    }

    public void Dispose()
    {
        _innerClient?.Dispose();
        GC.SuppressFinalize(this);
    }
}
