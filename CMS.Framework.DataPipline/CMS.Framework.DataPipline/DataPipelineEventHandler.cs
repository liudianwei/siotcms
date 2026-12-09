using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.EventBus.Abstractions;
using CMS.Framework.DataPipline.Services;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline;

public class DataPipelineEventHandler : IIntegrationEventHandlerSync<DataPipelineEvent>, IIntegrationEventHandlerSync, IIntegrationEventHandler<DataPipelineEvent>, IIntegrationEventHandler
{
	private readonly DataPipelineTopicService _topicService;

	private readonly ILogger _logger;

	public DataPipelineEventHandler(DataPipelineTopicService topicService, ILogger<DataPipelineEventHandler> logger)
	{
		_topicService = topicService;
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	public Task Handle(DataPipelineEvent @event)
	{
		List<SubscriptionRecvHandler> handlers = _topicService.GetHandlers(@event.Topic);
		if (handlers == null || handlers.Count == 0)
		{
			return Task.CompletedTask;
		}
		try
		{
			Parallel.ForEach(handlers, (SubscriptionRecvHandler handler) =>
			{
				handler(@event);
			});
		}
		catch (Exception ex)
		{
			_logger.LogWarning(ex, ex.Message);
		}
		return Task.CompletedTask;
	}

	public void HandleSync(DataPipelineEvent @event)
	{
		List<SubscriptionRecvHandler> handlers = _topicService.GetHandlers(@event.Topic);
		if (handlers == null || handlers.Count == 0)
		{
			return;
		}
		try
		{
			handlers.ForEach((SubscriptionRecvHandler p) =>
			{
				p(@event);
			});
		}
		catch (Exception ex)
		{
			_logger.LogWarning(ex, ex.Message);
		}
	}
}
