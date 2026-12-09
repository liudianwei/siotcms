using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class ChangeEdgeJudgmentUnit : DataProcessingUnitBase<ChangeEdgeJudgmentUnitConfig>
{
	private bool? _lastState;

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			Check(p);
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public ChangeEdgeJudgmentUnit(ChangeEdgeJudgmentUnitConfig config, ILogger<ChangeEdgeJudgmentUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<ChangeEdgeJudgmentUnitConfig>>)logger)
	{
		switch (config.Mode)
		{
		case EdgeJudgmentMode.Changed:
			_lastState = null;
			break;
		case EdgeJudgmentMode.Rising:
			_lastState = false;
			break;
		case EdgeJudgmentMode.Draping:
			_lastState = true;
			break;
		}
	}

	private void Check(DataMessage message)
	{
		if (!(message.GetFlowDynamicParamMap().Last((KeyValuePair<string, object> p) => p.Key == "LogicalJudgmentResultDataKey").Value is bool flag))
		{
			throw new KeyNotFoundException("LogicalJudgmentResultDataKey");
		}
		bool flag2 = false;
		switch (Config.Mode)
		{
		case EdgeJudgmentMode.Changed:
			flag2 = _lastState != flag;
			break;
		case EdgeJudgmentMode.Rising:
			flag2 = _lastState != flag && flag;
			break;
		case EdgeJudgmentMode.Draping:
			flag2 = _lastState != flag && !flag;
			break;
		}
		bool isBreak = !Config.IsCalculationOnly && !flag2;
		ProcessFlowPayload payload = new ProcessFlowPayload
		{
			Data = new Dictionary<string, object> { { "ChangeEdgeJudgmentResult", flag2 } }
		};
		message.UpdateProcessFlowInfo(this, payload, isBreak);
		_lastState = flag;
	}
}
