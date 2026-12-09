using System;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Microsoft.Extensions.Options;

namespace CMS.Project;

public class ProjectAccessor : IProjectAccessor
{
	private readonly IServiceProvider _serviceProvider;

	private readonly IProjectContext _projectContext;

	private readonly ProjectOptions _options;

	public Project? Project { get; private set; }

	public ProjectAccessor(IServiceProvider serviceProvider, IProjectContext projectContext, IOptions<ProjectOptions> options)
	{
		_serviceProvider = serviceProvider;
		_projectContext = projectContext;
		_options = options.Value;
	}

	public async ValueTask<Project?> GetProjectAsync(bool forceUpdate = false)
	{
		if (_projectContext.Project != null)
		{
			return _projectContext.Project;
		}
		if ((Project == null) | forceUpdate)
		{
			IProjectResolutionStrategy[] resolutionStrategies = _options.ResolutionStrategies;
			for (int i = 0; i < resolutionStrategies.Length; i++)
			{
				Project = await resolutionStrategies[i].ResolveProjectAsync(_serviceProvider);
				if (Project != null)
				{
					break;
				}
			}
		}
		return Project;
	}
}
