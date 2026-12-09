using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class SIOTListeningDataSource : DynamicExpressoDataSource<SIOTListeningDataSourceConfig>, IRunningControl
{
	private const uint MaxSupportedTimeout = 4294967294u;

	public static readonly string ChangedTagName = "ChangedTagName";

	private DateTime? _nextRunTime;

	private readonly Timer _timer;

	private bool _exec;

	private readonly IVariableDataCache _dataCache;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly ILogger _logger;

	private readonly int? _frequencySeconds;

	private DateTime _lastInvokeTime = DateTime.Now;

	public string[] ListenTags { get; private set; }

	public string[] ExpressionnTags { get; private set; }

	public object? LastExpressionResult { get; private set; }

	public bool LastConditionResult { get; private set; }

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public SIOTListeningDataSource(SIOTListeningDataSourceConfig config, PubSubClient pubSubClient, IVariableDataCache dataCache, IExpressionExecutor expressionExecutor, ILogger<SIOTListeningDataSource> logger)
		: base(config, pubSubClient, (ILogger<DynamicExpressoDataSource<SIOTListeningDataSourceConfig>>)logger)
	{
		_dataCache = dataCache ?? throw new ArgumentNullException("dataCache");
		_expressionExecutor = expressionExecutor ?? throw new ArgumentNullException("expressionExecutor");
		_logger = logger ?? throw new ArgumentNullException("logger");
		if (ExecutionContext.IsFlowSuppressed())
		{
			_timer = new Timer(TriggerFunc);
		}
		else
		{
			using (ExecutionContext.SuppressFlow())
			{
				_timer = new Timer(TriggerFunc);
			}
		}
		_frequencySeconds = Config.FrequencyUnit.ToSeconds(Config.FrequencyValue);
		ListenTags = Array.Empty<string>();
		ExpressionnTags = Array.Empty<string>();
	}

	private void AddListen()
	{
		if (Config.ListenTags != null)
		{
			ListenTags = Config.ListenTags.ToArray();
		}
		else if (Config.IsListenToTableVariable)
		{
			IEnumerable<string> source = Config.MetadataInfo.MetadataFieldInfos.Select((SIOTMetadataFieldInfo p) => p.VariableName);
			ListenTags = source.ToArray();
			string[] source2 = _expressionExecutor.DetectVariables(Config.Expression);
			ExpressionnTags = source2.ToArray();
		}
		else
		{
			string[] source3 = _expressionExecutor.DetectVariables(Config.Expression);
			ListenTags = source3.ToArray();
			ExpressionnTags = source3.ToArray();
		}
		if (ListenTags.Length != 0)
		{
			_dataCache.TagChanged += OnTagValueChanged;
		}
	}

	private void CancelListen()
	{
		if (ListenTags.Length != 0)
		{
			_dataCache.TagChanged -= OnTagValueChanged;
		}
	}

	private void OnTagValueChanged(object? sender, TagChangedEventArgs e)
	{
		try
		{
			foreach (TagValueChanged item in e.Changeds)
			{
				if (!Enumerable.Contains(ListenTags, item.Name))
				{
					continue;
				}
				CalculationConditionResult();
				if (LastConditionResult)
				{
					PublishDataMessage((ProcessFlowPayload payload) =>
					{
						payload.Data[ChangedTagName] = item.Name;
					});
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "OnTagValueChanged throw error");
		}
	}

	private void TriggerFunc(object? state)
	{
		DateTime now = DateTime.Now;
		if (_exec)
		{
			MessageCompensationThreadFunc();
		}
		(TimeSpan, TimeSpan)? dueTimeAndPeriod = GetDueTimeAndPeriod(now, Config.CreateTime, Config.FrequencyValue, Config.FrequencyUnit);
		if (!dueTimeAndPeriod.HasValue)
		{
			return;
		}
		TimeSpan dueTime = dueTimeAndPeriod.Value.Item1;
		TimeSpan period = dueTimeAndPeriod.Value.Item2;
		_exec = TimerTimeSpanAdjustment(ref dueTime, ref period);
		if (Config.FrequencyUnit == TimeUnit.秒)
		{
			TimeSpan ts = TimeSpan.Zero;
			if (_nextRunTime.HasValue && _nextRunTime < now)
			{
				ts = _nextRunTime.Value - now;
				if (dueTime.Add(ts) < TimeSpan.Zero)
				{
					ts = TimeSpan.Zero;
				}
			}
			_timer.Change(dueTime.Add(ts), period);
			if (dueTime != TimeSpan.Zero)
			{
				_nextRunTime = now.Add(dueTime.Add(ts));
			}
			else
			{
				_nextRunTime = null;
			}
		}
		else
		{
			_timer.Change(dueTime, period);
		}
	}

	public static (TimeSpan, TimeSpan)? GetDueTimeAndPeriod(DateTime nowDateTime, DateTime effectiveDateTime, int? interval, TimeUnit? unit)
	{
		if (!interval.HasValue || !unit.HasValue)
		{
			return null;
		}
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(4294967294.0);
		if (effectiveDateTime <= nowDateTime)
		{
			DateTime dateTime = effectiveDateTime;
			int num = 0;
			switch (unit)
			{
			case TimeUnit.年:
				num = (nowDateTime.Year - dateTime.Year) / interval.Value;
				dateTime = dateTime.AddYears(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddYears(interval.Value);
				}
				break;
			case TimeUnit.月:
				num = ((nowDateTime.Year - dateTime.Year) * 12 + nowDateTime.Month - dateTime.Month) / interval.Value;
				dateTime = dateTime.AddMonths(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddMonths(interval.Value);
				}
				break;
			case TimeUnit.日:
				num = (int)(nowDateTime - dateTime).TotalDays / interval.Value;
				dateTime = dateTime.AddDays(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddDays(interval.Value);
				}
				break;
			case TimeUnit.时:
				num = (int)(nowDateTime - dateTime).TotalHours / interval.Value;
				dateTime = dateTime.AddHours(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddHours(interval.Value);
				}
				break;
			case TimeUnit.分:
				num = (int)(nowDateTime - dateTime).TotalMinutes / interval.Value;
				dateTime = dateTime.AddMinutes(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddMinutes(interval.Value);
				}
				break;
			case TimeUnit.秒:
				return (TimeSpan.FromSeconds(interval.Value), TimeSpan.FromMilliseconds(4294967294.0));
			default:
				return null;
			}
			timeSpan = dateTime - nowDateTime;
		}
		else
		{
			timeSpan = effectiveDateTime - nowDateTime;
		}
		return (TimeSpan.FromMilliseconds(Math.Ceiling(timeSpan.TotalMilliseconds)), TimeSpan.FromMilliseconds(4294967294.0));
	}

	public static bool TimerTimeSpanAdjustment(ref TimeSpan dueTime, ref TimeSpan period)
	{
		bool result = true;
		if ((long)dueTime.TotalMilliseconds > 4294967294u)
		{
			dueTime = TimeSpan.FromMilliseconds(4294967294.0);
			result = false;
		}
		if ((long)period.TotalMilliseconds > 4294967294u)
		{
			period = TimeSpan.FromMilliseconds(4294967294.0);
		}
		return result;
	}

	public new void Start()
	{
		AddListen();
		CalculationConditionResult();
		TriggerOnInit();
		if (_frequencySeconds.HasValue)
		{
			(TimeSpan, TimeSpan)? dueTimeAndPeriod = GetDueTimeAndPeriod(DateTime.Now, Config.CreateTime, Config.FrequencyValue, Config.FrequencyUnit);
			if (dueTimeAndPeriod.HasValue)
			{
				TimeSpan dueTime = dueTimeAndPeriod.Value.Item1;
				TimeSpan period = dueTimeAndPeriod.Value.Item2;
				_exec = TimerTimeSpanAdjustment(ref dueTime, ref period);
				_timer.Change(dueTime, period);
			}
		}
	}

	public new void Stop()
	{
		CancelListen();
		if (_frequencySeconds.HasValue)
		{
			_timer.Dispose();
		}
	}

	private void CalculationConditionResult()
	{
		bool lastConditionResult = false;
		object obj = null;
		if (Config.IsListenToTableVariable)
		{
			if (Config.HasExpression)
			{
				ExpressionnTags.ToList().ForEach((string x) =>
				{
					SetExpressionVariable(x, GetTagValue(x));
				});
				obj = ExecuteExpressionForObject(Config.Expression);
				lastConditionResult = ObjectConverter.ToBool(obj);
			}
			else
			{
				lastConditionResult = true;
			}
		}
		else
		{
			try
			{
				obj = _expressionExecutor.ExecuteAsync(Config.Expression).GetAwaiter().GetResult();
			}
			catch (Exception exception)
			{
				_logger.LogWarning(exception, "执行表达式 {Expression} 失败", Config.Expression);
				obj = null;
			}
			if (obj != null && LastExpressionResult != null)
			{
				lastConditionResult = Config.ConditionDetail switch
				{
					ConditionDetail.Unknow => false, 
					ConditionDetail.变真 => ChangedToTrue(obj), 
					ConditionDetail.变假 => ChangedToFalse(obj), 
					ConditionDetail.真假变化 => BoolChanged(obj), 
					ConditionDetail.值变化 => !LastExpressionResult.Equals(obj), 
					_ => throw new NotImplementedException(), 
				};
			}
		}
		LastExpressionResult = obj;
		LastConditionResult = lastConditionResult;
	}

	private bool ChangedToTrue(object expressionResult)
	{
		bool flag = ObjectConverter.ToBool(LastExpressionResult);
		bool flag2 = ObjectConverter.ToBool(expressionResult);
		return !flag & flag2;
	}

	private bool ChangedToFalse(object expressionResult)
	{
		bool flag = ObjectConverter.ToBool(LastExpressionResult);
		bool flag2 = ObjectConverter.ToBool(expressionResult);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	private bool BoolChanged(object expressionResult)
	{
		bool flag = ObjectConverter.ToBool(LastExpressionResult);
		bool flag2 = ObjectConverter.ToBool(expressionResult);
		return flag != flag2;
	}

	private void TriggerOnInit()
	{
		if (Config.TriggerOnInitialization && !Config.IsListenToTableVariable && LastExpressionResult != null && ((Config.ConditionDetail == ConditionDetail.变真 && ObjectConverter.ToBool(LastExpressionResult)) || (Config.ConditionDetail == ConditionDetail.变假 && !ObjectConverter.ToBool(LastExpressionResult))))
		{
			PublishDataMessage();
		}
	}

	private void PublishDataMessage(Action<ProcessFlowPayload>? payloadSetting = null)
	{
		DataMessage dataMessage = GetDataMessage(payloadSetting);
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}

	private DataMessage GetDataMessage(Action<ProcessFlowPayload>? payloadSetting = null)
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		if (!Config.IsFillMetadataVariableValue)
		{
			Dictionary<string, object> data = Config.MetadataInfo.MetadataFieldInfos.ToDictionary((SIOTMetadataFieldInfo p) => p.Name, (SIOTMetadataFieldInfo p) => GetTagValue(p.VariableName));
			ProcessFlowPayload processFlowPayload = new ProcessFlowPayload
			{
				Data = data
			};
			payloadSetting?.Invoke(processFlowPayload);
			dataMessage.UpdateProcessFlowInfo(this, processFlowPayload);
		}
		else
		{
			ProcessFlowPayload processFlowPayload2 = new ProcessFlowPayload
			{
				Data = new Dictionary<string, object>()
			};
			payloadSetting?.Invoke(processFlowPayload2);
			dataMessage.UpdateProcessFlowInfo(this, processFlowPayload2);
		}
		_lastInvokeTime = DateTime.Now;
		return dataMessage;
	}

	private object? GetTagValue(string tag)
	{
		return _dataCache.GetEntity(tag)?.Value;
	}

	private void MessageCompensationThreadFunc()
	{
		if (_frequencySeconds.HasValue && LastConditionResult)
		{
			DataMessage dataMessage = GetDataMessage();
			if (_logger.IsEnabled(LogLevel.Trace))
			{
				_logger.LogTrace("【" + ID + "】Invoked By MessageCompensationThread," + dataMessage.ToJsonString());
			}
			PublishDataMessage(dataMessage);
		}
	}
}
