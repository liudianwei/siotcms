using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;
using SYC.Threading;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public abstract class SQLPollingDataSource<TPollingDataSourceConfig, TMetadataInfo> : DataSourceBase<TPollingDataSourceConfig>, IRunningControl where TPollingDataSourceConfig : SQLPollingDataSourceConfig<TMetadataInfo> where TMetadataInfo : MetadataBasicInfo
{
	protected readonly BackgroundThreadHelper _thread;

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public SQLPollingDataSource(TPollingDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
		_thread = new BackgroundThreadHelper(TimeSpan.FromSeconds(config.InvokeInterval), ThreadFunc);
	}

	protected virtual void ThreadFunc()
	{
	}

	public new virtual void Start()
	{
		_thread.Start();
	}

	public new virtual void Stop()
	{
		_thread.Stop();
	}
}
