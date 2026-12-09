using System;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectResolutionStrategy
{
	ValueTask<Project?> ResolveProjectAsync(IServiceProvider serviceProvider);
}
