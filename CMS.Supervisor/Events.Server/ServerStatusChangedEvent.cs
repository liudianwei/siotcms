using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Events.Server;

public class ServerStatusChangedEvent : ValueChangedMessage<ServerStatus>
{
	public ServerStatusChangedEvent(ServerStatus status)
		: base(status)
	{
	}
}
