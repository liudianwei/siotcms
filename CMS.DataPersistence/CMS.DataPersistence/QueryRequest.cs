using System;
using System.Collections.Generic;

namespace CMS.DataPersistence;

public class QueryRequest : Dictionary<string, object>, IQueryRequest, IReadOnlyQueryRequest
{
	public Type? Type { get; set; }

	public string? SetName { get; set; }

	public int? FieldCount { get; set; }

	public T GetOrDefault<T>(string name)
	{
		if (TryGetValue(name, out object value) && value is T)
		{
			return (T)value;
		}
		return default;
	}
}
