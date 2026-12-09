using System.Linq;
using System.Net;
using System.Threading.Tasks;
using CMS.Framework.Authorization.Enums;
using Microsoft.AspNetCore.Http;

namespace CMS.Framework.Authorization.Middlewares;

public class AuthorizationMiddleware
{
	private readonly RequestDelegate _next;

	public AuthorizationMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task InvokeAsync(HttpContext httpContext, IAuthorizationInfoService authorizationInfoService)
	{
		if (!httpContext.Request.Headers.TryGetValue("environment", out var value) || !value.Contains("runningtime"))
		{
			await _next(httpContext);
			return;
		}
		IPAddress ipAddress = httpContext.Connection.RemoteIpAddress;
		if (ipAddress == null)
		{
			httpContext.Response.StatusCode = 403;
			await httpContext.Response.WriteAsync("No IP address detected!");
			return;
		}
		authorizationInfoService.Access(ipAddress, VisitType.Http);
		if (!authorizationInfoService.IsAccessible(ipAddress))
		{
			httpContext.Response.StatusCode = 429;
			await httpContext.Response.WriteAsync("当前服务端访问数过多，请稍后重试");
			authorizationInfoService.Offline(ipAddress, VisitType.Http);
		}
		else
		{
			await _next(httpContext);
			authorizationInfoService.Offline(ipAddress, VisitType.Http);
		}
	}
}
