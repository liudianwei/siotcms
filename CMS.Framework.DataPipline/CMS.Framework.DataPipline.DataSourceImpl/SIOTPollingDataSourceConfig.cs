using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class SIOTPollingDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "SIOTPolling";

	public Type HandlerType => typeof(SIOTPollingDataSource);

	public TimeUnit FrequencyUnit { get; set; }

	public int FrequencyValue { get; set; }

	public SIOTMetadataInfo MetadataInfo { get; set; }

	public DateTime EffectiveDateTime { get; set; }

	public bool HasExpression => !string.IsNullOrWhiteSpace(Expression);

	public string? Expression { get; set; }

	public bool IsAggregateTable { get; set; }

	public SIOTPollingDataSourceConfig(string id, TimeUnit frequencyUnit, int frequencyValue, SIOTMetadataInfo metadataInfo, DateTime effectiveDateTime, bool isAggregateTable, string? expression = null)
	{
		ID = id;
		FrequencyUnit = frequencyUnit;
		FrequencyValue = frequencyValue;
		MetadataInfo = metadataInfo ?? throw new ArgumentNullException("metadataInfo");
		EffectiveDateTime = effectiveDateTime;
		Expression = expression;
		IsAggregateTable = isAggregateTable;
	}

	public void Check()
	{
	}
}
