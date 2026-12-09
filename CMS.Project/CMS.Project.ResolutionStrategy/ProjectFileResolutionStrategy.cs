using System;
using System.IO;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project.ResolutionStrategy;

public class ProjectFileResolutionStrategy : IProjectResolutionStrategy
{
	private readonly string _projectFilePath;

	public ProjectFileResolutionStrategy(string projectFilePath)
	{
		_projectFilePath = projectFilePath;
	}

	public async ValueTask<Project?> ResolveProjectAsync(IServiceProvider serviceProvider)
	{
		if (!File.Exists(_projectFilePath))
		{
			return null;
		}
		try
		{
			return await serviceProvider.GetRequiredService<IProjectFile>().GetProjectAsync(_projectFilePath);
		}
		catch (Exception)
		{
			return null;
		}
	}
}
