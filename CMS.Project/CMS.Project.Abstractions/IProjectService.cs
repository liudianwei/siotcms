using System;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectService
{
	string Key { get; }

	int Priority { get; }

	bool AuthRequired { get; }

	bool AllowTrial { get; }

	bool AllowBaseAuth { get; }

	ProjectServiceState State { get; }

	string Description { get; }

	Task StartAsync(IServiceProvider serviceProvider);

	Task StopAsync(IServiceProvider serviceProvider);
}
