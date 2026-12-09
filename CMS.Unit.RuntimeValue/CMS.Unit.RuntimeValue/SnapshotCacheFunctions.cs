using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Expression.Attributes;
using CMS.Unit.RuntimeValue.Abstractions;

namespace CMS.Unit.RuntimeValue;

public class SnapshotCacheFunctions
{
	private IVariableDataSnapshotCache _cache;

	public const string SnapshotCacheFunctionTypeKey = "时序";

	public SnapshotCacheFunctions(IVariableDataSnapshotCache cache)
	{
		_cache = cache;
	}

	[FunctionDescription("时序", Hidden = true)]
	public bool? PREVALUE_BOOL(string? var_name, decimal? offset = 1m)
	{
		return PREVALUE<bool?>(var_name, offset);
	}

	[FunctionDescription("时序", Hidden = true)]
	public decimal? PREVALUE_DECIMAL(string? var_name, decimal? offset = 1m)
	{
		return PREVALUE<decimal?>(var_name, offset);
	}

	[FunctionDescription("时序", Hidden = true)]
	public DateTime? PREVALUE_DATETIME(string? var_name, decimal? offset = 1m)
	{
		return PREVALUE<DateTime?>(var_name, offset);
	}

	[FunctionDescription("时序", Hidden = true)]
	public string? PREVALUE_STRING(string? var_name, decimal? offset = 1m)
	{
		return PREVALUE<string>(var_name, offset);
	}

	[FunctionDescription("时序", Comment = "返回变量时间轴的上一记录值", Example = "PREVALUE(\"Tag1\")")]
	public T? PREVALUE<T>([ParameterDescription("获取值的变量名称")] string? var_name, [ParameterDescription("可选，向前获取第offset个的记录值，默认为1")] decimal? offset = 1m)
	{
		if (var_name == null || !offset.HasValue || offset.Value < 0m)
		{
			return default;
		}
		return GetValue<T>(_cache.GetValue(var_name, decimal.ToInt32(offset.Value)));
	}

	[FunctionDescription("时序", Hidden = true)]
	public bool?[] MVALUES_BOOL(string? var_name, decimal? count)
	{
		return MVALUES<bool?>(var_name, count);
	}

	[FunctionDescription("时序", Hidden = true)]
	public decimal?[] MVALUES_DECIMAL(string? var_name, decimal? count)
	{
		return MVALUES<decimal?>(var_name, count);
	}

	[FunctionDescription("时序", Hidden = true)]
	public DateTime?[] MVALUES_DATETIME(string? var_name, decimal? count)
	{
		return MVALUES<DateTime?>(var_name, count);
	}

	[FunctionDescription("时序", Hidden = true)]
	public string?[] MVALUES_STRING(string? var_name, decimal? count)
	{
		return MVALUES<string>(var_name, count);
	}

	[FunctionDescription("时序", Comment = "返回变量时间轴最近的N个记录值(moving values)", Example = "MVALUES(\"Tag1\"，10) -> Tag1最近10个记录值合集")]
	public T?[] MVALUES<T>([ParameterDescription("获取值的变量名称")] string? var_name, [ParameterDescription("最近记录值个数")] decimal? count)
	{
		if (var_name == null || !count.HasValue)
		{
			return Array.Empty<T>();
		}
		return (from x in _cache.GetValues(var_name, decimal.ToInt32(count.Value))
			select GetValue<T>(x.Value)).ToArray();
	}

	[FunctionDescription("时序", Hidden = true)]
	public bool?[] MTVALUES_BOOL(string? var_name, decimal? time)
	{
		return MTVALUES<bool?>(var_name, time);
	}

	[FunctionDescription("时序", Hidden = true)]
	public decimal?[] MTVALUES_DECIMAL(string? var_name, decimal? time)
	{
		return MTVALUES<decimal?>(var_name, time);
	}

	[FunctionDescription("时序", Hidden = true)]
	public DateTime?[] MTVALUES_DATETIME(string? var_name, decimal? time)
	{
		return MTVALUES<DateTime?>(var_name, time);
	}

	[FunctionDescription("时序", Hidden = true)]
	public string?[] MTVALUES_STRING(string? var_name, decimal? time)
	{
		return MTVALUES<string>(var_name, time);
	}

	[FunctionDescription("时序", Comment = "返回变量时间轴最近时间范围内的所有记录值(moving time values)", Example = "MTVALUES(\"Tag1\"，10) -> Tag1最近10秒记录值合集")]
	public T?[] MTVALUES<T>([ParameterDescription("获取值的变量名称")] string? var_name, [ParameterDescription("最近时间范围，单位秒")] decimal? time)
	{
		if (var_name == null || !time.HasValue)
		{
			return Array.Empty<T>();
		}
		TimeSpan relativeTimeSpan = TimeSpan.FromSeconds(decimal.ToDouble(time.Value));
		return (from x in _cache.GetValues(var_name, relativeTimeSpan)
			select GetValue<T>(x.Value)).ToArray();
	}

