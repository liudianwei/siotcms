using CMS.Project.Abstractions;

namespace CMS.Project;

public class ProjectContext : IProjectContext
{
	public Project? Project { get; set; }
}
