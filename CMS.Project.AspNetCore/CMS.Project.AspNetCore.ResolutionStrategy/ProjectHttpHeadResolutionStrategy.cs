using Microsoft.AspNetCore.Http;

namespace CMS.Project.AspNetCore.ResolutionStrategy;

public class ProjectHttpHeadResolutionStrategy : ProjectHttpResolutionStrategy
{
	public const string ProjectHeadKey = "X-Project";

	public override string? GetProjectIdFromHttpContext(HttpContext httpContext)
	{
		if (httpContext.Request.Headers.TryGetValue("X-Project", out var value))
		{
			return value;
		}
		return null;
	}
}
