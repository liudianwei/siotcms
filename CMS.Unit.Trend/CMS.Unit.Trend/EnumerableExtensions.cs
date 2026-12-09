using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Trend;

public static class EnumerableExtensions
{
	public static IEnumerable<TResult> Collect<TSource, TResult>(this IEnumerable<TSource> values, Func<TSource, TResult> selector)
	{
		return (from e in values.Select(selector)
			where e != null
			select e).Distinct().ToArray();
	}

	public static IEnumerable<string> Collect<TSource>(this IEnumerable<TSource> values, Func<TSource, string?> selector)
	{
		return (from e in values.Select(selector)
			where !string.IsNullOrWhiteSpace(e)
			select (e)).Distinct().ToArray();
	}

	public static bool IsEmpty(this IDictionary<string, object?> keyValuePairs)
	{
		if (keyValuePairs != null)
		{
			return keyValuePairs.All((KeyValuePair<string, object> e) => string.IsNullOrEmpty(e.Value?.ToString()));
		}
		return true;
	}
}
