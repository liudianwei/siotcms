using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectServiceRunner
{
	IReadOnlyCollection<IProjectService> Services { get; }

	event Action<string, ProjectServiceState>? ServiceStateChanged;

	Task<ProjectServiceState?> GetServiceState(string key);

	Task<(bool, string?)> StartServiceAsync(string? key = null);

	Task<(bool, string?)> StopServiceAsync(string? key = null);

	Task<(bool, string?)> ReloadServiceAsync(string? key = null, bool onlyWhenStarted = true);
}
