using CommunityToolkit.Mvvm.Messaging.Messages;
using Wpf.Ui.Appearance;

namespace CMS.Supervisor.Events.Settings;

public class ThemeChangedEvent : ValueChangedMessage<ThemeType>
{
	public ThemeChangedEvent(ThemeType theme)
		: base(theme)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}
}
