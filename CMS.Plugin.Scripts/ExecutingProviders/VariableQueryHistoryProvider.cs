using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using CMS.Unit.VariableTimingData;
using InfluxDB.Client.Core.Flux.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Scripts.ExecutingProviders;

public class VariableQueryHistoryProvider : IScriptAddition, IScriptExecutor, IScriptExecutorFactory
{
	public static readonly ScriptExecuteIdentity ReadHistoryIdentity = new ScriptExecuteIdentity("CMS.RuntimeVariable", "readHistory");

	public static readonly VariableQueryHistoryProvider Instance = new VariableQueryHistoryProvider();

	private static readonly string Code = ScriptLoader.Load("CMS.RuntimeVariable.readHistory");

	private static readonly string[] dateTimeFormat = new string[12]
	{
		"yyyy", "yyyy-MM", "yyyy-MM-dd", "yyyy-MM-dd HH", "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss", "yyyy", "yyyy/MM", "yyyy/MM/dd", "yyyy/MM/dd HH",
		"yyyy/MM/dd HH:mm", "yyyy/MM/dd HH:mm:ss"
	};

	private readonly Dictionary<string, VariableInfo> varMap = new Dictionary<string, VariableInfo>();

	public IEnumerable<ScriptMethodIdentity> MethodIdentities => new ScriptMethodIdentity[1]
	{
		new ScriptMethodIdentity("变量", "查询变量历史数据", "Dictionary<DateTimeOffset,string> data=ReadHistory(\"a1\",\"2024-04-23 11:22:33\",\"2024-04-23 11:24:33\");", "查询变量的指定时间范围的历史记录", "Dictionary<DateTimeOffset, string> 查询后的结果", new Argument[3]
		{
			new Argument("name", "string", "变量名"),
			new Argument("startTime", "string", "开始时间"),
			new Argument("endTime", "string", "结束时间")
		}, "Dictionary<DateTimeOffset, string> ReadHistory(string varName, string startTime, string endTime)")
	};

	public virtual ScriptExecuteIdentity Identity => ReadHistoryIdentity;

	public bool SendScripter => true;

	public IScriptExecutor CreateScriptExecutor(IServiceProvider provider)
	{
		return this;
	}

	private DateTime ToDateTime(string start)
	{
		string[] array = dateTimeFormat;
		foreach (string format in array)
		{
			if (DateTime.TryParseExact(start, format, null, DateTimeStyles.None, out var result))
			{
				return result;
			}
		}
		return DateTime.Parse(start);
	}

	private (DateTime, DateTime) GetRange(string start, string end)
	{
		DateTime dateTime = ToDateTime(start);
		DateTime dateTime2 = dateTime;
		if (string.IsNullOrEmpty(end))
		{
			if (start.Length == 4)
			{
				dateTime2 = dateTime2.AddYears(1);
			}
			else if (start.Length == 7)
			{
				dateTime2 = dateTime2.AddMonths(1);
			}
			else if (start.Length == 10)
			{
				dateTime2 = dateTime2.AddDays(1.0);
			}
			else if (start.Length == 13)
			{
				dateTime2 = dateTime2.AddHours(1.0);
			}
			else
			{
				dateTime2 = ((start.Length != 16) ? dateTime2.AddSeconds(1.0) : dateTime2.AddMinutes(1.0));
			}
		}
		else
		{
			dateTime2 = ToDateTime(end);
		}
		return (dateTime.ToUniversalTime(), dateTime2.ToUniversalTime());
	}

	public async Task<string[]> ExecuteAsync(IServiceProvider provider, string[] inputs)
	{
		VariableTimingDataServiceBox requiredService = provider.GetRequiredService<VariableTimingDataServiceBox>();
		provider.GetRequiredService<IVariableTypeDeterminer>();
		IVarTagRepository requiredService2 = provider.GetRequiredService<IVarTagRepository>();
		string name = inputs[0];
		string start = inputs[1];
		string end = ((inputs.Length > 2) ? inputs[2] : null);
		VariableInfo variableInfo = FindTag(requiredService2, name);
		if (variableInfo == null)
		{
			return Array.Empty<string>();
		}
		(DateTime, DateTime) range = GetRange(start, end);
		DateTime item = range.Item1;
		DateTime item2 = range.Item2;
		string query = $"from(bucket: \"{requiredService.DengineIdentity.Bucket}\")\r\n  |> range(start: {item:yyyy-MM-ddTHH:mm:ssZ}, stop: {item2:yyyy-MM-ddTHH:mm:ssZ})\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{requiredService.DengineIdentity.Measurement}\" and r[\"_field\"]==\"{GetColumn(requiredService2, variableInfo.Name)}\" and r[\"variable\"] == \"{variableInfo.Id}\")\r\n  |> sort(desc:true)\r\n";
		List<FluxTable> list;
		try
		{
			list = await requiredService.Connection.GetQueryApi().QueryAsync(query, requiredService.DengineIdentity.Org);
			if (list.Count == 0)
			{
				return Array.Empty<string>();
			}
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			return Array.Empty<string>();
		}
		Dictionary<DateTimeOffset, string> dictionary = new Dictionary<DateTimeOffset, string>();
		foreach (FluxRecord record in list[0].Records)
		{
			object value2 = record.GetValue();
			DateTimeOffset key = record.GetTime().GetValueOrDefault().ToDateTimeOffset()
				.ToLocalTime();
			dictionary[key] = value2?.ToString();
		}
		return new string[1] { JsonSerializer.Serialize(dictionary) };
	}

	public VariableInfo? FindTag(IVarTagRepository tagRespository, string name)
	{
		return tagRespository.AsQueryable().FirstOrDefault((VarTag x) => x.Name == name)?.ToInfo();
	}

	public string GetColumn(IVarTagRepository tagRespository, string id)
	{
		if (!varMap.ContainsKey(id))
		{
			FindVars(tagRespository, new string[1] { id });
		}
		if (varMap.TryGetValue(id, out VariableInfo value))
		{
			return GetValueColumn(value.DataType, (value.Type != VariableType.IO) ? ((double?)null) : value.GetConfig<IOVariableConfig>()?.Zoom);
		}
		return "_value";
	}

	public void FindVars(IVarTagRepository tagRespository, IEnumerable<string> fields)
	{
		foreach (string field in fields)
		{
			if (!varMap.ContainsKey(field))
			{
				VariableInfo variableInfo = FindTag(tagRespository, field);
				if (variableInfo != null)
				{
					varMap[field] = variableInfo;
					varMap[variableInfo.Name] = variableInfo;
				}
			}
		}
	}

	public string GetValueColumn(VariableDataType type, double? zoom)
	{
		if (!VariableDataType.FloatTypes.HasFlag(type) && zoom.HasValue && zoom.ToString().Contains('.'))
		{
			return "fval";
		}
		if (VariableDataType.SaveAsLongTypes.HasFlag(type))
		{
			return "lval";
		}
		if (VariableDataType.UInt64.HasFlag(type))
		{
			return "uval";
		}
		if (VariableDataType.FloatTypes.HasFlag(type))
		{
			return "fval";
		}
		if (VariableDataType.DateTimeTypes.HasFlag(type))
		{
			return "tval";
		}
		if (VariableDataType.StringTypes.HasFlag(type))
		{
			return "sval";
		}
		throw new NotSupportedException(type.ToString());
	}

	public string Modify(string script)
	{
		return script + "\n" + Code;
	}
}
