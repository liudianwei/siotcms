using System.Collections.Generic;
using CMS.Framework.Authorization;
using CMS.Supervisor.Events;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CommunityToolkit.Mvvm.Messaging;

namespace CMS.Supervisor;

public class AuthorizationSubscriber : IAuthorizationSubscriber
{
	private readonly AuthBuilderService _authBuilder;

	public string SubscriberName => "CMS.Supervisor";

	public AuthorizationSubscriber(AuthBuilderService authBuilder)
	{
		_authBuilder = authBuilder;
	}

	public void AuthorizeFailed(IAuthorizationInfoService info)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		_authBuilder.UpdateAuthInfo((SlmAuthStatus)(((int)info.Status == 2) ? 1 : 2));
		IMessengerExtensions.Send<AuthorizationEvent>((IMessenger)(object)WeakReferenceMessenger.Default, new AuthorizationEvent(info));
	}

	public void AuthorizeSucceed(IAuthorizationInfoService info)
	{
		_authBuilder.UpdateAuthInfo((SlmAuthStatus)0);
		IMessengerExtensions.Send<AuthorizationEvent>((IMessenger)(object)WeakReferenceMessenger.Default, new AuthorizationEvent(info));
	}

	public void TrialExpired(IEnumerable<string> trialNames, IAuthorizationInfoService info)
	{
		IMessengerExtensions.Send<AuthorizationEvent>((IMessenger)(object)WeakReferenceMessenger.Default, new AuthorizationEvent(info));
	}
}
