using System;
using System.Linq;
using CMS.Framework.AOP.Filters;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Repository.Abstracstions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.AuthorityManagement.Controllers;

[ApiController]
[ApiVersion("1.0")]
[TypeFilter(typeof(LogExceptionAsyncFilterAttribute))]
[TypeFilter(typeof(CMSArgumentExceptionFilterAttribute))]
[Authorize]
public class AuthControllerBase : ControllerBase
{
	/// <summary>
	/// 获得当前登录用户
	/// </summary>
	/// <returns></returns>
	protected CMSUser? GetCurrentUser()
	{
		string idStr = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
		IUserRepository requiredService = HttpContext.RequestServices.GetRequiredService<IUserRepository>();
		if (string.IsNullOrWhiteSpace(idStr))
		{
			return null;
		}
		if (idStr == "SuperAdmin" || idStr == "Tourist")
		{
			return requiredService.AsQueryable().FirstOrDefault((CMSUser p) => p.UserName == idStr);
		}
		if (Guid.TryParse(idStr, out var userId))
		{
			return requiredService.AsQueryable().FirstOrDefault((CMSUser p) => p.Id == userId);
		}
		return null;
	}
}
