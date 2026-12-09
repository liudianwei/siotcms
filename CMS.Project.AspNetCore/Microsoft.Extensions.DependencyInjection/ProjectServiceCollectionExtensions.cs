using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Project.AspNetCore.ResolutionStrategy;

namespace Microsoft.Extensions.DependencyInjection;

public static class ProjectServiceCollectionExtensions
{
	public static IServiceCollection AddProjectWithHttp(this IServiceCollection services, Action<ProjectOptions>? setup = null)
	{
		services.AddProject((ProjectOptions Options) =>
		{
			List<IProjectResolutionStrategy> httpResolutionStrategies = new List<IProjectResolutionStrategy>
			{
				new ProjectHttpQueryResolutionStrategy(),
				new ProjectHttpHeadResolutionStrategy(),
				new ProjectHttpCookieResolutionStrategy()
			};
			Options.ResolutionStrategies.ToList().ForEach((IProjectResolutionStrategy strategy) =>
			{
				httpResolutionStrategies.Add(strategy);
			});
			Options.ResolutionStrategies = httpResolutionStrategies.ToArray();
			setup?.Invoke(Options);
		});
		return services;
	}
}
