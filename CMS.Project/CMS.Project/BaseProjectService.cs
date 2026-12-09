using System;
using System.Threading.Tasks;
using CMS.Project.Abstractions;

namespace CMS.Project;

public abstract class BaseProjectService : IProjectService
{
	public abstract string Key { get; }

	public virtual int Priority => 500;

	public ProjectServiceState State { get; private set; }

	public abstract string Description { get; }

	public virtual bool AuthRequired { get; }

	public virtual bool AllowTrial { get; } = true;

	public virtual bool AllowBaseAuth { get; }

	public virtual Task StartAsync(IServiceProvider serviceProvider)
	{
		State = ProjectServiceState.Started;
		return Task.CompletedTask;
	}

	public virtual Task StopAsync(IServiceProvider serviceProvider)
	{
		State = ProjectServiceState.Stopped;
		return Task.CompletedTask;
	}
}
