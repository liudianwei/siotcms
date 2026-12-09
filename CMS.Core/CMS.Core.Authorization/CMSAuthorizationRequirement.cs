using Microsoft.AspNetCore.Authorization;

namespace CMS.Core.Authorization;

public class CMSAuthorizationRequirement : IAuthorizationRequirement
{
	public const string Policy = "CMSPolicy";
}
