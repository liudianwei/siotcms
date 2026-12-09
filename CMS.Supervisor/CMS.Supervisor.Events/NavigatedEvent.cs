using CommunityToolkit.Mvvm.Messaging.Messages;

namespace CMS.Supervisor.Events;

public class NavigatedEvent : ValueChangedMessage<string>
{
	public NavigatedEvent(string pageTag)
		: base(pageTag)
	{
	}
}
