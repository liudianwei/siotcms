using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class ChangeEdgeJudgmentUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "ChangeEdgeJudgment";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(ChangeEdgeJudgmentUnit);

	public EdgeJudgmentMode Mode { get; set; }

	public bool IsCalculationOnly { get; set; }

	public ChangeEdgeJudgmentUnitConfig(string id, EdgeJudgmentMode mode = EdgeJudgmentMode.Rising, bool isCalculationOnly = false)
	{
		ID = id;
		Mode = mode;
		IsCalculationOnly = isCalculationOnly;
	}

	public void Check()
	{
	}
}
