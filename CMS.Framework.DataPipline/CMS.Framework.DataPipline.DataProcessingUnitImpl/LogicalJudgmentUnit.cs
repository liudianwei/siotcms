using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class LogicalJudgmentUnit : DataProcessingUnitBase<LogicalJudgmentUnitConifg>
{
	private readonly IExpressionExecutor _expressionExecutor;

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			bool flag = Convert.ToBoolean(_expressionExecutor.ExecuteAsync(Config.Expression).GetAwaiter().GetResult());
			bool isBreak = !Config.IsCalculationOnly && !flag;
			ProcessFlowPayload processFlowPayload = new ProcessFlowPayload
			{
				Data = new Dictionary<string, object>
				{
					{ Config.OutputFlowVariableName, flag },
					{ "LogicalJudgmentResultDataKey", flag }
				}
			};
			if (!string.IsNullOrEmpty(Config.OutputFlowVariableName))
			{
				processFlowPayload.Data.Add(Config.OutputFlowVariableName, flag);
			}
			p.UpdateProcessFlowInfo(this, processFlowPayload, isBreak);
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public LogicalJudgmentUnit(LogicalJudgmentUnitConifg config, ILogger<LogicalJudgmentUnit> logger, IExpressionExecutor expressionExecutor)
		: base(config, (ILogger<DataProcessingUnitBase<LogicalJudgmentUnitConifg>>)logger)
	{
		_expressionExecutor = expressionExecutor;
	}
}
