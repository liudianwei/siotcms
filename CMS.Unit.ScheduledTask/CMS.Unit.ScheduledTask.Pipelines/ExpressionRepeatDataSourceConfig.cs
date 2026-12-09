using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class ExpressionRepeatDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public bool TriggerOnInitialization;

	public string ID { get; set; }

	public string Type { get; } = "ScheduledTaskExpressionRepeatDataSource";

	public Type HandlerType => typeof(ExpressionRepeatDataSource);

	public string Expression { get; }

	public ConditionDetail ConditionDetail { get; }

	public ExpressionRepeatDataSourceConfig(string id, string expression, ConditionDetail conditionDetail, bool triggerOnInitialization)
	{
		ID = id;
		Expression = expression;
		ConditionDetail = conditionDetail;
		TriggerOnInitialization = triggerOnInitialization;
	}

	public void Check()
	{
		if (ConditionDetail == ConditionDetail.Unknow || ConditionDetail == ConditionDetail.真假变化 || ConditionDetail == ConditionDetail.值变化)
		{
			throw new NotSupportedException("只支持变值或变假");
		}
	}
}
