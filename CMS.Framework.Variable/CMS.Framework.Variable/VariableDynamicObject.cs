using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CMS.Framework.Variable;

public class VariableDynamicObject : DynamicObject, IDictionary<string, object?>, ICollection<KeyValuePair<string, object?>>, IEnumerable<KeyValuePair<string, object?>>, IEnumerable
{
	private class PathSegment
	{
		public string Name { get; set; } = string.Empty;

		public bool IsArrayIndex { get; set; }

		public int Index { get; set; }

		public override string ToString()
		{
			if (!IsArrayIndex)
			{
				return Name;
			}
			return $"[{Index}]";
		}
	}

	private readonly Dictionary<string, object?> _properties = new Dictionary<string, object>();

	public object? this[string key]
	{
		get
		{
			if (!_properties.TryGetValue(key, out object value))
			{
				return null;
			}
			return value;
		}
		set
		{
			_properties[key] = value;
		}
	}

	public ICollection<string> Keys => _properties.Keys;

	public ICollection<object?> Values => _properties.Values;

	public int Count => _properties.Count;

	public bool IsReadOnly => false;

	public static VariableDynamicObject Create()
	{
		return new VariableDynamicObject();
	}

	public static VariableDynamicObject FromJson(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			throw new ArgumentException("JSON字符串不能为空", "json");
		}
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			ReadCommentHandling = JsonCommentHandling.Skip
		};
		Dictionary<string, JsonElement> dictionary = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, options);
		if (dictionary == null)
		{
			return new VariableDynamicObject();
		}
		return ConvertToDynamic(dictionary);
	}

	private static VariableDynamicObject ConvertToDynamic(Dictionary<string, JsonElement> dict)
	{
		VariableDynamicObject variableDynamicObject = new VariableDynamicObject();
		foreach (KeyValuePair<string, JsonElement> item in dict)
		{
			variableDynamicObject[item.Key] = ConvertJsonElement(item.Value);
		}
		return variableDynamicObject;
	}

	private static object? ConvertJsonElement(JsonElement element)
	{
		return element.ValueKind switch
		{
			JsonValueKind.Object => ConvertJsonObject(element), 
			JsonValueKind.Array => ConvertJsonArray(element), 
			JsonValueKind.String => element.GetString(), 
			JsonValueKind.Number => ConvertJsonNumber(element), 
			JsonValueKind.True => true, 
			JsonValueKind.False => false, 
			JsonValueKind.Null => null, 
			_ => null, 
		};
	}

	private static VariableDynamicObject ConvertJsonObject(JsonElement element)
	{
		VariableDynamicObject variableDynamicObject = new VariableDynamicObject();
		foreach (JsonProperty item in element.EnumerateObject())
		{
			variableDynamicObject[item.Name] = ConvertJsonElement(item.Value);
		}
		return variableDynamicObject;
	}

	private static List<object?> ConvertJsonArray(JsonElement element)
	{
		return element.EnumerateArray().Select(ConvertJsonElement).ToList();
	}

	private static object ConvertJsonNumber(JsonElement element)
	{
		if (element.TryGetInt32(out var value))
		{
			return value;
		}
		if (element.TryGetInt64(out var value2))
		{
			return value2;
		}
		if (element.TryGetDouble(out var value3))
		{
			return value3;
		}
		return element.GetDecimal();
	}

	public object? GetValue(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return this;
		}
		PathSegment[] array = ParsePath(path);
		object value = this;
		PathSegment[] array2 = array;
		foreach (PathSegment pathSegment in array2)
		{
			if (value == null)
			{
				return null;
			}
			if (pathSegment.IsArrayIndex)
			{
				if (value is IList list && pathSegment.Index < list.Count)
				{
					value = list[pathSegment.Index];
					continue;
				}
				return null;
			}
			if (value is VariableDynamicObject variableDynamicObject)
			{
				if (!variableDynamicObject.TryGetValue(pathSegment.Name, out value))
				{
					return null;
				}
				continue;
			}
			return null;
		}
		return value;
	}

	public void SetValue(string path, object? value)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentException("路径不能为空", "path");
		}
		PathSegment[] array = ParsePath(path);
		if (array.Length == 0)
		{
			throw new ArgumentException("路径格式不正确", "path");
		}
		SetValueInternal(this, array, 0, value);
	}

	private void SetValueInternal(object current, PathSegment[] segments, int index, object? value)
	{
		if (index < segments.Length)
		{
			PathSegment pathSegment = segments[index];
			bool isLastSegment = index == segments.Length - 1;
			if (pathSegment.IsArrayIndex)
			{
				HandleArraySegment(current, pathSegment, segments, index, isLastSegment, value);
			}
			else
			{
				HandlePropertySegment(current, pathSegment, segments, index, isLastSegment, value);
			}
		}
	}

	private void HandleArraySegment(object current, PathSegment segment, PathSegment[] segments, int index, bool isLastSegment, object? value)
	{
		if (!(current is IList list))
		{
			throw new InvalidOperationException($"路径段 {segment} 需要一个列表，但找到了 {current?.GetType().Name ?? "null"}");
		}
		EnsureListLength(list, segment.Index);
		if (isLastSegment)
		{
			list[segment.Index] = value;
			return;
		}
		PathSegment nextSegment = segments[index + 1];
		object obj = list[segment.Index];
		obj = EnsureCorrectObjectType(obj, nextSegment);
		list[segment.Index] = obj;
		SetValueInternal(obj, segments, index + 1, value);
	}

	private void HandlePropertySegment(object current, PathSegment segment, PathSegment[] segments, int index, bool isLastSegment, object? value)
	{
		if (!(current is VariableDynamicObject variableDynamicObject))
		{
			throw new InvalidOperationException("路径段 " + segment.Name + " 需要一个对象，但找到了 " + (current?.GetType().Name ?? "null"));
		}
		if (isLastSegment)
		{
			variableDynamicObject[segment.Name] = value;
			return;
		}
		PathSegment pathSegment = segments[index + 1];
		if (!variableDynamicObject.TryGetValue(segment.Name, out object value2))
		{
			value2 = CreateObjectForSegment(pathSegment);
			variableDynamicObject[segment.Name] = value2;
		}
		else
		{
			value2 = EnsureCorrectObjectType(value2, pathSegment);
			variableDynamicObject[segment.Name] = value2;
		}
		SetValueInternal(value2, segments, index + 1, value);
	}

	private static void EnsureListLength(IList list, int requiredIndex)
	{
		while (list.Count <= requiredIndex)
		{
			list.Add(null);
		}
	}

	private static object CreateObjectForSegment(PathSegment segment)
	{
		if (!segment.IsArrayIndex)
		{
			return new VariableDynamicObject();
		}
		return new List<object>();
	}

	private static object? EnsureCorrectObjectType(object? obj, PathSegment nextSegment)
	{
		if (obj == null)
		{
			return CreateObjectForSegment(nextSegment);
		}
		if (nextSegment.IsArrayIndex && !(obj is IList))
		{
			return new List<object>();
		}
		if (!nextSegment.IsArrayIndex && !(obj is VariableDynamicObject))
		{
			return new VariableDynamicObject();
		}
		return obj;
	}

	private PathSegment[] ParsePath(string path)
	{
		List<PathSegment> list = new List<PathSegment>();
		foreach (Match item in new Regex("([^\\.\\[\\]]+)|\\[(\\d+)\\]").Matches(path))
		{
			if (item.Groups[1].Success)
			{
				list.Add(new PathSegment
				{
					Name = item.Groups[1].Value
				});
			}
			else if (item.Groups[2].Success)
			{
				list.Add(new PathSegment
				{
					IsArrayIndex = true,
					Index = int.Parse(item.Groups[2].Value)
				});
			}
		}
		return list.ToArray();
	}

	public string ToJson(bool indented = false)
	{
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			WriteIndented = indented
		};
		return JsonSerializer.Serialize(this, options);
	}

	public override bool TryGetMember(GetMemberBinder binder, out object? result)
	{
		if (_properties.TryGetValue(binder.Name, out result))
		{
			return true;
		}
		result = new VariableDynamicObject();
		_properties[binder.Name] = result;
		return true;
	}

	public override bool TrySetMember(SetMemberBinder binder, object? value)
	{
		_properties[binder.Name] = value;
		return true;
	}

	public override bool TryGetIndex(GetIndexBinder binder, object[] indexes, out object? result)
	{
		result = null;
		if (indexes.Length != 1)
		{
			return false;
		}
		if (indexes[0] is int num)
		{
			List<string> list = _properties.Keys.ToList();
			if (num >= 0 && num < list.Count)
			{
				result = _properties[list[num]];
				return true;
			}
			return false;
		}
		if (indexes[0] is string key)
		{
			return _properties.TryGetValue(key, out result);
		}
		return false;
	}

	public override bool TrySetIndex(SetIndexBinder binder, object[] indexes, object? value)
	{
		if (indexes.Length != 1)
		{
			return false;
		}
		if (indexes[0] is string key)
		{
			_properties[key] = value;
			return true;
		}
		return false;
	}

	public void Add(string key, object? value)
	{
		_properties.Add(key, value);
	}

	public bool ContainsKey(string key)
	{
		return _properties.ContainsKey(key);
	}

	public bool Remove(string key)
	{
		return _properties.Remove(key);
	}

	public bool TryGetValue(string key, out object? value)
	{
		return _properties.TryGetValue(key, out value);
	}

	public void Add(KeyValuePair<string, object?> item)
	{
		_properties.Add(item.Key, item.Value);
	}

	public void Clear()
	{
		_properties.Clear();
	}

	public bool Contains(KeyValuePair<string, object?> item)
	{
		if (_properties.TryGetValue(item.Key, out object value))
		{
			return object.Equals(value, item.Value);
		}
		return false;
	}

	public void CopyTo(KeyValuePair<string, object?>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0 || arrayIndex > array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		if (array.Length - arrayIndex < Count)
		{
			throw new ArgumentException("目标数组空间不足");
		}
		int num = arrayIndex;
		foreach (KeyValuePair<string, object> property in _properties)
		{
			array[num++] = new KeyValuePair<string, object>(property.Key, property.Value);
		}
	}

	public bool Remove(KeyValuePair<string, object?> item)
	{
		if (Contains(item))
		{
			return _properties.Remove(item.Key);
		}
		return false;
	}

	public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
	{
		return _properties.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _properties.GetEnumerator();
	}
}
