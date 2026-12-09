using System;
using CMS.Project.AspNetCore;

namespace Microsoft.AspNetCore.Builder;

public static class ProjectAppBuilderExtensions
{
	public static IApplicationBuilder UseDynamicProject(this IApplicationBuilder app)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		return app.UseMiddleware<DynamicProjectMiddleware>(Array.Empty<object>());
	}

	public static IApplicationBuilder UseDynamicProjectCheck(this IApplicationBuilder app)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		return app.UseMiddleware<DynamicProjectCheckMiddleware>(Array.Empty<object>());
	}
}
