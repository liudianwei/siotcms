using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectStorage
{
	ValueTask<Project?> GetProjectAsync(string id);

	ValueTask<Project[]> GetAllProjectAsync();

	ValueTask SaveProjectAsync(string id, Project project);

	ValueTask RemoveProjectAsync(string id);
}
