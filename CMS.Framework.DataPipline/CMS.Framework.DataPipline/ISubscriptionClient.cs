using System.Collections.Generic;

namespace CMS.Framework.DataPipline;

public interface ISubscriptionClient
{
	string SubscriberName { get; }

	string GropuName { get; }

	IReadOnlyCollection<string> Topic { get; }

	void AddSubscriptionTopic(string topic, SubscriptionRecvHandler handler);

	void RemoveSubscriptionTopic(string topic);
}
