using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CMS.Project.Abstractions;

namespace CMS.Unit.Trend;

public static class ObjectExtensions
{
	public static void Trim(this object obj)
	{
		if (obj == null)
		{
			return;
		}
		if (obj is IEnumerable enumerable)
		{
			{
				foreach (object item in enumerable)
				{
					item.TrimObj();
				}
				return;
			}
		}
		obj.TrimObj();
	}

	private static void TrimObj(this object obj)
	{
		if (obj == null)
		{
			return;
		}
		PropertyInfo[] array = (from e in obj.GetType().GetProperties()
			where e.PropertyType == typeof(string) && e.CanWrite && e.CanRead
			select e).ToArray();
		foreach (PropertyInfo propertyInfo in array)
		{
			object value = propertyInfo.GetValue(obj);
			if (value != null)
			{
				propertyInfo.SetValue(obj, value.ToString()?.Trim());
			}
		}
	}

	public static bool IsTrue(this object? obj)
	{
		Tuple<bool, bool, bool> tuple = CompatibleValue(obj?.ToString());
		if (tuple.Item1)
		{
			return tuple.Item3;
		}
		return false;
	}

	public static bool IsFalse(this object? obj)
	{
		Tuple<bool, bool, bool> tuple = CompatibleValue(obj?.ToString());
		if (tuple.Item1)
		{
			return !tuple.Item3;
		}
		return false;
	}

	public static Tuple<bool, bool, bool> CompatibleValue(string? value)
	{
		bool item;
		if (!(item = bool.TryParse(value, out var result)))
		{
			if (!double.TryParse(value, out var result2))
			{
				return new Tuple<bool, bool, bool>(item1: false, item2: false, item3: false);
			}
			result = result2 != 0.0;
		}
		return new Tuple<bool, bool, bool>(item1: true, item, result);
	}

	public static async Task<string> GetDBNameAsync(this IProjectAccessor projectAccessor)
	{
		return (await projectAccessor.GetProjectAsync()).Info.Id.ToLower() + "_data";
	}
}
