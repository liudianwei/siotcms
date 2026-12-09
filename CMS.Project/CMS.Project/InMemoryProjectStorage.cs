using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Project.Abstractions;

namespace CMS.Project;

public class InMemoryProjectStorage : IProjectStorage
{
	private Dictionary<string, Project> _projects = new Dictionary<string, Project>();

	public ValueTask<Project?> GetProjectAsync(string id)
	{
		if (!_projects.ContainsKey(id))
		{
			return ValueTask.FromResult<Project>(null);
		}
		return ValueTask.FromResult(_projects[id]);
	}

	public ValueTask<Project[]> GetAllProjectAsync()
	{
		return ValueTask.FromResult(_projects.Values.ToArray());
	}

	public ValueTask SaveProjectAsync(string id, Project project)
	{
		_projects[id] = project;
		return ValueTask.CompletedTask;
	}

	public ValueTask RemoveProjectAsync(string id)
	{
		if (_projects.ContainsKey(id))
		{
			_projects.Remove(id);
		}
		return ValueTask.CompletedTask;
	}
}
