using System;
using CMS.Framework.DataPipline.Models;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class RepeatedTaskProcessingUnitConfig : DynamicExpressoDataProcessingUnitConfig
{
	public const string RepeatedTaskFrequentKey = "RepeatedTaskProcessingUnitFrequent";

	public const string RepeatedTaskCancelKey = "RepeatedTaskProcessingUnitCancel";

	public sealed override string ID { get; set; }

	public override string Type { get; } = "RepeatedTaskProcessingUnit";

	public override Type HandlerType { get; } = typeof(RepeatedTaskProcessingUnit);

	public override string GroupName { get; set; } = string.Empty;

	public TimeUnit FrequencyUnit { get; }

	public int FrequencyValue { get; }

	public int Times { get; }

	public string? StopExpression { get; }

	public RepeatedTaskProcessingUnitConfig(string id, TimeUnit frequencyUnit, int frequencyValue, int times, string? stopExpression, string lastValueShareKey = "")
		: base(lastValueShareKey)
	{
		ID = id;
		FrequencyUnit = frequencyUnit;
		FrequencyValue = frequencyValue;
		Times = times;
		StopExpression = stopExpression;
	}

	public override void Check()
	{
	}
}
