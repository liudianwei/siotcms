using System;
using System.Collections.Generic;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class VariableDataSnapshotCacheUnit
{
	private readonly SnapshotValueKind kind;

	private readonly DateTime[] times;

	private readonly decimal?[]? decimalValues;

	private readonly float?[]? floatValues;

	private readonly double?[]? doubleValues;

	private readonly bool?[]? boolValues;

	private readonly DateTime?[]? dateTimeValues;

	private readonly string?[]? stringValues;

	private readonly object?[]? objectValues;

	private int head;

	private int count;

	public string Name { get; init; }

	public VariableInfo Info { get; init; }

	public DateTime LastUpdateTime { get; set; }

	public int Count => count;

	public VariableDataSnapshotCacheUnit(string name, VariableInfo info, int capacity)
	{
		if (capacity <= 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		Name = name;
		Info = info;
		times = new DateTime[capacity];
		head = 0;
		count = 0;
		LastUpdateTime = DateTime.UtcNow;
		kind = GetKind(info.DataType);
		switch (kind)
		{
		case SnapshotValueKind.Bool:
			boolValues = new bool?[capacity];
			break;
		case SnapshotValueKind.Decimal:
			decimalValues = new decimal?[capacity];
			break;
		case SnapshotValueKind.Float:
			floatValues = new float?[capacity];
			break;
		case SnapshotValueKind.Double:
			doubleValues = new double?[capacity];
			break;
		case SnapshotValueKind.DateTime:
			dateTimeValues = new DateTime?[capacity];
			break;
		case SnapshotValueKind.String:
			stringValues = new string[capacity];
			break;
		default:
			objectValues = new object[capacity];
			break;
		}
	}

	public void Add(DateTime utcTime, object? value)
	{
		times[head] = utcTime;
		switch (kind)
		{
		case SnapshotValueKind.Bool:
			boolValues[head] = ConvertToNullableBool(value);
			break;
		case SnapshotValueKind.Decimal:
			decimalValues[head] = ConvertToNullableDecimal(value);
			break;
		case SnapshotValueKind.Float:
			floatValues[head] = ConvertToNullableFloat(value);
			break;
		case SnapshotValueKind.Double:
			doubleValues[head] = ConvertToNullableDouble(value);
			break;
		case SnapshotValueKind.DateTime:
			dateTimeValues[head] = ConvertToNullableDateTime(value);
			break;
		case SnapshotValueKind.String:
			stringValues[head] = value as string;
			break;
		default:
			objectValues[head] = value;
			break;
		}
		head++;
		if (head == times.Length)
		{
			head = 0;
		}
		if (count < times.Length)
		{
			count++;
		}
	}

	public void Trim(DateTime expirationUtc)
	{
		while (count > 0)
		{
			int indexFromLatest = GetIndexFromLatest(count - 1);
			if (!(times[indexFromLatest] >= expirationUtc))
			{
				count--;
				continue;
			}
			break;
		}
	}

	public object? GetValueAtOffset(int offsetPoint)
	{
		if (offsetPoint < 0 || offsetPoint >= count)
		{
			return null;
		}
		int indexFromLatest = GetIndexFromLatest(offsetPoint);
		return GetValueAtIndex(indexFromLatest);
	}

	public object? GetValueAtTimePoint(DateTime timePoint)
	{
		for (int i = 0; i < count; i++)
		{
			int indexFromLatest = GetIndexFromLatest(i);
			if (times[indexFromLatest] <= timePoint)
			{
				return GetValueAtIndex(indexFromLatest);
			}
		}
		return null;
	}

	public List<KeyValuePair<DateTime, object?>> GetValuesLatest(int takeCount)
	{
		if (takeCount <= 0 || count == 0)
		{
			return new List<KeyValuePair<DateTime, object>>();
		}
		takeCount = Math.Min(takeCount, count);
		List<KeyValuePair<DateTime, object>> list = new List<KeyValuePair<DateTime, object>>(takeCount);
		for (int i = 0; i < takeCount; i++)
		{
			int indexFromLatest = GetIndexFromLatest(i);
			list.Add(new KeyValuePair<DateTime, object>(times[indexFromLatest], GetValueAtIndex(indexFromLatest)));
		}
		return list;
	}

	public List<KeyValuePair<DateTime, object?>> GetValuesSince(DateTime timePoint)
	{
		if (count == 0)
		{
			return new List<KeyValuePair<DateTime, object>>();
		}
		List<KeyValuePair<DateTime, object>> list = new List<KeyValuePair<DateTime, object>>();
		for (int i = 0; i < count; i++)
		{
			int indexFromLatest = GetIndexFromLatest(i);
			DateTime dateTime = times[indexFromLatest];
			object valueAtIndex = GetValueAtIndex(indexFromLatest);
			if (dateTime > timePoint)
			{
				list.Add(new KeyValuePair<DateTime, object>(dateTime, valueAtIndex));
				continue;
			}
			list.Add(new KeyValuePair<DateTime, object>(timePoint, valueAtIndex));
			return list;
		}
		return list;
	}

	private int GetIndexFromLatest(int offsetFromLatest)
	{
		int num = head - 1 - offsetFromLatest;
		if (num < 0)
		{
			num += times.Length;
		}
		return num;
	}

	private object? GetValueAtIndex(int index)
	{
		return kind switch
		{
			SnapshotValueKind.Bool => boolValues[index], 
			SnapshotValueKind.Decimal => decimalValues[index], 
			SnapshotValueKind.Float => floatValues[index], 
			SnapshotValueKind.Double => doubleValues[index], 
			SnapshotValueKind.DateTime => dateTimeValues[index], 
			SnapshotValueKind.String => stringValues[index], 
			_ => objectValues[index], 
		};
	}

	private static SnapshotValueKind GetKind(VariableDataType dataType)
	{
		if (VariableDataType.Bool.HasFlag(dataType))
		{
			return SnapshotValueKind.Bool;
		}
		if (VariableDataType.IntegerTypes.HasFlag(dataType))
		{
			return SnapshotValueKind.Decimal;
		}
		if (VariableDataType.Double.HasFlag(dataType))
		{
			return SnapshotValueKind.Double;
		}
		if (VariableDataType.Float.HasFlag(dataType))
		{
			return SnapshotValueKind.Float;
		}
		if (VariableDataType.DateTimeTypes.HasFlag(dataType))
		{
			return SnapshotValueKind.DateTime;
		}
		if (VariableDataType.StringTypes.HasFlag(dataType))
		{
			return SnapshotValueKind.String;
		}
		return SnapshotValueKind.Object;
	}

	private static bool? ConvertToNullableBool(object? value)
	{
		if (value != null)
		{
			if (value is bool value2)
			{
				return value2;
			}
			if (value is IConvertible)
			{
				return TryConvert<bool>(value);
			}
			return null;
		}
		return null;
	}

	private static decimal? ConvertToNullableDecimal(object? value)
	{
		if (value != null)
		{
			if (value is decimal value2)
			{
				return value2;
			}
			if (value is IConvertible)
			{
				return TryConvert<decimal>(value);
			}
			return null;
		}
		return null;
	}

	private static float? ConvertToNullableFloat(object? value)
	{
		if (value != null)
		{
			if (value is float value2)
			{
				return value2;
			}
			if (value is IConvertible)
			{
				return TryConvert<float>(value);
			}
			return null;
		}
		return null;
	}

	private static double? ConvertToNullableDouble(object? value)
	{
		if (value != null)
		{
			if (value is double value2)
			{
				return value2;
			}
			if (value is IConvertible)
			{
				return TryConvert<double>(value);
			}
			return null;
		}
		return null;
	}

	private static DateTime? ConvertToNullableDateTime(object? value)
	{
		if (value != null)
		{
			if (value is DateTime value2)
			{
				return value2;
			}
			if (value is IConvertible)
			{
				return TryConvert<DateTime>(value);
			}
			return null;
		}
		return null;
	}

	private static T? TryConvert<T>(object value) where T : struct
	{
		try
		{
			return (T)Convert.ChangeType(value, typeof(T));
		}
		catch
		{
			return null;
		}
	}
}
