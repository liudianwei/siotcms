using System;
using System.Collections.Generic;
using System.Timers;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Services;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class RepeatedTaskProcessingUnit : DynamicExpressoDataProcessingUnit<RepeatedTaskProcessingUnitConfig>, IRunningControl
{
	private readonly PubSubClient _pubSubClient;

	private readonly IVariableDataCache _dataCache;

	private readonly IExpressionExecutor _expressionExecutor;

	private new readonly ILogger<RepeatedTaskProcessingUnit> _logger;

	private readonly List<string> _expressionVariables = new List<string>();

	private IDataPipelineParts? _dataSource;

	private Timer? _timer;

	private int _repeatedTimes;

	public RepeatedTaskProcessingUnit(RepeatedTaskProcessingUnitConfig config, DynamicExpressResultLastValueShareCache shareCache, PubSubClient pubSubClient, IVariableDataCache dataCache, ILogger<RepeatedTaskProcessingUnit> logger, IExpressionExecutor expressionExecutor)
		: base(config, shareCache, (ILogger<DynamicExpressoDataProcessingUnit<RepeatedTaskProcessingUnitConfig>>)logger)
	{
		_pubSubClient = pubSubClient;
		_dataCache = dataCache;
		_logger = logger;
		_expressionExecutor = expressionExecutor;
		if (!string.IsNullOrEmpty(config.StopExpression))
		{
			string[] collection = _expressionExecutor.DetectVariables(Config.StopExpression);
			_expressionVariables.AddRange(collection);
		}
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
		foreach (IDataPipelineParts item in parentPipeline)
		{
			if (item.NodeType == NodeType.DataSource)
			{
				_dataSource = item;
				break;
			}
		}
	}

	public new void Stop()
	{
		base.Stop();
		StopTimer();
	}

	protected override void Process(List<DataMessage> messages)
	{
		bool flag = false;
		foreach (DataMessage message in messages)
		{
			if (IsCallToCancel(message))
			{
				StopTimer();
				return;
			}
			if (IsRepeatedMessage(message))
			{
				flag = true;
				continue;
			}
			Dictionary<string, object> data = new Dictionary<string, object> { { "RepeatedTaskProcessingUnitFrequent", false } };
			ProcessFlowPayload payload = new ProcessFlowPayload
			{
				Data = data
			};
			message.UpdateProcessFlowInfo(_dataSource, payload);
		}
		if (!flag)
		{
			StartTimer();
		}
	}

	private bool IsRepeatedMessage(DataMessage message)
	{
		message.GetFlowDynamicParamMap().TryGetValue("RepeatedTaskProcessingUnitFrequent", out object value);
		if (value is bool)
		{
			return (bool)value;
		}
		return false;
	}

	private bool IsCallToCancel(DataMessage message)
	{
		message.GetFlowDynamicParamMap().TryGetValue("RepeatedTaskProcessingUnitCancel", out object value);
		if (value is bool)
		{
			return (bool)value;
		}
		return false;
	}

	private void SendRepeatedMessage()
	{
		DataMessage dataMessage = new DataMessage();
		Dictionary<string, object> data = new Dictionary<string, object> { { "RepeatedTaskProcessingUnitFrequent", true } };
		ProcessFlowPayload payload = new ProcessFlowPayload
		{
			Data = data
		};
		dataMessage.AddProcessFlowInfo(_dataSource);
		dataMessage.UpdateProcessFlowInfo(_dataSource, payload);
		List<DataMessage> messages = new List<DataMessage> { dataMessage };
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
		}
		string dataFlowInputTopic = _pubSubClient.GetDataFlowInputTopic(new List<IDataPipelineParts> { _dataSource });
		_pubSubClient.Publish(new DataPipelineEvent(dataFlowInputTopic, messages));
		_repeatedTimes++;
		if (Config.Times > 0 && _repeatedTimes >= Config.Times)
		{
			StopTimer();
		}
	}

	private void StartTimer()
	{
		StopTimer();
		int milliseconds = GetMilliseconds(Config.FrequencyUnit, Config.FrequencyValue);
		_timer = new Timer(milliseconds);
		_timer.Elapsed += TimerElapsed;
		_timer.AutoReset = true;
		_timer.Enabled = true;
		if (_expressionVariables.Count > 0)
		{
			_dataCache.TagChanged += OnTagValueChanged;
		}
	}

	private void StopTimer()
	{
		_repeatedTimes = 0;
		if (_expressionVariables.Count > 0)
		{
			_dataCache.TagChanged -= OnTagValueChanged;
		}
		if (_timer != null)
		{
			_timer.Elapsed -= TimerElapsed;
			_timer.Stop();
			_timer.Dispose();
			_timer = null;
		}
	}

	private void TimerElapsed(object? sender, ElapsedEventArgs e)
	{
		SendRepeatedMessage();
	}

	private int GetMilliseconds(TimeUnit unit, int value)
	{
		return unit switch
		{
			TimeUnit.毫秒 => value, 
			TimeUnit.秒 => value * 1000, 
			TimeUnit.分 => value * 1000 * 60, 
			TimeUnit.时 => value * 1000 * 60 * 60, 
			TimeUnit.日 => value * 1000 * 60 * 60 * 24, 
			TimeUnit.周 => value * 1000 * 60 * 60 * 24 * 7, 
			_ => throw new ArgumentOutOfRangeException("unit", unit, null), 
		};
	}

	private void OnTagValueChanged(object? sender, TagChangedEventArgs e)
	{
		if (_timer == null)
		{
			return;
		}
		try
		{
			bool flag = false;
			foreach (TagValueChanged changed in e.Changeds)
			{
				if (_expressionVariables.Contains(changed.Name))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				_expressionVariables.ForEach((string x) =>
				{
					SetExpressionVariable(x, GetTagValue(x));
				});
				bool? flag2 = ExecuteExpression(Config.StopExpression);
				if (flag2.HasValue && flag2.Value)
				{
					StopTimer();
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "OnTagValueChanged throw error");
		}
	}

	private object? GetTagValue(string tag)
	{
		return _dataCache.GetEntity(tag)?.Value;
	}
}
