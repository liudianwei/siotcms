using System;
using System.IO;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project;

public abstract class ProjectWorker : IProjectWorker, IDisposable
{
	private readonly IServiceScope _serviceScope;

	public IServiceProvider ServiceProvider => _serviceScope.ServiceProvider;

	public Project? Project { get; private set; }

	public ProjectWorker(IServiceScopeFactory serviceScopeFactory)
	{
		_serviceScope = serviceScopeFactory.CreateScope();
	}

	public IProjectWorker UseProject(Project project)
	{
		if (!File.Exists(project.FilePath))
		{
			throw new FileNotFoundException(project.FilePath);
		}
		ServiceProvider.GetRequiredService<IProjectContext>().Project = project;
		Project = project;
		return this;
	}

	public void Dispose()
	{
		_serviceScope.Dispose();
	}
}
