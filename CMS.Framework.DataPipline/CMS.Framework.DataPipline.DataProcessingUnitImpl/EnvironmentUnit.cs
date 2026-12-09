using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class EnvironmentUnit : DataProcessingUnitBase<EnvironmentUnitConfig>
{
	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = new Dictionary<string, object>
				{
					{ "记录时间", p.CreateTime },
					{
						"_id",
						DateTime.Now.Ticks
					}
				}
			});
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public EnvironmentUnit(EnvironmentUnitConfig config, ILogger<EnvironmentUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<EnvironmentUnitConfig>>)logger)
	{
	}
}
