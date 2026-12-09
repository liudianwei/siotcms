using System;
using System.Globalization;
using System.Threading.Tasks;
using SYC.Tool.Redis.Abstractions;

namespace SYC.Tool.Redis.Extensions;

public static class IRedisClientExtensions
{
	public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

	public static async Task<long> StackPush(this IRedisClient client, string key, string value)
	{
		return await client.RPush(key, value);
	}

	public static async Task<string> StackPop(this IRedisClient client, string key)
	{
		return await client.RPop(key);
	}

	public static async Task<bool> StackClear(this IRedisClient client, string key)
	{
		return await client.Del(key);
	}

	public static async Task<long> StackLen(this IRedisClient client, string key)
	{
		return await client.LLen(key);
	}

	public static async Task<long> QueuePush(this IRedisClient client, string key, params string[] values)
	{
		return await client.RPush(key, values);
	}

	public static async Task<string> QueuePop(this IRedisClient client, string key)
	{
		return await client.LPop(key);
	}

	public static async Task<string[]> QueuePop(this IRedisClient client, string key, long count)
	{
		return await client.LPop(key, count);
	}

	public static async Task<bool> QueueClear(this IRedisClient client, string key)
	{
		return await client.Del(key);
	}

	public static async Task<long> QueueLen(this IRedisClient client, string key)
	{
		return await client.LLen(key);
	}

	public static async Task<bool> SetBool(this IRedisClient client, string key, bool? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetSbyte(this IRedisClient client, string key, sbyte? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetByte(this IRedisClient client, string key, byte? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetShort(this IRedisClient client, string key, short? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetUShort(this IRedisClient client, string key, ushort? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetInt(this IRedisClient client, string key, int? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetUInt(this IRedisClient client, string key, uint? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetLong(this IRedisClient client, string key, long? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetULong(this IRedisClient client, string key, ulong? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetFloat(this IRedisClient client, string key, float? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetDouble(this IRedisClient client, string key, double? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetDecimal(this IRedisClient client, string key, decimal? value, TimeSpan? timeSpan = null)
	{
		return await client.Set(key, value?.ToString(), timeSpan);
	}

	public static async Task<bool> SetDateTime(this IRedisClient client, string key, DateTime? dateTime, TimeSpan? timeSpan = null)
	{
		string value = dateTime?.ToString("yyyy-MM-dd HH:mm:ss");
		return await client.Set(key, value, timeSpan);
	}

	public static async Task<bool?> GetBool(this IRedisClient client, string key)
	{
		if (bool.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<sbyte?> GetSByte(this IRedisClient client, string key)
	{
		if (sbyte.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<byte?> GetByte(this IRedisClient client, string key)
	{
		if (byte.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<short?> GetShort(this IRedisClient client, string key)
	{
		if (short.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<ushort?> GetUShort(this IRedisClient client, string key)
	{
		if (ushort.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<int?> GetInt(this IRedisClient client, string key)
	{
		if (int.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<uint?> GetUInt(this IRedisClient client, string key)
	{
		if (uint.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<long?> GetLong(this IRedisClient client, string key)
	{
		if (long.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<ulong?> GetULong(this IRedisClient client, string key)
	{
		if (ulong.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<float?> GetFloat(this IRedisClient client, string key)
	{
		if (float.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<double?> GetDouble(this IRedisClient client, string key)
	{
		if (double.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<decimal?> GetDecimal(this IRedisClient client, string key)
	{
		if (decimal.TryParse(await client.Get(key), out var result))
		{
			return result;
		}
		return null;
	}

	public static async Task<DateTime?> GetDateTime(this IRedisClient client, string key, string format = "yyyy-MM-dd HH:mm:ss")
	{
		if (DateTime.TryParseExact(await client.Get(key), format, null, DateTimeStyles.None, out var result))
		{
			return result;
		}
		return null;
	}
}
