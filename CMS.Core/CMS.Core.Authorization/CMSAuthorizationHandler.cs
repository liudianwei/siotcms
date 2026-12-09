using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore;
using CMS.Framework.AspNetCore.Models.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Core.Authorization;

public class CMSAuthorizationHandler : AuthorizationHandler<CMSAuthorizationRequirement>, IAuthorizationHandler
{
	private readonly ILogger<CMSAuthorizationHandler> _logger;

	private readonly UserTokenService _userTokenService;

	private readonly TokenInfo _tokenInfo;

	public CMSAuthorizationHandler(ILogger<CMSAuthorizationHandler> logger, UserTokenService userTokenService, IOptions<TokenInfo> options)
	{
		_tokenInfo = options.Value;
		_userTokenService = userTokenService;
		_logger = logger;
	}

	protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, CMSAuthorizationRequirement requirement)
	{
		HttpContext httpContext = (HttpContext)context.Resource;
		if (httpContext.Request.Headers.Authorization.Count == 0)
		{
			context.Fail(new AuthorizationFailureReason(this, "No token"));
			return Task.CompletedTask;
		}
		if (!httpContext.Request.Headers.Authorization.ToString().StartsWith("Bearer"))
		{
			context.Fail(new AuthorizationFailureReason(this, "Token invalid"));
			return Task.CompletedTask;
		}
		if (httpContext.User.Claims.FirstOrDefault((Claim x) => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier") == null)
		{
			context.Fail(new AuthorizationFailureReason(this, "No id claim"));
			return Task.CompletedTask;
		}
		context.Succeed(requirement);
		return Task.CompletedTask;
	}
}
