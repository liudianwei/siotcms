using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project;

public class ProjectCleaner : ProjectWorker, IProjectCleaner, IProjectWorker
{
	public ProjectCleaner(IServiceScopeFactory serviceScopeFactory)
		: base(serviceScopeFactory)
	{
	}

	public async Task CleanAsync(Project project, IList<string> ids)
	{
		if (project == null)
		{
			throw new ArgumentNullException("project");
		}
		IEnumerable<IProjectCleanUnit> services = ServiceProvider.GetServices<IProjectCleanUnit>();
		foreach (IProjectCleanUnit item in services)
		{
			if (item is IProjectActionWith projectActionWith)
			{
				projectActionWith.Project = Project;
			}
			await item.CleanAsync(project, ids);
		}
	}
}
