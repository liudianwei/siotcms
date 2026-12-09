using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CMS.Framework.Variable.Protocol;

public class Element
{
	private ValueRule? _valueRule;

	public string key { get; set; }

	public string name { get; set; }

	public string? type { get; set; }

	[JsonIgnore]
	public bool IsSelect => type == "select";

	[JsonIgnore]
	public bool IsValue => type == "value";

	[JsonIgnore]
	public bool IsVirtual { get; set; }

	public List<JToken>? selectValues { get; set; }

	public string? selectValue { get; set; }

	[JsonIgnore]
	public List<Element_SelectValue>? SelectValues_Real { get; set; }

	public ValueRule valueRule
	{
		get
		{
			if (_valueRule == null)
			{
				_valueRule = new ValueRule
				{
					defaultValue = string.Empty,
					rule = "^\\d+$"
				};
			}
			return _valueRule;
		}
		set
		{
			_valueRule = value;
		}
	}

	public string? systemType { get; set; }

	[JsonIgnore]
	public bool IsStrLength => systemType == "StrLength";

	public void Overwrite(JObject jObject)
	{
		if (jObject.TryGetValue(key + "_Advanced", out JToken value))
		{
			Advanced advanced = JsonConvert.DeserializeObject<Advanced>(value?.ToString() ?? string.Empty);
			if (advanced != null && advanced.valueRule != null)
			{
				Mapper(advanced.valueRule, valueRule);
			}
		}
	}

	public void Mapper(object source, object target)
	{
		foreach (PropertyInfo item in from e in source.GetType().GetProperties()
			where e.CanWrite && e.CanRead
			select e)
		{
			object value = item.GetValue(source);
			if (value != null)
			{
				object obj = item.GetValue(target);
				if (obj == null && IsCustomType(item.PropertyType))
				{
					obj = Activator.CreateInstance(item.PropertyType);
				}
				if (IsCustomType(item.PropertyType))
				{
					item.SetValue(target, obj);
					Mapper(value, obj);
				}
				else
				{
					item.SetValue(target, value);
				}
			}
		}
	}

	public bool IsCustomType(Type type)
	{
		if (type != typeof(object) && Type.GetTypeCode(type) == TypeCode.Object)
		{
			return type.IsClass;
		}
		return false;
	}

	public Element CopySth()
	{
		Element obj = MemberwiseClone() as Element;
		obj.valueRule = JsonConvert.DeserializeObject<ValueRule>(JsonConvert.SerializeObject(valueRule));
		return obj;
	}
}
