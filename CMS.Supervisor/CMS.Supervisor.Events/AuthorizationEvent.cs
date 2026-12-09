using CMS.Framework.Authorization;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace CMS.Supervisor.Events;

public class AuthorizationEvent : ValueChangedMessage<IAuthorizationInfoService>
{
	public AuthorizationEvent(IAuthorizationInfoService service)
		: base(service)
	{
	}
}
