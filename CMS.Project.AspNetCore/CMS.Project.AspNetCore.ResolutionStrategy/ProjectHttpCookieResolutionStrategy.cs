using Microsoft.AspNetCore.Http;

namespace CMS.Project.AspNetCore.ResolutionStrategy;

public class ProjectHttpCookieResolutionStrategy : ProjectHttpResolutionStrategy
{
	public const string ProjectCookieKey = "project";

	public override string? GetProjectIdFromHttpContext(HttpContext httpContext)
	{
		if (httpContext.Request.Cookies.TryGetValue("project", out string value))
		{
			return value;
		}
		return null;
	}
}
