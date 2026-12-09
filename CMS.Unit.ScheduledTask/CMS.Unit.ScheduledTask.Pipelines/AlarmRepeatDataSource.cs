using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Alarm.Abstractions.Event;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Core.Const;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class AlarmRepeatDataSource : DataSourceBase<AlarmRepeatDataSourceConfig>, IRunningControl
{
	private readonly IAlarmDataOperator _alarmDataOperator;

	private readonly VariableAlarmEventHandler _variableAlarmEventHandler;

	private readonly ILogger<AlarmRepeatDataSource> _logger;

	public AlarmRepeatDataSource(AlarmRepeatDataSourceConfig config, PubSubClient pubSubClient, ILogger<AlarmRepeatDataSource> logger, IAlarmDataOperator alarmDataOperator, VariableAlarmEventHandler variableAlarmEventHandler)
		: base(config, pubSubClient)
	{
		_logger = logger;
		_alarmDataOperator = alarmDataOperator;
		_variableAlarmEventHandler = variableAlarmEventHandler;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public new void Start()
	{
		_variableAlarmEventHandler.OnVariableAlarmEvent += OnVariableAlarmEvent;
		TriggerOnInit();
	}

	public new void Stop()
	{
		_variableAlarmEventHandler.OnVariableAlarmEvent -= OnVariableAlarmEvent;
	}

	private void OnVariableAlarmEvent(VariableAlarmEvent e)
	{
		try
		{
			AlarmTriggered(e);
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "OnVariableAlarmEvent throw error");
		}
	}

	private void AlarmTriggered(VariableAlarmEvent e)
	{
		if (!Enumerable.Contains(Config.AlarmPointIds, e.AlarmPointID))
		{
			return;
		}
		if (Config.AlarmState == e.TriggerState)
		{
			if (Config.MatchMode == MatchMode.Any)
			{
				PublishDataMessage(e.AlarmPointID);
			}
			else if (Config.MatchMode == MatchMode.All && IsAllMatch())
			{
				PublishDataMessage(e.AlarmPointID);
			}
		}
		else if (Config.MatchMode == MatchMode.All)
		{
			PublishCancelMessage();
		}
		else if (Config.MatchMode == MatchMode.Any && IsNoneMatch())
		{
			PublishCancelMessage();
		}
	}

	private void TriggerOnInit()
	{
		if (Config.TriggerOnInitialization && Config.AlarmState == AlarmTriggerState.Active && Config.AlarmPointIds.Length != 0)
		{
			if (Config.MatchMode == MatchMode.Any && IsAnyMatch())
			{
				PublishDataMessage(Config.AlarmPointIds[0]);
			}
			if (Config.MatchMode == MatchMode.All && IsAllMatch())
			{
				PublishDataMessage(Config.AlarmPointIds[0]);
			}
		}
	}

	private void PublishDataMessage(string alarmPointId)
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		Dictionary<string, object> data = new Dictionary<string, object> { { "AlarmPointID", alarmPointId } };
		ProcessFlowPayload payload = new ProcessFlowPayload
		{
			Data = data
		};
		dataMessage.UpdateProcessFlowInfo(this, payload);
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}

	private void PublishCancelMessage()
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		Dictionary<string, object> data = new Dictionary<string, object> { { "RepeatedTaskProcessingUnitCancel", true } };
		ProcessFlowPayload payload = new ProcessFlowPayload
		{
			Data = data
		};
		dataMessage.UpdateProcessFlowInfo(this, payload);
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Cancel Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}

	private bool IsAllMatch()
	{
		string[] alarmPointIds = Config.AlarmPointIds;
		foreach (string alarmPointID in alarmPointIds)
		{
			if (_alarmDataOperator.GetAlarmTriggerState(alarmPointID) != Config.AlarmState)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsAnyMatch()
	{
		string[] alarmPointIds = Config.AlarmPointIds;
		foreach (string alarmPointID in alarmPointIds)
		{
			if (_alarmDataOperator.GetAlarmTriggerState(alarmPointID) == Config.AlarmState)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsNoneMatch()
	{
		string[] alarmPointIds = Config.AlarmPointIds;
		foreach (string alarmPointID in alarmPointIds)
		{
			if (_alarmDataOperator.GetAlarmTriggerState(alarmPointID) == Config.AlarmState)
			{
				return false;
			}
		}
		return true;
	}
}