	[FunctionDescription("时序", Comment = "返回变量时间轴最近时间范围内的所有记录值的数量(moving time count)", Example = "MTCOUNT(\"Tag1\"，10) -> Tag1最近10秒数据集合的数量")]
	public decimal? MTCOUNT([ParameterDescription("获取值的变量名称")] string? var_name, [ParameterDescription("最近时间范围，单位秒")] decimal? time, [ParameterDescription("可选，是否忽略空值，默认为false")] bool? ignore_null = false)
	{
		if (var_name == null || !time.HasValue || !ignore_null.HasValue)
		{
			return null;
		}
		TimeSpan relativeTimeSpan = TimeSpan.FromSeconds(decimal.ToDouble(time.Value));
		List<KeyValuePair<DateTime, object>> list = _cache.GetValues(var_name, relativeTimeSpan);
		if (ignore_null.Value)
		{
			list = list.Where((KeyValuePair<DateTime, object> x) => x.Value != null).ToList();
		}
		return list.Count;
	}

	[FunctionDescription("时序", Comment = "返回给定变量名当前记录值与上一记录值的差值", Example = "DIFFLAST(\"Tag1\")")]
	public decimal? DIFFLAST([ParameterDescription("获取值的变量名称")] string? var_name)
	{
		if (var_name == null)
		{
			return null;
		}
		decimal? decimalValue = GetDecimalValue(_cache.GetValue(var_name, 0));
		if (!decimalValue.HasValue)
		{
			return null;
		}
		decimal? decimalValue2 = GetDecimalValue(_cache.GetValue(var_name, 1));
		if (!decimalValue2.HasValue)
		{
			return 0m;
		}
		return decimalValue - decimalValue2;
	}

	[FunctionDescription("时序", Comment = "返回给定变量名当前记录跟上一记录的真实差值，当差值为负数时返回0，当差值为正数或0时返回实际差值，没有上一值，返回0", Example = "TRUEDIFF(\"Tag1\")")]
	public decimal? TRUEDIFF([ParameterDescription("变量名称")] string? var_name)
	{
		decimal? num = DIFFLAST(var_name);
		if (!num.HasValue)
		{
			return null;
		}
		if (!(num < (decimal?)0m))
		{
			return num;
		}
		return 0m;
	}

	[FunctionDescription("时序", Comment = "返回变量最后两次数据采集的时间间隔，单位秒", Example = "INTERVALLAST(\"Tag1\")")]
	public decimal? INTERVALLAST([ParameterDescription("获取值的变量名称")] string? var_name)
	{
		if (var_name == null)
		{
			return null;
		}
		DateTime[] array = (from x in _cache.GetValues(var_name, 2)
			select x.Key).ToArray();
		if (array.Length != 2)
		{
			return null;
		}
		return (decimal)(array[0] - array[1]).TotalSeconds;
	}

	[FunctionDescription("时序", Comment = "返回变量最新的变化率，变化率=变化差值/时间间隔，单位每秒", Example = "DERIVATIVELAST(\"Tag1\")")]
	public decimal? DERIVATIVELAST([ParameterDescription("获取值的变量名称")] string? var_name)
	{
		if (var_name == null)
		{
			return null;
		}
		(DateTime, decimal)[] array = (from x in _cache.GetValues(var_name, 2)
			where x.Value != null && CanConvertToDecimal(x.Value.GetType())
			select (Key: x.Key, Convert.ToDecimal(x.Value))).ToArray();
		if (array.Length != 2)
		{
			return null;
		}
		return (array[0].Item2 - array[1].Item2) / (decimal)(array[0].Item1 - array[1].Item1).TotalSeconds;
	}

	[FunctionDescription("时序", Comment = "返回给定变量名当前记录值与上一记录值的差值，返回结果为负数时，自动加上量程数值，没有上一值时返回0", Example = "CHANGE(\"Tag\",100)")]
	public decimal? CHANGE([ParameterDescription("获取值的变量名称")] string? var_name, [ParameterDescription("量程值")] decimal? range)
	{
		if (var_name == null || !range.HasValue)
		{
			return null;
		}
		decimal? num = DIFFLAST(var_name);
		if (!num.HasValue)
		{
			return null;
		}
		if (!(num < (decimal?)0m))
		{
			return num;
		}
		return num + (decimal?)range.Value;
	}

	private bool CanConvertToDecimal(Type type)
	{
		if (!type.IsValueType)
		{
			return false;
		}
		if (!(type == typeof(decimal)) && !(type == typeof(float)))
		{
			return type == typeof(double);
		}
		return true;
	}

	private T? GetValue<T>(object? value)
	{
		if (value == null)
		{
			return default;
		}
		if ((typeof(T) == typeof(decimal) || typeof(T) == typeof(decimal?)) && !(value is decimal) && CanConvertToDecimal(value.GetType()))
		{
			value = Convert.ChangeType(value, typeof(decimal));
		}
		return (T)value;
	}

	private decimal? GetDecimalValue(object? value)
	{
		if (value == null)
		{
			return null;
		}
		if (CanConvertToDecimal(value.GetType()))
		{
			return Convert.ToDecimal(value);
		}
		return null;
	}
}
