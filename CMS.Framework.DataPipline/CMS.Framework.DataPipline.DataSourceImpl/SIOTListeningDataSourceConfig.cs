using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class SIOTListeningDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "SIOTListening";

	public Type HandlerType => typeof(SIOTListeningDataSource);

	public SIOTMetadataInfo MetadataInfo { get; set; }

	public string Expression { get; set; }

	public ConditionDetail ConditionDetail { get; set; }

	public int? FrequencyValue { get; set; }

	public TimeUnit FrequencyUnit { get; set; }

	public bool IsFillMetadataVariableValue { get; set; }

	public bool IsListenToTableVariable { get; set; }

	public bool HasExpression => !string.IsNullOrWhiteSpace(Expression);

	public IEnumerable<string>? ListenTags { get; set; }

	public DateTime CreateTime { get; set; } = DateTime.Now;

	public bool TriggerOnInitialization { get; set; }

	public SIOTListeningDataSourceConfig(string id, SIOTMetadataInfo metadataInfo, string expression, ConditionDetail conditionDetail, int? frequencyValue, TimeUnit frequencyUnit, bool isFillMetadataVariableValue, bool isListenToTableVariable)
		: this(id, metadataInfo, expression, conditionDetail, frequencyValue, frequencyUnit, isFillMetadataVariableValue, isListenToTableVariable, triggerOnInitialization: false)
	{
	}

	public SIOTListeningDataSourceConfig(string id, SIOTMetadataInfo metadataInfo, string expression, ConditionDetail conditionDetail, int? frequencyValue, TimeUnit frequencyUnit, bool isFillMetadataVariableValue, bool isListenToTableVariable, bool triggerOnInitialization)
	{
		ID = id;
		MetadataInfo = metadataInfo ?? throw new ArgumentNullException("metadataInfo");
		Expression = expression;
		ConditionDetail = conditionDetail;
		FrequencyValue = frequencyValue;
		FrequencyUnit = frequencyUnit;
		IsFillMetadataVariableValue = isFillMetadataVariableValue;
		IsListenToTableVariable = isListenToTableVariable;
		TriggerOnInitialization = triggerOnInitialization;
	}

	public void Check()
	{
	}
}
