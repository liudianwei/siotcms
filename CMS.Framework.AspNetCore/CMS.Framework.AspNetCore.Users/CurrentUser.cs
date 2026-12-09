using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace CMS.Framework.AspNetCore.Users;

public class CurrentUser : ICurrentUser
{
	public string? UserId { get; set; }

	public string? UserAccount { get; set; }

	public CurrentUser(IHttpContextAccessor httpContextAccessor)
	{
		try
		{
			UserAccount = httpContextAccessor.HttpContext?.User.Identity?.Name;
			Claim claim = httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault((Claim claim2) => claim2.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
			if (claim != null)
			{
				UserId = claim.Value;
			}
		}
		catch (Exception)
		{
			UserId = string.Empty;
			UserAccount = string.Empty;
		}
	}
}
