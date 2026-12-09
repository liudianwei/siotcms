using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Core.Const;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class VariableAlarmListeningDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "VariableAlarmListening";

	public Type HandlerType => typeof(VariableAlarmListeningDataSource);

	public string[] AlarmPointIDs { get; set; }

	public AlarmTriggerState? AlarmState { get; set; }

	public MatchMode MatchMode { get; set; }

	public int? FrequencyValue { get; set; }

	public TimeUnit FrequencyUnit { get; set; }

	public SIOTMetadataInfo MetadataInfo { get; set; }

	public bool TriggerOnInitialization { get; set; }

	public VariableAlarmListeningDataSourceConfig(string id, string[] alarmPointIDs, int? frequencyValue, TimeUnit frequencyUnit, SIOTMetadataInfo metadataInfo)
	{
		ID = id;
		AlarmPointIDs = alarmPointIDs ?? throw new ArgumentNullException("alarmPointIDs");
		FrequencyValue = frequencyValue;
		FrequencyUnit = frequencyUnit;
		MetadataInfo = metadataInfo ?? throw new ArgumentNullException("metadataInfo");
		AlarmState = AlarmTriggerState.Active;
		MatchMode = MatchMode.Any;
		TriggerOnInitialization = false;
	}

	public VariableAlarmListeningDataSourceConfig(string id, string[] alarmPointIDs, AlarmTriggerState? alarmState, MatchMode matchMode, int? frequencyValue, TimeUnit frequencyUnit, SIOTMetadataInfo metadataInfo, bool triggerOnInitialization)
	{
		ID = id;
		AlarmPointIDs = alarmPointIDs ?? throw new ArgumentNullException("alarmPointIDs");
		AlarmState = alarmState;
		MatchMode = matchMode;
		FrequencyValue = frequencyValue;
		FrequencyUnit = frequencyUnit;
		MetadataInfo = metadataInfo ?? throw new ArgumentNullException("metadataInfo");
		TriggerOnInitialization = triggerOnInitialization;
	}

	public void Check()
	{
	}
}
