using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable;

public class HeartbeatService
{
	private List<HeartbeatContext>? _heartbeats;

	private Timer? _heartbeatTimer;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly ILogger<HeartbeatService> _logger;

	public HeartbeatService(ILogger<HeartbeatService> logger, IVariableTypeDeterminer variableTypeDeterminer, IVariableDataCache variableDataCache, IExpressionExecutor expressionExecutor)
	{
		_expressionExecutor = expressionExecutor;
		_variableTypeDeterminer = variableTypeDeterminer;
		_logger = logger;
	}

	public void Start(IServiceProvider serviceProvider)
	{
		IEnumerable<VarHeartbeat> all = serviceProvider.GetRequiredService<IVarHeartbeatRepository>().GetAll();
		_heartbeats = (from x in all
			where x.Enabled
			select new HeartbeatContext(x.Name, x.Interval, x.Config, _expressionExecutor, _logger)).ToList();
		_heartbeatTimer = new Timer(OnHeartbeatTimerCallback, null, TimeSpan.Zero, TimeSpan.FromSeconds(1.0));
	}

	public void Stop()
	{
		_heartbeats?.Clear();
		_heartbeats = null;
		_heartbeatTimer?.Dispose();
		_heartbeatTimer = null;
	}

	private async void OnHeartbeatTimerCallback(object? state)
	{
		if (_heartbeats == null || _heartbeats.Count == 0)
		{
			return;
		}
		try
		{
			List<HeartbeatContext> source = _heartbeats.Where((HeartbeatContext x) => x.CanTrigger).ToList();
			Dictionary<string, object> writeHeartbeatsData = MergeDictionaries(source.Select((HeartbeatContext x) => x.GetWriteData()).ToArray());
			if (writeHeartbeatsData.Count != 0)
			{
				Guid traceId = Guid.NewGuid();
				_logger.LogInformation("心跳服务：开始下发，TraceId={id}，Count={count}", traceId, writeHeartbeatsData.Count);
				await _variableTypeDeterminer.WriteVariableAsync(writeHeartbeatsData, traceId);
				_logger.LogInformation("心跳服务：下发完成，TraceId={id}，Count={count}", traceId, writeHeartbeatsData.Count);
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "心跳服务：下发失败");
		}
	}

	private static Dictionary<TKey, TValue> MergeDictionaries<TKey, TValue>(params Dictionary<TKey, TValue>[] dictionaries) where TKey : notnull
	{
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
		for (int i = 0; i < dictionaries.Length; i++)
		{
			foreach (KeyValuePair<TKey, TValue> item in dictionaries[i])
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return dictionary;
	}
}
