using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class DemoDataSource : DataSourceBase<DemoDataSourceConfig>, IRunningControl
{
	private readonly BackgroundThreadHelper _thread;

	private readonly ILogger _logger;

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public DemoDataSource(DemoDataSourceConfig config, PubSubClient pubSubClient, ILogger<DemoDataSource> logger)
		: base(config, pubSubClient)
	{
		_thread = new BackgroundThreadHelper(TimeSpan.FromSeconds(config.InvokeInterval), ThreadFunc);
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	private void ThreadFunc()
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		dataMessage.UpdateProcessFlowInfo(this, new ProcessFlowPayload
		{
			Data = Config.TestData
		});
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
		}
		PublishDataMessage(dataMessage);
	}

	public new void Start()
	{
		_thread.Start();
	}

	public new void Stop()
	{
		_thread.Stop();
	}
}
