using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Core.Const;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class AlarmRepeatDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "ScheduledTaskAlarmRepeatDataSource";

	public Type HandlerType => typeof(AlarmRepeatDataSource);

	public string[] AlarmPointIds { get; }

	public AlarmTriggerState AlarmState { get; }

	public MatchMode MatchMode { get; }

	public bool TriggerOnInitialization { get; }

	public AlarmRepeatDataSourceConfig(string id, string[] alarmPointIds, AlarmTriggerState alarmState, MatchMode matchMode, bool triggerOnInitialization)
	{
		ID = id;
		AlarmPointIds = alarmPointIds;
		AlarmState = alarmState;
		MatchMode = matchMode;
		TriggerOnInitialization = triggerOnInitialization;
	}

	public void Check()
	{
	}
}
