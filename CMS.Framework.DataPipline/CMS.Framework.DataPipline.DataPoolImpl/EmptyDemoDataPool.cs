using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataPoolImpl;

public class EmptyDemoDataPool : DataPoolBase<EmptyDemoDataPoolConfig>
{
	protected override void Process(List<DataMessage> messages)
	{
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public EmptyDemoDataPool(EmptyDemoDataPoolConfig config, ILogger<EmptyDemoDataPool> logger)
		: base(config, (ILogger<DataPoolBase<EmptyDemoDataPoolConfig>>)logger)
	{
	}
}
