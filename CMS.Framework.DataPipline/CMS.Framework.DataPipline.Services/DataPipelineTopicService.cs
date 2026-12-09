using System.Collections.Concurrent;
using System.Collections.Generic;
using CMS.EventBus.Abstractions;

namespace CMS.Framework.DataPipline.Services;

public class DataPipelineTopicService
{
	private readonly IEventBus _eventBus;

	private readonly ConcurrentDictionary<string, List<SubscriptionRecvHandler>> _topicHandlerMap = new ConcurrentDictionary<string, List<SubscriptionRecvHandler>>();

	public IReadOnlyDictionary<string, List<SubscriptionRecvHandler>> TopicHandlerMap => _topicHandlerMap;

	public void AddHandler(string topic, SubscriptionRecvHandler handler)
	{
		_topicHandlerMap.AddOrUpdate(topic, (string text) => new List<SubscriptionRecvHandler> { handler }, (string text, List<SubscriptionRecvHandler> handlers) =>
		{
			handlers.Add(handler);
			return handlers;
		});
	}

	public void RemoveHandler(string topic, SubscriptionRecvHandler handler)
	{
		if (_topicHandlerMap.TryGetValue(topic, out List<SubscriptionRecvHandler> value) && value != null && value.Contains(handler))
		{
			value.Remove(handler);
		}
	}

	public void Publish(DataPipelineEvent @event)
	{
		_eventBus.Publish(@event);
	}

	public bool HasHandler(string topic, SubscriptionRecvHandler handler)
	{
		if (_topicHandlerMap.TryGetValue(topic, out List<SubscriptionRecvHandler> value) && value != null)
		{
			return value.Contains(handler);
		}
		return false;
	}

	public List<SubscriptionRecvHandler>? GetHandlers(string topic)
	{
		if (!_topicHandlerMap.TryGetValue(topic, out List<SubscriptionRecvHandler> value))
		{
			return null;
		}
		return value;
	}

	public DataPipelineTopicService(IEventBus eventBus)
	{
		_eventBus = eventBus;
		_eventBus.Subscribe<DataPipelineEvent, DataPipelineEventHandler>();
	}
}
