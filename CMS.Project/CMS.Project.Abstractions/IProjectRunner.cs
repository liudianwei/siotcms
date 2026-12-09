using System;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectRunner
{
	Project? Current { get; }

	ProjectState CurrentState { get; }

	event Action<ProjectState>? CurrentStateChanged;

	Task RunAsync(Project project, bool upgrade = true, bool force = false);

	Task StartAsync();

	Task StopAsync();
}
