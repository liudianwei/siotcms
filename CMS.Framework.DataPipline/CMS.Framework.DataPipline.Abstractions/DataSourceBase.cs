using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.Models;
using SYC.Threading;

namespace CMS.Framework.DataPipline.Abstractions;

public abstract class DataSourceBase<T> : IDataPipelineParts<T>, IDataPipelineParts, IQueueCacheable, IRunningControl, IDisposable where T : IDataSourceConfig
{
	protected readonly PubSubClient _pubSubClient;

	private readonly LimitQueueThreadPool<List<DataMessage>> _threadPool;

	public string ID => Config.ID;

	public NodeType NodeType => NodeType.DataSource;

	public T Config { get; }

	public int CurrentQueueLength => _threadPool.CurrentQueueLength;

	public abstract void Configure(List<IDataPipelineParts> parentPipeline);

	public void Start()
	{
	}

	public void Stop()
	{
		_threadPool.Dispose();
	}

	public void Dispose()
	{
		Stop();
	}

	public DataSourceBase(T config, PubSubClient pubSubClient)
	{
		T val = config;
		if (val == null)
		{
			throw new ArgumentNullException("config");
		}
		Config = val;
		_pubSubClient = pubSubClient;
		_pubSubClient.Init($"{NodeType}:{ID}");
		_threadPool = new LimitQueueThreadPool<List<DataMessage>>(10000, ThreadPoolFunc, 1);
		_threadPool.Tag = $"{config.HandlerType}_{config.ID}";
	}

	protected void PublishDataMessage(List<DataMessage> messages)
	{
		_threadPool.QueueUserWorkItem(messages);
	}

	protected void PublishDataMessage(DataMessage message)
	{
		PublishDataMessage(new List<DataMessage> { message });
	}

	private void ThreadPoolFunc(List<DataMessage> messages)
	{
		string dataFlowInputTopic = _pubSubClient.GetDataFlowInputTopic(new List<IDataPipelineParts> { this });
		_pubSubClient.Publish(new DataPipelineEvent(dataFlowInputTopic, messages));
	}
}
