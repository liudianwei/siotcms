using System;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class FormulaCalculationUnitConfig : DynamicExpressoDataProcessingUnitConfig
{
	public override string ID { get; set; }

	public override string Type => "FormulaCalculation";

	public override string GroupName { get; set; }

	public override Type HandlerType => typeof(FormulaCalculationUnit);

	public string Expression { get; set; }

	public string OutputFlowVariableName { get; set; }

	public FormulaCalculationUnitConfig(string id, string expression, string outputFlowVariableName, string lastValueShareKey = "")
		: base(lastValueShareKey)
	{
		ID = id;
		Expression = expression;
		OutputFlowVariableName = outputFlowVariableName;
	}

	public override void Check()
	{
	}
}
