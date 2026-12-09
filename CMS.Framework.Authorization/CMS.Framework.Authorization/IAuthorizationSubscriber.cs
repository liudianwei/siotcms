using System.Collections.Generic;

namespace CMS.Framework.Authorization;

public interface IAuthorizationSubscriber
{
	string SubscriberName { get; }

	void AuthorizeSucceed(IAuthorizationInfoService info);

	void AuthorizeFailed(IAuthorizationInfoService info);

	void TrialExpired(IEnumerable<string> trialNames, IAuthorizationInfoService info);
}
