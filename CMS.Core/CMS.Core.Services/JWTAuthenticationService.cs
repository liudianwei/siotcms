using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore;
using CMS.Framework.AspNetCore.Models.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CMS.Core.Services;

internal class JWTAuthenticationService : IAuthenticateService
{
	private readonly TokenInfo _tokenInfo;

	private readonly ILogger _logger;

	private readonly UserTokenService _userTokenService;

	public JWTAuthenticationService(ILogger<JWTAuthenticationService> logger, UserTokenService userTokenService, IOptions<TokenInfo> tokenInfo)
	{
		_userTokenService = userTokenService;
		_tokenInfo = tokenInfo.Value;
		_logger = logger;
	}

	public async ValueTask<string> IssueToken(string id)
	{
		List<Claim> list = new List<Claim>();
		bool foreNoExpires = false;
		if (!Guid.TryParse(id, out var _))
		{
			if (id == "Tourist")
			{
				foreNoExpires = true;
				list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "Tourist"));
			}
			else
			{
				id = "SuperAdmin";
				list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "SuperAdmin"));
			}
		}
		return await IssueToken(id, list.ToArray(), foreNoExpires);
	}

	public async ValueTask<string> IssueToken(string id, Claim[] claims, bool foreNoExpires = false)
	{
		Claim claim = new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", id);
		claims = ((claims != null) ? claims.Concat(new Claim[1] { claim }).ToArray() : new Claim[1] { claim });
		SigningCredentials signingCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenInfo.Secret ?? string.Empty)), "HS256");
		DateTime? dateTime = (((_tokenInfo.AccessExpiration == 0) | foreNoExpires) ? ((DateTime?)null) : new DateTime?(DateTime.Now.AddMinutes(_tokenInfo.AccessExpiration)));
		string? issuer = _tokenInfo.Issuer;
		string? audience = _tokenInfo.Audience;
		Claim[] claims2 = claims;
		DateTime? expires = dateTime;
		SigningCredentials signingCredentials2 = signingCredentials;
		JwtSecurityToken token = new JwtSecurityToken(issuer, audience, claims2, null, expires, signingCredentials2);
		string token2 = new JwtSecurityTokenHandler().WriteToken(token);
		_logger.LogInformation("Issue token:" + token2);
		await _userTokenService.SetKeyAsync(id, token2, null);
		return token2;
	}
}
