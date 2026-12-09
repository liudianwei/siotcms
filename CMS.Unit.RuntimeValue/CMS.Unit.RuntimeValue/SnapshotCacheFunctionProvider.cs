using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.RuntimeValue;

public class SnapshotCacheFunctionProvider : IExpressionFunctionProvider
{
	private IVariableDataSnapshotCache _cache;

	private IServiceScopeFactory _serviceScopeFactory;

	private static readonly Regex ParameterRegex = new Regex("\"([^\"]*)\"", RegexOptions.Compiled);

	public string Name { get; } = "snapshot";

	public SnapshotCacheFunctionProvider(IVariableDataSnapshotCache cache, IServiceScopeFactory serviceScopeFactory)
	{
		_cache = cache;
		_serviceScopeFactory = serviceScopeFactory;
	}

	public object GetFunctionContext()
	{
		return new SnapshotCacheFunctions(_cache);
	}

	public string[] DetectFunctionParameter(string funtion, string functionSegment)
	{
		Match match = ParameterRegex.Match(functionSegment);
		if (match.Success)
		{
			return new string[1] { match.Groups[1].Value };
		}
		return Array.Empty<string>();
	}

	public string PrepareFunction(string function, string functionSegment)
	{
		string text = Name + "." + function;
		switch (function)
		{
		case "PREVALUE":
		case "MVALUES":
		case "MTVALUES":
		{
			string[] array = DetectFunctionParameter(function, functionSegment);
			if (array.Length != 1)
			{
				break;
			}
			string item = array[0];
			using (IServiceScope serviceScope = _serviceScopeFactory.CreateScope())
			{
				List<VarTag> result = serviceScope.ServiceProvider.GetRequiredService<IVariableQueryService>().FindTagByNamesAsync(new List<string> { item }).GetAwaiter()
					.GetResult();
				if (result != null && result.Count > 0)
				{
					VarTag varTag = result[0];
					if (VariableDataType.Bool.HasFlag(varTag.DataType))
					{
						text += "_BOOL";
					}
					if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(varTag.DataType))
					{
						text += "_DECIMAL";
					}
					if (VariableDataType.DateTimeTypes.HasFlag(varTag.DataType))
					{
						text += "_DATETIME";
					}
					if (VariableDataType.StringTypes.HasFlag(varTag.DataType))
					{
						text += "_STRING";
					}
				}
			}
			break;
		}
		}
		return text;
	}
}
