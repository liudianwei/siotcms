using System;
using CMS.DataPersistence.Data;
using CMS.Project;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Core;

public class ProjectConnectionStringProvider : IProjectConnectionStringProvider
{
	private readonly IServiceProvider _serviceProvider;

	public ProjectConnectionStringProvider(IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	public string CreateConnectionString(string databaseTag)
	{
		CMS.Project.Project result = _serviceProvider.GetRequiredService<IProjectAccessor>().GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false)
			.GetAwaiter()
			.GetResult();
		if (result == null)
		{
			throw new ProjectNotFoundException();
		}
		return _serviceProvider.GetRequiredService<IDataSourceProvider>().CreateConnectionString(result.Info.Id + "_" + databaseTag);
	}
}
