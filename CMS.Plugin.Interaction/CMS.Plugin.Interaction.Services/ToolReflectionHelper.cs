using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Attributes;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Services;

public static class ToolReflectionHelper
{
	public static IEnumerable<ToolDefinition> GetToolDefinitions(Type providerType, string providerName)
	{
		IEnumerable<MethodInfo> enumerable = from m in providerType.GetMethods(BindingFlags.Instance | BindingFlags.Public)
			where m.GetCustomAttribute<ToolAttribute>() != null
			select m;
		foreach (MethodInfo item in enumerable)
		{
			ToolAttribute customAttribute = item.GetCustomAttribute<ToolAttribute>();
			yield return new ToolDefinition
			{
				Name = customAttribute.Name,
				Description = customAttribute.Description,
				ProviderName = providerName,
				Parameters = GenerateParameterSchema(item)
			};
		}
	}

	public static async Task<object> InvokeToolMethod(object providerInstance, string toolName, Dictionary<string, object>? arguments, CancellationToken cancellationToken)
	{
		MethodInfo methodInfo = FindToolMethod(providerInstance.GetType(), toolName);
		if (methodInfo == null)
		{
			throw new InvalidOperationException("Tool method '" + toolName + "' not found");
		}
		object[] parameters = ConvertArguments(methodInfo, arguments, cancellationToken);
		try
		{
			object obj = methodInfo.Invoke(providerInstance, parameters);
			if (obj is Task task)
			{
				await task;
				if (task.GetType().IsGenericType)
				{
					return task.GetType().GetProperty("Result")?.GetValue(task) ?? new object();
				}
				return new object();
			}
			return obj ?? new object();
		}
		catch (TargetInvocationException ex)
		{
			throw ex.InnerException ?? ex;
		}
	}

	private static MethodInfo? FindToolMethod(Type providerType, string toolName)
	{
		return providerType.GetMethods(BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.GetCustomAttribute<ToolAttribute>()?.Name == toolName);
	}

	private static Dictionary<string, object> GenerateParameterSchema(MethodInfo method)
	{
		List<ParameterInfo> list = (from p in method.GetParameters()
			where p.ParameterType != typeof(CancellationToken)
			select p).ToList();
		if (!list.Any())
		{
			return new Dictionary<string, object>
			{
				["type"] = "object",
				["properties"] = new Dictionary<string, object>(),
				["required"] = Array.Empty<string>()
			};
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<string> list2 = new List<string>();
		foreach (ParameterInfo item in list)
		{
			ToolParameterAttribute customAttribute = item.GetCustomAttribute<ToolParameterAttribute>();
			string text = item.Name ?? "unknown";
			dictionary[text] = new Dictionary<string, object>
			{
				["type"] = GetJsonSchemaType(item.ParameterType),
				["description"] = customAttribute?.Description ?? ("Parameter " + text)
			};
			if (customAttribute?.Required ?? (!item.HasDefaultValue))
			{
				list2.Add(text);
			}
		}
		return new Dictionary<string, object>
		{
			["type"] = "object",
			["properties"] = dictionary,
			["required"] = list2.ToArray()
		};
	}

	private static string GetJsonSchemaType(Type type)
	{
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			type = Nullable.GetUnderlyingType(type) ?? type;
		}
		switch (Type.GetTypeCode(type))
		{
		case TypeCode.Boolean:
			return "boolean";
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
			return "integer";
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return "number";
		case TypeCode.Char:
		case TypeCode.String:
			return "string";
		case TypeCode.DateTime:
			return "string";
		default:
			return (type.IsArray || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))) ? "array" : "object";
		}
	}

	private static object?[] ConvertArguments(MethodInfo method, Dictionary<string, object>? arguments, CancellationToken cancellationToken)
	{
		ParameterInfo[] parameters = method.GetParameters();
		object[] array = new object[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			if (parameterInfo.ParameterType == typeof(CancellationToken))
			{
				array[i] = cancellationToken;
				continue;
			}
			string name = parameterInfo.Name;
			if (name != null && arguments != null && arguments.ContainsKey(name))
			{
				object value = arguments[name];
				array[i] = ConvertValue(value, parameterInfo.ParameterType);
			}
			else if (parameterInfo.HasDefaultValue)
			{
				array[i] = parameterInfo.DefaultValue;
			}
			else
			{
				array[i] = GetDefaultValue(parameterInfo.ParameterType);
			}
		}
		return array;
	}

	private static object? ConvertValue(object value, Type targetType)
	{
		if (value == null)
		{
			return null;
		}
		if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			targetType = Nullable.GetUnderlyingType(targetType) ?? targetType;
		}
		if (targetType.IsAssignableFrom(value.GetType()))
		{
			return value;
		}
		if (value is JsonElement element)
		{
			return ConvertJsonElement(element, targetType);
		}
		try
		{
			return Convert.ChangeType(value, targetType);
		}
		catch
		{
			return GetDefaultValue(targetType);
		}
	}

	private static object? ConvertJsonElement(JsonElement element, Type targetType)
	{
		return Type.GetTypeCode(targetType) switch
		{
			TypeCode.Boolean => element.GetBoolean(), 
			TypeCode.SByte => element.GetSByte(), 
			TypeCode.Byte => element.GetByte(), 
			TypeCode.Int16 => element.GetInt16(), 
			TypeCode.UInt16 => element.GetUInt16(), 
			TypeCode.Int32 => element.GetInt32(), 
			TypeCode.UInt32 => element.GetUInt32(), 
			TypeCode.Int64 => element.GetInt64(), 
			TypeCode.UInt64 => element.GetUInt64(), 
			TypeCode.Single => element.GetSingle(), 
			TypeCode.Double => element.GetDouble(), 
			TypeCode.Decimal => element.GetDecimal(), 
			TypeCode.String => element.GetString(), 
			TypeCode.DateTime => element.GetDateTime(), 
			_ => JsonSerializer.Deserialize(element.GetRawText(), targetType), 
		};
	}

	private static object? GetDefaultValue(Type type)
	{
		if (!type.IsValueType)
		{
			return null;
		}
		return Activator.CreateInstance(type);
	}
}
