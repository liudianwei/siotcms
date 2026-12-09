using System;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project.ResolutionStrategy;

public class ProjectRunnerResolutionStrategy : IProjectResolutionStrategy
{
	public ValueTask<Project?> ResolveProjectAsync(IServiceProvider serviceProvider)
	{
		return ValueTask.FromResult(serviceProvider.GetService<IProjectRunner>()?.Current);
	}
}
