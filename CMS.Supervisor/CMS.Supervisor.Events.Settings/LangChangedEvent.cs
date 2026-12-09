using CommunityToolkit.Mvvm.Messaging.Messages;

namespace CMS.Supervisor.Events.Settings;

public class LangChangedEvent : ValueChangedMessage<string>
{
	public LangChangedEvent(string lang)
		: base(lang)
	{
	}
}
