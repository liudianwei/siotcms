using System;
using System.IO;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.Api;

public class HashBearerHandler : AuthenticationHandler<HashBearerOptions>
{
	public static string? StoredToken { get; set; }

	public HashBearerHandler(IOptionsMonitor<HashBearerOptions> options, ILoggerFactory logger, UrlEncoder encoder)
		: base(options, logger, encoder)
	{
		if (File.Exists(AppConsts.AccessTokenFilePath))
		{
			StoredToken = File.ReadAllText(AppConsts.AccessTokenFilePath);
		}
	}

	protected override Task<AuthenticateResult> HandleAuthenticateAsync()
	{
		if (!string.IsNullOrWhiteSpace(StoredToken))
		{
			string text = string.Empty;
			string text2 = Request.Headers.Authorization;
			if (string.IsNullOrEmpty(text2))
			{
				return Task.FromResult(AuthenticateResult.NoResult());
			}
			if (text2.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
			{
				text = text2.Substring("Bearer ".Length).Trim();
			}
			if (string.IsNullOrEmpty(text))
			{
				return Task.FromResult(AuthenticateResult.NoResult());
			}
			if (string.Equals(StoredToken, text, StringComparison.OrdinalIgnoreCase))
			{
				return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity("hash")), Scheme.Name)));
			}
			return Task.FromResult(AuthenticateResult.Fail("Invalid token"));
		}
		return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity("hash")), Scheme.Name)));
	}
}
