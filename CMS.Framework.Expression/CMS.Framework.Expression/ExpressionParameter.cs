using System;

namespace CMS.Framework.Expression;

public class ExpressionParameter
{
	public string Name { get; private set; }

	public Type Type { get; private set; }

	public object? Value { get; private set; }

	public ExpressionParameter(string name, object? value = null)
	{
		Name = name;
		(Type, Value) = PrepareValue((value == null) ? typeof(Nullable) : value.GetType(), value);
	}

	public ExpressionParameter(string name, Type type, object? value = null)
	{
		Name = name;
		(Type, Value) = PrepareValue(type, value);
	}

	public static (Type type, object? value) PrepareValue(Type type, object? value)
	{
		if (!IsNeedConvertToDecimal(type))
		{
			return (type: type, value: value);
		}
		type = typeof(decimal?);
		if (value != null)
		{
			value = Convert.ToDecimal(value);
		}
		return (type: type, value: value);
	}

	public static bool IsNeedConvertToDecimal(Type type)
	{
		if (!type.IsValueType)
		{
			return false;
		}
		if (!(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(float)) && !(type == typeof(double)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(byte)) && !(type == typeof(sbyte)) && !(type == typeof(long)))
		{
			return type == typeof(ulong);
		}
		return true;
	}
}
