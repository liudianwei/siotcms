using Microsoft.AspNetCore.Http;

namespace CMS.Project.AspNetCore.ResolutionStrategy;

public class ProjectHttpQueryResolutionStrategy : ProjectHttpResolutionStrategy
{
	public const string ProjectQueryKey = "project";

	public override string? GetProjectIdFromHttpContext(HttpContext httpContext)
	{
		if (httpContext.Request.QueryString.HasValue && httpContext.Request.Query.ContainsKey("project"))
		{
			return httpContext.Request.Query["project"];
		}
		return null;
	}
}
