using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class LogicalJudgmentUnitConifg : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "LogicalJudgment";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(LogicalJudgmentUnit);

	public string Expression { get; set; }

	public string OutputFlowVariableName { get; set; }

	public bool IsCalculationOnly { get; set; }

	public LogicalJudgmentUnitConifg(string id, string expression, string outputFlowVariableName = "", bool isCalculationOnly = false, string lastValueShareKey = "")
	{
		ID = id;
		Expression = expression;
		OutputFlowVariableName = outputFlowVariableName;
		IsCalculationOnly = isCalculationOnly;
	}

	public void Check()
	{
	}
}
