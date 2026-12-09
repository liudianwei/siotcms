using System;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project.AspNetCore.ResolutionStrategy;

public abstract class ProjectHttpResolutionStrategy : IProjectResolutionStrategy
{
	public ValueTask<Project?> ResolveProjectAsync(IServiceProvider serviceProvider)
	{
		IHttpContextAccessor requiredService = serviceProvider.GetRequiredService<IHttpContextAccessor>();
		if (requiredService == null || requiredService.HttpContext == null)
		{
			return ValueTask.FromResult<Project>(null);
		}
		IProjectStorage requiredService2 = serviceProvider.GetRequiredService<IProjectStorage>();
		if (requiredService2 == null)
		{
			return ValueTask.FromResult<Project>(null);
		}
		return ResolveProjectAsync(requiredService.HttpContext, requiredService2);
	}

	public async ValueTask<Project?> ResolveProjectAsync(HttpContext httpContext, IProjectStorage projectStorage)
	{
		try
		{
			string projectIdFromHttpContext = GetProjectIdFromHttpContext(httpContext);
			if (projectIdFromHttpContext == null)
			{
				return null;
			}
			return await projectStorage.GetProjectAsync(projectIdFromHttpContext);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public abstract string? GetProjectIdFromHttpContext(HttpContext httpContext);
}
