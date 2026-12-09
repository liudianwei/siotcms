using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

internal sealed class DataProcessingUnitTransportDecorator : DataProcessingUnitBase, IQueueCacheable, IRunningControl, IPipelinePartsDecorator, IDisposable
{
	private readonly DataProcessingUnitBase _inner;

	private readonly PubSubClient _pubSubClient;

	private new readonly ILogger _logger;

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

	public DataProcessingUnitTransportDecorator(DataProcessingUnitBase inner, PubSubClient pubSubClient, ILogger<DataProcessingUnitTransportDecorator> logger)
		: base(inner.Config, logger)
	{
		_inner = inner ?? throw new ArgumentNullException("inner");
		_pubSubClient = pubSubClient;
		_pubSubClient.Init($"{inner.NodeType}:{inner.ID}", inner.Config.GroupName);
		_logger = logger ?? throw new ArgumentNullException("logger");
		_threadPool = new LimitQueueThreadPool<List<DataMessage>>(typeof(IAllowDiscard).IsAssignableFrom(inner.Config.GetType()) ? 1 : 5000, ThreadPoolFunc, 1);
	}

	private void OnRecv(DataPipelineEvent @event)
	{
		_logger.LogTrace("OnRecv " + @event.Topic);
		List<DataMessage> dataMessages = @event.DataMessages;
		Process(dataMessages);
	}

	private void ThreadPoolFunc(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			p.AddProcessFlowInfo(this);
		});
		_inner.Handle(messages);
		List<DataMessage> list = messages.Where((DataMessage p) => p.ProcessFlowInfos.All((ProcessFlowInfo processFlowInfo) => !processFlowInfo.IsBreak && !processFlowInfo.IsError)).ToList();
		if (list.Any())
		{
			string dataFlowOutputTopic = _pubSubClient.GetDataFlowOutputTopic(list.First());
			_pubSubClient.Publish(new DataPipelineEvent(dataFlowOutputTopic, list));
		}
		if (messages.Any((DataMessage e) => e.ProcessFlowInfos.Any((ProcessFlowInfo p) => p.HasUnhandledDebugInfo)))
		{
			string dataDebugTopic = _pubSubClient.GetDataDebugTopic(messages[0].ProcessFlowInfos[0].NodeID);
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
