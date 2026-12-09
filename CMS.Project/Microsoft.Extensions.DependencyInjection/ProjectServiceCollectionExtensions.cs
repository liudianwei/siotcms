using System;
using System.Collections.Generic;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Project.ResolutionStrategy;

namespace Microsoft.Extensions.DependencyInjection;

public static class ProjectServiceCollectionExtensions
{
	public static IServiceCollection AddProject(this IServiceCollection services, Action<ProjectOptions>? setup = null)
	{
		services.AddScoped<IProjectAccessor, ProjectAccessor>();
		services.AddScoped<IProjectContext, ProjectContext>();
		services.AddTransient<IProjectBuilder, ProjectBuilder>();
		services.AddSingleton<IProjectStorage, InMemoryProjectStorage>();
		services.AddSingleton<ProjectRunner>();
		services.AddSingleton((Func<IServiceProvider, IProjectRunner>)((IServiceProvider x) => x.GetRequiredService<ProjectRunner>()));
		services.AddSingleton((Func<IServiceProvider, IProjectServiceRunner>)((IServiceProvider x) => x.GetRequiredService<ProjectRunner>()));
		services.AddScoped<IProjectPacker, ProjectPacker>();
		services.AddScoped<IProjectUnpacker, ProjectUnpacker>();
		services.AddScoped<IProjectCleaner, ProjectCleaner>();
		services.AddSingleton<IProjectUpgradedCache, JsonProjectUpgradeCache>();
		services.Configure((ProjectOptions options) =>
		{
			List<IProjectResolutionStrategy> list = new List<IProjectResolutionStrategy>
			{
				new ProjectRunnerResolutionStrategy()
			};
			options.ResolutionStrategies = list.ToArray();
			options.ProjectRunWithService = false;
			setup?.Invoke(options);
		});
		return services;
	}
}
