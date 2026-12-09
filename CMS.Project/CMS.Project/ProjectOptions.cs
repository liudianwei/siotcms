using System;
using CMS.Project.Abstractions;

namespace CMS.Project;

public class ProjectOptions
{
	public bool ProjectRunWithService { get; set; }

	public IProjectResolutionStrategy[] ResolutionStrategies { get; set; } = Array.Empty<IProjectResolutionStrategy>();
}
