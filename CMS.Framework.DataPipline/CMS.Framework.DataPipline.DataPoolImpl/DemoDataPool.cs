using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataPoolImpl;

public class DemoDataPool : DataPoolBase<DemoDataPoolConfig>
{
	private readonly ILogger _logger;

	protected override void Process(List<DataMessage> messages)
	{
		_logger.LogInformation("【" + ID + "】Invoked," + messages.ToJsonString());
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public DemoDataPool(DemoDataPoolConfig config, ILogger<DemoDataPool> logger)
		: base(config, (ILogger<DataPoolBase<DemoDataPoolConfig>>)logger)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
	}
}
