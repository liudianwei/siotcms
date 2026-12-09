using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Services;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline;

public class PubSubClient : ISubscriptionClient, IPublicationClient
{
	private readonly DataPipelineTopicService _topicService;

	private readonly ILogger _logger;

	private readonly Dictionary<string, SubscriptionRecvHandler> _clientTopic = new Dictionary<string, SubscriptionRecvHandler>();

	public string SubscriberName { get; private set; }

	public string GropuName { get; private set; }

	public IReadOnlyCollection<string> Topic => _clientTopic.Keys;

	public string PublisherName { get; private set; }

	public PubSubClient(DataPipelineTopicService topicService, ILogger<DataPipelineEventHandler> logger)
	{
		_topicService = topicService;
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	public void Init(string name, string gropuName = "")
	{
		SubscriberName = name ?? throw new ArgumentNullException("name");
		PublisherName = name;
		GropuName = gropuName;
	}

	public void AddSubscriptionTopic(string topic, SubscriptionRecvHandler handler)
	{
		if (!_clientTopic.ContainsKey(topic))
		{
			_clientTopic.Add(topic, handler);
			_topicService.AddHandler(topic, handler);
		}
	}

	public void RemoveSubscriptionTopic(string topic)
	{
		if (_clientTopic.ContainsKey(topic))
		{
			_topicService.RemoveHandler(topic, _clientTopic[topic]);
			_clientTopic.Remove(topic);
		}
	}

	public void Publish(DataPipelineEvent @event)
	{
		if (_clientTopic.ContainsKey(@event.Topic))
		{
			_logger.LogError("Loop Pub/Sub request blocked in Topic:" + @event.Topic);
		}
		else
		{
			_topicService.Publish(@event);
		}
	}

	public string GetDataFlowOutputTopic(DataMessage message)
	{
		List<string> values = message.ProcessFlowInfos?.Where((ProcessFlowInfo p) => !p.IsBreak && !p.IsError).OrderBy((ProcessFlowInfo p) => p.StepIndex).Select((ProcessFlowInfo p) => $"[{p.NodeType}:{p.NodeID}]")
			.ToList();
		return "DataFlow#" + string.Join('_', values);
	}

	public string GetDataFlowInputTopic(List<IDataPipelineParts> parentPipeline)
	{
		List<string> values = parentPipeline.Select((IDataPipelineParts p) => $"[{p.NodeType}:{p.ID}]").ToList();
		return "DataFlow#" + string.Join('_', values);
	}

	public string GetTableCompleteTopic(string metadataID)
	{
		return "TableComplete#" + metadataID;
	}

	public string GetDataDebugTopic(string nodeId)
	{
		return "DataDebug#" + nodeId;
	}

	public string GetTableChangedTopic(string tableId)
	{
		return "TableChanged#" + tableId;
	}
}
