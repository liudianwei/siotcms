using CommunityToolkit.Mvvm.Messaging.Messages;

namespace CMS.Supervisor.Events;

public class AppStatusChangedEvent : ValueChangedMessage<AppStatus>
{
	public AppStatusChangedEvent(AppStatus value)
		: base(value)
	{
	}
}
