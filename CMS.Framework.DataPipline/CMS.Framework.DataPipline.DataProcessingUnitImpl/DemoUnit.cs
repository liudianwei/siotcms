using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class DemoUnit : DataProcessingUnitBase<DemoUnitConfig>
{
	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = Config.TestData
			});
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public DemoUnit(DemoUnitConfig config, ILogger<DemoUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<DemoUnitConfig>>)logger)
	{
	}
}
