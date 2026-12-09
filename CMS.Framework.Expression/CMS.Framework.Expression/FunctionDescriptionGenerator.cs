using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CMS.Framework.Expression.Attributes;

namespace CMS.Framework.Expression;

public class FunctionDescriptionGenerator
{
	public static FunctionDescription[] GetFunctionDescription(object instance)
	{
		return GetFunctionDescription(instance.GetType());
	}

	public static FunctionDescription[] GetFunctionDescription(Type type)
	{
		List<FunctionDescription> list = new List<FunctionDescription>();
		MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);
		for (int i = 0; i < methods.Length; i++)
		{
			FunctionDescription functionDescription = GetFunctionDescription(methods[i]);
			if (functionDescription != null)
			{
				list.Add(functionDescription);
			}
		}
		return list.ToArray();
	}

	public static FunctionDescription? GetFunctionDescription(MethodInfo methodInfo)
	{
		FunctionDescriptionAttribute customAttribute = methodInfo.GetCustomAttribute<FunctionDescriptionAttribute>();
		if (customAttribute == null)
		{
			return null;
		}
		ParameterInfo[] parameters = methodInfo.GetParameters();
		FunctionParameterDescription[] parameters2 = parameters.Select((ParameterInfo p) =>
		{
			ParameterDescriptionAttribute customAttribute2 = p.GetCustomAttribute<ParameterDescriptionAttribute>();
			return new FunctionParameterDescription
			{
				Name = p.Name,
				Comment = (customAttribute2?.Comment ?? string.Empty)
			};
		}).ToArray();
		List<string> list = parameters.Select((ParameterInfo p) => (!p.HasDefaultValue) ? p.Name : ("[" + p.Name + "]")).ToList();
		ParameterInfo parameterInfo = parameters.FirstOrDefault((ParameterInfo p) => p.GetCustomAttribute<ParamArrayAttribute>() != null);
		if (parameterInfo != null)
		{
			list.Remove(parameterInfo.Name);
			for (int num = 1; num <= 2; num++)
			{
				list.Add("[" + parameterInfo.Name + num + "]");
			}
			list.Add("...");
		}
		string usage = methodInfo.Name + "(" + string.Join(", ", list) + ")";
		return new FunctionDescription
		{
			Type = customAttribute.Type,
			Name = methodInfo.Name,
			Usage = usage,
			Parameters = parameters2,
			Comment = customAttribute.Comment,
			Example = customAttribute.Example,
			Hidden = customAttribute.Hidden
		};
	}
}
