using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable;

public class HeartbeatContext(string name, int interval, VarHeartbeatConfig[] configs, IExpressionExecutor expressionExecutor, ILogger logger)
{
	private static readonly TimeSpan TriggerOffset = TimeSpan.FromMilliseconds(200.0);

	private readonly Dictionary<string, int[]> _rangeValueCache = new Dictionary<string, int[]>();

	public string Name { get; } = name;

	public int Interval { get; } = interval;

	public VarHeartbeatConfig[] Configs { get; } = configs;

	public int TriggerCount { get; private set; }

	public DateTime LastTriggerTime { get; private set; }

	public bool CanTrigger => (DateTime.Now - LastTriggerTime).Add(TriggerOffset) > TimeSpan.FromSeconds(Interval);

	public Dictionary<string, object?> GetWriteData()
	{
		DateTime now = DateTime.Now;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		VarHeartbeatConfig[] configs = Configs;
		foreach (VarHeartbeatConfig varHeartbeatConfig in configs)
		{
			try
			{
				object value;
				switch (varHeartbeatConfig.Type)
				{
				default:
					continue;
				case VarHeartbeatType.Expression:
					value = expressionExecutor.ExecuteAsync(varHeartbeatConfig.Value).GetAwaiter().GetResult();
					break;
				case VarHeartbeatType.RangeValue:
					value = GetRangeValueWriteData(varHeartbeatConfig.Tag, varHeartbeatConfig.Value);
					break;
				}
				dictionary[varHeartbeatConfig.Tag] = value;
			}
			catch (Exception exception)
			{
				logger.LogError(exception, "心跳服务：{name} -> {tag}，生成下发值失败", Name, varHeartbeatConfig.Tag);
			}
		}
		TriggerCount = ((TriggerCount < 2147482647) ? (TriggerCount + 1) : 0);
		LastTriggerTime = now;
		logger.LogInformation("心跳服务：{name} -> {value}", Name, string.Join(",", dictionary.Select((KeyValuePair<string, object> x) => $"{x.Key}:{x.Value}")));
		return dictionary;
	}

	private object? GetRangeValueWriteData(string tag, string value)
	{
		int[] array;
		if (_rangeValueCache.TryGetValue(tag, out int[] value2))
		{
			array = value2;
		}
		else
		{
			array = (from x in value.Split('~')
				where int.TryParse(x, out var _)
				select x).Select(int.Parse).ToArray();
			if (array.Length != 2)
			{
				return null;
			}
			_rangeValueCache[tag] = array;
		}
		int num = array[0];
		int num2 = array[1];
		int num3 = TriggerCount % (Math.Abs(num - num2) + 1);
		return (num < num2) ? (num + num3) : (num - num3);
	}
}
