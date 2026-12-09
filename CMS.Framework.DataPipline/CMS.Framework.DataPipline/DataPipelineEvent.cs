using System.Collections.Generic;
using CMS.EventBus.Events;
using CMS.Framework.DataPipline.Models;

namespace CMS.Framework.DataPipline;

public record DataPipelineEvent : IntegrationEvent
{
	public string Topic { get; set; }

	public List<DataMessage> DataMessages { get; set; }

	public DataPipelineEvent()
	{
	}

	public DataPipelineEvent(string topic, List<DataMessage> messages)
	{
		Topic = topic;
		DataMessages = messages;
	}
}
