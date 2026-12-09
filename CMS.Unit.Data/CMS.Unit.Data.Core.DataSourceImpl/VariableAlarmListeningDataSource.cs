using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.Alarm.Abstractions.Event;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Core.Const;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class VariableAlarmListeningDataSource : DataSourceBase<VariableAlarmListeningDataSourceConfig>, IRunningControl
{
	private readonly VariableAlarmEventHandler _variableAlarmEventHandler;

	private readonly IAlarmDataOperator _alarmDataOperator;

	private readonly IVariableDataCache _dataCache;

	private readonly ILogger<VariableAlarmListeningDataSource> _logger;

	private readonly BackgroundThreadHelper _messageCompensationThread;

	private readonly int? _frequencySeconds;

	private DateTime _lastInvokeTime = DateTime.Now;

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public VariableAlarmListeningDataSource(VariableAlarmListeningDataSourceConfig config, PubSubClient pubSubClient, IAlarmDataOperator alarmDataOperator, VariableAlarmEventHandler variableAlarmEventHandler, IVariableDataCache dataCache, ILogger<VariableAlarmListeningDataSource> logger)
		: base(config, pubSubClient)
	{
		_variableAlarmEventHandler = variableAlarmEventHandler ?? throw new ArgumentNullException("variableAlarmEventHandler");
		_alarmDataOperator = alarmDataOperator ?? throw new ArgumentNullException("alarmDataOperator");
		_messageCompensationThread = new BackgroundThreadHelper(TimeSpan.FromSeconds(1.0), MessageCompensationThreadFunc);
		_frequencySeconds = Config.FrequencyUnit.ToSeconds(Config.FrequencyValue);
		_dataCache = dataCache ?? throw new ArgumentNullException("dataCache");
		_logger = logger;
	}

	private void AddListen()
	{
		if (Config.AlarmPointIDs.Length != 0)
		{
			_variableAlarmEventHandler.OnVariableAlarmEvent += OnVariableAlarmEvent;
		}
	}

	private void CancelListen()
	{
		if (Config.AlarmPointIDs.Length != 0)
		{
			_variableAlarmEventHandler.OnVariableAlarmEvent -= OnVariableAlarmEvent;
		}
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
		if (Enumerable.Contains(Config.AlarmPointIDs, e.AlarmPointID) && (!Config.AlarmState.HasValue || e.TriggerState == Config.AlarmState))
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
	}

	private void TriggerOnInit()
	{
		if (Config.TriggerOnInitialization && Config.AlarmState == AlarmTriggerState.Active && Config.AlarmPointIDs.Length != 0)
		{
			if (Config.MatchMode == MatchMode.Any && IsAnyMatch())
			{
				PublishDataMessage(Config.AlarmPointIDs[0]);
			}
			if (Config.MatchMode == MatchMode.All && IsAllMatch())
			{
				PublishDataMessage(Config.AlarmPointIDs[0]);
			}
		}
	}

	private DataMessage GetDataMessage(string alarmPointID)
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		Dictionary<string, object> data = Config.MetadataInfo.MetadataFieldInfos.ToDictionary((SIOTMetadataFieldInfo p) => p.Name, (SIOTMetadataFieldInfo p) => GetTagValue(p.VariableName));
		ProcessFlowPayload processFlowPayload = new ProcessFlowPayload
		{
			Data = data
		};
		processFlowPayload.Data.Add("AlarmPointID", alarmPointID);
		dataMessage.UpdateProcessFlowInfo(this, processFlowPayload);
		_lastInvokeTime = DateTime.Now;
		return dataMessage;
	}

	private void PublishDataMessage(string alarmPointId)
	{
		DataMessage dataMessage = GetDataMessage(alarmPointId);
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}

	private bool IsAllMatch()
	{
		string[] alarmPointIDs = Config.AlarmPointIDs;
		foreach (string alarmPointID in alarmPointIDs)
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
		string[] alarmPointIDs = Config.AlarmPointIDs;
		foreach (string alarmPointID in alarmPointIDs)
		{
			if (_alarmDataOperator.GetAlarmTriggerState(alarmPointID) == Config.AlarmState)
			{
				return true;
			}
		}
		return false;
	}

	private object? GetTagValue(string tag)
	{
		return _dataCache.GetEntity(tag)?.Value;
	}

	public new void Start()
	{
		AddListen();
		_messageCompensationThread.Start();
		TriggerOnInit();
	}

	public new void Stop()
	{
		CancelListen();
		_messageCompensationThread.Stop();
	}

	private void MessageCompensationThreadFunc()
	{
		if (_frequencySeconds.HasValue && (DateTime.Now - _lastInvokeTime).TotalSeconds > (double?)_frequencySeconds)
		{
			(from id in Config.AlarmPointIDs
				let state = _alarmDataOperator.GetAlarmTriggerState(id)
				where state == AlarmTriggerState.Active
				select new
				{
					ID = id,
					TriggerState = state
				}).ToList().ForEach(p =>
			{
				PublishDataMessage(p.ID);
			});
		}
	}
}
