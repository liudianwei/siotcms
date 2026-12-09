using System;
using System.Collections.Generic;
using System.Threading;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class SIOTPollingDataSource : DataSourceBase<SIOTPollingDataSourceConfig>, IRunningControl, IDisposable
{
	private const uint MaxSupportedTimeout = 4294967294u;

	private bool _exec;

	private readonly Timer _timer;

	private readonly ILogger _logger;

	private readonly IVariableDataCache _dataCache;

	private readonly IExpressionExecutor _expressionExecutor;

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public SIOTPollingDataSource(SIOTPollingDataSourceConfig config, PubSubClient pubSubClient, IVariableDataCache dataCache, ILogger<SIOTPollingDataSource> logger, IExpressionExecutor expressionExecutor)
		: base(config, pubSubClient)
	{
		_dataCache = dataCache ?? throw new ArgumentNullException("dataCache");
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
		_logger = logger ?? throw new ArgumentNullException("logger");
		_expressionExecutor = expressionExecutor ?? throw new ArgumentNullException("expressionExecutor");
	}

	private void TriggerFunc(object? state)
	{
		DateTime now = DateTime.Now;
		if (_exec)
		{
			ExcuteSource();
			if (Config.FrequencyUnit == TimeUnit.日 || Config.FrequencyUnit == TimeUnit.时 || Config.FrequencyUnit == TimeUnit.分 || Config.FrequencyUnit == TimeUnit.秒 || Config.FrequencyUnit == TimeUnit.毫秒)
			{
				return;
			}
		}
		(TimeSpan, TimeSpan)? dueTimeAndPeriod = GetDueTimeAndPeriod(now, Config.EffectiveDateTime, Config.FrequencyValue, Config.FrequencyUnit);
		if (dueTimeAndPeriod.HasValue)
		{
			TimeSpan dueTime = dueTimeAndPeriod.Value.Item1;
			TimeSpan period = dueTimeAndPeriod.Value.Item2;
			_exec = TimerTimeSpanAdjustment(ref dueTime, ref period);
			_timer.Change(dueTime, period);
		}
	}

	private void ExcuteSource()
	{
		DataMessage dataMessage = CreateDataMessage();
		if (Config.HasExpression)
		{
			try
			{
				if (!ObjectConverter.ToBool(_expressionExecutor.ExecuteAsync(Config.Expression).GetAwaiter().GetResult()))
				{
					return;
				}
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "执行表达式失败");
				return;
			}
		}
		dataMessage.AddProcessFlowInfo(this);
		if (!Config.IsAggregateTable)
		{
			Dictionary<string, object> datas = new Dictionary<string, object>();
			Config.MetadataInfo.MetadataFieldInfos.ForEach((SIOTMetadataFieldInfo x) =>
			{
				datas.Add(x.Name, GetTagValue(x.VariableName));
			});
			dataMessage.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = datas
			});
		}
		else
		{
			dataMessage.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = new Dictionary<string, object>()
			});
		}
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}

	private DataMessage CreateDataMessage()
	{
		return new DataMessage(Config);
	}

	private object? GetTagValue(string tag)
	{
		return _dataCache.GetEntity(tag)?.Value;
	}

	public new void Start()
	{
		(TimeSpan, TimeSpan)? dueTimeAndPeriod = GetDueTimeAndPeriod(DateTime.Now, Config.EffectiveDateTime, Config.FrequencyValue, Config.FrequencyUnit);
		if (dueTimeAndPeriod.HasValue)
		{
			TimeSpan dueTime = dueTimeAndPeriod.Value.Item1;
			TimeSpan period = dueTimeAndPeriod.Value.Item2;
			_exec = TimerTimeSpanAdjustment(ref dueTime, ref period);
			_timer.Change(dueTime, period);
		}
	}

	public new void Stop()
	{
		Dispose();
	}

	public new void Dispose()
	{
		_timer.Dispose();
	}

	public static (TimeSpan, TimeSpan)? GetDueTimeAndPeriod(DateTime nowDateTime, DateTime effectiveDateTime, int? interval, TimeUnit? unit)
	{
		if (!interval.HasValue || !unit.HasValue)
		{
			return null;
		}
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(4294967294.0);
		TimeSpan item = TimeSpan.FromMilliseconds(4294967294.0);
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
				item = TimeSpan.FromDays(interval.Value);
				num = (int)(nowDateTime - dateTime).TotalDays / interval.Value;
				dateTime = dateTime.AddDays(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddDays(interval.Value);
				}
				break;
			case TimeUnit.时:
				item = TimeSpan.FromHours(interval.Value);
				num = (int)(nowDateTime - dateTime).TotalHours / interval.Value;
				dateTime = dateTime.AddHours(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddHours(interval.Value);
				}
				break;
			case TimeUnit.分:
				item = TimeSpan.FromMinutes(interval.Value);
				num = (int)(nowDateTime - dateTime).TotalMinutes / interval.Value;
				dateTime = dateTime.AddMinutes(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddMinutes(interval.Value);
				}
				break;
			case TimeUnit.秒:
				item = TimeSpan.FromSeconds(interval.Value);
				num = (int)(nowDateTime - dateTime).TotalSeconds / interval.Value;
				dateTime = dateTime.AddSeconds(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddSeconds(interval.Value);
				}
				break;
			case TimeUnit.毫秒:
				item = TimeSpan.FromMilliseconds(interval.Value);
				num = (int)(nowDateTime - dateTime).TotalMilliseconds / interval.Value;
				dateTime = dateTime.AddMilliseconds(num * interval.Value);
				while (dateTime < nowDateTime)
				{
					dateTime = dateTime.AddMilliseconds(interval.Value);
				}
				break;
			default:
				return null;
			}
			timeSpan = dateTime - nowDateTime;
		}
		else
		{
			timeSpan = effectiveDateTime - nowDateTime;
		}
		return (TimeSpan.FromMilliseconds(Math.Ceiling(timeSpan.TotalMilliseconds)), item);
	}

	public static bool TimerTimeSpanAdjustment(ref TimeSpan dueTime, ref TimeSpan period)
	{
		bool result = true;
		if ((long)dueTime.TotalMilliseconds >= 4294967294u)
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
}
