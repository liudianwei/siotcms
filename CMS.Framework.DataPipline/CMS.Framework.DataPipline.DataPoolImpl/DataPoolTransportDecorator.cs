using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Framework.DataPipline.DataPoolImpl;

internal sealed class DataPoolTransportDecorator : DataPoolBase, IQueueCacheable, IRunningControl, IPipelinePartsDecorator, IDisposable
{
	private DataPoolBase _inner;

	private PubSubClient _pubSubClient;

	private readonly ILogger _logger;

	private readonly LimitQueueThreadPool<List<DataMessage>> _threadPool;

	private string _inputTopioc;

	public IDataPipelineParts<IDataPipelinePartsConfig> Inner => _inner as IDataPipelineParts<IDataPipelinePartsConfig>;

	public string Tag
	{
		get
		{
			return _threadPool.Tag;
		}
		set
		{
			_threadPool.Tag = value;
		}
	}

	public int CurrentQueueLength
	{
		get
		{
			if (!(_inner is IQueueCacheable queueCacheable))
			{
				return _threadPool.CurrentQueueLength;
			}
			return queueCacheable.CurrentQueueLength;
		}
	}

	public override string ID => _inner.ID;

	protected override void Process(List<DataMessage> messages)
	{
		ThreadPoolFunc(messages);
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
		_inputTopioc = _pubSubClient.GetDataFlowInputTopic(parentPipeline);
		_inner.Configure(parentPipeline);
	}

	public DataPoolTransportDecorator(DataPoolBase inner, PubSubClient pubSubClient, ILogger<DataPoolTransportDecorator> logger)
		: base(inner.Config, logger)
	{
		_inner = inner;
		_pubSubClient = pubSubClient;
		_pubSubClient.Init($"{inner.NodeType}:{inner.ID}", inner.Config.GroupName);
		_logger = logger;
		_threadPool = new LimitQueueThreadPool<List<DataMessage>>(typeof(IAllowDiscard).IsAssignableFrom(inner.Config.GetType()) ? 1 : 5000, ThreadPoolFunc, 1);
	}

	private void OnRecv(DataPipelineEvent @event)
	{
		_logger.LogTrace("OnRecv " + @event.Topic);
		List<DataMessage> dataMessages = @event.DataMessages;
		Handle(dataMessages);
	}

	private void ThreadPoolFunc(List<DataMessage> messages)
	{
		_inner.Handle(messages);
		if (messages.Where((DataMessage p) => p.ProcessFlowInfos.All((ProcessFlowInfo processFlowInfo) => !processFlowInfo.IsBreak && !processFlowInfo.IsError)).ToList().Any() && Config.MetadataBasicInfo != null)
		{
			_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableCompleteTopic(Config.MetadataBasicInfo?.ID), messages));
		}
		if (messages.Any((DataMessage e) => e.ProcessFlowInfos.Any((ProcessFlowInfo p) => p.HasUnhandledDebugInfo)))
		{
			string dataDebugTopic = _pubSubClient.GetDataDebugTopic(messages.First().ProcessFlowInfos.First().NodeID);
			_pubSubClient.Publish(new DataPipelineEvent(dataDebugTopic, messages));
		}
	}

	public void Start()
	{
		_pubSubClient.AddSubscriptionTopic(_inputTopioc, OnRecv);
		if (_inner is IRunningControl runningControl)
		{
			runningControl.Start();
		}
	}

	public void Stop()
	{
		_pubSubClient.RemoveSubscriptionTopic(_inputTopioc);
		_threadPool.Dispose();
		if (_inner is IRunningControl runningControl)
		{
			runningControl.Stop();
		}
	}

	public void Dispose()
	{
		Stop();
	}
}
